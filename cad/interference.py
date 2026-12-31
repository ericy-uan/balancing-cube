"""Check positive common volume on installed OpenCascade solids in millimetres."""
import itertools, json, sys
from assembly import installed, Instance, np, PARTS
from geometry import INPUT

def bounds(shape):
    b=shape.BoundingBox()
    return np.array([[b.xmin,b.ymin,b.zmin],[b.xmax,b.ymax,b.zmax]])

def overlap(a,b,tol=1e-6):
    return (np.minimum(a[1],b[1])-np.maximum(a[0],b[0])>tol).all()

def audit(parts,focus=None):
    shapes={p.ref:p.shape() for p in parts}
    bb={k:bounds(s) for k,s in shapes.items()}
    envelope=np.stack((np.min(list(bb.values()),axis=(0,1)),np.max(list(bb.values()),axis=(0,1))))
    print('Extents in mm:',np.round(envelope,5).tolist(),flush=True)
    assert np.allclose(envelope,[[-75]*3,[75]*3],atol=1e-5)
    hits=[]
    tested=0
    for p,q in itertools.combinations(parts,2):
        if focus and not ({p.key,q.key}&set(focus)):continue
        a,b=p.ref,q.ref
        if not overlap(bb[a],bb[b]):continue
        tested+=1
        common=shapes[a].intersect(shapes[b])
        volume=sum(s.Volume() for s in common.Solids())
        if volume>1e-5:
            hit=[a,b,round(volume,6),bounds(common).round(4).tolist()]
            print('INTERFERENCE',hit,flush=True)
            hits.append(hit)
    print(len(parts),'parts,',tested,'bounding-box candidates,',len(hits),'common volumes over 1e-5 mm3',flush=True)
    return dict(count=len(parts),box=envelope.round(6).tolist(),candidates=tested,interferences=hits)

if __name__=='__main__':
    report=audit(installed(),sys.argv[1:])
    (INPUT/'collisions.json').write_text(json.dumps(report),encoding='utf-8')
    if report['interferences']:sys.exit(1)
