"""Pressure-drag sensitivity and inertia loads. Integrate spoke height on the STEP solid."""
from math import pi, cos, sin
import json
import csv
import numpy as np
import cadquery as cq
from OCP.IntCurvesFace import IntCurvesFace_ShapeIntersector
from OCP.gp import gp_Pnt,gp_Lin,gp_Dir
from lens import INPUT,ROOT,REPORT,dump

base=json.loads((ROOT/'cad/reference/v1-mass.json').read_text())['rotors']['Z']
installed=json.loads((ROOT/'cad/reference/wheel-controls.json').read_text())['JHD']
m0=base['kg']-installed['mass_g']*.001
j0=base['axial_kgm2']-installed['J_kgm2']
lever0=base['kg']*(base['com_m'][2]-.053)-installed['mass_g']*(installed['centre_z_mm']-53)*1e-6
residual=base['kg']*base['eccentricity_m']

def pressure(shape,key,n,ri,samples):
    # Centreline height includes roots. For JHD the window span sets the interrupted annulus.
    a,b=(21.8,40.2) if key=='JHD' else (20.5,ri)
    phase={'RFCD':pi/2,'JHD':0.}.get(key,pi/6)
    ray=IntCurvesFace_ShapeIntersector()
    ray.Load(shape.wrapped,1.e-7)
    dr=(b-a)/samples
    integral=0.
    for r in a+(np.arange(samples)+.5)*dr:
        line=gp_Lin(gp_Pnt(r*cos(phase),r*sin(phase),-10),gp_Dir(0,0,1))
        ray.Perform(line,0,90)
        assert ray.IsDone() and ray.NbPnt()>=2,(key,r)
        z=[ray.Pnt(i+1).Z() for i in range(ray.NbPnt())]
        integral+=dr*(max(z)-min(z))*r**3
    if key in ('JHD','RFCD'):
        assert abs(integral/(.75*(b**4-a**4))-1)<.0001
    return n*integral*1.e-15

def screen(row):
    key=row['wheel']
    n=int(row.get('count',6 if key in ('JHD','RFCD') else key[-1]))
    ri=float(row.get('ri_mm',42 if key in ('JHD','RFCD') else 40))
    s=cq.importers.importStep(str(INPUT/(key+'.step'))).val()
    i=pressure(s,key,n,ri,400)
    error=pressure(s,key,n,ri,200)/i-1
    assert abs(error)<.002
    drag=.5*1.2*(5250*pi/30)**3*i
    data=dict(wheel=key,spokes=n,ri_mm=ri,interrupted_integral_m5=i,
              projected_W_per_Cd_5250=drag,quadrature_delta_pct=error*100)
    m=float(row['mass_g'])*.001
    j=float(row['J_kgm2'])
    # RFCD has no fitted countersinks. No virtual stack fit or load credit.
    fitted=key!='RFCD'
    data.update(stack_g=(m+m0)*1000 if fitted else None,stack_J_kgm2=(j+j0) if fitted else None,
                stack_specific_mm2=(j+j0)/(m+m0)*1.e6 if fitted else None,
                stack_radial_g_N=(m+m0)*9.80665 if fitted else None,
                tilt_Nmm_at_face_1g=(lever0+m*(float(row['centre_z_mm'])-53)*.001)*9806.65 if fitted else None,
                residual_gmm=residual*1.e6 if fitted else None,
                stack_eccentricity_um=residual/(m+m0)*1.e6 if fitted else None)
    for rpm in (2983,4550,5250,6063.75):
        w=rpm*pi/30
        tag=str(rpm).replace('.','p')
        data.update({tag+'_wheel_J':.5*j*w*w,tag+'_wheel_Nms':j*w,
                     tag+'_stack_J':.5*(j+j0)*w*w if fitted else None,
                     tag+'_stack_gyro_Nm_per_rad_s':(j+j0)*w if fitted else None,
                     tag+'_stack_residual_N':residual*w*w if fitted else None,
                     tag+'_spoke_pass_Hz':n*rpm/60.})
    return data

if __name__=='__main__':
    rows=[]
    for name in ['count','shortlist','refined']:
        for r in csv.DictReader((REPORT/(name+'.csv')).read_text().splitlines()):
            rows.append(screen(r))
    for r in rows:
        r['break_even_Cd_vs_JHD']=rows[0]['projected_W_per_Cd_5250']/r['projected_W_per_Cd_5250']
        if r['wheel'] in ('JHD','RFCD','medium3','medium6','light8-R40.25'):
            print(r['wheel'],r['projected_W_per_Cd_5250'],r['tilt_Nmm_at_face_1g'])
    assert len(rows)==37
    dump(REPORT/'loads-and-windage.csv',rows)
