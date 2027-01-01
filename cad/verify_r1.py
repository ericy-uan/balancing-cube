"""Independent geometry, accessibility and mass reconciliation before/after native insertion."""
import json,sys
from collections import Counter
from hashlib import sha256
import cadquery as cq
import numpy as np
from geometry import ROOT, MATERIALS,brep
from assembly import installed,PARTS
from replacement import use,difference
from interference import audit,bounds
from verify import sweeps
import mass,service
from panel_r1 import R1,component
from panel_design import lands,corners,HOLES
from panel_slice import local,REPORT
from check_rotor_step import path as wheel_step

EXPORT=ROOT/'exports'/'R1'
REFERENCE=ROOT/'cad'/'reference'
PRINTS=Counter(Frame=1,Carrier=3,LogicCover=1,RearCover=1,PowerCover=1,Tray=1,Cradle=1,Deck=1)

def read(p):
    return json.loads(p.read_text(encoding='utf8'))

def write(p,data):
    (REPORT/(p+'.json')).write_text(json.dumps(data,indent=2)+'\n',encoding='utf8')

def exchange(file):
    obj=cq.importers.importStep(str(file)).val()
    assert len(obj.Solids())==1 and obj.isValid()
    return obj.Solids()[0]

def inspect(key,s,control,expected):
    lands(key,R1)
    original=local(control,key)
    result=local(s,key)
    assert np.allclose(bounds(original),bounds(result),atol=1.e-5)
    assert result.isValid() and len(result.Solids())==1
    geom_delta=difference(s,expected)
    assert geom_delta<1e-5,geom_delta
    added=sum(v.Volume() for v in result.cut(original).Solids())
    removed=original.cut(result).Solids()
    assert added<1e-5 and len(removed)==4
    data=[]
    for piece in removed:
        (a,b,z),(A,B,Z)=bounds(piece)
        assert np.allclose((z,Z),(1.2,3),atol=1.e-5)
        assert any(np.allclose((a,b,A,B),box,atol=1.e-5) for box in R1[key])
        # Entire removed solid lies within one reserved rectangle. Check every original
        # through feature, landing, flange and well against these conservative bounds.
        data.append(dict(bounds_mm=bounds(piece).round(5).tolist(),volume_mm3=piece.Volume()))
    assert abs(sum(d['volume_mm3'] for d in data)+s.Volume()-control.Volume())<1.e-4
    return dict(unchanged_box_mm=bounds(s).round(5).tolist(),original_mm3=control.Volume(),
                updated_mm3=s.Volume(),symmetric_difference_to_design_mm3=geom_delta,added_mm3=added,
                holes=len(corners+HOLES[key]),connectors=len(PARTS[key].connectors),removed=data)

def ledger(cad):
    base=read(REFERENCE/'v1-mass.json')
    assert Counter(p.key for p in installed() if p.key in PRINTS)==PRINTS and sum(PRINTS.values())==10
    def printed(r):
        return sum(r['component_g'][name]*count for name,count in PRINTS.items())
    def residual(r):
        return r['total']['kg']*1000-printed(r)-r['component_g']['Battery']
    delta_wheels=3*(cad['component_g']['Rotor']-base['component_g']['Rotor'])
    assert abs(residual(cad)-residual(base)-delta_wheels)<1e-4
    slices=read(REPORT/'slice-ribs.json')
    def net(d,layout):
        rows=[r for r in slices if r['d']==d and r['layout']==layout]
        assert len(rows)==3 and not any(r['warning'] for r in rows)
        return sum(r['part_g'] for r in rows)
    change=net(1.8,'four')-net(0,'stock')
    print_base=145
    pack=186
    adjusted=residual(cad)+print_base+pack
    return dict(baseline_solid_CAD_g=base['total']['kg']*1000,R1_solid_CAD_g=cad['total']['kg']*1000,
                print_counts=PRINTS,baseline_bulk_prints_g=printed(base),R1_bulk_prints_g=printed(cad),
                bulk_pack_reference_g=base['component_g']['Battery'],R1_minus_baseline_wheels_g=delta_wheels,
                user_print_slice_g=print_base,user_Tattu_1050_nominal_g=pack,
                pilot_three_stock_g=net(0,'stock'),pilot_three_stock_profile_R1_geometry_g=net(1.8,'stock'),
                pilot_three_four_layer_control_g=net(0,'four'),pilot_three_four_layer_R1_g=net(1.8,'four'),
                pilot_geometry_only_four_layer_delta_g=net(1.8,'four')-net(0,'four'),
                baseline_with_user_inputs_g=residual(base)+print_base+pack,
                R1_hold_print_total_g=adjusted,
                R1_illustrative_same_profile_delta_g=adjusted+net(1.8,'stock')-net(0,'stock'),
                R1_illustrative_process_and_geometry_delta_g=adjusted+change,
                assumption='145 g covers these ten parts. Only apply the paired pilot change if comparing like settings. 186 g replaces the pack mass only.')

def run(native=False):
    label='exchange' if native else 'local'
    detail={}
    MATERIALS['ASA']=('ASA Aero | raw filament reference',.99)
    for key in R1:
        control=brep(PARTS[key].solid)
        model=component(key,1.8)
        file=EXPORT/('BC-'+key[:-5]+'-R1.step')
        s=exchange(file) if native else model
        detail[key]=inspect(key,s,control,model)
        if native:detail[key]['sha256']=sha256(file.read_bytes()).hexdigest()
        use(key,s)
        PARTS[key].mat='ASA'
        print(key,s.Volume(),flush=True)
    use('Rotor',exchange(wheel_step))
    parts=installed()
    full=audit(parts)
    assert full['count']==138 and not full['interferences']
    full.update(panels=detail,sweeps=sweeps(parts),service=service.verify())
    assert full['service']['external_driver_paths']==48 and len(full['service']['panel_paths'])==3
    write(label+'-assembly',full)
    r=mass.report()
    write(label+'-mass',r)
    result=ledger(r)
    write(label+'-ledger',result)
    print(result,flush=True)

if __name__=='__main__':run('--native' in sys.argv)
