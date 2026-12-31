"""Sampled attitude loop and limited torque actuator for virtual experiments only."""
from collections import deque
from plant import (Plant, CAD, GRAVITY, MOTOR, PACK, RPM, X, Z, RESET, GAINS,
                   validated, support, unit, rot, mj, math, np)

class Run(Plant):
    def __init__(self,settings=None,dt=.0005):
        super().__init__(settings,dt)
        self.tick=0
        self.rng=np.random.default_rng(150)
        self.stop=False
        self.saturated=False
        self.demo=self.p['mode']=='demo'
        self.motor_only=self.p['mode']=='motor'
        self.phase='flat' if self.demo or self.motor_only else self.p['mode']
        self.peak_inclination=0.
        self.brake_started=None
        self.missed=False
        self.inertia=np.array([CAD['rotors'][a]['axial_kgm2'] for a in 'XYZ'])+self.p['extraJ']
        self.counts=deque()
        self.encoder=np.zeros(3)
        self.drive_limits()
        if self.demo:
            self.edge_arm=support(self.p,True)
            self.vertex_arm=arm=support(self.p,False)
            self.roll=math.atan2(arm[1],arm[2])
            self.pitch=math.atan2(arm[0],math.hypot(*arm[1:]))
            self.edge_up=unit(self.edge_arm)
            self.vertex_up=unit(arm)
            self.lift_axis=unit(np.cross(self.vertex_up,self.edge_up))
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
        if changes.keys() & {'delay','period','enabled','ki','edge_ki'}:self.reset_loop()
        self.p.update(changes)
        if 'period' in changes:self.counts.clear()
        self.drive_limits()
        if changes.keys() & {'duty','torque','rpm','voltage','amps'}:
            self.d.ctrl[:]=self.bounded(self.d.ctrl,*self.limits())

    def drive_limits(self):
        p=self.p
        point=MOTOR[p['duty']]
        ratio=p['voltage']/MOTOR['volts'] if p['voltage']>PACK['cutoff_V'] else 0.
        self.no_load=MOTOR['unloaded']*ratio
        self.speed_limit=min(p['rpm'],self.no_load)
        self.amps_per_Nm=point['amps']/point['torque']
        self.max_torque=min(p['torque'],point['torque'],p['amps']/self.amps_per_Nm) if ratio else 0.
        self.max_power=point['watts']*min(1.,ratio)
        self.amps_per_watt=point['amps']/self.max_power if self.max_power else 0.

    def current(self,torque):
        # Use the larger fraction of point torque or power. Actual DC current needs measurement.
        per_nm=np.maximum(self.amps_per_Nm,abs(self.d.qvel[-3:])*self.amps_per_watt)
        return float(abs(torque) @ per_nm)

    def bounded(self,torque,lo,hi):
        # Share the pack budget without credit for braking or an unspecified burst duration.
        value=np.clip(torque,lo,hi)
        total=self.current(value)
        if total>self.p['amps']:value*=self.p['amps']/total
        return value

    def limits(self):
        speed=self.d.qvel[-3:]
        # A linear no-load speed curve, with full opposing torque still available.
        # The peak sets the slope only. Both directions obey the selected duty and power caps.
        cap=np.minimum(self.max_torque,self.max_power/np.maximum(abs(speed),1e-9))
        rpm=speed*RPM
        slope=MOTOR['peak']['torque']/MOTOR['unloaded']
        drive=np.clip((self.no_load-abs(rpm))*slope,0,cap)
        drive[abs(rpm)>=self.speed_limit]=0.
        return -np.where(speed<0,drive,cap),np.where(speed>0,drive,cap)

    def placement(self):
        """A finite external hand torque tips the free cube. Never overwrite its pose or spin."""
        t=self.tick*self.dt
        if t<.6:phase='flat'
        elif t<2.4:phase='lift_edge'
        elif t<5 or self.missed:phase='edge'
        elif t<6.8:phase='lift_vertex'
        else:phase='vertex'
        if phase=='lift_vertex' and self.phase=='edge':
            if self.tilt()>.25 or np.linalg.norm(self.omega)>.05 or self.d.ncon!=2:
                self.missed=True
                return
        if phase!=self.phase:
            self.phase=phase
            self.edge=phase in ('lift_edge','edge')
            self.axis=X if self.edge else self.lift_axis
            self.up=self.edge_up if self.edge else self.vertex_up
            self.d.xfrc_applied[self.root].fill(0)
            self.reset_loop()
        if phase not in ('lift_edge','lift_vertex'):return
        # Quintic ease with a short dwell. Release just off balance so the wheels must catch it.
        u=min(1.,(t-(.6 if self.edge else 5.))/1.6)
        angle=(self.roll if self.edge else self.pitch)-math.radians(1.)
        target=angle*u**3*(10-15*u+6*u*u)
        rate=angle*30*u*u*(1-u)**2/1.6
        self.up=(Z if self.edge else self.edge_up) @ rot(self.axis*target)
        arm=self.edge_arm if self.edge else self.vertex_arm
        gravity=CAD['total']['kg']*GRAVITY*np.cross(arm,self.R[2])
        torque=gravity-42*np.cross(self.R[2],self.up)+2.8*(self.axis*rate-self.omega)
        if self.edge:torque*=X
        self.d.xfrc_applied[self.root,3:]=self.R @ torque/max(1.,np.linalg.norm(torque)/2.5)

    def motor_attempt(self,interval):
        # A direct X-wheel spin-up/stop experiment, not a swing-up controller.
        # Use virtual shaft speed to switch phases; physical encoder and driver behaviour remain uncalibrated.
        self.setpoint.fill(0)
        speed=float(self.d.qvel[-3])
        if self.phase=='motor_done':return
        if not self.p['enabled'] or self.speed_limit<=0 or self.max_torque<=0:
            self.phase='motor_done'
            return
        if self.phase=='flat':self.phase='spin_up'
        if self.phase=='spin_up':
            if speed*RPM>=.9*self.speed_limit or self.tick*self.dt>=8.:
                self.phase='brake'
                self.brake_started=self.tick
            else:
                self.setpoint[0]=self.max_torque
                return
        if self.phase=='brake':
            if speed<=0.5 or (self.tick-self.brake_started)*self.dt>=8.:
                self.phase='settle'
                self.brake_started=self.tick
            else:
                # Approach zero speed without commanding an unbounded instantaneous lock.
                self.setpoint[0]=-min(self.max_torque,self.inertia[0]*speed/max(interval,.02))
        elif self.phase=='settle' and (self.tick-self.brake_started)*self.dt>=.5:
            self.phase='motor_done'

    def sample(self):
        p=self.p
        n=max(1,round(p['period']*.001/self.dt))
        interval=n*self.dt
        self.next_sample=self.tick+n
        # Count signed encoder transitions over roughly 40 ms, independent of display sampling.
        resolution=2*math.pi/MOTOR['edges']
        count=np.rint(self.d.qpos[-3:]/resolution)
        self.counts.append(count)
        window=max(1,round(.04/interval))
        while len(self.counts)>window+1:self.counts.popleft()
        self.encoder=(count-self.counts[0])*(resolution/(window*interval))
        if self.motor_only:
            self.motor_attempt(interval)
            return
        if not p['enabled'] or self.phase not in ('edge','vertex'):
            self.setpoint.fill(0)
            return
        up=self.R[2]
        cross=np.cross(up,self.up)
        mag=np.linalg.norm(cross)
        error=cross*(math.atan2(mag,up @ self.up)/mag) if mag>1e-12 else cross
        error+=math.radians(p['bias']-p['trim'])*self.axis
        if p['noise']:error+=np.radians(p['noise'])*self.rng.normal(size=3)
        reading=np.hstack((error,self.omega,self.encoder))
        # Sensor delay is quantised in whole sample periods. Hold the first reading at startup.
        self.history.append(reading)
        while len(self.history)>round(p['delay']/p['period'])+1:self.history.popleft()
        if self.filtered is None or p['lowpass']==0:self.filtered=self.history[0].copy()
        else:self.filtered+=(1-math.exp(-2*math.pi*p['lowpass']*interval))*(self.history[0]-self.filtered)
        e,w,spin=np.split(self.filtered,3)
        yaw_rate=self.up*(w @ self.up)
        kp,ki,kd,momentum=(p[('edge_' if self.edge else '')+k] for k in GAINS)
        if self.edge:
            e=e*X
            base=(kp*e+kd*w+momentum*spin)*X
        else:
            # Wheel speed feedback returns stored momentum by allowing a small opposing lean.
            base=(kp*e+kd*(w-yaw_rate)+p['yaw']*yaw_rate
                  +momentum*(spin-self.up*(spin @ self.up)))
        lo,hi=self.limits()
        trial=np.clip(self.i+e*interval,-p['integral'],p['integral'])
        demand=base+ki*trial
        winding=((demand>hi)&(e>0))|((demand<lo)&(e<0))
        if self.current(np.clip(demand,lo,hi))>p['amps']:winding|=demand*e>0
        self.i=np.where(winding,self.i,trial) if ki else np.zeros(3)
        self.setpoint=base+ki*self.i

    def step(self,n):
        if type(n) is not int or not 0<=n<=200000:raise ValueError('Step count outside bounds')
        p=self.p
        lag=1-math.exp(-self.dt*1000/p['lag']) if p['lag'] else 1.
        mean=lag*p['lag']*.001/self.dt
        for _ in range(n):
            if self.stop:break
            if self.demo and self.tick%max(1,round(.002/self.dt))==0:
                mj.mj_forward(self.m,self.d)
                self.placement()
            elif self.tick>=self.next_sample:
                mj.mj_forward(self.m,self.d)
            if self.tick>=self.next_sample:
                self.sample()
            # Apply the integrated torque of a first-order hold, preserving the endpoint for the next tick.
            lo,hi=self.limits()
            cmd=self.bounded(self.setpoint,lo,hi)
            old=self.bounded(self.d.ctrl,lo,hi)
            self.saturated=bool(np.any(abs(cmd-self.setpoint)>1e-9))
            self.d.ctrl[:]=cmd+(old-cmd)*mean
            mj.mj_step(self.m,self.d)
            self.d.ctrl[:]=old+(cmd-old)*lag
            self.tick+=1
            # An ideal pivot is valid only while the other vertices remain above the floor.
            if not self.free and self.R[2,int(self.edge):].min() < -1e-7:
                self.stop=True
        mj.mj_forward(self.m,self.d)
        self.peak_inclination=max(self.peak_inclination,math.degrees(math.acos(np.clip(self.R[2,2],-1,1))))
        if not np.isfinite(self.d.qpos).all() or abs(self.d.time-self.tick*self.dt)>1e-6:
            raise ArithmeticError('Integration lost stability. Reduce gains or step size.')

    def state(self):
        d=self.d
        y=self.R[2]
        feet=d.contact.pos.tolist() if self.free else [[0.,0.,0.]]
        return dict(t=d.time,position=d.xpos[self.root].tolist(),q=d.xquat[self.root].tolist(),
                    wheels=d.qpos[-3:].tolist(),rpm=(d.qvel[-3:]*RPM).tolist(),torque=d.ctrl.tolist(),
                    tilt=self.tilt(),rate=np.degrees(self.omega).tolist(),
                    lean=math.degrees(math.atan2(np.cross(y,self.up) @ self.axis, y @ self.up)),
                    saturation=self.saturated,stop=self.stop,contacts=d.ncon,
                    target=self.up.tolist(),com=d.subtree_com[self.root].tolist(),
                    phase=self.phase,peakInclination=self.peak_inclination,missed=self.missed,assist=float(np.linalg.norm(d.xfrc_applied[self.root,3:])),
                    inclination=math.degrees(math.acos(np.clip(y[2],-1,1))),
                    amps=self.current(d.ctrl),encoder=(self.encoder*RPM).tolist(),
                    energy=(.5*self.inertia*d.qvel[-3:]**2).tolist(),feet=feet,
                    speedLimit=self.speed_limit,torqueLimit=self.max_torque,powerLimit=self.max_power)

if __name__=='__main__':
    for mode in ('edge','vertex'):
        for contact in (False,True):
            r=Run(dict(mode=mode,contact=contact))
            r.step(3000)
            print(mode,contact,'tilt at 1.5 s',round(r.tilt(),6),'rpm',np.round(r.d.qvel[-3:]*RPM,2))
            r.push(.004*r.axis)
            r.step(13000)
            print('at 8 s',round(r.tilt(),6),'rpm',np.round(r.d.qvel[-3:]*RPM,2),'stopped',r.stop)
