"""Cross-check wheel section integrals with the V1 OpenCascade model. SI except section geometry in mm."""
from math import pi, sqrt
import json
from pathlib import Path
import numpy as np

HERE = Path(__file__).resolve().parent
V1 = json.loads((HERE / 'variants/v1.json').read_text(encoding='utf8'))
STACK = V1['rotors']['Z']
RADIUS = 50.
PAD = 20.5
RHO = 2700.
SPEED = 5250.
SENSITIVITY = SPEED * 1.10 * 25.2 / 24
G = 9.80665
# Each section integral contains volume, polar volume moment, first moment about motor face.
# Units are mm^3, mm^5, mm^4.
XG, WG = np.polynomial.legendre.leggauss(48)

def section(a, b, thickness, z, angle=2*pi):
    """Integrate a cylindrical band of arbitrary angular coverage at each radius."""
    r = (a+b)*.5 + (b-a)*.5*XG
    t = thickness(r) if callable(thickness) else thickness
    theta = angle(r) if callable(angle) else angle
    v = WG*(b-a)*.5*r*t*theta
    return np.array([sum(v), sum(v*r*r), sum(v)*(z-53.)])

def disc(radius, t, z, pitch=0):
    volume = pi*radius**2*t
    return volume*np.array([1., radius**2/2+pitch**2, z-53.])

def centre():
    # Subtract the conical volume in addition to the cylindrical shank.
    base = disc(PAD, 5, 63) - disc(12.1, 5, 63)
    base -= 6*disc(1.7, 5, 63, 15.5)
    dz = (1+XG)*.775
    for inc, weight in zip(dz, WG*.775):
        z = 63.95+inc
        base -= 6*(disc(1.7+inc,weight,z,15.5)-disc(1.7,weight,z,15.5))
    return base

def rim(inner):
    # Two half-millimetre outside chamfers on the original 9 mm blank.
    return section(inner,49.5,9,65) + section(49.5,50,lambda r: 9-2*(r-49.5),65)

def circular(ro=42., width=18.4, count=6, pitch=31., t=3.):
    assert PAD < pitch-width/2 and pitch+width/2 < ro
    assert width < 2*pitch*np.sin(pi/count)
    return centre()+rim(ro)+section(PAD,ro,t,65.5-t/2)-count*disc(width/2,t,65.5-t/2,pitch)

def properties(integrals, density=RHO):
    volume, polar, first = integrals
    return np.array([volume*1e-9*density,polar*1e-15*density,first*1e-12*density])

V1_WHEEL = properties(circular())
STACK_FIXED = np.array([STACK['kg'],STACK['axial_kgm2'],
                        STACK['kg']*(STACK['com_m'][2]-.053)])-V1_WHEEL

def metrics(wheel):
    mass, inertia, first = wheel
    total, J, Q = wheel+STACK_FIXED
    omega = SPEED*pi/30
    fast = SENSITIVITY*pi/30
    # A symmetric rotor adds no radial first moment. Keep the existing asymmetric clamp.
    residual = STACK['kg']*STACK['eccentricity_m']
    return dict(wheel_g=mass*1e3, wheel_J_kgm2=inertia, wheel_J_per_m_mm2=inertia/mass*1e6,
                stack_g=total*1e3, stack_J_kgm2=J, stack_J_per_m_mm2=J/total*1e6,
                stack_com_overhang_mm=Q/total*1e3, face_gravity_Nm=Q*G,
                gravity_N=total*G, modeled_unbalance_N=residual*omega**2,
                H_Nms=J*omega, stored_J=J*omega**2/2, sensitivity_J=J*fast**2/2,
                sensitivity_unbalance_N=residual*fast**2, rim_speed_m_s=omega*RADIUS/1000,
                ideal_accel_time_to_2983_s=J*(2983*pi/30)/.094)

def check_v1():
    from mass import props
    mass, com, tensor = props('Rotor')
    exact = [mass, tensor[2,2], mass*(com[2]-.053)]
    np.testing.assert_allclose(V1_WHEEL, exact, rtol=1.e-7, atol=1.e-12)
    assert abs(mass*1000 - V1['component_g']['Rotor']) < 1.e-6
    print('V1 analytical and B-rep m, J, m*z', V1_WHEEL, exact)
    print(json.dumps(metrics(V1_WHEEL),indent=2))

if __name__ == '__main__':
    check_v1()
