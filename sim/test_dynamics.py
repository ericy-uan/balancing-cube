"""Independent static equations, conservation, convergence and recovery regressions."""
from controller import Run
from plant import CAD, GRAVITY, MOTOR, PACK, RPM, X, mj, np, validated
from serve import command
from types import SimpleNamespace
import json

def acceleration():
    # Parallel-axis and angular momentum calculation at rest, independent of MuJoCo M and bias.
    a=Run(dict(mode='edge',contact=False,angle=3.))
    pivot=np.array([0,-.075,-.075])
    total=CAD['total']
    lever=np.array(total['com_m'])-pivot
    local_g=-GRAVITY*a.R[2]
    M=np.zeros((4,4))
    M[0,0]=total['inertia_kgm2'][0][0]+total['kg']*np.sum(lever[1:]**2)
    tau=np.zeros(4)
    tau[0]=total['kg']*X @ np.cross(lever,local_g)
    for i,axis in enumerate(np.eye(3),1):
        r=CAD['rotors']['XYZ'[i-1]]
        arm=np.array(r['com_m'])-r['bearing_m']
        u=np.cross(axis,arm)
        M[i,i]=r['axial_kgm2']
        M[i,0]=M[0,i]=X @ np.array(r['inertia_kgm2']) @ axis+r['kg']*np.cross(X,r['com_m']-pivot) @ u
        tau[i]=r['kg']*u @ local_g
    a.d.ctrl[:]=[.08,-.02,.01]
    tau[1:]+=a.d.ctrl
    mj.mj_forward(a.m,a.d)
    direct=np.linalg.solve(M,tau)
    residual=max(abs(a.d.qacc-direct))
    assert np.allclose(a.d.qacc,direct,rtol=2e-6,atol=1e-5),(a.d.qacc,direct)
    return float(residual)

def momentum():
    a=Run(dict(mode='vertex',contact=True,drag=0.,angle=0.))
    a.m.opt.gravity[:]=0.
    a.d.qpos[2]=1.
    a.d.ctrl[:]=[.08,-.06,.09]
    a.m.opt.integrator=mj.mjtIntegrator.mjINT_RK4
    mj.mj_step(a.m,a.d,nstep=400)
    mj.mj_forward(a.m,a.d)
    mj.mj_subtreeVel(a.m,a.d)
    residual=np.linalg.norm(a.d.subtree_angmom[a.root])
    assert not a.d.ncon and residual<1e-7 and np.max(np.abs(a.omega))>.1,residual
    assert np.dot(a.omega,a.d.ctrl)<0
    return float(residual)

def hardware():
    a=Run(dict(mode='vertex',voltage=24.,angle=0.))
    assert a.speed_limit==5250 and a.max_torque==.094 and a.max_power==29.
    assert np.allclose(a.inertia,.00014991506955,rtol=1e-8,atol=0)
    assert GRAVITY*CAD['total']['kg']*(.075+CAD['total']['com_m'][1])>MOTOR['peak']['torque']
    for duty in ('continuous','rated'):
        a.configure(dict(duty=duty))
        point=MOTOR[duty]
        for sign in (-1,1):
            a.d.qvel[-3:]=sign*np.array([0,point['rpm'],5250])/RPM
            lo,hi=a.limits()
            drive,brake=(hi,-lo) if sign==1 else (-lo,hi)
            assert drive[0]==point['torque'] and drive[2]==0 and brake[2]>0
            assert abs(drive[1]-point['torque'])<.002
            for limit in (drive,brake):
                assert max(abs(a.d.qvel[-3:]*limit))<=point['watts']+1e-9
                assert a.current(limit)<=PACK['continuous_A']+1e-9
    a.configure(dict(duty='continuous',voltage=22.2,amps=2.,rpm=1500.))
    assert a.speed_limit==1500 and abs(a.no_load-4856.25)<1e-9
    a.d.qvel[-3:]=[1800/RPM,-1800/RPM,0.]
    lo,hi=a.limits()
    assert hi[0]==0 and lo[1]==0 and lo[0]<0 and hi[1]>0
    a.d.qvel[:]=0.
    a.setpoint[:]=1.
    a.next_sample=1000
    a.step(100)
    assert a.saturated and 1.99<a.state()['amps']<=2.000001
    assert np.allclose(a.d.ctrl,.094/3,atol=.0001)
    a.configure(dict(voltage=18.))
    assert not a.d.ctrl.any() and a.speed_limit==0.
    a.step(1)
    assert not a.d.ctrl.any()
    b=Run(dict(mode='edge',angle=0.))
    for i in range(11):
        b.d.qpos[-3:]=np.array([i,-i,0])*2*np.pi/20
        b.sample()
    assert np.allclose(b.state()['encoder'],[750,-750,0])
    return dict(nominal_unloaded_rpm=Run().speed_limit,edges_per_turn=MOTOR['edges'])

def demonstration():
    a=Run()
    first=a.state()
    assert first['phase']=='flat' and first['inclination']==0 and first['contacts']==4
    assert abs(first['position'][2]-.075)<1e-7 and not any(first['rpm'])
    phases=[]
    peak=assist=0.
    previous=first
    holds={}
    for i in range(1,901):
        a.step(20)
        s=a.state()
        stage=s['phase']
        if not phases or stage!=phases[-1]:phases.append(stage)
        assert not s['stop'] and not s['missed']
        assert abs(s['inclination']-previous['inclination'])<1.
        assert np.linalg.norm(np.subtract(s['position'],previous['position']))<.002
        previous=s
        peak=max(peak,*map(abs,s['rpm']))
        assist=max(assist,s['assist'])
        assert peak<s['speedLimit'] and s['amps']<=6.000001
        assert max(map(abs,s['torque']))<=.09400001
        if not stage.startswith('lift'):assert s['assist']==0
        if stage=='edge':assert s['contacts']==2 and not any(s['torque'][1:])
        if stage=='vertex':assert s['contacts']==1
        if i in (241,681):assert .8<s['tilt']<1.2
        if i in (490,900):
            assert s['tilt']<.1
            holds[stage]=s['tilt']
    assert phases==['flat','lift_edge','edge','lift_vertex','vertex']
    assert 1.7<assist<=2.5 and peak>100
    a.push(-.004*a.axis)
    a.step(4000)
    assert a.tilt()<.05 and a.d.ncon==1
    off=Run(dict(enabled=False))
    off.step(14000)
    assert off.missed and off.phase=='edge' and off.tilt()>40 and off.d.ncon==4
    assert off.state()['assist']==0 and not off.d.ctrl.any()
    return dict(hold_error_deg=holds,peak_rpm=peak,peak_external_Nm=assist)

def motor_only():
    results={}
    for duty in ('continuous','rated'):
        r=Run(dict(mode='motor',duty=duty))
        first=r.state()
        assert first['contacts']==4 and first['inclination']==0 and first['phase']=='flat'
        phases=[]
        peak=0.
        for _ in range(1700):
            r.step(20)
            s=r.state()
            if not phases or phases[-1]!=s['phase']:phases.append(s['phase'])
            assert s['assist']==0 and not r.d.xfrc_applied.any()
            assert s['amps']<=PACK['continuous_A']+1e-6
            assert max(map(abs,s['torque']))<=MOTOR[duty]['torque']+1e-8
            peak=max(peak,abs(s['rpm'][0]))
            if s['phase']=='motor_done':break
        assert phases==['spin_up','brake','settle','motor_done'],phases
        assert .89*r.speed_limit<peak<=r.speed_limit
        assert abs(s['rpm'][0])<20 and s['contacts']==4 and s['peakInclination']<.01
        results[duty]=dict(peak_rpm=peak,peak_inclination_deg=s['peakInclination'],final_contacts=s['contacts'])
    server=SimpleNamespace()
    command(server,dict(reset=True,settings=dict(mode='motor')))
    try:command(server,dict(impulse=.004))
    except ValueError:pass
    else:raise AssertionError('External impulse accepted by motor-only test')
    return results

def run():
    results=dict(edge_max_error_rad_s2=acceleration(),free_momentum_residual_Nms=momentum(),
                 hardware=hardware(),demo=demonstration(),motor_only=motor_only())
    batch=command(SimpleNamespace(),dict(reset=True,steps=41))
    assert np.allclose([s['t'] for s in batch['samples']],[0,.01,.02])
    assert abs(batch['frame']['t']-.0205)<1e-8
    for mode in ('edge','vertex'):
        for contact in (False,True):
            key=mode+('_floor' if contact else '_pivot')
            opts=dict(mode=mode,contact=contact,angle=1.5)
            a=Run(opts|dict(enabled=False))
            a.step(600)
            assert a.tilt()>a.p['angle']*2
            passive=a.tilt()
            a=Run(opts)
            a.step(3000)
            before=a.tilt()
            a.push(.004*a.axis)
            a.step(13000)
            assert before<.08 and a.tilt()<.025 and not a.stop,(key,a.state())
            results[key]=dict(passive_300ms_deg=passive,initial_recovery_1p5s_deg=before,after_impulse_8s_deg=a.tilt())
        traces=[]
        for dt in (.0005,.00025):
            b=Run(dict(mode=mode,contact=False),dt)
            trace=[]
            for _ in range(100):
                b.step(round(.02/dt))
                trace.append([b.tilt(),*(b.d.qvel[-3:]*RPM)])
            traces.append(np.array(trace))
        delta=np.abs(traces[0]-traces[1])
        assert delta[:,0].max()<.002 and delta[:,1:].max()<1,delta.max(axis=0)
        results[mode+'_refinement']=dict(peak_delta_deg=float(delta[:,0].max()),peak_delta_rpm=float(delta[:,1:].max()))
    s=Run(dict(mode='edge',contact=False,torque=.012,edge_ki=5.,rpm=120.,angle=5.))
    for _ in range(30):
        s.step(10)
        assert abs(s.d.ctrl[0])<=.0120001 and abs(s.i[0])<1e-10
    assert s.saturated
    s.step(4000)
    assert s.stop
    for invalid in [dict(mode='wall'),dict(kp=-1),dict(noise=float('nan')),dict(x=1),dict(enabled=1),
                    dict(gravity=0.),dict(torque=.63),dict(rpm=5500),dict(voltage=26.),
                    dict(amps=13.),dict(duty='peak'),dict(edge_kd=-1)]:
        try:validated(invalid)
        except ValueError:continue
        raise AssertionError(invalid)
    return results

if __name__=='__main__':print(json.dumps(run(),indent=2))
