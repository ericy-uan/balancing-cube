"""Double-sided CNC lens candidates. The mounting face of each is at Z = 60.5 mm."""
from math import hypot, pi
from pathlib import Path
import csv
import cadquery as cq
from geometry import O, Z, ROOT, INPUT, brep, cut, cyl, csk, cone, annulus, ring
from wheel_controls import controls, metrics, precise

REPORT=ROOT/'validation'/'rim'
REPORT.mkdir(exist_ok=True,parents=True)
COUNTS=(3,4,5,6,8)
# Tangential diameter, axial diameter on the two tool planes, and the two root radii.
PROFILES={
    'light':(5.4,2.4,9.,3.3,1.,1.6),
    'medium':(6.,2.5,10.,3.8,.95,1.6),
    'stout':(6.8,2.7,11.25,4.4,.85,1.6),
}
# Section refinements separate from the first 255-point count and depth grid.
REFINED={
    'deep':(5.4,2.7,9.,4.4,.85,1.6),
    'fair':(5.4,2.6,9.,4.0,.9,1.6),
    'oval':(5.8,2.7,10.,4.4,.85,1.6),
    'tall':(6.25,2.7,10.75,4.4,.85,1.6),
    'slim':(5.4,2.5,9.,3.75,.95,1.6),
}
ALL_PROFILES={**PROFILES,**REFINED}

def section(x,ri,profile):
    w,t,W,T,_,_=ALL_PROFILES[profile]
    u=(x-19)/(ri+1-19)
    return w+(W-w)*u,t+(T-t)*u,63+1.5*u

def centres(ri):
    hub=brep(cut(cyl(20.5,60.5,65.5),cyl(12.1,59,71),
                  *(csk(x,y,65.5,60.5) for x,y in ring(6,15.5))))
    rim=brep(cut(annulus(50,ri,60.5,69.5),
                 cut(cyl(51,68.8,70),cone(50.2,49,68.8,70)),
                 cut(cyl(51,60,61.2),cone(49,50.2,60,61.2))))
    return hub,rim

def wheel(n,ri=40.,profile='medium'):
    assert n in COUNTS and 39<=ri<=43
    def ellipse(x):
        w,t,z=section(x,ri,profile)
        pl=cq.Plane(origin=(x,0,z),xDir=(0,1,0),normal=(1,0,0))
        return cq.Workplane(pl).ellipse(w/2,t/2).val()
    arm=cq.Solid.makeLoft([ellipse(x) for x in (19,ri+1)])
    hub,rim=centres(ri)
    # First spoke lies between two bolt centre lines. The bolt pattern never rotates.
    arms=[arm.rotate(O,Z,30+360*i/n) for i in range(n)]
    raw=hub.fuse(*arms,rim).clean()
    assert len(raw.Solids())==1
    s=raw.Solids()[0]
    for radius,blend in zip((20.5,ri),ALL_PROFILES[profile][4:]):
        def on_root(edge):
            if edge.geomType() in ('CIRCLE','LINE'):
                return False
            p=edge.positionAt(.5)
            return abs(hypot(p.x,p.y)-radius)<1.e-4
        edges=[e for e in s.Edges() if on_root(e)]
        assert len(edges)>=n
        s=s.fillet(blend,edges).Solids()[0]
    assert s.isValid(),(n,ri,profile)
    return s

def dump(path,rows):
    with Path(path).open('w',encoding='utf8',newline='') as handle:
        out=csv.DictWriter(handle,list(rows[0]),lineterminator='\n')
        out.writeheader()
        out.writerows(rows)

def save(key,solid):
    measure=metrics(solid)
    dest=INPUT/(key+'.step')
    solid.exportStep(str(dest))
    loaded=cq.importers.importStep(str(dest)).val()
    check=metrics(loaded)
    assert abs(check['volume_mm3']-measure['volume_mm3'])<.005
    assert abs(check['J_kgm2']/measure['J_kgm2']-1)<1e-6
    return dict(wheel=key,**measure)

if __name__=='__main__':
    rows=[save(k,s) for k,s in controls().items()]
    for n in COUNTS:
        row=save(f'medium{n}',wheel(n))
        print(row['wheel'],round(row['mass_g'],4),round(row['specific_mm2'],2),flush=True)
        rows.append(row)
    dump(REPORT/'count.csv',rows)
