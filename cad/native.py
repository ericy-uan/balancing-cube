"""Native Onshape sketches and standard feature request bodies. Dimensions in mm."""
import json
from pathlib import Path
from math import hypot

def param(ptype, key, **data):
    return dict(btType='BTMParameter'+ptype, parameterId=key, **data)

def scalar(key, value):
    return param('Quantity-147',key,expression=f'{value} mm',isInteger=False)

def local(key, value):
    return param('String-149',key,value=value)

def query(key, expr):
    return param('QueryList-148',key,queries=[dict(btType='BTMIndividualQuery-138',queryString='query='+expr+';')])

def constraint(ctype, cid, key, other=None, dim=None):
    p=[local('localFirst',key)]
    if other is not None:
        p.append(local('localSecond',other))
    if dim is not None:
        p.append(scalar('length',dim))
    return dict(btType='BTMSketchConstraint-2',constraintType=ctype,entityId=cid,parameters=p)

def sketch(name,entities,constraints,plane='Top'):
    return dict(feature=dict(btType='BTMSketch-151',featureType='newSketch',name=name,
        parameters=[query('sketchPlane',f'qCreatedBy(makeId("{plane}"), EntityType.FACE)')],
        entities=entities,constraints=constraints))

def square(side=150):
    a=side/2000
    pts=[(-a,-a),(a,-a),(a,a),(-a,a)]
    lines,locks=[],[]
    for i,(x,y) in enumerate(pts):
        dx,dy=pts[(i+1)%4][0]-x,pts[(i+1)%4][1]-y
        d=hypot(dx,dy)
        k=f'edge{i}'
        lines.append(dict(btType='BTMSketchCurveSegment-155',entityId=k,startPointId=k+'.start',endPointId=k+'.end',
            startParam=0,endParam=d,geometry=dict(btType='BTCurveGeometryLine-117',pntX=x,pntY=y,dirX=dx/d,dirY=dy/d)))
        locks.extend([constraint('COINCIDENT',f'join{i}',k+'.end',f'edge{(i+1)%4}.start'),
                      constraint('VERTICAL' if i%2 else 'HORIZONTAL',f'alignment{i}',k)])
    locks.extend([constraint('FIX','anchor','edge0.start'),constraint('LENGTH','edgeSize','edge0',dim=side),
                  constraint('EQUAL','squareSides','edge0','edge1')])
    return sketch('Contact square | 150 mm',lines,locks)

def circles(name,items,plane='Top'):
    curves,dims=[],[]
    for i,(x,y,d) in enumerate(items):
        k=f'circle{i}'
        curves.append(dict(btType='BTMSketchCurve-4',entityId=k,centerId=k+'.center',
            geometry=dict(btType='BTCurveGeometryCircle-115',radius=d/2000,xCenter=x/1000,yCenter=y/1000,xDir=1,yDir=0,clockwise=False)))
        dims.extend([constraint('FIX',k+'loc',k+'.center'),constraint('DIAMETER',k+'dia',k,dim=d)])
    return sketch(name,curves,dims,plane)

def pad(name,sketch_id,thickness,symmetric=False):
    return dict(feature=dict(btType='BTMFeature-134',featureType='extrude',name=name,parameters=[
        param('Enum-145','bodyType',enumName='ExtendedToolBodyType',value='SOLID'),
        param('Enum-145','operationType',enumName='NewBodyOperationType',value='NEW'),
        query('entities',f'qSketchRegion(makeId("{sketch_id}"), true)'),
        param('Enum-145','endBound',enumName='BoundingType',value='BLIND'),
        scalar('depth',thickness),param('Boolean-144','symmetric',value=symmetric)]))

if __name__=='__main__':
    out=Path('.work/input')
    out.mkdir(parents=True,exist_ok=True)
    for key,data in {'layout':square(),'sweep':circles('Swept diameter | 100 mm',[(-6,-6,100)]),
                     'motorSketch':circles('BM50 housing | family outline',[(0,0,48)]),
                     'wheelSketch':circles('Wheel blank | outer diameter',[(0,0,100)])}.items():
        (out/(key+'.json')).write_text(json.dumps(data,indent=2),encoding='utf8')
