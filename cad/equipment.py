"""Envelope reconstructions for equipment. See docs/SOURCES.md for evidence and open dimensions."""
from geometry import *
from structure import switch_xy

p=Part('Board',8,'C58A | UNMEASURED board and plugs','FR','146957',
       'Space claim only. FR-4 substrate with component and plug reservations. Confirm PCB edges, holes, underside, IMU axes, screen and connectors.',
       evidence('C')['advertised_mass_g'])
w=p.dim('pcbY','Assumed board width along Y',86)
h=p.dim('pcbZ','Assumed board height along Z',62)
t=p.dim('pcbT','Assumed board thickness',1.6)
pl=p.dim('plug','Assumed mated plug projection',12.4)
pitch=p.dim('pitch','Assumed motor connector spacing',21)
zmid=24
inner=-54+t
ports=[(i-1.5)*pitch for i in range(4)]
# Blank, four mated headings, DC input, display and central component keep-out.
p.solid=union(box(-54,inner,-w/2,w/2,zmid-h/2,zmid+h/2),
              *(box(inner-.1,inner+pl,y-9.5,y+9.5,36,44) for y in ports),
              box(inner-.1,inner+pl,-39,-25,0,10),
              box(inner-.1,inner+6.2,1,32,2,22),
              box(inner-.1,inner+4.5,-20,-4,12,28))
p.mc(O).mc((-54,0,zmid),X,Y)
for y in ports:p.mc((inner+pl,y,40),X,Y)
p.mc((inner+pl,-32,5),X,Y)

b=evidence('BT')
p=Part('Battery',9,'E626S | pack and assumed port','ABS','243043',
       'WHEELTEC 24-DC pack. Model the case as plastic with published assembly mass. Verify jack position, orientation and plug body.',
       b['mass_g'])
a,l,h=[p.dim(k,s,u) for k,s,u in zip(('lengthX','widthY','heightZ'),('Case length','Case width','Case height'),b['case'])]
r=p.dim('corner','Assumed corner radius',2)
dx=p.dim('jackX','Assumed port X from left',24)
dz=p.dim('jackZ','Assumed port Z above base',21)
x=-64+dx
y=-60+l
z=-62+dz
p.solid=cut(rounded(-64+a/2,-60+l/2,-62,a,l,h,r),
            cylinder((x,y-10,z),(x,y+.1,z),2.75))
p.mc(O).mc((x,y,z),Y,Z)
