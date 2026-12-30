"""Shared drive cartridge. The local axis is Z. The motor face is at Z = 53."""
from geometry import *

motor=evidence('M')
# Mass of the simple shaft representation is deducted from the nominal 174 g package.
shaft_mass=3.141592654*3**2*14.5*7.85/1000
p=Part('Motor',1,'BM50 | housing · 24 V provisional','AL','293947',
       'Standard family case. The mass estimate excludes the separate shaft. Check the 24 V variant and safe screw engagement.',174-shaft_mass)
pcd=p.dim('mountPitch','M3 pitch circle | verify',motor['pcd'])
wide=p.dim('socketReach','Width including socket | verify',motor['width_over_socket'])
pilot=p.dim('tapDepth','Thread reservation only',4.5)
rear=p.dim('bossDepth','Rear projection',motor['rear_projection'])
# Native sketch and pad supply the main case. Three blind seats reserve the threads.
body=union(blank(24,25.6,53),cyl(7,25.6-rear,25.8),box(19,wide-24,-9,9,46.5,51.5))
p.solid=cut(body,annulus(25,23,35.2,35.7),annulus(25,23.3,43.8,44.5),
    box(wide-24-3,wide-24+1,-8,8,47.25,50.75),
    *(cyl(1.52,53-pilot,54,x,y) for x,y in ring(3,pcd/2,180)),
    *(cone(1.7,3.1,51.8,53.2,x,y) for x,y in ring(3,12.5,180)),
    cyl(3.16,52.1,54))
p.mc((0,0,53))

p=Part('Shaft',1,'BM50 | output shaft · verify flat','ST','B5C2C7',
       'Nominal steel shaft. The undimensioned D-flat, fillet, end form and allowable loads require inspection.')
sd=p.dim('shaftDia','Shaft diameter',motor['shaft_d'])
sl=p.dim('projection','Projection from face',motor['shaft_length'])
p.solid=cyl(sd/2,53,53+sl)
p.mc((0,0,53))

p=Part('Rotor',2,'Rotor | six-window CNC wheel','AL','B7C8D1',
       'Candidate 6061-T6 blank. Concentric relief with six equal windows. Review stress, finish, balance and containment before manufacture.')
rim=p.dim('pocketDiameter','Rim inner diameter',84)
hubdiam=p.dim('pilotClear','Hub clearance diameter',24.2)
spider=p.dim('windowBore','Web window diameter',18.4)
pitch=p.dim('boltPitch','Interface pitch circle',31)
windowPitch=p.dim('windowPitch','Web window pitch circle',62)
p.solid=cut(blank(50,60.5,69.5),cyl(hubdiam/2,59,71),
    annulus(rim/2,20.5,59.5,62.5),cyl(rim/2,65.5,71),
    *(cyl(spider/2,59,71,x,y) for x,y in ring(6,windowPitch/2,30)),
    *(csk(x,y,65.5,60.5) for x,y in ring(6,pitch/2)),
    cut(cyl(51,68.8,70),cone(50.2,49,68.8,70)),
    cut(cyl(51,60,61.2),cone(49,50.2,60,61.2)))
p.mc((0,0,53))

p=Part('Hub',3,'Split flange | provisional shaft clamp','AL','DE8742',
       'Concept clamp. Bore fit, D-flat, hub slip capacity, bolt preload, residual imbalance and axial retention are unresolved.')
bore=p.dim('shaftHole','Nominal bore reservation',6.05)
sleeve=p.dim('registerOD','Sleeve diameter',23.6)
pitch=p.dim('boltPitch','Rotor bolt pitch diameter',31)
split=p.dim('slotWidth','Split width',0.8)
# Place the split between adjacent flange screws. Fit the wheel after access to the pinch screw.
p.solid=cut(union(cyl(18.5,57,60.5),cyl(sleeve/2,60,69.25)),
    cyl(bore/2,56,70),box(-split/2,split/2,0,20,56,70),
    cylinder((-14,7.2,64),(14,7.2,64),1.55),
    cylinder((3.5,7.2,64),(14,7.2,64),2.95),
    *(cyl(1.52,56.8,61,x,y) for x,y in ring(6,pitch/2)))
p.mc((0,0,53))
