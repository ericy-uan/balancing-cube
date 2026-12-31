"""Independent static equations, conservation, convergence and recovery regressions."""
from controller import Run
from plant import CAD, RPM, X, mj, np, validated
import json

def acceleration():
    # Parallel-axis and angular momentum calculation at rest, independent of MuJoCo M and bias.
    a=Run(dict(mode='edge',angle=3.))
    pivot=np.array([0,-.075,-.075])
    total=CAD['total']
    lever=np.array(total['com_m'])-pivot
    local_g=-a.p['gravity']*a.R[2]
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
    a=Run(dict(contact=True,gravity=0.,drag=0.,angle=0.))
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

def run():
    results=dict(edge_max_error_rad_s2=acceleration(),free_momentum_residual_Nms=momentum())
    for mode in ('edge','vertex'):
        for contact in (False,True):
            key=mode+('_floor' if contact else '_pivot')
            opts=dict(mode=mode,contact=contact)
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
            b=Run(dict(mode=mode),dt)
            trace=[]
            for _ in range(100):
                b.step(round(.02/dt))
                trace.append([b.tilt(),*(b.d.qvel[-3:]*RPM)])
            traces.append(np.array(trace))
        delta=np.abs(traces[0]-traces[1])
        assert delta[:,0].max()<.002 and delta[:,1:].max()<1,delta.max(axis=0)
        results[mode+'_refinement']=dict(peak_delta_deg=float(delta[:,0].max()),peak_delta_rpm=float(delta[:,1:].max()))
    s=Run(dict(mode='edge',torque=.012,ki=5.,rpm=120.,angle=5.))
    for _ in range(30):
        s.step(10)
        assert abs(s.d.ctrl[0])<=.0120001 and abs(s.i[0])<1e-10
    assert s.saturated
    s.step(4000)
    assert s.stop
    for invalid in [dict(mode='wall'),dict(kp=-1),dict(noise=float('nan')),dict(x=1),dict(enabled=1)]:
        try:validated(invalid)
        except ValueError:continue
        raise AssertionError(invalid)
    return results

if __name__=='__main__':print(json.dumps(run(),indent=2))
