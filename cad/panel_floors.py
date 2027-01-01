"""Assess short-span pockets with R4 plan corners and an R1 floor blend."""
import json
from panel_design import cover
from panel_plate import solve
from panel_compare import stiffness,PROFILES
from panel_slice import REPORT,sliced

LANDS={
    'LogicCover':[[24,20,58,38],[-58,20,-24,38]],
    'RearCover':[[24,-14,44,14],[-44,-14,-24,14]],
    'PowerCover':[[40,20,60,44],[40,-46,60,-10]]
}
SHAPE=dict(areas=LANDS,plan=4.,root=1.)
def props(profile):
    d=PROFILES[profile]
    return dict(top=int(d.get('top_shell_layers',5)),bottom=int(d.get('bottom_shell_layers',3)),
                core=int(d.get('sparse_infill_density','15%')[:-1])/100)

def evaluation(key,n,depth,profile,**opts):
    return solve(key,n,[depth]*2,local=True,**SHAPE,**{**props(profile),**opts})[0]

def compare(control,r):
    ratios=stiffness(control,r)
    for k in ('floor1','floor2'):
        ratios[k]=control[k+'_Nmm']/r[k+'_Nmm']
    return ratios

def part(key,depth):
    return cover(key,[depth]*2,**SHAPE)

def catalog(bambu=False):
    runs=[]
    for key in LANDS:
        if not bambu:control=evaluation(key,88,0,'stock')
        for d in [0,1.4,1.6,1.8]:
            if bambu and not d:continue
            if bambu:s=part(key,d)
            for profile in ['stock','balanced','lean','even']:
                if bambu:
                    row=sliced(key,s,'floor'+str(round(d*10))+'-'+profile,PROFILES[profile])
                    row['volume_mm3']=s.Volume()
                else:
                    if d==1.4 and profile=='even':continue
                    r=evaluation(key,88,d,profile)
                    ratios=compare(control,r)
                    print(key,d,profile,*(round(v,3) for v in ratios.values()),flush=True)
                    row=dict(panel=key,ratios=ratios,values=r)
                runs.append(dict(d=d,layout=profile,**row))
    target='slice-floor' if bambu else 'floor-screen'
    (REPORT/(target+'.json')).write_text(json.dumps(runs,indent=2)+'\n',encoding='utf8')

if __name__=='__main__':
    import sys
    catalog('--slice' in sys.argv)
