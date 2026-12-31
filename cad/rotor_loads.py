"""Static load comparison. Recreate inputs with check_rims.py. Results are not allowable stresses."""
from math import pi
import csv
import sys
import numpy as np
from tets import tetrahedra
from elasticity import consistent,solve
from wheel_study import HERE,SENSITIVITY,STACK_FIXED,G,V1_WHEEL
from rim_depth import section_properties

def test(name,h):
    # Keep these targets tied to the CAD comparison without importing OpenCascade alongside gmsh.
    if name=='v1':
        wheel=V1_WHEEL
        rho=2700.
    else:
        from rim_depth import CASES
        case=CASES[name]
        rho=case[-1]
        wheel=section_properties(*case)
    E=71.0e9 if rho==2800. else 68.3e9
    p,t,err=tetrahedra(HERE.parent/'.work/input'/f'wheel-{name}.step',h)
    x=p*.001
    r=np.linalg.norm(p[:,:2],axis=1)
    clamp=(np.abs(p[:,2]-60.5)<1.e-5)&(r>=12.1-1.e-6)&(r<=18.5+1.e-6)
    omega=SENSITIVITY*pi/30
    angular_accel=.630/(wheel[1]+STACK_FIXED[1])
    e=np.eye(3)
    loads={
        'rotation': omega**2*(x*([1,1,0])),
        'acceleration': -angular_accel*np.cross(e[2],x),
        'axial_1g':np.broadcast_to(-G*e[2],x.shape),
        'gyro_1rad_s':-2*omega*x[:,0,None]*e[2]
    }
    f=[consistent(x,t,rho*a) for a in loads.values()]
    assert abs(f[2].sum(axis=0)[2]/(-G*wheel[0])-1)<.025
    # Validate nodal moment of the tangential load against the independent polar integral.
    tz=np.cross(x,f[1]).sum(axis=0)[2]
    assert abs(tz/(-angular_accel*wheel[1])-1)<.025
    centers=p[t].mean(axis=1)
    shell=np.linalg.norm(centers[:,:2],axis=1)>20.5
    for key,(u,stress) in zip(loads,solve(x,t,clamp,f,E)):
        yield dict(wheel=name,mesh_mm=h,nodes=len(x),elements=len(t),fixed=int(clamp.sum()),
                   volume_error_pct=round(err*100,5),case=key,
                   peak_MPa=round(float(stress.max())/1e6,7),
                   web_and_rim_peak_MPa=round(float(stress[shell].max())/1e6,7),
                   web_and_rim_p99_MPa=round(float(np.percentile(stress[shell],99))/1e6,7),
                   max_in_plane_um=round(float(np.linalg.norm(u[:,:2],axis=1).max())*1e6,6),
                   max_axial_um=round(float(abs(u[:,2]).max())*1e6,6))

if __name__=='__main__':
    if len(sys.argv)>1:
        print(*test(sys.argv[1],float(sys.argv[2])),sep='\n')
    else:
        results=[]
        for h in (2.3,1.6,1.15):
            for name in ('v1','light','capacity','wide','six'):
                rows=list(test(name,h))
                results.extend(rows)
                print(name,h,rows[0]['nodes'],rows[0]['web_and_rim_peak_MPa'],rows[2]['max_axial_um'], flush=True)
        with (HERE/'variants/rotor-elasticity.csv').open('w',encoding='utf8',newline='') as f:
            writer=csv.DictWriter(f,list(results[0]),lineterminator='\n')
            writer.writeheader()
            writer.writerows(results)
