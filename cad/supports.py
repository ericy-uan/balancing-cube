"""Proposed PLA supports. Use fit allowances independently of purchased dimensions."""
from geometry import *
from structure import tray_locs, cradle_locs, power_locs

p=Part('Tray',14,'Instrument tray | edge clips','PLA','177D80',
       'Rigid edge landing proposal with rear clearance. Verify snap travel, IMU axes, access and actual board edge keep-outs.')
back=p.dim('depth','Separation from service panel',11.5)
gap=p.dim('edge','Board lateral allowance per side',.3)
thick=p.dim('thickness','Back plate thickness',2.5)
x=-71.5+back
# Board is carried on edge strips. Retention lips overlap only the component-free border.
tray=[box(x,x+thick,-52.5,52.5,-13,52.5)]
for y,z in tray_locs:tray.append(cylinder((-71.5,y,z),(x+1,y,z),3.5))
for i in (-1,1):
    y0,y1=sorted([i*40,i*45.5])
    s0,s1=sorted([i*(43+gap),i*45.5])
    tray.append(box(x+thick-.2,-54,y0,y1,-11,51))
    for z in (-5,23):
        tray.append(box(-55,-50.5,s0,s1,z,z+9))
        tray.append(box(-52.15,-50.5,y0,y1,z,z+9))
tray.extend([box(-58,-52,-39,39,-13,-11.2),box(-58,-52,-39,39,51.2,52.5)])
p.solid=cut(union(*tray),
    *(cylinder((-72,y,z),(-65.5,y,z),1.52) for y,z in tray_locs),
    *(box(x-1,x+thick+1,y-8,y+8,-6,46) for y in (-26,0,26)))
p.mc().mc((-54,0,20),X,Y)

strap_x=(-33,-8)
p=Part('Cradle',13,'Battery cradle | twin strap channels','PLA','1F7780',
       'Lower tray, side lips and twin strap grooves. Allow for case movement, temperature and cable withdrawal. Do not preload cells.')
height=p.dim('rise','Side lip above shelf',5)
slot=p.dim('slot','Strap slot width',9)
base=union(box(-62.5,26.5,-54,10.7,-64,-62),
           box(-62.5,-61.1,-53,10,-63,-62+height),
           box(24.9,26.5,-53,10,-63,-62+height),
           box(-61.5,25.5,-54,-52.7,-63,-62+height),
           box(-61.5,25.5,9.3,10.7,-63,-62+height),
           *(cyl(3.65,-71.5,-63,x,y) for x,y in cradle_locs))
p.solid=cut(base,*(cyl(1.52,-72,-65.8,x,y) for x,y in cradle_locs),
            *(box(x-slot/2,x+slot/2,y0,y1,-65,-56) for x in strap_x
              for y0,y1 in [(-55,-52.45),(9.05,11)]),
            box(-20,-12.5,9.2,12,-66,-55))
p.mc().mc((3.1,7.5,0))
for x in strap_x:p.mc((x,0,0))

p=Part('Strap',13,'Pack strap | removable loop','NY','E19B41',
       'Woven webbing proxy. The overlap, closure and permissible case pressure need verification with the physical pack.')
w=p.dim('width','Webbing width',8)
t=p.dim('thickness','Webbing thickness',.9)
x=strap_x[0]
p.solid=cut(box(x-w/2,x+w/2,-52.5-t,9.1+t,-64-t,-20+t),
            box(x-w,x+w,-52.5,9.1,-64,-20))
p.mc((x,0,0))

p=Part('Deck',14,'Power tray | terminal and fuse seats','PLA','168488',
       'Two closed lever seats and inline fuse cradle. Confirm clip retention, cable route and access with the panel out.')
t=p.dim('floorThickness','Shelf thickness',2.4)
rc=p.dim('clipDepth','Clip height',5)
plate=[box(-20,52,11,52.5,-55-t,-55),
       *(cyl(3.4,-71.5,-56 if y<50 else -64,x,y) for x,y in power_locs),
       *(slab(x,52,-67,7.5,16,3.75) for x in (-16,48)),
       *(slab(x,48,-66,7.5,8,10) for x in (-16,48))]
for x in (-15,19):
    plate.extend([box(x-1.8,x+31.6,34.05,35.5,-56,-55+rc),
                  *(box(u,u+1.55,16,34.4,-56,-55+rc) for u in (x-1.8,x+30.05)),
                  *(box(u,u+1.35,13.9,15.25,-56,-55+rc) for u in (x,x+28.45))])
    for u,v in [(x-1.8,x+1),(x+28.8,x+31.6)]:
        plate.extend([box(u,u+1.55,21,27,-56,-45.5) if u<x else box(v-1.55,v,21,27,-56,-45.5),
                      box(u,v,21,27,-46.6,-45.5)])
for y in (34.1,51.25):
    plate.append(box(3,21,y,y+1.25,-56,-41))
for x in (1.8,20.8):
    for y in (36.2,47.8):plate.append(box(x,x+1.4,y,y+3,-56,-45))
p.solid=cut(union(*plate),*(cyl(1.52,-72,-65.6,x,y) for x,y in power_locs),
            box(28,43,40,51,-62,-54))
p.mc().mc((-15,15.5,-55)).mc((19,15.5,-55)).mc((0,-1.6,0))
