"""Explore rib spacing, same-process controls and shell sensitivity for ASA Aero."""
import json
from panel_design import AREAS,cover
from panel_slice import REPORT,SUPPORT,EVEN,sliced
from panel_plate import solve,CASES

PROFILES={'stock':SUPPORT,'even':EVEN,
          'balanced':{**SUPPORT,'top_shell_layers':'4','bottom_shell_layers':'4','top_shell_thickness':'0.8','sparse_infill_density':'10%'},
          'lean':{**SUPPORT,'top_shell_layers':'4','top_shell_thickness':'0.8','sparse_infill_density':'10%'}}
TESTS={'LogicCover':{'upper':[2,3],'outer':[4,5,6,7],'upperSide':[6,7],'lowerSide':[4,5]},
       'RearCover':{'outer':[2,3,4,5],'top':[6,7,8,9],'middle':[0,1]},
       'PowerCover':{'side':[2,4],'right':[1,2,3,4],'upper':[5,6],'bottom':[0],'outer':[1,2,4,6,9]}}
def screen(bambu=False):
    data=[]
    for key,tests in TESTS.items():
        control=None
        for name,ids in {'control':[],'grid':range(len(AREAS[key])),**tests}.items():
            depths=[1.8 if i in ids else 0 for i in range(len(AREAS[key]))]
            if bambu:
                s=cover(key,depths)
                profiles=PROFILES if not ids else {'stock':SUPPORT}
                for profile,conf in profiles.items():
                    r=sliced(key,s,'option-'+name+'-'+profile,conf)
                    data.append(dict(name=name,layout=profile,mm3=s.Volume(),**r))
            else:
                row,_,_=solve(key,66,depths)
                if control is None: control=row
                ratios=stiffness(control,row)
                data.append(dict(panel=key,name=name,**ratios))
                print(key,name,*(round(v,3) for v in ratios.values()),flush=True)
    file=REPORT/('slice-options.json' if bambu else 'screen.json')
    file.write_text(json.dumps(data,indent=2)+'\n',encoding='utf8')

def stiffness(base,row):
    ratios={s:base[s+'_Nmm']/row[s+'_Nmm'] for s in CASES if s+'_Nmm' in row}
    if 'compression_N_mm' in row:
        ratios['buckling']=row['compression_N_mm']/base['compression_N_mm']
    return ratios

if __name__=='__main__':
    import sys
    screen('--slice' in sys.argv)
