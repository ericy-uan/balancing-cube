"""Load the actual native STEP, using native mass and J."""
from lens_loads import REPORT,CAD,run
import csv,json
from shutil import copyfile

if __name__=='__main__':
    key='Onshape-R1'
    copyfile(CAD.parent/'exports/R1/BC-Rotor-R1.step',CAD.parent/'.work/input'/(key+'.step'))
    src=json.loads((CAD/'reference/r1-wheel.json').read_text(encoding='utf8'))
    src['ri_mm']=src['nominal_dimensions_mm']['ri']
    rows=[]
    assert src['nominal_dimensions_mm']['count']==5
    for h,fine,stitch in ((1.45,.58,.0002),(1.45,.58,.003),(1.30,.42,.003)):
        row=run(key,src,h,fine,stitch)
        row['stitch_mm']=stitch
        row['web_size_mm']=fine
        print(h, row['nodes'],row['mode1_Hz'],row['speed_bound_MPa'],row['torsion_Nm_rad'],flush=True)
        rows.append(row)
    with (REPORT/'elastic-onshape.csv').open('w',newline='',encoding='utf8') as handle:
        table=csv.DictWriter(handle,fieldnames=list(rows[0]),lineterminator='\n')
        table.writeheader()
        table.writerows(rows)
