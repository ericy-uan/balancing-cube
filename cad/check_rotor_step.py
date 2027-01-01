"""Accept the Onshape single-part STEP only after an independent geometry and interface check."""
from math import pi,sin,cos
from hashlib import sha256
import json
import numpy as np
import cadquery as cq
from OCP.IntCurvesFace import IntCurvesFace_ShapeIntersector
from OCP.gp import gp_Pnt,gp_Lin,gp_Dir
from lens import ROOT,REPORT,section
from replacement import check_wheel

path=ROOT/'exports'/'R1'/'BC-Rotor-R1.step'

def chord_check(s):
    rays=IntCurvesFace_ShapeIntersector()
    rays.Load(s.wrapped,1.e-7)
    rows=[]
    for r in (23,26,30,34,37):
        w,t,z=section(r,40.25,'stout')
        samples=[]
        for i in range(5):
            alpha=pi/6+2*pi*i/5
            centre=gp_Pnt(r*cos(alpha),r*sin(alpha),z)
            lengths=[]
            errors=[]
            for j in range(32):
                angle=j*2*pi/32
                y,dz=cos(angle)*w/2,sin(angle)*t/2
                normal=gp_Dir(-sin(alpha)*y,cos(alpha)*y,dz)
                rays.Perform(gp_Lin(centre,normal),0,7)
                assert rays.IsDone() and rays.NbPnt()>=1,(r,i,j)
                d=min(rays.WParameter(k+1) for k in range(rays.NbPnt()))
                lengths.append(d)
                errors.append(abs(d-np.hypot(y,dz)))
            samples.append([lengths[0]+lengths[16],lengths[8]+lengths[24],max(errors),
                            max(abs(lengths[k]-lengths[(16-k)%32]) for k in range(32))])
        a=np.array(samples)
        rows.append(dict(radius_mm=r,nominal_width_mm=w,nominal_thickness_mm=t,nominal_z_seat_mm=z-60.5,
                         width_mm=float(a[:,0].mean()),thickness_mm=float(a[:,1].mean()),
                         max_profile_delta_mm=float(a[:,2].max()),max_mirror_delta_mm=float(a[:,3].max())))
    return rows

if __name__=='__main__':
    s=cq.importers.importStep(str(path)).val()
    print(len(s.Solids()),len(s.Faces()),s.isValid(),s.Center(),s.Volume(),flush=True)
    assert s.isValid() and len(s.Solids())==1
    rows=chord_check(s)
    print(rows,flush=True)
    assert max(r['max_profile_delta_mm'] for r in rows)<.01
    # Compare reimport to the native mass API on a 1 µm numerical scale.
    # The builder retains 0.1 µm for its own unexported source. Neither is a balance tolerance.
    report=check_wheel(s,exchange=True)
    source=json.loads((ROOT/'cad/reference/r1-wheel.json').read_text())
    assert np.linalg.norm(source['centre_mm'][:2])*1000<1.
    assert abs(report['wheel']['mass_g']-source['mass_g'])<.02
    assert abs(report['wheel']['J_kgm2']/source['J_kgm2']-1)<.0002
    report.update(sha256=sha256(path.read_bytes()).hexdigest(),sections=rows,
                  samples='5 free-span stations x 5 arms x 32 rays through the Onshape STEP')
    print(report['wheel'],flush=True)
    (REPORT/'step-check.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf8')
