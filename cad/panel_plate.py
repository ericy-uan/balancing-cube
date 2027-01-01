"""Flat panel comparison in N and mm. Mixed transverse shear, bilinear rotations.
No impact, preload, geometric nonlinearity, or local strength certification.
"""
from itertools import product
import numpy as np
from scipy.sparse import coo_matrix
from scipy.sparse.linalg import eigsh, splu, LinearOperator
from panel_design import (AREAS,VENTS,HOLES,PLAN_R,ROOT_R,corners,cradle_locs,power_locs)

NU=.32
E=1510.
G=400.
CASES=('distributed','patch','twist','payload')
SIGN=np.array([[-1,-1],[1,-1],[1,1],[-1,1]],float).T

def element(h,nu=NU):
    """Return local unit bending, shear, uniform biaxial geometric and stress matrices."""
    D=np.array([[1,nu,0],[nu,1,0],[0,0,(1-nu)/2]])/(1-nu**2)
    a,b=SIGN
    def shape(x,y):
        return (1+x*a)*(1+y*b)/4,a*(1+y*b)/(2*h),b*(1+x*a)/(2*h)
    def shear(x,y):
        n,nx,ny=shape(x,y)
        r=np.zeros((2,12))
        r[0,0::3],r[1,0::3],r[0,1::3],r[1,2::3]=nx,ny,-n,-n
        return r
    def bend(x,y):
        _,nx,ny=shape(x,y)
        B=np.zeros((3,12))
        B[0,1::3],B[1,2::3],B[2,1::3],B[2,2::3]=nx,ny,ny,nx
        return B
    Kb,Ks,Kg=np.zeros((3,12,12))
    for x,y in product(np.array([-1,1])/np.sqrt(3),repeat=2):
        B=bend(x,y)
        T=sum(shear(0,i)[0]*(1+y*i)/2 for i in (-1,1))
        U=sum(shear(i,0)[1]*(1+x*i)/2 for i in (-1,1))
        H=np.stack((T,U))
        W=shear(x,y)[:,::3]
        Kb+=B.T@D@B*h*h/4
        Ks+=H.T@H*h*h/4
        Kg[::3,::3]+=W.T@W*h*h/4
    assert (np.linalg.eigvalsh(Kb+Ks)<1e-10).sum()==3
    return Kb,Ks,Kg,D@bend(0,0)

def domain(key,n):
    t=np.linspace(-66,66,n+1)
    u,v=np.meshgrid(t,t)
    ids=np.arange((n+1)**2).reshape(u.shape)
    cells=np.stack((ids[:-1,:-1],ids[:-1,1:],ids[1:,1:],ids[1:,:-1]),-1).reshape(-1,4)
    u,v=u.ravel(),v.ravel()
    x,y=u[cells].mean(1),v[cells].mean(1)
    wall=66-np.maximum(abs(x),abs(y))
    if key:
        wall=np.minimum(wall,4-np.hypot(np.maximum(abs(x)-62,0),np.maximum(abs(y)-62,0)))
        for i,j in corners+HOLES[key]:
            wall=np.minimum(wall,np.hypot(x-i,y-j)-1.7)
        for i,j,w in VENTS[key]:
            wall=np.minimum(wall,np.hypot(np.maximum(abs(x-i)-w/2,0),y-j)-1.5)
        if key=='PowerCover':
            wall=np.minimum(wall,np.maximum(abs(x+38)-12,abs(y-30.5)-17))
    good=wall>0
    return u,v,cells[good],x[good],y[good],wall[good]

def design(key,x,y,depths,areas=AREAS,plan=PLAN_R,root=ROOT_R):
    t=np.full(x.shape,3.)
    rim=np.zeros(x.shape)
    zones=[]
    for (a,b,A,B),depth in zip(areas[key],depths,strict=True):
        dx=abs(x-(a+A)/2)-(A-a)/2+plan
        dy=abs(y-(b+B)/2)-(B-b)/2+plan
        inside=plan-np.hypot(np.maximum(dx,0),np.maximum(dy,0))-np.minimum(np.maximum(dx,dy),0)
        mask=inside>0
        zones.append(mask)
        if depth:
            t[mask]-=depth
            rise=root-np.sqrt(root**2-np.clip(root-inside,0,root)**2)
            t[mask]+=rise[mask]
            rim[(inside<=0)&(inside>-.84)]=np.maximum(rim[(inside<=0)&(inside>-.84)],depth)
    return t,rim,zones

def laminate(t,wall,rim,top=5,core=.15,bottom=3):
    """Outer face at z=0. Integrate skin and smeared core about their elastic centroid."""
    a=np.minimum(t,.2*bottom)
    b=np.maximum(a,t-np.maximum(.2*top,rim))
    f=np.where(wall<=.84,1.,core)
    A=t-(1-f)*(b-a)
    c=(t**2-(1-f)*(b**2-a**2))/(2*A)
    I=(t**3-(1-f)*(b**3-a**3))/3-A*c*c
    shear=t*t/(t+(1/f-1)*(b-a))
    assert (I>0).all() and (shear>0).all()
    return I,shear,np.maximum(c,t-c)

def solve(key,n,depths,*,top=5,core=.15,bottom=3,modulus=E,shear=G,support='screws',buckling=True,areas=AREAS,mode_map=False,
          plan=PLAN_R,root=ROOT_R,local=False):
    h=132/n
    u,v,cells,x,y,wall=domain(key,n)
    if key:
        t,rim,zones=design(key,x,y,depths,areas,plan,root)
        I,A,c=laminate(t,wall,rim,top,core,bottom)
        fixed=np.minimum.reduce([np.hypot(u-a,v-b) for a,b in corners])<=3.35
        if support=='ledge':
            fixed|=(np.maximum(abs(u),abs(v))>=62.8)|(np.minimum(abs(u),abs(v))>=54)
        else:
            assert support=='screws'
    else:
        t=np.full(x.shape,.8)
        I,A,c,zones=t**3/12,t,t/2,[]
        fixed=(abs(u)==66)|(abs(v)==66)
    dof=(3*cells[:,:,None]+np.arange(3)).reshape(-1,12)
    active=np.zeros(len(u)*3,dtype=bool)
    active[dof]=True
    active[::3]&=~fixed
    index=np.full(active.shape,-1)
    index[active]=np.arange(active.sum())
    row,col=index[np.broadcast_to(dof[:,:,None],(len(x),12,12))],index[np.broadcast_to(dof[:,None,:],(len(x),12,12))]
    keep=(row>=0)&(col>=0)
    rows,cols=row[keep],col[keep]
    def assemble(k):
        return coo_matrix((np.broadcast_to(k,keep.shape)[keep],(rows,cols)),shape=(active.sum(),)*2).tocsc()
    Kb,Ks,Kg,B=element(h)
    wi=I*modulus
    wa=A*(5/6)*shear
    K=assemble(wi[:,None,None]*Kb+wa[:,None,None]*Ks)
    lu=splu(K)
    cases=CASES+tuple('floor'+str(i+1) for i in range(len(zones))) if local else CASES
    F=np.zeros((len(u)*3,len(cases)))
    def load(case,mask,force):
        assert mask.any()
        F[::3,case]+=np.bincount(cells[mask].ravel(),minlength=len(u))*(force/(4*mask.sum()))
    load(0,np.ones(len(x),bool),10)
    load(1,np.hypot(x,y)<=8,10)
    for a,b in product((-1,1),repeat=2):
        load(2,np.hypot(x-36*a,y-54*b)<=4,2.5*a*b)
    if local:
        for i,(a,b,A,B_) in enumerate(areas[key]):
            load(4+i,np.hypot(x-(A+a)/2,y-(B_+b)/2)<=6,10)
    def hardware(positions,kg):
        for a,b in positions:
            load(3,np.hypot(x-a,y-b)<=3.7,kg*9.80665*3/len(positions))
    if key=='LogicCover':
        hardware(HOLES[key],.10)
    elif key=='PowerCover':
        hardware(cradle_locs,.22)
        hardware(power_locs,.05)
        load(3,np.maximum(abs(x+38)-12,abs(y-30.5)-17)<=2,.02*9.80665*3)
    assert np.allclose(abs(F).sum(0)[:3],10)
    U=np.zeros_like(F)
    U[active]=lu.solve(F[active])
    assert np.linalg.norm(K@U[active]-F[active])<1e-6
    le=U[dof]
    stress=(B@le)*(modulus*c[:,None,None])
    vm=np.sqrt(stress[:,0]**2+stress[:,1]**2-stress[:,0]*stress[:,1]+3*stress[:,2]**2)
    energy=np.sum(le*((Kb@le)*wi[:,None,None]+(Ks@le)*wa[:,None,None]),1)
    work=(U*F).sum(0)
    assert np.allclose(energy.sum(0),work,atol=1e-8)
    fractions=energy/np.maximum(work,1e-20)
    out={'n':n,'edge_mm':h,'elems':len(x),'dof':int(active.sum()),'plate_mm3':float(t.sum()*h*h)}
    for i,label in enumerate(cases):
        if work[i]>0:
            out[label+'_mm']=float(np.max(abs(U[::3,i])))
            out[label+'_Nmm']=float(work[i])
            out[label+'_p99_MPa']=float(np.percentile(vm[:,i],99))
            out[label+'_max_MPa']=float(vm[:,i].max())
    if buckling:
        H=assemble(Kg)
        inv=LinearOperator(K.shape,lu.solve)
        vals,vec=eigsh(K,k=1,M=H,sigma=0,OPinv=inv,v0=np.random.default_rng(1).normal(size=K.shape[0]),tol=1e-7)
        assert vals[0]>0
        assert np.linalg.norm(K@vec[:,0]-vals[0]*(H@vec[:,0]))<1e-5*vals[0]*np.linalg.norm(H@vec[:,0])
        out['compression_N_mm']=float(vals[0])
        if mode_map:
            mode=np.zeros(active.shape)
            mode[active]=vec[:,0]
            m=mode[dof]
            en=np.sum(m*((m@Kb)*wi[:,None]+(m@Ks)*wa[:,None]),1)
            fractions=np.column_stack((fractions,en/en.sum()))
    return out, np.array([fractions[z].sum(0) for z in zones]), (x,y,fractions)

def benchmark(n=66):
    d,*_=solve(None,n,[])
    D=E*.8**3/(12*(1-NU**2))
    coeff=d['distributed_mm']*D/(10*132**2)
    ratio=d['compression_N_mm']*132**2/(2*np.pi**2*D)
    assert abs(coeff/.004062-1)<.01 and abs(ratio-1)<.01
    return {'mesh':n,'wD_qL4':float(coeff),'compression_ratio':float(ratio)}

if __name__=='__main__':
    import json
    from panel_slice import REPORT
    data={'square':[benchmark(n) for n in (44,66,88)]}
    for key,regions in AREAS.items():
        row,frac,_=solve(key,88,[0]*len(regions))
        data[key]=dict(control=row,energy_share=frac.tolist())
        print(key,row,flush=True)
        print(np.round(frac*100,2))
    (REPORT/'control-energy.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf8')
