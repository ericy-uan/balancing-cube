"""Rounded spokes for the V2 CNC wheel. Positive Z faces the outer cover."""
from math import cos, sin, pi
from geometry import (annulus, arc_profile, blank, cone, csk, cut, cyl, ring,
                      root, union)

def window(i, count, half, fillet, inner, outer):
    """Cut the space between two spokes with circular arcs tangent at each transition."""
    alpha = 2*pi/count
    def rotate(pt, t):
        x,y=pt
        return (x*cos(t)-y*sin(t), x*sin(t)+y*cos(t))
    def reflect(pt):
        return rotate((pt[0], -pt[1]), alpha)
    def end(r, side):
        d = r-side*fillet
        y = half+fillet
        x = root(d*d-y*y)
        vx,vy=side*x/d,side*y/d
        # Unit bisector between the side contact normal (0,-1) and the radial one.
        length = root(2-2*vy)
        mid = (x+fillet*vx/length, y+fillet*(vy-1)/length)
        return (x, half),mid,(x*r/d,y*r/d)
    a,fa,b=end(inner,-1)
    c,fc,d=end(outer,1)
    def arc_mid(r):
        return (r*cos(alpha/2), r*sin(alpha/2))
    path=[(c,), (fc,d), (arc_mid(outer),reflect(d)), (reflect(fc),reflect(c)),
          (reflect(a),), (reflect(fa),reflect(b)), (arc_mid(inner),b), (fa,a)]
    start=rotate(a,i*alpha)
    steps=[tuple(rotate(p,i*alpha) for p in s) for s in path]
    return arc_profile(start,steps,57,71)

def rimmed(count, width, t, r, depth, pilot=24.2, pitch=31., fillet=3.):
    """Retain the original native 9 mm pad. Add rear material only at the rim."""
    assert 9.5<=depth<=11 and 38<=r<=47 and 2.5<=t<=3 and 3<=count<=8
    z0=69.5-depth
    mid=69.5-depth/2
    lo,hi=mid-t/2,mid+t/2
    assert 60.5<lo and hi<=65.5
    stock=union(blank(50,60.5,69.5),annulus(50,r,z0,60.8))
    return cut(stock,
        cyl(pilot/2,57.,71.),annulus(r,20.5,59.5,lo),
        annulus(r,20.5,hi,71.),cyl(20.6,65.5,71.),
        *(window(i,count,width/2,fillet,20.5,r) for i in range(count)),
        *(csk(x,y,65.5,60.5) for x,y in ring(6,pitch/2)),
        cut(cyl(51,68.8,70),cone(50.2,49,68.8,70)),
        cut(cyl(51,z0-.5,z0+.7),cone(49,50.2,z0-.5,z0+.7)))
