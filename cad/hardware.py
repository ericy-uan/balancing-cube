"""Nominal steel fasteners. Thread engagement is represented without helical surfaces."""
from geometry import *

def socket(across,lo,hi,x):
    return prism([(x+a,b) for a,b in ring(6,across/sqrt(3))],lo,hi)

def flush(length,x):
    p=Part(f'CS{length}',12,f'M3 × {length} | countersunk','ST','899CA8',
           'ISO 10642 envelope with ideal maximum cone. Check installed head and thread engagement.')
    total=p.dim('overall','Length including head',length)
    d=p.dim('headOD','Maximum ideal cone',6.72)
    rise=d/2-3.25
    p.solid=cut(union(cyl(1.5,rise-total,-1.6,x),cone(1.5,d/2,-1.75,rise,x)),
                socket(2,rise-1.1,rise+1,x))
    p.mc((x,0,0))

flush(6,0)
flush(8,10)
flush(25,20)

p=Part('Nut',12,'M3 | hex nut 5.5 AF','ST','90A4AF',
       'DIN 934 space claim. Screw and nut use a small radial gap in place of threads.')
af=p.dim('across','Width across flats',5.5)
t=p.dim('height','Height',2.4)
p.solid=cut(socket(af,0,t,30),cyl(1.52,-1,t+1,30))
p.mc((30,0,0))

p=Part('Cap',12,'M3 × 10 | clamp cap screw','ST','415462',
       'ISO 4762 socket cap envelope. Confirm the split hub can close and be balanced before use.')
length=p.dim('reach','Length below head',10)
head=p.dim('headDia','Head diameter',5.5)
p.solid=cut(union(cyl(1.5,-length,0.2,40),cyl(head/2,0,3,40)),socket(2.5,1.5,4,40))
p.mc((40,0,0))
