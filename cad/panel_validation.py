"""Convergence, orthogonal load and process sensitivities. Relative comparisons only."""
import json
from math import sqrt
from panel_r1 import R1,REPORT
from panel_ribs import simulate,ratios

def probes(r):
    f=[k.split('_')[0] for k in r if k.startswith('floor') and k.endswith('_Nmm')]
    assert len(f)==4
    # Static elastic-work equivalent to one millijoule. 10 N reference force.
    cases=[]
    for k in f:
        scale=sqrt(2/r[k+'_Nmm'])
        cases.append(dict(case=k,peak_equivalent_N=10*scale,
                          equiv_peak_MPa=scale*r[k+'_max_MPa'],max_deflection_mm=scale*r[k+'_mm']))
    result={'local_1mJ':cases}
    if 'payload_mm' in r:
        result['linear_10g_mm']=r['payload_mm']*(10/3)
        result['linear_10g_peak_MPa']=r['payload_max_MPa']*(10/3)
    return result

def verify():
    records=[]
    tests=[('reference',88,{}),('refine',132,{}),('fine',176,{}),('frame',132,dict(support='ledge')),
           ('low',132,dict(modulus=1220,shear=200,core=.075)),('solid',132,dict(core=1.))]
    for key in R1:
        for tag,n,config in tests:
            results={}
            for name,d,p in [('control',0,'stock'),('process',0,'four'),('geometry',1.8,'stock'),('R1',1.8,'four')]:
                if name in ('process','geometry') and tag!='refine':continue
                r=simulate(key,R1,n,d,p,**config)
                results[name]=dict(values=r,**probes(r))
                if name!='control':
                    rel=ratios(results['control']['values'],r)
                    results[name]['relative_stiffness']=rel
            simple=list(rel.values())
            print(key,tag,round(min(simple[:-4]),3),round(min(simple[-4:]),3),flush=True)
            records.append(dict(panel=key,scenario=tag,n=n,overrides=config,**results))
    (REPORT/'panel-check.json').write_text(json.dumps(records,indent=2)+'\n',encoding='utf8')

if __name__=='__main__':verify()
