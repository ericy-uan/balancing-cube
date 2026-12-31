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
