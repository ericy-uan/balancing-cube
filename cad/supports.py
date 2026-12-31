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
    for z in (-5,39):
        tray.append(box(-55,-50.5,s0,s1,z,z+9))
        tray.append(box(-52.15,-50.5,y0,y1,z,z+9))
tray.extend([box(-58,-52,-39,39,-13,-11.2),box(-58,-52,-39,39,51.2,52.5)])
p.solid=cut(union(*tray),
    *(cylinder((-72,y,z),(-65.5,y,z),1.52) for y,z in tray_locs),
    *(box(x-1,x+thick+1,y-8,y+8,-6,46) for y in (-26,0,26)))
p.mc().mc((-54,0,20),X,Y)
