"""Neutral STEP without third-party downloads. Each occurrence is independently selectable."""
import sys
import numpy as np
import cadquery as cq
from assembly import cartridge, installed, solid, location
from geometry import ROOT
from step import export_step,finish_color

def spread(p):
    r=p.ref
    if p.spin or ' / ' in r:
        direction=np.eye(3)['XYZ'.index(r[0])]
        shift=100
        if p.key in ('Window','CS25') or 'Corner' in r:shift=205
        elif p.key=='Shield':shift=165
        elif p.spin:shift=135
        return direction*shift
    if r.startswith('LogicCover') or p.key in ('Board','Tray'):return np.array([-108,0,0])
    if r.startswith('RearCover'):return np.array([0,-105,0])
    if p.key=='Frame' or p.key.startswith('Lead'):return np.zeros(3)
    return np.array([0,0,-128])

def write(mode):
    parts=cartridge() if mode=='drive' else installed()
    name={'drive':'02-drive-module','cube':'03-cube-stage-1','exploded':'04-cube-exploded'}[mode]
    a=cq.Assembly(name=name)
    volume=0
    for i,p in enumerate(parts):
        m=p.mat.copy()
        if mode=='exploded':m[:3,3]+=spread(p)
        label=f'{i+1:03d}-'+p.ref.replace(' / ','-').replace(' ','-')
        a.add(solid(p.key),loc=location(m),color=finish_color(p.key),name=label)
        volume+=solid(p.key).Volume()
    reloaded=export_step(a,ROOT/'exports'/(name+'.step'),len(parts),volume)
    if mode=='cube':
        b=reloaded.BoundingBox()
        assert np.allclose([b.xlen,b.ylen,b.zlen],[150]*3,atol=1e-4)

if __name__=='__main__':
    for mode in sys.argv[1:] or ['drive','cube','exploded']:write(mode)
