"""Cross ribs maintain transverse load paths and bound the thin spans."""
import json
from panel_ribs import simulate,ratios
from panel_compare import PROFILES
from panel_design import cover,lands
from panel_slice import REPORT,SUPPORT,sliced
import sys

# Keep full thickness transverse webs, all lands and a wide strip around the centre.
R1={
    'LogicCover':[[24,20,36,38],[46,20,58,38],[-36,20,-24,38],[-58,20,-46,38]],
    'RearCover':[[24,-14,44,-3],[24,3,44,14],[-44,-14,-24,-3],[-44,3,-24,14]],
    'PowerCover':[[40,20,60,29],[40,35,60,44],[40,-46,60,-35],[40,-21,60,-10]]
}
PROFILES['four']={**SUPPORT,'top_shell_layers':'4','top_shell_thickness':'0.8'}
BLENDS=dict(areas=R1,plan=3.,root=.8)

def component(key,depth):
    return cover(key,[depth]*len(R1[key]),**BLENDS)

def trials(bambu):
    table=[]
    for k in R1:
        lands(k,R1)
        if not bambu:base=simulate(k,R1,88,0,'stock')
        for depth in (0,1.6,1.8):
            if bambu:s=component(k,depth)
            for p in ('stock','four','balanced'):
                if bambu:
                    row=sliced(k,s,'rib'+str(round(depth*10))+'-'+p,PROFILES[p])
                    row['volume_mm3']=s.Volume()
                else:
                    r=simulate(k,R1,88,depth,p)
                    rel=ratios(base,r)
                    print(k,depth,p,*(round(v,3) for v in rel.values()),flush=True)
                    row=dict(panel=k,properties=r,ratios=rel)
                table.append(dict(d=depth,layout=p,**row))
    target='slice-ribs' if bambu else 'rib-finalists'
    (REPORT/(target+'.json')).write_text(json.dumps(table,indent=2)+'\n',encoding='utf8')

if __name__=='__main__':trials('--slice' in sys.argv)
