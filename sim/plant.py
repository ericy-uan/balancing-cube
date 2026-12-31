"""MuJoCo model in SI units. Body coordinates coincide with the fitted CAD at zero spin."""
from pathlib import Path
from itertools import product
import json
import math
import mujoco as mj
import numpy as np

HERE = Path(__file__).resolve().parent
CAD = json.loads((HERE.parent / 'cad' / 'mass.json').read_text(encoding='utf8'))
PACK = json.loads((HERE.parent / 'cad' / 'data' / 'BT.json').read_text(encoding='utf8'))
# Standard direct-drive BM50, 24 V column and blue operating points supplied with this build.
MOTOR = dict(volts=24., unloaded=5250., no_load_A=.5, edges=20, peak=dict(torque=.630, watts=86.8, amps=12.5),
             continuous=dict(torque=.094, rpm=2983., watts=29., amps=2.),
             rated=dict(torque=.085, rpm=4550., watts=40., amps=1.9),
             efficiency=dict(torque=.082, rpm=4579., watts=39., amps=1.87))
GRAVITY = 9.80665
X, Y, Z = np.eye(3)
RPM = 60 / (2 * np.pi)
CORNERS = .075 * np.array(list(product((-1., 1.), repeat=3)))

# Engineering scenarios only. No value below constitutes an operating limit.
DEFAULTS = dict(mode='demo', contact=True, angle=1., azimuth=0., floor=0.7,
                drag=2e-6, extraJ=0., dx=0., dy=0., dz=0.,
                enabled=True, kp=12., ki=0., kd=1.36, yaw=.08, momentum=.00145,
                edge_kp=10., edge_ki=0., edge_kd=1.12, edge_momentum=.00170,
                duty='continuous', voltage=PACK['nominal_V'], amps=PACK['continuous_A'],
                torque=MOTOR['continuous']['torque'], rpm=MOTOR['unloaded'],
                lag=8., period=4., delay=0., lowpass=45.,
                bias=0., noise=0., integral=0.05, trim=0.)
# Units shown by the control labels. Changes in the first group require a fresh model.
LIMITS = dict(angle=(-25,25), azimuth=(-180,180), floor=(.02,2),
              drag=(0,.002), extraJ=(0,.0004), dx=(-15,15),dy=(-15,15),dz=(-15,15),
              kp=(0,100),ki=(0,50),kd=(0,10),yaw=(0,2),momentum=(-.002,.002),
              voltage=(PACK['cutoff_V'],PACK['full_V']),amps=(0,PACK['continuous_A']),
              torque=(0,MOTOR['continuous']['torque']),rpm=(50,MOTOR['unloaded']),
              lag=(0,150),period=(1,40),delay=(0,100),
              lowpass=(0,500),bias=(-5,5),noise=(0,3),integral=(0,1),trim=(-6,6))
GAINS = ('kp','ki','kd','momentum')
LIMITS.update({'edge_'+k:LIMITS[k] for k in GAINS})
RESET = {'mode','contact','angle','azimuth','floor','drag','extraJ','dx','dy','dz'}

def validated(changes):
    if not isinstance(changes,dict) or not changes.keys()<=DEFAULTS.keys():
        raise ValueError('Unknown parameter')
    for k,v in changes.items():
        if k=='mode':
            if v not in ('demo','motor','vertex','edge'):raise ValueError('Choose demo, motor-only, edge or vertex')
        elif k=='duty':
            if v not in ('continuous','rated'):raise ValueError('Choose continuous or rated')
        elif isinstance(DEFAULTS[k],bool):
            if type(v) is not bool:raise ValueError('Switch required for '+k)
        else:
            lo,hi=LIMITS[k]
            if type(v) not in (float,int) or not lo<=v<=hi:raise ValueError(f'{k} outside [{lo}, {hi}]')
    return changes

def unit(v):
    return v/np.linalg.norm(v)

def rot(v):
    """Exponential map for a rotation vector, including its zero limit."""
    q=np.zeros(4)
    a=np.linalg.norm(v)
    if a==0:return np.eye(3)
    mj.mju_axisAngle2Quat(q,v/a,a)
    m=np.empty(9)
    mj.mju_quat2Mat(m,q)
    return m.reshape(3,3)

def vec(v):
    return ' '.join(f'{x:.16g}' for x in v)

def inertial(data,offset):
    m=data['kg']
    c=np.array(data['com_m'])-offset
    a=np.array(data['inertia_kgm2'])
    return f'<inertial pos="{vec(c)}" mass="{m}" fullinertia="{vec(a[[0,1,2,0,0,1],[0,1,2,1,2,2]])}"/>'

def support(p,edge):
    pivot=np.array([0 if edge else -.075,-.075,-.075])
    arm=np.array(CAD['total']['com_m'])+np.array([p['dx'],p['dy'],p['dz']])*.001-pivot
    if edge:arm[0]=0
    return arm

def model_xml(p,dt):
    edge=p['mode']!='vertex'
    pivot=np.array([0 if edge else -.075,-.075,-.075])
    # A calibration displacement shifts the fixed group's centroid to give the chosen whole-cube COM.
    delta=np.array([p['dx'],p['dy'],p['dz']])*.001
    static=CAD['fixed']
    corrected=np.array(static['com_m'])+delta*CAD['total']['kg']/static['kg']
    fixed=inertial(dict(static,com_m=corrected),np.zeros(3))
    up=unit(support(p,edge))
    # At equilibrium, body +up points along world +Z. Horizontal X follows the selected edge.
    u=unit(X-np.dot(X,up)*up)
    v=np.cross(up,u)
    axis=X if edge else u*np.cos(np.radians(p['azimuth']))+v*np.sin(np.radians(p['azimuth']))
    R=np.stack([u,v,up]) @ rot(axis*math.radians(p['angle']))
    if p['mode'] in ('demo','motor'):
        R=np.eye(3)
        up=Z
    pos=-R @ pivot
    ground=''
    shape=''
    if p['contact']:
        joint='<freejoint/>'
        pos[2]=-(CORNERS @ R[2]).min()+(-1e-9 if p['mode'] in ('demo','motor') else .00001)
        contact=f'friction="{p["floor"]} .001 .0001" condim="3" solref="0.004 1" solimp=".95 .99 .0002"'
        ground=f'<geom type="plane" size="1 1 .01" {contact}/>'
        shape=f'<geom type="box" size=".075 .075 .075" {contact}/>'
    else:
        kind='hinge' if edge else 'ball'
        joint=f'<joint type="{kind}" pos="{vec(pivot)}" axis="1 0 0"/>'
    wheels=''
    drive=''
    for name,normal in zip('XYZ',np.eye(3)):
        r=CAD['rotors'][name]
        b=np.array(r['bearing_m'])
        wheels+=f"""<body name="{name}" pos="{vec(b)}">
            <joint name="wheel{name}" type="hinge" axis="{vec(normal)}" damping="{p['drag']}" armature="{p['extraJ']}"/>
            {inertial(r,b)}</body>"""
        drive+=f'<motor name="motor{name}" joint="wheel{name}" gear="1"/>'
    integrator='implicitfast' if p['contact'] else 'RK4'
    xml=f"""<mujoco model="Cube 150">
    <compiler angle="radian" inertiafromgeom="false"/>
    <option timestep="{dt}" integrator="{integrator}" cone="elliptic" gravity="0 0 {-GRAVITY}"/>
    <worldbody>{ground}
        <body name="cube" pos="{vec(pos)}" xyaxes="{vec(R[:,0])} {vec(R[:,1])}">
        {joint}{fixed}{shape}{wheels}</body>
    </worldbody><actuator>{drive}</actuator></mujoco>"""
    return xml,up,axis

class Plant:
    def __init__(self,settings=None,dt=.0005):
        self.p=DEFAULTS|validated({} if settings is None else settings)
        if self.p['mode'] in ('demo','motor') and not self.p['contact']:
            raise ValueError('Flat-start experiments need table contact')
        self.xml,self.up,self.axis=model_xml(self.p,dt)
        self.m=mj.MjModel.from_xml_string(self.xml)
        self.d=mj.MjData(self.m)
        self.dt=dt
        self.free=self.p['contact']
        self.edge=self.p['mode']!='vertex'
        self.root=self.m.body('cube').id
        self.index=[self.m.body(i).id for i in 'XYZ']
        mj.mj_forward(self.m,self.d)
        assert abs(mj.mj_getTotalmass(self.m)-CAD['total']['kg'])<1e-10

    @property
    def R(self):
        return self.d.xmat[self.root].reshape(3,3)

    @property
    def omega(self):
        if self.free:return self.d.qvel[3:6]
        if self.edge:return X*self.d.qvel[0]
        return self.d.qvel[:3]

    def tilt(self):
        return math.degrees(math.atan2(np.linalg.norm(np.cross(self.R[2],self.up)),self.R[2] @ self.up))

    def push(self,impulse):
        # Instantaneous angular impulse at the chassis. Solve the constrained mass matrix,
        # so unpowered wheel velocities are free to react to the base rate change.
        force=np.zeros(self.m.nv)
        mj.mj_applyFT(self.m,self.d,np.zeros(3),self.R @ impulse,
                      self.d.xpos[self.root],self.root,force)
        dv=np.zeros((1,self.m.nv))
        mj.mj_solveM(self.m,self.d,dv,force.reshape(1,-1))
        self.d.qvel[:]+=dv[0]
        mj.mj_forward(self.m,self.d)

if __name__=='__main__':
    for mode,contact in product(('edge','vertex'),(False,True)):
        a=Plant(dict(mode=mode,contact=contact,angle=1.5))
        assert abs(a.tilt()-1.5)<1e-7
        a.push(.001*a.axis)
        mj.mj_step(a.m,a.d,nstep=200)
        mj.mj_forward(a.m,a.d)
        print(mode,'floor' if contact else 'pivot',a.m.nv,round(a.tilt(),5))
        assert a.tilt()>1.5
