"""Fixed-envelope, single-piece rotor search. Run from the project root."""
from functools import lru_cache
import csv
from math import asin, hypot, pi, sqrt
import json
import numpy as np
from wheel_study import (HERE, PAD, RHO, STACK, SPEED, SENSITIVITY, V1_WHEEL, centre,
                         rim, circular, metrics, properties, section, G)

MATERIALS = {'6061-T6':2700., '7075':2800., 'Ti-6Al-4V':4430., 'steel':7850.}
BASE = metrics(V1_WHEEL)
FILLET = 3.
MASS = V1_WHEEL[0]
HUB = centre()

@lru_cache(None)
def web(count, width, ro, fillet=FILLET):
    """Integrate actual spoke material, including both pairs of tangent fillets per window."""
    half = width/2
    ri, rr, a = PAD+fillet, ro-fillet, half+fillet
    assert ri < rr and asin(a/ri) < pi/count
    def leg(r):
        return hypot(sqrt(r*r-a*a),half)
    def sector(c):
        def span(r):
            cosine = (c*c + r*r - fillet*fillet)/(2*c*r)
            return 2*count*(asin(a/c) - np.arccos(np.clip(cosine,-1,1)))
        return span
    return (section(PAD,leg(ri),1,53,sector(ri)) +
            section(leg(ri),leg(rr),1,53,lambda r:2*count*np.arcsin(half/r)) +
            section(leg(rr),ro,1,53,sector(rr)))

@lru_cache(None)
def band(ro):
    return rim(ro)

def plate(n,width,t,ro,z):
    area,polar,_ = web(n,width,ro)
    return t*np.array([area,polar,area*(z-53)])

def spoked(n, width, t, ro, density, rim_density=None):
    body = HUB+plate(n,width,t,ro,65.5-t/2)
    return properties(body,density)+properties(band(ro),rim_density or density)

def evaluate(record, wheel):
    m = metrics(wheel)
    speed = SENSITIVITY*pi/30
    m['H_at_V1_energy_Nms'] = min(m['H_Nms'],sqrt(2*m['stack_J_kgm2']*BASE['stored_J']))
    m['rpm_at_V1_energy'] = SPEED*min(1.,sqrt(BASE['stack_J_kgm2']/m['stack_J_kgm2']))
    m['hoop_scale_MPa'] = record['rim_kg_m3']*(.05*speed)**2/1.e6
    # Flat, stationary contact with arbitrary spin about a principal axis.
    # The applied reaction is limited by drive torque irrespective of J.
    m['mass_ok'] = wheel[0] <= MASS+1.e-12
    m['overhang_ok'] = wheel[2] <= V1_WHEEL[2]+1.e-12
    m['momentum_ok'] = wheel[1] >= V1_WHEEL[1]-1.e-12
    m['screened'] = bool(m['mass_ok'] and m['overhang_ok'] and m['momentum_ok']
                         and record['profile'] != 'separate-ring')
    return record | {k: v.item() if isinstance(v,np.generic) else v for k,v in m.items()}

def case(profile,material,n,width,t,ro,dense=False):
    rho = MATERIALS[material]
    if profile=='circular':
        wheel = properties(circular(ro,width,n,31.,t),rho)
    else:
        wheel = spoked(n,width,t,ro,RHO if dense else rho,rho)
    return evaluate(dict(profile=profile, material=('6061 + '+material if dense else material),
                         rim_kg_m3=rho, count=n, width_mm=width, web_mm=t,
                         rim_inner_mm=ro), wheel)

def search():
    yield case('circular','6061-T6',6,18.4,3.,42.)
    for material in MATERIALS:
        for t in [2.5,3.,3.5]:
            for width in [15.,17.,18.4,20.]:
                for r in [40.,41.,42.,43.,44.,45.]:
                    if 31+width/2+.5 <= r:
                        yield case('circular',material,6,width,t,r)
        for n in (3,4,6,8):
            for width in (5.,6.,7.,8.,9.,10.):
                for t in (2.5,3.,3.5):
                    for i in range(370,471):
                        yield case('spoke',material,n,width,t,i/10)
    # Optimistic bound with a separate dense ring, excluding joint mass and clearances.
    for material in ('steel','Ti-6Al-4V'):
        for i in range(420,491):
            yield case('separate-ring',material,6,6.,3.,i/10,True)

def write():
    rows=list(search())
    feasible=[r for r in rows if r['screened']]
    objective=lambda r:r['stack_J_per_m_mm2']
    winner=max(feasible,key=objective)
    assert winner['wheel_J_per_m_mm2']>BASE['wheel_J_per_m_mm2'] and winner['stack_g']<BASE['stack_g']
    selected=[('V1',rows[0]), ('max J / stack mass',winner),
              ('max J / wheel mass',max(feasible,key=lambda r:r['wheel_J_per_m_mm2'])),
              ('max absolute J',max(feasible,key=lambda r:r['stack_J_kgm2'])),
              ('min wheel mass',min(feasible,key=lambda r:r['wheel_g']))]
    summary={}
    for mat in MATERIALS:
        for profile,n in [('circular',6)]+[('spoke',n) for n in (3,4,6,8)]:
            group=[r for r in rows if r['material']==mat and r['profile']==profile and r['count']==n]
            valid=[r for r in group if r['screened']]
            label=f'{mat} {profile} {n}'
            summary[label]=dict(tried=len(group),passed=len(valid))
            if valid:
                selected.append((label,max(valid,key=objective)))
            elif n==3:
                selected.append((label+' lightest (fails)',min(group,key=lambda r:r['wheel_g'])))
        selected.append((mat+' matching winner dimensions',
                         case('spoke',mat,winner['count'],winner['width_mm'],winner['web_mm'],winner['rim_inner_mm'])))
    for mat in ('steel','Ti-6Al-4V'):
        group=[r for r in rows if r['material']=='6061 + '+mat and r['mass_ok'] and r['overhang_ok']]
        selected.append((mat+' hypothetical separate rim',max(group,key=objective)))
    for r in rows:
        assert 0<r['wheel_J_per_m_mm2']<2500 and r['stack_J_kgm2']>0
    result=dict(total=len(rows), feasible=len(feasible),groups=summary,winner=winner,
                version_one=rows[0],spoke_root_radius_mm=FILLET)
    (HERE/'variants/rotor-search.json').write_text(json.dumps(result,indent=2)+'\n',encoding='utf8')
    with (HERE/'variants/rotors.csv').open('w',encoding='utf8',newline='') as f:
        writer=csv.DictWriter(f,['selection']+list(rows[0]),lineterminator='\n')
        writer.writeheader()
        for label,r in selected:
            writer.writerow({'selection':label}|{k:round(v,12) if isinstance(v,float) else v for k,v in r.items()})
    print(len(rows),'points,',len(feasible),'pass the geometry and load screen')
    print('best',winner)
    for label,row in selected[:11]:
        print(label,*(round(row[k],4) for k in ('count','width_mm','web_mm','rim_inner_mm','wheel_g','wheel_J_per_m_mm2','stack_J_per_m_mm2')))

if __name__=='__main__':
    write()
