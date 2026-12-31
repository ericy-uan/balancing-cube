"""Contact frame and service covers. The envelope is ±75 mm in all directions."""
from geometry import *
from drive import lug_xy

corners=[(i*58.5,j*58.5) for i in (-1,1) for j in (-1,1)]
offset=-6
p=Part('Frame',5,'Frame | twelve contact rails','PLA','173542',
       'Single printed frame proposed. Outer rails set the contact planes. Thread reservations require inserts or a validated tapping process.')
seat=p.dim('seatDepth','Panel recess depth',3.5)
lip=p.dim('aperture','Opening between backing ledges',125.6)
pocket=p.dim('panelPocket','Face pocket width',133)
half=pocket/2
cuts=[box(-half,half,-half,half,-half,half)]
for axis in range(3):
    for side in (-1,1):
        lower,upper=(75-seat,76) if side>0 else (-76,-75+seat)
        def window(a,b,c,d):
            return ('B',cycle((-a,-b,c),axis),cycle((a,b,d),axis))
        cuts.extend([window(half,half,lower,upper),window(lip/2,54,-76,76),window(54,lip/2,-76,76)] if side==1 else [window(half,half,lower,upper)])
        for x,y in corners:
            cuts.append(cylinder(cycle((x,y,side*65.9),axis),cycle((x,y,side*72),axis),1.52))
p.solid=cut(native_block(150,150,150),*cuts)
# Ordered connectors for the three cartridges, then the three service covers.
for k in (0,1,2):p.mc(cycle((offset,offset,53),k),cycle(Z,k),cycle(X,k))
for k in (0,1,2):p.mc(cycle((0,0,-71.5),k),cycle(NEG_Z,k),cycle(X,k))
p.mc(O)

p=Part('Window',7,'Window | recessed drive face','PC','B7DAE942',
       'Transparent polycarbonate face proposal with flush fasteners. Verify impact, edge distance, preload and local bearing stresses.')
t=p.dim('thickness','Window thickness',3)
drive_corners=[(x-offset,y-offset) for x,y in corners]
p.solid=cut(rounded(-offset,-offset,71.5,132,132,t,4),
    *(csk(x,y,71.5+t,71.5) for x,y in drive_corners+lug_xy))
p.mc((0,0,53))
for x,y in drive_corners+lug_xy:p.mc((x,y,71.5+t))
for x,y in lug_xy:p.mc((x,y,53),NEG_Z,X)

def on_negative(g,k):
    """Place a local outer panel on -Z, -X or -Y by proper rotation."""
    def tr(pt):
        x,y,z=pt
        return cycle((x,-y,-z),k)
    typ,*a=g
    if typ in ('U','D'):return (typ,*(on_negative(t,k) for t in a))
    s,t=tr(a[0]),tr(a[1])
    if typ=='B':
        return ('B',tuple(map(min,s,t)),tuple(map(max,s,t)))
    return (typ,s,t,*a[2:])

def service(part,k,holes=(),reliefs=()):
    all_holes=corners+list(holes)
    face=cut(rounded(0,0,71.5,132,132,3,4),
        *(csk(x,-y,74.5,71.5) for x,y in all_holes),*reliefs)
    part.solid=on_negative(face,k)
    part.mc(cycle((0,0,-71.5),k),cycle(NEG_Z,k),cycle(X,k))
    for x,y in all_holes:
        part.mc(cycle((x,y,-74.5),k),cycle(NEG_Z,k),cycle(X,k))

def vents(centres,width=32):
    return [union(slab(x,-y,71,width,3,4),cyl(1.5,71,75,x-width/2,-y),cyl(1.5,71,75,x+width/2,-y)) for x,y in centres]

tray_locs=[(y,z) for y in (-49,49) for z in (-4,52)]
p=Part('LogicCover',7,'Port | instrument service panel','PLA','224554',
       'Removable negative X panel. Four recessed mounting positions keep the controller tray independent from the motor modules.')
service(p,1,tray_locs,vents([(i*22,z) for i in (-1,1) for z in (-51,-43,-35,-27)],29))
p.mc(O)

p=Part('RearCover',7,'Rear | slotted service panel','PLA','224554',
       'Negative Y service panel. The assembly can be inspected from this side after power isolation and removal of the cover.')
service(p,2,reliefs=vents([(i*24,z) for i in (-1,1) for z in (-46,-38,-30,-22,22,30,38,46)],34))

# All hole positions are in world X and Y. Keep the corner ledges clear.
cradle_locs=[(x,y) for x in (-48,7) for y in (-49,-10)]
power_locs=[(x,y) for x in (-16,48) for y in (13,56)]
switch_xy=(-38,30.5)
p=Part('PowerCover',7,'Base | recessed isolator well','PLA','224554',
       'Removable negative Z assembly carrying a recessed cutoff, fuse and battery supports. Check access with the selected hardware.')
service(p,0,cradle_locs+power_locs)
opening=p.dim('panelHole','Switch bushing cutout',12.5)
p.solid=cut(union(p.solid,box(-52,-24,11.5,49.5,-72,-43)),
    box(-50,-26,13.5,47.5,-76,-46),cyl(opening/2,-47,-42,*switch_xy))
p.mc(O)
