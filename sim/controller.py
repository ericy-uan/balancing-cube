"""Sampled attitude loop and limited torque actuator for virtual experiments only."""
from collections import deque
from plant import Plant, RPM, X, RESET, validated, mj, math, np

class Run(Plant):
    def __init__(self,settings=None,dt=.0005):
        super().__init__(settings,dt)
        self.tick=0
        self.rng=np.random.default_rng(150)
        self.stop=False
        self.saturated=False
        self.reset_loop()

    def reset_loop(self):
        self.saturated=False
        self.i=np.zeros(3)
        self.setpoint=np.zeros(3)
        self.next_sample=self.tick
        self.history=deque()
        self.filtered=None

    def configure(self,changes):
        validated(changes)
        if changes.keys() & RESET:raise ValueError('Restart to change the plant')
        if changes.keys() & {'delay','period','enabled','ki'}:self.reset_loop()
        self.p.update(changes)

    def limits(self):
        p=self.p
        fraction=self.d.qvel[-3:]*(RPM/p['rpm'])
        # A linear no-load speed curve, with full opposing torque still available.
        return (-p['torque']*np.clip(1+fraction,0,1),p['torque']*np.clip(1-fraction,0,1))

    def sample(self):
        p=self.p
        n=max(1,round(p['period']*.001/self.dt))
        interval=n*self.dt
        self.next_sample=self.tick+n
        if not p['enabled']:
            self.setpoint.fill(0)
            return
        up=self.R[2]
        cross=np.cross(up,self.up)
        mag=np.linalg.norm(cross)
        error=cross*(math.atan2(mag,up @ self.up)/mag) if mag>1e-12 else cross
        error+=math.radians(p['bias']-p['trim'])*self.axis
        if p['noise']:error+=np.radians(p['noise'])*self.rng.normal(size=3)
        reading=np.hstack((error,self.omega,self.d.qvel[-3:]))
        # Sensor delay is quantised in whole sample periods. Hold the first reading at startup.
        self.history.append(reading)
        while len(self.history)>round(p['delay']/p['period'])+1:self.history.popleft()
        if self.filtered is None or p['lowpass']==0:self.filtered=self.history[0].copy()
        else:self.filtered+=(1-math.exp(-2*math.pi*p['lowpass']*interval))*(self.history[0]-self.filtered)
        e,w,spin=np.split(self.filtered,3)
        yaw_rate=self.up*(w @ self.up)
        if self.edge:
            e=e*X
            base=(p['kp']*e+p['kd']*w+p['momentum']*spin)*X
        else:
            # Wheel speed feedback returns stored momentum by allowing a small opposing lean.
            base=(p['kp']*e+p['kd']*(w-yaw_rate)+p['yaw']*yaw_rate
                  +p['momentum']*(spin-self.up*(spin @ self.up)))
        lo,hi=self.limits()
        trial=np.clip(self.i+e*interval,-p['integral'],p['integral'])
        demand=base+p['ki']*trial
        winding=((demand>hi)&(e>0))|((demand<lo)&(e<0))
        self.i=np.where(winding,self.i,trial) if p['ki'] else np.zeros(3)
        self.setpoint=base+p['ki']*self.i
        self.saturated=bool(np.any(self.setpoint>hi+1e-9) or np.any(self.setpoint<lo-1e-9))

    def step(self,n):
        if type(n) is not int or not 0<=n<=200000:raise ValueError('Step count outside bounds')
        p=self.p
        lag=1-math.exp(-self.dt*1000/p['lag']) if p['lag'] else 1.
        mean=lag*p['lag']*.001/self.dt
        for _ in range(n):
            if self.stop:break
            if self.tick>=self.next_sample:
                mj.mj_forward(self.m,self.d)
                self.sample()
            # Apply the integrated torque of a first-order hold, preserving the endpoint for the next tick.
            lo,hi=self.limits()
            cmd=np.clip(self.setpoint,lo,hi)
            old=np.clip(self.d.ctrl,lo,hi)
            self.d.ctrl[:]=cmd+(old-cmd)*mean
            mj.mj_step(self.m,self.d)
            self.d.ctrl[:]=old+(cmd-old)*lag
            self.tick+=1
            # An ideal pivot is valid only while the other vertices remain above the floor.
            if not self.free and self.R[2,int(self.edge):].min() < -1e-7:
                self.stop=True
        mj.mj_forward(self.m,self.d)
        if not np.isfinite(self.d.qpos).all() or abs(self.d.time-self.tick*self.dt)>1e-6:
            raise ArithmeticError('Integration lost stability. Reduce gains or step size.')

    def state(self):
        d=self.d
        y=self.R[2]
        return dict(t=d.time,position=d.xpos[self.root].tolist(),q=d.xquat[self.root].tolist(),
                    wheels=d.qpos[-3:].tolist(),rpm=(d.qvel[-3:]*RPM).tolist(),torque=d.ctrl.tolist(),
                    tilt=self.tilt(),rate=np.degrees(self.omega).tolist(),
                    lean=math.degrees(math.atan2(np.cross(y,self.up) @ self.axis, y @ self.up)),
                    saturation=self.saturated,stop=self.stop,contacts=d.ncon,
                    target=self.up.tolist(),com=d.subtree_com[self.root].tolist())

if __name__=='__main__':
    for mode in ('edge','vertex'):
        for contact in (False,True):
            r=Run(dict(mode=mode,contact=contact))
            r.step(3000)
            print(mode,contact,'tilt at 1.5 s',round(r.tilt(),6),'rpm',np.round(r.d.qvel[-3:]*RPM,2))
            r.push(.004*r.axis)
            r.step(13000)
            print('at 8 s',round(r.tilt(),6),'rpm',np.round(r.d.qvel[-3:]*RPM,2),'stopped',r.stop)
