"""Integrate component B-reps with uniform density or specified total mass, in SI."""
from functools import lru_cache
import numpy as np
import cadquery as cq
import json
from assembly import installed, solid, PARTS
from geometry import ROOT, MATERIALS

def shift(r):
    return np.dot(r,r)*np.eye(3)-np.outer(r,r)

@lru_cache(None)
def props(key):
    p=PARTS[key]
    s=solid(key)
    if isinstance(p.solid,cq.Shape):
        # Adaptive integration is important on the revised lofts and rolling-ball blends.
        from OCP.BRepGProp import BRepGProp
        from OCP.GProp import GProp_GProps
        if key=='Rotor':
            from wheel_controls import rotor_properties
            props3,err=rotor_properties(s)
        else:
            props3=GProp_GProps()
            err=BRepGProp.VolumeProperties_s(s.wrapped,props3,1.e-8,True,False)
        assert err<1.e-6 and p.mass is None
        rho=MATERIALS[p.mat][1]*1.e-6
        tensor=props3.MatrixOfInertia()
        I=np.array([[tensor.Value(i+1,j+1) for j in range(3)] for i in range(3)])
        return props3.Mass()*rho,np.array(props3.CentreOfMass().Coord())*.001,I*rho*1.e-6
    vol=s.Volume()
    mass=p.mass/1000 if p.mass is not None else vol*MATERIALS[p.mat][1]*1e-6
    com=np.array(s.Center().toTuple())*.001
    inertia=np.array(cq.Shape.matrixOfInertia(s))*mass/vol*1e-6
    return mass,com,inertia

def aggregate(group):
    total=0.
    first=np.zeros(3)
    origin=np.zeros((3,3))
    for inst in group:
        m,centre,tensor=props(inst.key)
        R=inst.mat[:3,:3]
        c=R @ centre+inst.mat[:3,3]*.001
        total+=m
        first+=m*c
        origin+=R @ tensor @ R.T+m*shift(c)
    com=first/total
    I=origin-total*shift(com)
    assert np.allclose(I,I.T) and np.min(np.linalg.eigvalsh(I))>0
    return dict(kg=total,com_m=com.tolist(),inertia_kgm2=I.tolist())

def report():
    parts=installed()
    total=aggregate(parts)
    body=aggregate([p for p in parts if not p.spin])
    rotors={}
    for k,axis in enumerate('XYZ'):
        group=[p for p in parts if p.spin==axis]
        ref=next(p for p in group if p.key=='Shaft')
        loc=ref.mat[:3,:3] @ [0,0,.053]+ref.mat[:3,3]*.001
        spin=aggregate(group)
        span=np.array(spin['com_m'])-loc
        spin['bearing_m']=loc.tolist()
        spin['axial_kgm2']=spin['inertia_kgm2'][k][k]+spin['kg']*shift(span)[k,k]
        spin['eccentricity_m']=np.linalg.norm(np.delete(span,k))
        rotors[axis]=spin
    assert abs(body['kg']+sum(r['kg'] for r in rotors.values())-total['kg'])<1e-9
    assert np.ptp([r['axial_kgm2'] for r in rotors.values()])<1e-10
    return dict(count=len(parts),total=total,fixed=body,rotors=rotors,
                component_g={k:round(props(k)[0]*1000,7) for k in sorted({p.key for p in parts})})

if __name__=='__main__':
    r=report()
    out=ROOT/'cad'/'mass.json'
    out.write_text(json.dumps(r,indent=2)+'\n',encoding='utf8')
    print('Mass',round(r['total']['kg'],6),'kg, COM in mm',np.round(np.array(r['total']['com_m'])*1000,3))
    print('Stack J',r['rotors']['X']['axial_kgm2'],'kg m², estimated eccentricity',
          r['rotors']['X']['eccentricity_m']*1e6,'micrometres')
