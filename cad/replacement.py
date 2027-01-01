"""Check replacement solids against the original assembly without changing upstream definitions."""
import json
import numpy as np
import mass
from assembly import PARTS, solid, installed
from geometry import brep,cyl,annulus
from interference import audit
from verify import sweeps
from wheel_controls import metrics
from lens import wheel,REPORT

def use(key,s):
    assert s.isValid() and len(s.Solids())==1
    PARTS[key].solid=s
    solid.cache_clear()
    mass.props.cache_clear()

def difference(a,b):
    return sum(s.Volume() for s in a.cut(b).Solids())+sum(s.Volume() for s in b.cut(a).Solids())

def check_wheel(s,*,exchange=False):
    old=brep(PARTS['Rotor'].solid)
    # Compare the complete mounting pad, all six seats, and every point of the original chamfered OD.
    pad=brep(cyl(20.5,59,71))
    rim=brep(annulus(51,42,59,71))
    changed=[difference(s.intersect(g),old.intersect(g)) for g in (pad,rim)]
    assert max(changed)<1e-5,changed
    assert len(PARTS['Rotor'].connectors)==7
    use('Rotor',s)
    a=installed()
    report=audit(a,['Rotor'])
    assert not report['interferences']
    report.update(pad_difference_mm3=changed[0],original_outer_band_difference_mm3=changed[1],
                  sweeps=sweeps(a),wheel=metrics(s,integration_check_um=1. if exchange else .1))
    stack=mass.report()['rotors']
    assert np.ptp([v['axial_kgm2'] for v in stack.values()])<1.e-10
    report['stack']=stack['Z']
    return report

if __name__=='__main__':
    import sys
    for label,ri,name in [('stout5',40.25,'stout'),('tall5',40.31,'tall')]:
        if sys.argv[1:] and label not in sys.argv[1:]:
            continue
        prior=PARTS['Rotor'].solid
        r=check_wheel(wheel(5,ri,name))
        PARTS['Rotor'].solid=prior
        solid.cache_clear()
        mass.props.cache_clear()
        (REPORT/(label+'-fit.json')).write_text(json.dumps(r,indent=2)+'\n',encoding='utf8')
        print(label,r['wheel'],r['stack']['axial_kgm2'],flush=True)
