"""Search rounded pockets on a 2 mm lattice by original elastic energy and first mode.
Re-solve finalists with the recessed floors. Direct slicing controls the final choice.
"""
import numpy as np
import json
from itertools import product
from panel_design import HOLES,corners,VENTS,AREAS,lands
from panel_plate import solve
from panel_compare import stiffness
from panel_slice import REPORT

def candidates(key):
    _,_,(x,y,f)=solve(key,132,[0]*len(AREAS[key]),mode_map=True)
    # Integral images of cell energy, plus an excluded-region map.
    field=np.zeros((132,132,f.shape[1]+1))
    field[(x+66).astype(int),(y+66).astype(int),:-1]=f
    X,Y=np.meshgrid(np.arange(132)-65.5,np.arange(132)-65.5,indexing='ij')
    bad=(np.minimum(abs(X),abs(Y))>54)|((abs(X)<9)&(abs(Y)<9))
    for i,j in corners+HOLES[key]:
        bad|=np.hypot(X-i,Y-j)<6.71
    for i,j,w in VENTS[key]:
        bad|=np.hypot(np.maximum(abs(X-i)-w/2,0),Y-j)<7.21
    if key=='PowerCover':
        bad|=np.hypot(np.maximum(abs(X+38)-14,0),np.maximum(abs(Y-30.5)-19,0))<4.71
    field[:,:,-1]=bad
    p=np.pad(field.cumsum(0).cumsum(1),((1,0),(1,0),(0,0)))
    def sums(box):
        a,b,A,B=box.T+66
        return p[A,B]+p[a,b]-p[A,b]-p[a,B]
    # Width of an unsupported recess limited to 20, length to 42. Mirror the vented pair.
    groups=[]
    for w,h in product(range(12,43,2),repeat=2):
        if min(w,h)>20 or w*h<300:
            continue
        x0=4 if key!='PowerCover' else -60
        i,j=np.meshgrid(np.arange(x0,61-w,2),np.arange(-60,61-h,2))
        box=np.column_stack((i.ravel(),j.ravel(),i.ravel()+w,j.ravel()+h))
        if key=='RearCover':
            box=box[(box[:,1]+box[:,3])==0]
        score=sums(box)
        if key!='PowerCover':
            score+=sums(box[:,[2,1,0,3]]*[-1,1,-1,1])
        valid=(score[:,-1]==0)&(score[:,:-1].max(1)<.18)
        if valid.any():
            groups.append(np.column_stack((box[valid],score[valid,:-1])))
    z=np.vstack(groups)
    a,b,A,B=z[:,:4].T
    area=(A-a)*(B-b)
    if key=='PowerCover':
        # Test pairs separated by at least one full rib. Also protect the central instrument path.
        score=z[:,4:].max(1)
        shortlist=[]
        for i,j in product(range(-60,60,20),repeat=2):
            inside=np.flatnonzero((a>=i)&(a<i+20)&(b>=j)&(b<j+20))
            for f in np.linspace(.012,.065,10):
                ids=inside[score[inside]<=f]
                if len(ids):shortlist.append(ids[(area[ids]-score[ids]*1000).argmax()])
        ids=np.unique(shortlist)
        l,r=np.triu_indices(len(ids),k=1)
        l,r=ids[l],ids[r]
        ok=(A[l]+5<=a[r])|(A[r]+5<=a[l])|(B[l]+5<=b[r])|(B[r]+5<=b[l])
        l,r=l[ok],r[ok]
        boxes=np.stack((z[l,:4],z[r,:4]),1)
        weight=area[l]+area[r]
        costs=z[l,4:]+z[r,4:]
    else:
        boxes=np.stack((z[:,:4],z[:,[2,1,0,3]]*[-1,1,-1,1]),1)
        weight=2*area
        costs=z[:,4:]
    return boxes.astype(int),weight,np.maximum(costs,0)

def sweep():
    data={}
    for k in AREAS:
        boxes,weight,costs=candidates(k)
        print(k,len(boxes),flush=True)
        base=solve(k,88,[0]*len(AREAS[k]))[0]
        scores=.75*costs.max(1)+.25*costs.mean(1)
        chosen=[]
        for limit in [.025,.035,.045,.055,.065,.075,.085,.10,.12,.15]:
            ids=np.flatnonzero(scores<=limit)
            if len(ids)==0:continue
            j=ids[(weight[ids]-scores[ids]*800).argmax()]
            if j not in chosen:chosen.append(j)
        runs=[]
        for idx in chosen:
            layout={k:boxes[idx].tolist()}
            lands(k,layout)
            r=solve(k,88,[1.8]*2,areas=layout)[0]
            keep=stiffness(base,r)
            print(k,layout[k],int(weight[idx]),round(min(keep.values()),3),flush=True)
            runs.append(dict(bounds=layout[k],nominal_rectangle_area_mm2=int(weight[idx]),
                             energy_fractions=costs[idx].tolist(),ratios=keep))
        data[k]=dict(candidates=len(boxes),finalists=runs)
    (REPORT/'layout-search.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf8')

if __name__=='__main__':sweep()
