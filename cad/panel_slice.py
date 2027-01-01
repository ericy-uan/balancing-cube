"""Offline ASA Aero comparisons only. No device connection or print action."""
import json
import os
from pathlib import Path
import subprocess
from zipfile import ZipFile
import xml.etree.ElementTree as ET
from geometry import ROOT,brep,O
from check import PARTS

BBL=Path(os.environ.get('ProgramFiles','C:/Program Files'))/'Bambu Studio'
OUT=ROOT/'.work'/'slices'
REPORT=ROOT/'validation'/'panels'
COVERS={'LogicCover':1,'RearCover':2,'PowerCover':0}
SUPPORT={'enable_support':'1','support_type':'normal(auto)','support_on_build_plate_only':'1'}
EVEN={**SUPPORT,'top_shell_layers':'3','top_shell_thickness':'0.6'}
for folder in (OUT,REPORT):
    folder.mkdir(exist_ok=True,parents=True)

def local(s,key):
    return s.rotate(O,(1,1,1),-120*COVERS[key]).translate((0,0,74.5))

def preset(group,profile):
    folder=BBL/'resources'/'profiles'/'BBL'/group
    source=next(folder.rglob(profile+'.json'))
    data=json.loads(source.read_text(encoding='utf-8-sig'))
    parent=preset(group,data.pop('inherits')) if 'inherits' in data else {}
    return {**parent,**data}

def configure(folder,overrides=None):
    for g,name in [('machine','Bambu Lab X2D 0.4 nozzle'),('filament','Bambu ASA-Aero @BBL X2D 0.4 nozzle'),('process','0.20mm Standard @BBL X2D')]:
        data=preset(g,name)
        if g=='process' and overrides:
            assert set(overrides)<={'top_shell_layers','bottom_shell_layers','sparse_infill_density','wall_loops','sparse_infill_pattern',
                                    'enable_support','support_on_build_plate_only','support_type','top_shell_thickness'}
            data.update(overrides)
        (folder/(g+'.json')).write_text(json.dumps(data),encoding='utf8')

def sliced(key,s,tag,overrides=None):
    work=OUT/(tag+'-'+key)
    work.mkdir(exist_ok=True)
    configure(work,overrides)
    obj=local(s,key)
    assert abs(obj.BoundingBox().zmin)<1e-5
    obj.exportStl(str(work/'panel.stl'),.015,.08,relative=False)
    args=[str(BBL/'bambu-studio.exe'),'--debug','2','--curr-bed-type','High Temp Plate',
          '--arrange','1','--load-settings','machine.json;process.json','--load-filaments','filament.json',
          '--slice','0','--export-3mf','plate.3mf','panel.stl']
    with (work/'slice.log').open('wb') as handle:
        proc=subprocess.run(args,cwd=work,stdout=handle,stderr=subprocess.STDOUT,
                            creationflags=subprocess.CREATE_NO_WINDOW,timeout=200)
    result=json.loads((work/'result.json').read_text(encoding='utf8'))
    assert proc.returncode==0 and result['return_code']==0,result.get('error_string')
    plate,=result['sliced_plates']
    mat,=plate['filaments']
    with ZipFile(work/'plate.3mf') as archive:
        c=json.loads(archive.read('Metadata/project_settings.config'))
        info=ET.fromstring(archive.read('Metadata/slice_info.config'))
        version=info.find('.//header_item[@key="X-BBL-Client-Version"]').attrib['value']
        support=info.find('.//filament').attrib['used_for_support']=='true'
        assert abs(float(info.find('.//metadata[@key="weight"]').attrib['value'])-mat['total_used_g'])<.011
    assert c['filament_type'][0]=='ASA-AERO' and c['enable_support']==(overrides or {}).get('enable_support','0')
    for k,v in (overrides or {}).items():
        assert c[k]==v,(k,c[k],v)
    assert float(c['layer_height'])==.2 and float(c['filament_flow_ratio'][0])==.52
    selected=('layer_height','line_width','top_shell_layers','bottom_shell_layers','wall_loops','sparse_infill_density',
              'sparse_infill_pattern','nozzle_temperature','filament_flow_ratio','filament_density','brim_type','enable_support','curr_bed_type',
              'top_shell_thickness','support_type','support_on_build_plate_only')
    row=dict(panel=key,tag=tag,version=version,profile='X2D 0.4 / 0.20 Standard / ASA-Aero',
             settings={k:c[k] for k in selected},part_g=mat['main_used_g'],plate_g=mat['total_used_g'],
             plate_seconds=plate['total_predication'],warning=plate['warning_message'],
             bridge_seconds=plate['feature_type_times'].get('Bridge',0))
    if c['enable_support']=='1':
        row.update(support_generated=support,extra_g=row['plate_g']-row['part_g'])
        assert row['extra_g']>=0 and (not support or row['extra_g']>0)
        assert not row['warning'],row
    print(tag,key,round(row['part_g'],3),'g',row['warning'],flush=True)
    return row

def batch(tag,shapes,overrides=None):
    data=[sliced(k,s,tag,overrides) for k,s in shapes.items()]
    (REPORT/('slice-'+tag+'.json')).write_text(json.dumps(data,indent=2)+'\n',encoding='utf8')
    return data

if __name__=='__main__':
    batch('baseline',{k:brep(PARTS[k].solid) for k in COVERS})
