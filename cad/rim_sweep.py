"""Compare 255 design points. Replicate isolated identical spoke increments analytically."""
from math import pi,sin
from lens import REPORT,COUNTS,PROFILES,centres,section,wheel,save,metrics,precise,controls,dump

def sweep():
    installed=metrics(controls()['JHD'])
    rows=[]
    for step in range(156,173):
        ri=step/4
        centre=[precise(c) for c in centres(ri)]
        V0,J0=[sum(m[i] for m in centre) for i in (0,1)]
        for name,(w,t,W,T,hf,rf) in PROFILES.items():
            # Roots do not touch. Volumes and polar integrals about the shaft add.
            vm,jm,*_=precise(wheel(3,ri,name))
            profiles=[section(20.5+i*(ri-20.5)/200,ri,name) for i in range(201)]
            nose=min(b*b/(2*a) for a,b,_ in profiles)
            smallest=min(pi*a*b*.25 for a,b,_ in profiles)
            assert nose>=.5
            for n in COUNTS:
                # Bound spacing by the smallest hub chord minus the full width and both root allowances.
                gap=2*20.5*sin(pi/n)-W-2*max(hf,rf)
                assert gap>0
                V=V0+n/3*(vm-V0)
                J=J0+n/3*(jm-J0)
                m=V*.0027
                j=J*2.7e-12
                rows.append(dict(profile=name,count=n,ri_mm=ri,mass_g=m,J_kgm2=j,specific_mm2=J/V,
                                 rim_mass_pct=100*centre[1][0]/V,free_nose_min_mm=nose,
                                 core_min_mm2=smallest,meets_J_and_mass=int(m<=installed['mass_g'] and j>=installed['J_kgm2'])))
        print('Ri',ri,'mm complete',flush=True)
    dump(REPORT/'sweep.csv',rows)
    best=[]
    for n in COUNTS:
        for name in PROFILES:
            subset=[r for r in rows if r['profile']==name and r['count']==n]
            choices=[r for r in subset if r['meets_J_and_mass']]
            pick=max(choices or subset,key=lambda r:r['specific_mm2'])
            name_id=f'{name}{n}-R{pick["ri_mm"]:g}'
            row=save(name_id,wheel(n,pick['ri_mm'],name))
            assert abs(pick['specific_mm2']-row['specific_mm2'])<.002
            assert abs(pick['mass_g']-row['mass_g'])<.0001
            best.append(dict(**row,profile=name,count=n,ri_mm=pick['ri_mm'],meets_J_and_mass=pick['meets_J_and_mass']))
            print(name_id,round(row['mass_g'],4),round(row['specific_mm2'],2),pick['meets_J_and_mass'],flush=True)
    dump(REPORT/'shortlist.csv',best)

if __name__=='__main__':
    sweep()
