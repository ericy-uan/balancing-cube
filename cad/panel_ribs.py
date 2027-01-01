"""Test transverse ribs at the same measured keep-outs as the broad pockets."""
import json
from panel_design import cover,lands
from panel_floors import LANDS,props
from panel_slice import REPORT,sliced
from panel_plate import solve
from panel_compare import stiffness,PROFILES

def split(rect,rib=6):
    x,y,X,Y=rect
    if X-x>Y-y:
        return [[x,y,(x+X-rib)/2,Y],[(x+X+rib)/2,y,X,Y]]
    return [[x,y,X,(y+Y-rib)/2],[x,(y+Y+rib)/2,X,Y]]

def areas(width):
    return {k:[box for r in pair for box in split(r,width)] for k,pair in LANDS.items()}

def simulate(k,layout,n,d,config,**opts):
    settings={**props(config),**opts}
    return solve(k,n,[d]*len(layout[k]),local=True,areas=layout,plan=3.,root=.8,**settings)[0]

def ratios(base,r):
    ret=stiffness(base,r)
    for k in (c for c in r if c.startswith('floor') and c.endswith('_Nmm')):
        ret[k.split('_')[0]]=base[k]/r[k]
    return ret

def catalogue():
    rows=[]
    for k in LANDS:
        for width in [6,10]:
            grid=areas(width)
            lands(k,grid)
            base=simulate(k,grid,88,0,'stock')
            for d in [1.4,1.6,1.8]:
                for config in ('stock','balanced'):
                    r=simulate(k,grid,88,d,config)
                    rel=ratios(base,r)
                    print(k,width,d,config,*(round(v,3) for v in rel.values()),flush=True)
                    rows.append(dict(panel=k,rib=width,depth=d,layout=config,ratios=rel,properties=r))
    (REPORT/'rib-screen.json').write_text(json.dumps(rows,indent=2)+'\n',encoding='utf8')

if __name__=='__main__':catalogue()
