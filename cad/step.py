"""Export named, coloured solids in mm. Re-open the exchange file before reporting success."""
from pathlib import Path
import cadquery as cq
from check import PARTS
from geometry import ROOT, check

def export_step(assembly,path,count,volume):
    path=Path(path)
    path.parent.mkdir(parents=True,exist_ok=True)
    assembly.export(str(path),exportType='STEP',mode='default',write_pcurves=False)
    # Keep local machine information out of neutral exchange headers.
    buf=path.read_bytes()
    assert b'\\Users\\' not in buf and b'C:/' not in buf
    if b'\r\n' in buf:path.write_bytes(buf.replace(b'\r\n',b'\n'))
    loaded=cq.importers.importStep(str(path)).val()
    print(path.name,'round trip:',len(loaded.Solids()),'solids',round(loaded.Volume(),3),'mm3',flush=True)
    assert loaded.isValid() and len(loaded.Solids())==count
    assert abs(loaded.Volume()-volume)<max(.1,volume*1e-6)
    return loaded

def finish_color(key):
    rgba=PARTS[key].rgb()
    return cq.Color(*rgba)

if __name__=='__main__':
    keys=['Carrier','Motor','Shaft','Rotor','Hub','Shield']
    assy=cq.Assembly(name='Drive-01-core')
    vol=0.
    for name in keys:
        shape=check(name)
        assy.add(shape,name='BC-'+name,color=finish_color(name))
        vol+=shape.Volume()
    export_step(assy,ROOT/'exports'/'01-drive-core.step',len(keys),vol)
