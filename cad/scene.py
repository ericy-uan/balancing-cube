"""Build one indexed mesh per definition. Occurrence poses come from the CAD assembly."""
import json, gzip
from exchange import spread
from assembly import installed, solid, PARTS, np
from geometry import ROOT

def mesh(key):
    p=PARTS[key]
    vertices,triangles=solid(key).tessellate(.055,.14)
    pts=np.array([v.toTuple() for v in vertices]).round(5)
    indices=np.array(triangles)
    assert np.isfinite(pts).all() and indices.min()>=0 and indices.max()<len(pts)
    return dict(label=p.name,color=p.color,xyz=pts.ravel().tolist(),index=indices.ravel().tolist())

def bake():
    parts=installed()
    meshes={key:mesh(key) for key in sorted(set(p.key for p in parts))}
    occurrences=[dict(key=p.key,name=p.ref,spin=p.spin,matrix=p.mat.ravel().tolist(),
                      spread=spread(p).tolist()) for p in parts]
    assert len(occurrences)==len(set(p['name'] for p in occurrences))
    scene=dict(unit='mm',definitions=meshes,instances=occurrences)
    out=ROOT/'sim'/'web'/'assembly.json.gz'
    out.write_bytes(gzip.compress(json.dumps(scene,separators=(',',':')).encode(),compresslevel=6,mtime=0))
    print(len(meshes),'unique meshes,',len(parts),'instances,',sum(len(v['index'])//3 for v in meshes.values()),'source triangles,',out.stat().st_size,'bytes')

if __name__=='__main__':bake()
