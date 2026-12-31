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
zmid=20
inner=-54+t
ports=[(i-1.5)*pitch for i in range(4)]
# Blank, four mated connectors, DC input, display and central component keep-out.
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
dx=p.dim('jackX','Assumed port X from left',24,installed=64.9)
dz=p.dim('jackZ','Assumed port Z above base',21,installed=25)
x=-64+dx
y=-60+l
z=-62+dz
p.solid=cut(rounded(-64+a/2,-60+l/2,-62,a,l,h,r),
            cylinder((x,y-10,z),(x,y+.1,z),2.75))
p.mc(O).mc((x,y,z),Y,Z)

j=evidence('J')
p=Part('Wago',10,'221-415 | five-way envelope','PA','F89536',
       'Original closed-lever proxy with five wire openings. Verify terminal position and lever sweep from the supplied connector.',j['mass_g'])
w=p.dim('width','Width',j['width'])
d=p.dim('depth','Depth',j['depth'])
t=p.dim('height','Closed height',j['height'])
pitch=p.dim('spacing','Assumed terminal pitch',5.8)
# Local origin at the left front bottom, offset for a clear Part Studio layout.
left=-15
front=15.5
base=-55
xs=[left+w/2+i*pitch for i in range(-2,3)]
p.solid=cut(union(box(left,left+w,front,front+d,base,base+t-1.6),
              *(box(x-2.35,x+2.35,front+4,front+d-1,base+t-2,base+t) for x in xs)),
              *(cylinder((x,front-1,base+3.4),(x,front+11,base+3.4),1.65) for x in xs))
p.mc((left,front,base))
for x in xs:p.mc((x,front,base+3.4),NEG_Y,X)

sw=evidence('SW')
p=Part('Switch',10,'S1A | recessed cutoff candidate','ABS','545F64',
       'NKK S1A dimensional model. Lever shown upright at mid-travel. Verify load type, isolation, nut, anti-rotation and insulated lugs.')
w=p.dim('bodyWidth','Case width',sw['footprint'][0])
d=p.dim('bodyLength','Case length',sw['footprint'][1])
h=p.dim('bodyHeight','Case height',sw['body'])
bush=p.dim('bushing','Threaded bush length',sw['bushing'])
arm=p.dim('arm','Lever projection',sw['lever'])
lug=p.dim('lug','Tab height',sw['lugs'])
x,y=switch_xy
face=-43
p.solid=union(slab(x,y,face,w,d,h),cyl(6,face-bush,face+.25,x,y),
              cyl(2.5,face-bush-arm,face-bush+.1,x,y),
              *(slab(x,yy,face+h-.1,6,1.2,lug+.1) for yy in (y-8,y+8)))
p.mc(O).mc((x,y,-46),NEG_Z,X)
for yy in (y-8,y+8):p.mc((x,yy,face+h+lug))

p=Part('SwitchNut',10,'S1A | panel nut allowance','BR','C59855',
       'Provisional plated brass nut space. Check supplied hardware, thread projection and anti-rotation.')
af=p.dim('flats','Assumed nut width',17)
t=p.dim('height','Assumed nut thickness',3)
p.solid=cut(prism([(x+i,y+j) for i,j in ring(6,af/sqrt(3))],-46-t,-46),cyl(6.1,-47-t,-45,x,y))
p.mc((x,y,-46),NEG_Z,X)

fh=evidence('FH')
p=Part('Holder',10,'0FHM0001ZXJ-RED | MINI holder','TPV','AC3434',
       'Rev D outer dimensions. Boot, insertion cavity and lead relief profiles are approximate. Verify installed sealing and cooling.')
span=p.dim('total','Overall moulded length',fh['length'])
w=p.dim('body','Centre length',fh['body'])
d=p.dim('depth','Depth',fh['width'])
h=p.dim('height','Centre height',fh['height'])
relief=p.dim('boot','Assumed lead boss diameter',7)
x,y,z=12,45,-55
p.solid=cut(union(rounded(x,y,z,w,d,h,1.5),
              cylinder((x-span/2,y,z+6),(x+span/2,y,z+6),relief/2)),
              slab(x,y,z+h-17,11.4,4.4,18))
p.mc(O).mc((x,y,z+h))
p.mc((x-span/2,y,z+6),NEG_X,Z).mc((x+span/2,y,z+6),X,Y)

f=evidence('F')
p=Part('Fuse',10,'0297005.H | MINI size candidate','PA','D3AF82',
       'Candidate envelope only. Coordination with pack, wire and motor load unresolved. Assumed dielectric and blade distribution.')
w=p.dim('width','Width',f['width'])
d=p.dim('thickness','Thickness',f['depth'])
h=p.dim('height','Body height',f['body'])
l=p.dim('blades','Blade length',f['blades'])
bottom=-33-h
p.solid=union(slab(x,y,bottom,w,d,h),
              *(slab(x+dx,y,bottom-l,2.8,.8,l+.2) for dx in (-3.9,3.9)))
p.mc((x,y,-33))
