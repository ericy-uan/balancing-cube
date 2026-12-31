"""Packaged wire envelopes, not a wiring diagram. See docs/SOURCES.md before use."""
from math import dist
from geometry import *

ROUTES={}
def lead(key,name,points,color,diameter,motor=None):
    p=Part(key,11,name,'PVC',color,
           'Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.')
    d=p.dim('jacket','Assumed outside diameter',diameter)
    body=strand(points,d/2)
    if motor is not None:
        # The same shallow plug allocation plugs into each BM50 recess.
        stock=box(17.8,24,-13.7,1.7,47.4,50.6)
        plug=('B',cycle(stock[1],motor),cycle(stock[2],motor))
        body=union(plug,body)
    p.solid=body
    p.mc()
    ROUTES[key]=dict(mm=sum(dist(a,b) for a,b in zip(points,points[1:])),path=points)
    return p

lead('LeadZ','Z drive | seven-way loom',[
    (22,-6,49),(27,-6,49),(31,-10,48),(31,-28,44),(23,-36,40),
    (-23,-36,40),(-32,-31.5,40),(-40,-31.5,40)],'1A8CAB',4,0)

lead('LeadX','X drive | seven-way loom',[
    (49,22,-6),(49,29,-6),(46,34,0),(42,34,19),(34,29,28),
    (22,24,32),(-18,24,32),(-26,21,36),(-33,10.5,40),(-40,10.5,40)],'E49A41',4,1)

lead('LeadY','Y drive | seven-way loom',[
    (-6,49,22),(-6,49,28),(-13,47,35),(-26,39,40),
    (-34,31.5,40),(-40,31.5,40)],'AE70D9',4,2)

p=Part('Plug',11,'Battery | barrel plug allowance','ABS','394651',
       'DC 5.5 x 2.1 system. Assumed right-angle overmould and strain relief. Verify insertion depth, taper, polarity and current.')
d=p.dim('barrelOD','Assumed barrel diameter',5.4)
l=p.dim('insertion','Assumed insertion depth',8)
w=p.dim('jacket','Assumed overmould width',10)
p.solid=union(box(4-w/2,4+w/2,9.1,25,-42,-32),
            cut(cylinder((4,9.1-l,-37),(4,10,-37),d/2),
                cylinder((4,9-l,-37),(4,10.1,-37),1.05)))
p.mc().mc((4,9.1,-37),Y,Z)

lead('Feed','Pack feed | holder input',[
    (9,22,-37),(36,22,-37),(43,26,-40),(46,33,-45),
    (46,39,-48),(43,43.4,-49),(40,43.4,-49)],'B93334',3.2)

lead('Fused','Holder | isolator input',[
    (-16,43.4,-49),(-20.7,43.4,-49),(-21,44,-38),(-23,48.5,-33),
    (-32,48.5,-31),(-38,48.5,-24),(-38,48.5,-14),(-38,45,-10),
    (-38,40,-10),(-38,38.5,-11.5),(-38,38.5,-13.6)],'E25944',3.2)

lead('Switched','Isolator output | positive junction',[
    (-38,22.5,-13.6),(-38,22.5,-9),(-34,18,-7),(-24,12,-10),
    (-15,12.4,-11),(-11.7,12.4,-15),(-11.7,12.4,-49),
    (-11.7,13.5,-51.6),(-11.7,15.5,-51.6)],'CD4845',2.8)

lead('Return','Pack return | negative junction',[
    (9,17,-37),(24,17,-37),(30,13,-38),(31,8,-42),
    (31,7,-48),(28.1,10,-51.6),(28.1,15.5,-51.6)],'273541',2.8)

lead('Plus','Positive junction | board supply',[
    (-40,-35,5),(-35,-35,5),(-28,-29,-4),(-20,-15,-10),
    (-10,-5,-11),(-5.9,3,-12),(-5.9,10,-14),(-5.9,12.4,-18),
    (-5.9,12.4,-49),(-5.9,13.6,-51.6),(-5.9,15.5,-51.6)],'C74744',2.8)

lead('Minus','Return junction | board return',[
    (-40,-29,5),(-35,-29,5),(-25,-18,1),(-8,-6,0),
    (14,2,-6),(22.3,9,-12),(22.3,12.4,-18),
    (22.3,12.4,-49),(22.3,13.6,-51.6),(22.3,15.5,-51.6)],'26384B',2.8)
