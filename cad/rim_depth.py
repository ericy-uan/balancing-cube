"""Explore a longer rim inside the existing PC shield. Reuse the V1 wheel section check."""
from functools import lru_cache
import csv
from rim_search import (plate, BASE, MATERIALS, HUB, HERE, section, properties, evaluate)

CASES={
    'light':(3,5.,2.5,42.7,11.,2800.),
    'capacity':(3,5.,2.5,41.6,11.,2800.),
    'wide':(3,6.,3.,42.4,11.,2700.),
    'six':(6,5.,2.5,42.5,11.,2700.),
}

@lru_cache(None)
def outer(ro,t):
    z=69.5-t/2
    return section(ro,49.5,t,z)+section(49.5,50,lambda r:t-2*(r-49.5),z)

def section_properties(n,width,t,ro,depth,rho):
    # At 11 mm the rim is centered on Z64. The hub-side web top remains flush or recessed.
    z=min(65.5-t/2,69.5-depth/2)
    return properties(HUB+plate(n,width,t,ro,z)+outer(ro,depth),rho)

def row(n,width,t,ro,depth,mat):
    rho=MATERIALS[mat]
    wheel=section_properties(n,width,t,ro,depth,rho)
    result=evaluate(dict(profile='rear-extension',material=mat,rim_kg_m3=rho,
                         count=n,width_mm=width,web_mm=t,rim_inner_mm=ro,rim_depth_mm=depth),
                    wheel)
    assert (69.5-depth)-56.5>=2
    result.update(back_gap_mm=69.5-depth-56.5,
                  wheel_specific_pct=100*(result['wheel_J_per_m_mm2']/BASE['wheel_J_per_m_mm2']-1),
                  stack_specific_pct=100*(result['stack_J_per_m_mm2']/BASE['stack_J_per_m_mm2']-1),
                  J_gain_pct=100*(result['stack_J_kgm2']/BASE['stack_J_kgm2']-1),
                  all_three_delta_g=3*(result['wheel_g']-BASE['wheel_g']))
    return result

def explore():
    count=0
    best={}
    def add(group,r):
        # Prefer the lighter wheel when specific inertias coincide.
        score=r['stack_J_per_m_mm2'] if group.endswith('stack') else r['wheel_J_per_m_mm2']
        if group not in best or score>best[group][0]:best[group]=(score,r)
    for depth in (9.,10.,11.):
        for material in MATERIALS:
            for n in (3,4,6,8):
                for width in (5.,6.,7.,8.):
                    for t in (2.5,3.):
                        for i in range(380,483):
                            count+=1
                            r=row(n,width,t,i/10,depth,material)
                            if not r['screened']:continue
                            key=f'{material} d{int(depth)}'
                            add(key+' stack',r)
                            add(key+' wheel',r)
                            if n in (3,6) and depth==11 and material=='6061-T6':
                                add(f'{n} spokes stack',r)
                                add(f'{n} spokes wheel',r)
                                if t>=3 and width>=6:
                                    add(f'{n} spokes wider wheel',r)
                            add('all stack',r)
                            add('all wheel',r)
    table={k:v[1] for k,v in best.items()}
    assert table['all wheel']['wheel_J_per_m_mm2']>BASE['wheel_J_per_m_mm2']
    assert table['all stack']['stack_J_kgm2']>=BASE['stack_J_kgm2']
    print('tried',count)
    with (HERE/'variants/deep-rim.csv').open('w',encoding='utf8',newline='') as f:
        writer=csv.DictWriter(f,['selection']+list(table['all wheel']),lineterminator='\n')
        writer.writeheader()
        for label,r in sorted(table.items()):
            writer.writerow({'selection':label}|{k:round(v,12) if isinstance(v,float) else v for k,v in r.items()})
            if 'd9' in label or 'd10' in label:continue
            print(label,r['material'],*(round(r[k],3) for k in ('count','width_mm','web_mm','rim_inner_mm','wheel_g','J_gain_pct','wheel_specific_pct','stack_specific_pct','face_gravity_Nm')))
    return table

if __name__=='__main__':explore()
