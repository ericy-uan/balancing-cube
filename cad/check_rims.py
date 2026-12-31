"""Compare integrated section and OpenCascade inertia before building the wheel into the assembly."""
import math
import numpy as np
import cadquery as cq
from geometry import brep, INPUT, ROOT
from rim import rimmed
from rim_depth import section_properties
from wheel_study import metrics, V1_WHEEL

# CadQuery output in .work is also the input to the independent tetrahedral study.
CASES={
    'light':(3,5.,2.5,42.7,11.,2800.),
    'capacity':(3,5.,2.5,41.6,11.,2800.),
    'wide':(3,6.,3.,42.4,11.,2700.),
    'six':(6,5.,2.5,42.5,11.,2700.),
}

def compare(name,case):
    shape=brep(rimmed(*case[:-1]))
    assert shape.isValid() and len(shape.Solids())==1
    b=shape.BoundingBox()
    np.testing.assert_allclose([b.xlen,b.ylen,b.zmin,b.zmax],[100.,100.,58.5,69.5],atol=1e-6)
    density=case[-1]
    c=shape.Center()
    m=shape.Volume()*1.e-9*density
    J=np.array(cq.Shape.matrixOfInertia(shape))*1.e-15*density
    model=np.array([m,J[2,2],m*(c.z-53)*1.e-3])
    np.testing.assert_allclose(model,section_properties(*case),rtol=1.e-7,atol=1.e-12)
    assert abs(J[0,0]-J[1,1])<1e-11 and math.hypot(c.x,c.y)<1e-6
    assert np.max(np.abs(np.triu(J,k=1)))<1.e-11
    print(name,'mass g, axial J, specific J, rear clearance',round(m*1000,5),J[2,2],
          round(metrics(model)['wheel_J_per_m_mm2'],3),round(b.zmin-56.5,4),flush=True)
    path=str(INPUT/f'wheel-{name}.step')
    shape.exportStep(path)
    back=cq.importers.importStep(path).val()
    assert back.isValid() and len(back.Solids())==1
    assert abs(back.Volume()-shape.Volume())<.01

if __name__=='__main__':
    source=cq.importers.importStep(str(ROOT/'exports/01-drive-core.step')).val()
    ref,=[s for s in source.Solids() if abs(s.Volume()*.0000027-V1_WHEEL[0])<1.e-7]
    assert ref.isValid()
    ref.exportStep(str(INPUT/'wheel-v1.step'))
    for name,case in CASES.items():
        compare(name,case)
