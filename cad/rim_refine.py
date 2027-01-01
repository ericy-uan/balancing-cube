"""Axial section refinement. Shortlist at similar momentum with a 0.5% design reserve."""
from lens import wheel,save,controls,dump,metrics,REPORT,REFINED

def refine():
    j0=metrics(controls()['JHD'])['J_kgm2']
    trials=[]
    for name in REFINED:
        for n in (4,5,6):
            ri=40.2
            for _ in range(3):
                j=metrics(wheel(n,ri,name))['J_kgm2']
                # Local radial derivative of annulus inertia, g/mm³ converted to kg/mm³.
                ri=round(ri+(j-j0*1.005)/(2*3.14159265*ri**3*9*2.7e-12),2)
            key=f'{name}{n}-R{ri:g}'
            row=save(key,wheel(n,ri,name))
            assert abs(row['J_kgm2']/j0-1.005)<.00055
            print(key,round(row['mass_g'],3),round(row['specific_mm2'],2),flush=True)
            trials.append(dict(**row,profile=name,count=n,ri_mm=ri))
    dump(REPORT/'refined.csv',trials)

if __name__=='__main__':
    refine()
