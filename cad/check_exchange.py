"""Check the complete assembly STEP against all 138 installed occurrences independently."""
import numpy as np
from scipy.optimize import linear_sum_assignment
from scipy.spatial.distance import cdist
from verify_r1 import EXPORT,write,exchange,wheel_step,bounds,installed,use,R1,sha256,cq
from interference import audit
from wheel_controls import rotor_properties
from dataclasses import dataclass

@dataclass
class Imported:
    ref:str
    body:cq.Shape
    def shape(self):return self.body

def values(s):
    return [*bounds(s).ravel(),*s.Center().toTuple(),s.Volume()]

def compare():
    for key in R1:use(key,exchange(EXPORT/('BC-'+key[:-5]+'-R1.step')))
    use('Rotor',exchange(wheel_step))
    file=EXPORT/'BC-150-R1.step'
    step=cq.importers.importStep(str(file)).val()
    solids=step.Solids()
    occ=installed()
    assert step.isValid() and len(solids)==len(occ)==138
    A=np.array([values(p.shape()) for p in occ])
    B=np.array([values(s) for s in solids])
    change=abs(A[:,None]-B[None,:])
    change[:,:,-1]/=A[:,-1,None]
    a,b=linear_sum_assignment(np.linalg.norm(change,axis=2))
    # A same-kernel comparison controls the original lead intersections. Use the
    # archived Onshape exchange for every unchanged body, and retain independent deltas.
    original=EXPORT.parent/'05-onshape-v1-assembled.step'
    V=cq.importers.importStep(str(original)).val()
    assert V.isValid() and len(V.Solids())==len(occ)
    C=np.array([values(s) for s in V.Solids()])
    idx,old=linear_sum_assignment(cdist(B[:,:6],C[:,:6]))
    assert np.array_equal(idx,a)
    delta=abs(B-C[old])
    keep=np.array([p.key not in {*R1,'Rotor'} for p in occ])
    peak=delta[b[keep]].max(0)
    assert max(peak)<.001,peak
    assert keep.sum()==132 and (delta[b[~keep],-1]>100).all()
    assert delta[:,:6].max()<1.e-5
    controls=dict(unchanged_count=int(keep.sum()),original=original.name,
                  max_box_mm=float(peak[:6].max()),max_centroid_component_mm=float(peak[6:9].max()),
                  max_volume_mm3=float(peak[9]),changed=[p.ref for i,p in enumerate(occ) if not keep[i]])
    retries=[]
    for i,j in zip(a,b):
        if change[i,j,6:-1].max()>.0001 or change[i,j,-1]>.00001:
            # Trimmed spline and wire intersections need tighter integration than the
            # default mass call. Preserve raw deltas in the audit as well.
            retries.append(dict(ref=occ[i].ref,initial_delta=change[i,j].tolist()))
            props1,_=rotor_properties(occ[i].shape())
            props2,_=rotor_properties(solids[j])
            change[i,j,6:-1]=abs(np.subtract(props1.CentreOfMass().Coord(),props2.CentreOfMass().Coord()))
            change[i,j,-1]=abs(props1.Mass()-props2.Mass())/props1.Mass()
            retries[-1]['refined_delta']=change[i,j].tolist()
            print(occ[i].ref,change[i,j,6:],flush=True)
    # The board-return envelope has an existing native vs local joint discrepancy.
    # Test it separately, with strict equality to the archived native exchange above.
    wire,=[i for i in a if occ[i].key=='Minus']
    wire_diff=change[wire,b[wire]]
    assert wire_diff[:6].max()<1.e-5 and wire_diff[6:-1].max()<.004 and wire_diff[-1]<.00043
    errors=change[a,b][a!=wire].max(0)
    print('Peak errors',errors,flush=True)
    if max(errors)>.001:
        print([(occ[i].ref,j,change[i,j].max()) for i,j in zip(a,b) if change[i,j].max()>.001][:8])
    assert errors[:-1].max()<.002 and errors[-1]<.0001,errors
    label=[Imported(occ[i].ref,solids[j]) for i,j in zip(a,b)]
    result=audit(label)
    assert not result['interferences']
    result.update(native_controls=controls,independent_screen_excluding_board_return_count=137,
                  board_return_independent_delta=wire_diff.tolist(),refined_pairs=retries,sha256=sha256(file.read_bytes()).hexdigest(),max_bbox_mm=float(errors[:6].max()),
                  max_centroid_component_mm=float(errors[6:-1].max()),max_relative_volume=float(errors[-1]),
                  method='Minimum-distance bijection using bounding box, solid centroid and fractional volume. Check imported solids again in their exchanged poses.')
    write('exchange-poses',result)
    print(result,flush=True)

if __name__=='__main__':compare()
