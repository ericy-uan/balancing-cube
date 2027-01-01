"""Local panel coordinates follow the two cyclic positive axes. Inner face is z=3."""
from math import hypot
from geometry import O, brep
from check import PARTS
from structure import corners, tray_locs, cradle_locs, power_locs
import cadquery as cq
from panel_slice import local, COVERS

def mirror(box):
    x,y,X,Y=box
    return (-X,y,-x,Y)

def pair(box):
    return [box,mirror(box)]

# Candidate pocket mouths (xmin, ymin, xmax, ymax). Preserve frame land, bosses, vents and well.
AREAS={
    'LogicCover':pair((3,-20,41,14))+pair((3,20,41,59))+pair((47,-52,60,-12))+pair((47,5,60,43)),
    'RearCover':pair((3,-15,41,15))+pair((47,-52,60,-3))+pair((47,3,60,52))
                +pair((3,52,41,60))+pair((3,-60,41,-52)),
    'PowerCover':[(-41,-42,0,-17),(14,-52,34,-30),(40,-52,60,-30),
                  (14,-24,34,2),(40,-24,60,2),(-9,20,13,49),(19,20,41,49),
                  (-41,-3,0,6),(-41,-60,0,-51),(-60,-42,-53,-17)]
}
HOLES={'LogicCover':tray_locs,'RearCover':[],'PowerCover':cradle_locs+power_locs}
VENTS={'LogicCover':[(x,y,29) for x in (-22,22) for y in (-51,-43,-35,-27)],
       'RearCover':[(x,y,34) for x in (-24,24) for y in (-46,-38,-30,-22,22,30,38,46)],
       'PowerCover':[]}
PLAN_R=3.
ROOT_R=.4

def distances(a,b):
    x,y,X,Y=a
    u,v,U,V=b
    return hypot(max(x-U,u-X,0),max(y-V,v-Y,0))

def lands(key,areas=AREAS):
    for i,r in enumerate(areas[key]):
        x,y,X,Y=r
        assert max(map(abs,r))<=60 and min(X-x,Y-y)>2*PLAN_R
        assert min(max(abs(x),abs(X)),max(abs(y),abs(Y)))<=54
        assert all(distances(r,q)>=5 for q in areas[key][:i])
        assert all(distances(r,(u,v,u,v))>=6.0 for u,v in corners+HOLES[key])
        assert all(distances(r,(u-w/2,v,u+w/2,v))>=5 for u,v,w in VENTS[key])
        if key=='PowerCover':
            assert distances(r,(-52,11.5,-24,49.5))>=4

def pocket(bounds,d,plan=PLAN_R,root=ROOT_R):
    x,y,X,Y=bounds
    assert .5<=d<=1.8 and 0<root<d and 2*plan<min(X-x,Y-y)
    b=cq.Solid.makeBox(X-x,Y-y,d+1,(x,y,3-d))
    uprights=[e for e in b.Edges() if e.BoundingBox().zlen>.5]
    b=b.fillet(plan,uprights).Solids()[0]
    floor=[e for e in b.Edges() if e.BoundingBox().zmax<3-d+.001]
    return b.fillet(root,floor).Solids()[0]

def cover(key,depths,areas=AREAS,plan=PLAN_R,root=ROOT_R):
    lands(key,areas)
    assert len(depths)==len(areas[key])
    panel=local(brep(PARTS[key].solid),key)
    tools=[pocket(r,d,plan,root) for r,d in zip(areas[key],depths) if d]
    if tools:
        panel=panel.cut(*tools).clean()
    assert len(panel.Solids())==1 and panel.isValid()
    return panel.translate((0,0,-74.5)).rotate(O,(1,1,1),COVERS[key]*120).Solids()[0]

if __name__=='__main__':
    from panel_slice import batch, SUPPORT, EVEN
    for d in (.6,1.,1.4,0,1.6,1.8):
        samples={}
        for name,cells in AREAS.items():
            s=cover(name,[d]*len(cells))
            print(name,d,'removed %',100*(1-s.Volume()/brep(PARTS[name].solid).Volume()),flush=True)
            samples[name]=s
        configs=[('d',None)] if 0<d<=1.4 else [('support',SUPPORT),('even',EVEN)]
        for label,settings in configs:
            batch(label+str(round(d*10)),samples,settings)
