"""Installed and unmounted Main wheels. All local dimensions in mm."""
import json
from functools import lru_cache
from geometry import ROOT, O, Z, brep, cut, cyl, ring, annulus, cone, box
from OCP.BRepGProp import BRepGProp
from OCP.GProp import GProp_GProps

@lru_cache(maxsize=2)
def rotor_properties(solid):
    props=GProp_GProps()
    error=BRepGProp.VolumeProperties_s(solid.wrapped,props,1.e-8,True,False)
    x,y,_=props.CentreOfMass().Coord()
    if x*x+y*y>=1.e-8:
        # AP242 trimmed splines can defeat the default quadrature error estimate.
        # Integrate with independent Gauss-Kronrod rules split at the B-spline knots.
        props=GProp_GProps()
        error=BRepGProp.VolumePropertiesGK_s(solid.wrapped,props,1.e-6,True,True,True,True,False)
    assert 0<=error<1.e-6,error
    return props,error

def precise(solid):
    props,error=rotor_properties(solid)
    return props.Mass(),props.MatrixOfInertia().Value(3,3),props.CentreOfMass().Coord(),error

def alternate():
    """Reconstruct Main RFCD from Sketch 2, its four extrusions and the paired 0.3 chamfers."""
    pilot=brep(cut(cyl(20.5,-5,1.5),cyl(12.1,-7,7),*(cyl(1.7,-7,7,x,y) for x,y in ring(6,15.5))))
    outer=brep(cut(annulus(49.5,42,-4,4),cut(cyl(50,3.5,4.3),cone(49.7,48.9,3.5,4.3)),
                   cut(cyl(50,-4.3,-3.5),cone(48.9,49.7,-4.3,-3.5))))
    arm=brep(box(19,43,-2.5,2.5,-1.5,1.5))
    return pilot.fuse(outer,*(arm.rotate(O,Z,90+i*60) for i in range(6))).clean().Solids()[0]

def metrics(solid,*,integration_check_um=.1):
    assert len(solid.Solids())==1 and solid.isValid()
    vol,polar,(x,y,z),err=precise(solid)
    assert err<1e-6 and (x*x+y*y)**.5*1000<integration_check_um, (err,x,y)
    return dict(volume_mm3=vol,mass_g=vol*.0027,J_kgm2=polar*2.7e-12,
                specific_mm2=polar/vol,centre_z_mm=z,radial_offset_um=(x*x+y*y)**.5*1000)

def controls():
    from check import PARTS
    baseline=json.loads((ROOT/'cad/reference/main-2027-01-01.json').read_text())['wheel_studio']
    shapes={'JHD':brep(PARTS['Rotor'].solid),'RFCD':alternate()}
    for key,shape in shapes.items():
        r=metrics(shape)
        assert abs(r['volume_mm3']-baseline[key]['volume_mm3'])<.0001
        if baseline[key]['installed']:
            assert abs(r['J_kgm2']-baseline[key]['Izz_kg_m2'])<1e-12
    return shapes

if __name__=='__main__':
    outfile=ROOT/'cad/reference/wheel-controls.json'
    values={k:metrics(s) for k,s in controls().items()}
    outfile.write_text(json.dumps(values,indent=2)+'\n',encoding='utf8')
    print(values)
