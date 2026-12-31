"""Rigid transforms in mm shared by the CAD checks, Onshape insertion and simulator."""
from dataclasses import dataclass
from functools import lru_cache
import json
import numpy as np
import cadquery as cq
from OCP.gp import gp_Trsf
from check import PARTS
from geometry import INPUT, brep

def pose(connector):
    origin,z,x=map(lambda a:np.array(a,dtype=float),connector)
    m=np.eye(4)
    m[:3,:3]=np.column_stack((x,np.cross(z,x),z))
    m[:3,3]=origin
    assert np.allclose(m[:3,:3].T @ m[:3,:3],np.eye(3))
    return m

def joint(host,seat,key,foot=0):
    return pose(PARTS[host].connectors[seat]) @ np.linalg.inv(pose(PARTS[key].connectors[foot]))

def location(matrix):
    tr=gp_Trsf()
    tr.SetValues(*matrix[:3,:].ravel())
    return cq.Location(tr)

@lru_cache(None)
def solid(key):
    item=brep(PARTS[key].solid)
    assert item.isValid() and len(item.Solids())==1,key
    return item

@dataclass
class Instance:
    ref:str
    key:str
    mat:np.ndarray
    host:str=''
    seat:int=0
    foot:int=0
    spin:str=''
    def shape(self):
        return solid(self.key).moved(location(self.mat))
    def record(self):
        p=PARTS[self.key]
        m=self.mat.copy()
        m[:3,3]*=.001
        return dict(ref=self.ref,key=self.key,host=self.host,seat=self.seat,foot=self.foot,
                    studio=p.studio,name=p.name,transform=m.ravel().tolist(),spin=self.spin)

def add(group,host,seat,key,ref='',foot=0,moving=False):
    parent=next(o for o in group if o.ref==host)
    m=parent.mat @ joint(parent.key,seat,key,foot)
    group.append(Instance(ref or key,key,m,host,seat,foot,'Z' if moving else ''))

def cartridge():
    group=[Instance('Carrier','Carrier',np.eye(4))]
    for key,host in [('Motor','Carrier'),('Shaft','Motor'),('Hub','Shaft'),
                     ('Rotor','Hub'),('Shield','Carrier'),('Window','Shield')]:
        add(group,host,0,key,moving=key in ('Shaft','Rotor','Hub'))
    for i in range(1,4):add(group,'Carrier',i,'CS6','Motor bolt '+str(i))
    for i in range(1,7):add(group,'Rotor',i,'CS8','Rim bolt '+str(i),moving=True)
    add(group,'Hub',1,'Cap','Clamp bolt',moving=True)
    for label,start,key in [('Corner',1,'CS8'),('Lug',5,'CS25'),('Nut',9,'Nut')]:
        for i in range(4):add(group,'Window',start+i,key,label+' '+str(i+1))
    return group

def chassis():
    fixed=[Instance('Frame','Frame',np.eye(4))]
    for key,seat in [('LogicCover',4),('RearCover',5),('PowerCover',3)]:
        add(fixed,'Frame',seat,key)
    for key,count in [('LogicCover',8),('RearCover',4),('PowerCover',12)]:
        for i in range(1,count+1):add(fixed,key,i,'CS8',f'{key} bolt {i:02}')
    add(fixed,'LogicCover',9,'Tray')
    add(fixed,'Tray',1,'Board',foot=1)
    add(fixed,'PowerCover',13,'Cradle')
    add(fixed,'Cradle',1,'Battery')
    for i in (1,2):add(fixed,'Cradle',i+1,'Strap','Webbing '+str(i))
    add(fixed,'PowerCover',13,'Switch')
    add(fixed,'Switch',1,'SwitchNut')
    add(fixed,'PowerCover',13,'Deck')
    add(fixed,'Deck',1,'Wago','Positive junction')
    add(fixed,'Deck',2,'Wago','Return junction')
    add(fixed,'Deck',3,'Holder')
    add(fixed,'Holder',1,'Fuse')
    add(fixed,'Battery',1,'Plug',foot=1)
    for key in ('LeadZ','LeadX','LeadY','Feed','Fused','Switched','Return','Plus','Minus'):
        add(fixed,'Frame',6,key)
    return fixed

def installed():
    parts=chassis()
    for i,axis in enumerate('ZXY'):
        base=joint('Frame',i,'Carrier')
        assert np.array_equal(base[:3,2],np.eye(3)['XYZ'.index(axis)])
        for p in cartridge():
            parts.append(Instance(axis+' / '+p.ref,p.key,base @ p.mat,spin=axis if p.spin else ''))
    assert len(set(p.ref for p in parts))==len(parts)
    return parts

if __name__=='__main__':
    for key,group in [('cart',cartridge()),('top',chassis())]:
        data=[p.record() for p in group]
        (INPUT/(key+'.json')).write_text(json.dumps(data,ensure_ascii=False),encoding='utf8')
        print(key,len(group),'leaf parts at this level')
    print(len(installed()),'installed parts')
