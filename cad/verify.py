"""Continuous upper bounds for the occupied volume of each spinning stack."""
import json
from geometry import cyl, brep, ROOT
from assembly import installed,location,joint,np
from interference import audit,overlap,bounds
from harness import ROUTES

def sweeps(parts):
    # Shank and head envelopes fit the same axial bands as the hub and rim.
    # Extend the sleeve to the front of the rim. Ignoring holes is conservative.
    # The conservative third cylinder includes the V2 rear rim extension.
    bands=[(3,53,57),(18.5,57,60.5),(50,58.5,69.5)]
    result={}
    other={}
    shapes={p.ref:p.shape() for p in parts}
    for i,axis in enumerate('ZXY'):
        m=location(joint('Frame',i,'Carrier'))
        stack=[brep(cyl(*b)).moved(m) for b in bands]
        box=[bounds(s) for s in stack]
        hits=[]
        for p in parts:
            shape=shapes[p.ref]
            if p.spin==axis:
                rem=shape.cut(*stack)
                vol=sum(s.Volume() for s in rem.Solids())
                assert vol<1e-4,(p.ref,vol)
                continue
            for a,b in zip(stack,box):
                if overlap(b,bounds(shape)):
                    vol=sum(s.Volume() for s in a.intersect(shape).Solids())
                    if vol>1e-5:hits.append((p.ref,vol))
        # Compare full sweeps, not just the other two rotors at one angle.
        for name,old in other.items():
            assert min(a.distance(b) for a in old for b in stack)>0,(name,axis)
        other[axis]=stack
        def dist(b,name):
            return round(stack[b].distance(shapes[axis+' / '+name]),6)
        result[axis]=dict(interferences=hits,radial_mm=dist(2,'Shield'),outer_mm=dist(2,'Window'),
                          back_mm=dist(1,'Carrier'),head_mm=min(dist(1,'Motor bolt '+str(k)) for k in (1,2,3)))
        result[axis]['rim_rear_mm']=dist(2,'Carrier')
        route_gaps={p.ref:min(c.distance(shapes[p.ref]) for c in stack)
                    for p in parts if p.key in ROUTES or p.key=='Plug'}
        route=min(route_gaps,key=route_gaps.get)
        result[axis].update(nearest_wire=route,wire_mm=round(route_gaps[route],5))
        assert result[axis]['rim_rear_mm']>=2. and result[axis]['radial_mm']>=3.5
        print(axis,result[axis],flush=True)
        assert not hits
    return result

if __name__=='__main__':
    parts=installed()
    report=audit(parts)
    assert not report['interferences']
    report['sweeps']=sweeps(parts)
    report['routes_mm']={k:round(v['mm'],3) for k,v in ROUTES.items()}
    (ROOT/'cad'/'verification.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf8')
