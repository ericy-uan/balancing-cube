"""Linear fixed-pad screening. Units are SI after meshing. See docs/RIM.md for limits."""
import csv
import json
from pathlib import Path
import sys
import numpy as np
from elasticity import solve,consistent
from tets import tetrahedra

CAD=Path(__file__).resolve().parent
REPORT=CAD.parent/'validation/rim'
STACK=json.loads((CAD/'reference/v1-mass.json').read_text())['rotors']['Z']
INSTALLED=json.loads((CAD/'reference/wheel-controls.json').read_text())['JHD']
REST_J=STACK['axial_kgm2']-INSTALLED['J_kgm2']
OMEGA=6063.75*np.pi/30
RHO=2700.
G=9.80665

def cases(files=('count.csv','shortlist.csv')):
    out={}
    for filename in files:
        for row in csv.DictReader((REPORT/filename).read_text().splitlines()):
            out[row['wheel']]=row
    return out

def run(key,row,h,web_size=None,stitch_mm=None):
    ri=float(row.get('ri_mm',42 if key in ('JHD','RFCD') else 40))
    web=None if web_size is None else (web_size,ri)
    p,t,err=tetrahedra(CAD.parent/'.work/input'/(key+'.step'),h,web=web,stitch_mm=stitch_mm)
    # The unmounted Main study is compared at its own rear pad, not installed.
    bottom=-5. if key=='RFCD' else 60.5
    x=(p-[0,0,bottom])*.001
    r=np.linalg.norm(p[:,:2],axis=1)
    fixed=(np.abs(x[:,2])<1.e-8)&(r<=18.50001)
    J=float(row['J_kgm2'])
    alpha=.630/(J+REST_J)
    ez=np.array([0.,0.,1.])
    accelerations={
        'spin': OMEGA**2*x*[1,1,0],
        'torque': -alpha*np.cross(ez,x),
        'gravity': np.broadcast_to(-G*ez,x.shape),
        'roll': -2*OMEGA*x[:,0,None]*ez,
        'pitch': -2*OMEGA*x[:,1,None]*ez
    }
    loads=[consistent(x,t,RHO*a) for a in accelerations.values()]
    assert abs(loads[2].sum(0)[2]/(-G*float(row['mass_g'])*.001)-1)<.025
    torque=abs(np.cross(x,loads[1]).sum(0)[2])
    assert abs(torque/(alpha*J)-1)<.025
    assert abs(abs(np.cross(x,loads[3]).sum(0)[1])/(OMEGA*J)-1)<.025
    cent=p[t].mean(1)
    rc=np.linalg.norm(cent[:,:2],axis=1)
    outer=rc>20.5
    rim=r>=49.
    record=dict(wheel=key,mesh_mm=h,nodes=len(x),elements=len(t),clamped=int(fixed.sum()),
                volume_error_pct=100*err)
    modal=[]
    result=dict(zip(accelerations,solve(x,t,fixed,loads,68.3e9,modal=modal,rho=RHO)))
    record.update({f'mode{i+1}_Hz':f for i,f in enumerate(modal)})
    for case,(u,stress) in result.items():
        record[case+'_global_MPa']=stress.max()*1.e-6
        record[case+'_web_rim_MPa']=stress[outer].max()*1.e-6
        record[case+'_web_rim_p99_MPa']=np.percentile(stress[outer],99)*1.e-6
        record[case+'_rim_axial_um']=np.max(np.abs(u[rim,2]))*1.e6
        record[case+'_rim_xy_um']=np.max(np.linalg.norm(u[rim,:2],axis=1))*1.e6
    rz=np.cross(x[rim],result['torque'][0][rim])[:,2]/(r[rim]*.001)**2
    # Distributed angular inertia load. Apparent stiffness is specific to this loading.
    record['torsion_Nm_rad']=torque/abs(rz.mean())
    record['twist_urad']=abs(rz.mean())*1.e6
    spin=result['spin'][1]
    torque_stress=result['torque'][1]
    gyro=np.hypot(result['roll'][1],result['pitch'][1])
    gravity=result['gravity'][1]
    # Conservative combinations of stress norms, independent sensitivities, no torque at no-load speed.
    combos={'continuous':(2983,.094,1,1),'rated':(4550,.085,1,1),'no_load':(5250,0,1,1),
            'launch':(0,.630,0,1),'speed':(6063.75,0,5,1),'shock':(0,0,0,10)}
    for label,(rpm,tau,rate,g) in combos.items():
        f=rpm*np.pi/30/OMEGA
        amp=torque_stress*tau/.630+gyro*f*rate+gravity*g
        bound=spin*f*f+amp
        record[label+'_bound_MPa']=bound.max()*1e-6
        record[label+'_outer_bound_MPa']=bound[outer].max()*1e-6
    # Screen independent cycling with full 0-to-high speed excursion and reversed perturbations.
    # Nominal fully reversed coupon strength is not a part fatigue allowable.
    alternating=.5*spin+torque_stress+5*gyro+gravity
    goodman=alternating/97.e6+.5*spin/310.e6
    record['coupon_index']=goodman.max()
    record['outer_coupon_index']=goodman[outer].max()
    record['worst_yield_ratio']=276/max(record[k+'_bound_MPa'] for k in combos)
    return {k:round(float(v),8) if isinstance(v,(float,np.floating)) else v for k,v in record.items()}

if __name__=='__main__':
    h=float(sys.argv[1])
    refined=sys.argv[2:3]==['refined']
    local=sys.argv[2:3]==['web']
    web=float(sys.argv[3]) if local else None
    data=cases(('refined.csv',)) if refined else cases()
    if local:
        data.update(cases(('refined.csv',)))
    chosen=sys.argv[4 if local else 3 if refined else 2:] or data
    tag=f'web-{web:g}-' if local else 'refined-' if refined else ''
    dest=REPORT/f'elastic-{tag}{h:g}.csv'
    done=list(csv.DictReader(dest.read_text().splitlines())) if dest.exists() else []
    for key in chosen:
        if any(r['wheel']==key for r in done):
            continue
        row=run(key,data[key],h,web)
        print(key,h,row['nodes'],row['mode1_Hz'],row['spin_global_MPa'],row['spin_web_rim_MPa'],flush=True)
        with dest.open('a',encoding='utf8',newline='') as output:
            writer=csv.DictWriter(output,list(row),lineterminator='\n')
            if not done:
                writer.writeheader()
            writer.writerow(row)
        done.append(row)
