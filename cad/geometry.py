"""Single dimensional description used by the native FeatureScript and STEP backends.

Every length is in millimetres. Local +Z is the shaft direction for drive parts.
Numbers with an expression also become editable inputs in the Onshape feature dialog.
"""
from math import sin, cos, radians, sqrt
from pathlib import Path
from dataclasses import dataclass, field
import json

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
INPUT = ROOT / '.work' / 'input'
INPUT.mkdir(parents=True, exist_ok=True)
PARTS = {}
O = (0,0,0)
X,Y,Z = (1,0,0),(0,1,0),(0,0,1)
NEG_X,NEG_Y,NEG_Z = (-1,0,0),(0,-1,0),(0,0,-1)

def evidence(key):
    return json.loads((HERE/'data'/f'{key}.json').read_text(encoding='utf8'))

def root(x):
    return Length(sqrt(x), 'sqrt('+n(x)+')') if isinstance(x,Length) else sqrt(x)

def n(x):
    if isinstance(x, Length):return x.expr
    return f'{float(x):.9f}'.rstrip('0').rstrip('.') or '0'

class Length(float):
    def __new__(cls,value,expr):
        v=super().__new__(cls,value)
        v.expr=expr
        return v
    def __add__(self,o):return Length(float(self)+float(o),f'({n(self)} + {n(o)})')
    __radd__=__add__
    def __sub__(self,o):return Length(float(self)-float(o),f'({n(self)} - {n(o)})')
    def __rsub__(self,o):return Length(float(o)-float(self),f'({n(o)} - {n(self)})')
    def __neg__(self):return Length(-float(self),f'(-{n(self)})')
    def __mul__(self,o):return Length(float(self)*float(o),f'({n(self)} * {n(o)})')
    __rmul__=__mul__
    def __truediv__(self,o):return Length(float(self)/float(o),f'({n(self)} / {n(o)})')

def v(a):return 'vector('+', '.join(map(n,a))+')'
def xyz(a):return tuple(map(float,a))
def point(radius,angle):
    return (radius*round(cos(radians(angle)),9),radius*round(sin(radians(angle)),9))
def ring(nholes,r,phase=0):
    return [point(r,phase+i*360/nholes) for i in range(nholes)]
def box(x0,x1,y0,y1,z0,z1):
    assert x1>x0 and y1>y0 and z1>z0, (x0,x1,y0,y1,z0,z1)
    return ('B',(x0,y0,z0),(x1,y1,z1))
def slab(x,y,z,w,h,t):
    return box(x-w/2,x+w/2,y-h/2,y+h/2,z,z+t)
def cylinder(a,b,r):
    assert a!=b and r>0
    return ('C',a,b,r)
def cyl(r,z0,z1,x=0,y=0):
    return cylinder((x,y,z0),(x,y,z1),r)
def cone(r1,r2,z0,z1,x=0,y=0):
    return ('K',(x,y,z0),(x,y,z1),r1,r2)
def ball(at,r):return ('S',at,r)
def union(*parts):return ('U',*parts) if len(parts)>1 else parts[0]
def cut(base,*tools):return ('D',base,*tools) if tools else base
def rounded(x,y,z,w,h,t,r):
    return union(slab(x,y,z,w-2*r,h,t),slab(x,y,z,w,h-2*r,t),
        *(cyl(r,z,z+t,x+i*(w/2-r),y+j*(h/2-r)) for i in (-1,1) for j in (-1,1)))
def annulus(ro,ri,z0,z1,x=0,y=0):
    return cut(cyl(ro,z0,z1,x,y),cyl(ri,z0-1,z1+1,x,y))
def strand(points,r):
    return union(*(cylinder(a,b,r) for a,b in zip(points,points[1:])),*(ball(p,r) for p in points[1:-1]))
def csk(x,y,ztop,zbot,bore=1.7,outer=3.25):
    return union(cyl(bore,zbot-0.2,ztop+0.1,x,y),cone(bore,outer+0.1,ztop-(outer-bore),ztop+0.1,x,y))
def blank(r,z0,z1):
    return ('N',r,z0,z1)
def native_block(x,y,z):
    return ('NB',x,y,z)
def prism(points,lo,hi):
    return ('P',points,lo,hi)
def arc_profile(start,segments,lo,hi):
    """Closed wire of (end,) lines and (mid, end) three-point arcs."""
    assert hi>lo and all(len(s) in (1,2) for s in segments)
    assert start==segments[-1][-1]
    return ('A',start,segments,lo,hi)
def hexagon(across,lo,hi):
    return prism(ring(6,across/sqrt(3)),lo,hi)
def cycle(pt,k):
    a,b,c=pt
    return [pt,(c,a,b),(b,c,a)][k%3]

# Nominal bulk densities in g/cm³. Composite envelopes can carry a separate mass.
MATERIALS={
 'PLA':('PLA | bulk reference',1.24),
 'AL':('Aluminium 6061-T6 | candidate',2.70),
 'AL7':('Aluminium 7075-T651 | candidate',2.80),
 'ST':('Steel | nominal',7.85),
 'PC':('Polycarbonate | guard candidate',1.20),
 'FR':('FR-4 | board reference',1.85),
 'ABS':('ABS | housing proxy',1.05),
 'TPV':('TPV | holder proxy',1.00),
 'PA':('Polyamide | insulation proxy',1.14),
 'CU':('Copper | conductor',8.96),
 'PVC':('Insulated harness | effective estimate',2.35),
 'NY':('Woven strap | effective estimate',0.80),
 'BR':('Brass | nominal',8.50),
 'RUB':('Elastomer pad | nominal',1.15)
}

@dataclass
class Part:
    key:str
    studio:int
    name:str
    mat:str
    color:str
    note:str
    mass:float=None
    solid:tuple=None
    inputs:dict=field(default_factory=dict)
    connectors:list=field(default_factory=list)
    def __post_init__(self):
        assert self.key not in PARTS
        PARTS[self.key]=self
    initial:dict=field(default_factory=dict)
    bounds:dict=field(default_factory=dict)
    def dim(self,key,name,value,*,installed=None,bounds=None):
        if bounds:
            lo,hi=bounds
            assert lo <= value <= hi
            self.bounds[key]=bounds
        self.initial[key]=value
        if installed is not None:value=installed
        self.inputs[key]=(name,value)
        return Length(value,'('+key+')')
    def mc(self,pos=O,axis=Z,ref=X):
        self.connectors.append((pos,axis,ref))
        return self
    @property
    def feature(self):return 'cube'+self.key
    def body(self,eid,mid):
        return dict(feature=dict(btType='BTMFeature-134',featureType=self.feature,name=self.name,
          namespace=f'e{eid}::m{mid}',parameters=[
           dict(btType='BTMParameterQuantity-147',parameterId=k,expression=f'{val} mm',isInteger=False)
           for k,(label,val) in self.inputs.items()]))
    def rgb(self):
        return tuple(int(self.color[i:i+2],16)/255 for i in range(0,len(self.color),2))
    def fs(self,test=False):
        lines=[]
        seq=0
        def emit(s):lines.append('        '+s)
        def node(g):
            nonlocal seq
            k,*a=g
            seq+=1
            idv=f'id + "s{seq}"'
            q='qCreatedBy('+idv+', EntityType.BODY)'
            if k in ('U','D'):
                nodes=[node(x) for x in a]
                if k=='U':
                    emit('opBoolean(context, '+idv+', { "tools" : qUnion(['+', '.join(nodes)+']), "operationType" : BooleanOperationType.UNION });')
                else:
                    emit('opBoolean(context, '+idv+', { "targets" : '+nodes[0]+', "tools" : qUnion(['+', '.join(nodes[1:])+']), "operationType" : BooleanOperationType.SUBTRACTION });')
                return nodes[0]
            if k=='NB':
                x,y,z=a
                if not test:
                    emit('const stock = qNthElement(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), 0);')
                    emit('opTransform(context, '+idv+', { "bodies" : stock, "transform" : transform(vector(0, 0, '+n(-z/2)+') * millimeter) });')
                    return 'stock'
                k='B'
                a=[(-x/2,-y/2,-z/2),(x/2,y/2,z/2)]
            if k in ('A','P'):
                lo,hi=a[-2:]
                sk=f'id + "p{seq}"'
                emit(f'var profile{seq} = newSketchOnPlane(context, {sk}, {{ "sketchPlane" : plane(vector(0, 0, {n(lo)}) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) }});')
                if k=='P':
                    points=a[0]
                    args=', '.join(v(pt)+' * millimeter' for pt in points+[points[0]])
                    emit(f'skPolyline(profile{seq}, "boundary", {{ "points" : [{args}] }});')
                else:
                    cur,segments=a[:2]
                    for j,seg in enumerate(segments):
                        op='skArc' if len(seg)==2 else 'skLineSegment'
                        fields=['start','mid','end'] if len(seg)==2 else ['start','end']
                        args=', '.join('"'+key+'" : '+v(pt)+' * millimeter' for key,pt in zip(fields,(cur,*seg)))
                        emit(f'{op}(profile{seq}, "e{j}", {{ {args} }});')
                        cur=seg[-1]
                emit(f'skSolve(profile{seq});')
                emit(f'opExtrude(context, {idv}, {{ "entities" : qSketchRegion({sk}), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : {n(hi-lo)} * millimeter }});')
                emit(f'opDeleteBodies(context, id + "clean{seq}", {{ "entities" : qCreatedBy({sk}, EntityType.BODY) }});')
                return q
            if k=='N':
                if not test:
                    emit('const stock = qNthElement(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), 0);')
                    emit('opTransform(context, '+idv+', { "bodies" : stock, "transform" : transform(vector(0, 0, '+n(a[1])+') * millimeter) });')
                    return 'stock'
                a=[(0,0,a[1]),(0,0,a[2]),a[0]]
                k='C'
            if k=='B':op='fCuboid'; args={'corner1':v(a[0]),'corner2':v(a[1])}
            if k in ('C','K'):
                op='fCylinder' if k=='C' else 'fCone'
                args={'bottomCenter':v(a[0]),'topCenter':v(a[1])}
                if k=='C':args['radius']=n(a[2])
                else:args.update(bottomRadius=n(a[2]),topRadius=n(a[3]))
            if k=='S':op='fEllipsoid';args={'center':v(a[0]),'radius':v([a[1]]*3)}
            emit(op+'(context, '+idv+', { '+', '.join('"'+p+'" : '+s+' * millimeter' for p,s in args.items())+' });')
            return q
        pre=[]; defaults=[]
        for key,(label,val) in self.inputs.items():
            pre.append('        annotation { "Name" : '+json.dumps(label,ensure_ascii=False)+' }')
            spec='NONNEGATIVE_LENGTH_BOUNDS'
            if key in self.bounds:
                lo,hi=self.bounds[key]
                spec='{ (millimeter) : ['+', '.join(n(x) for x in (lo,self.initial[key],hi))+'] } as LengthBoundSpec'
            pre.append('        isLength(definition.'+key+', '+spec+');')
            defaults.append('"'+key+'" : '+n(self.initial[key])+' * millimeter')
            emit(f'const {key} = definition.{key} / millimeter;')
        target=node(self.solid)
        emit('const finished = '+target+';')
        emit('if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");')
        mat,dens=MATERIALS[self.mat]
        props={'NAME':json.dumps(self.name,ensure_ascii=False),'PART_NUMBER':json.dumps('BC-'+self.key),
               'DESCRIPTION':json.dumps(self.note,ensure_ascii=False),
               'MATERIAL':'material("'+mat+'", '+n(dens)+' * gram / centimeter ^ 3)',
               'APPEARANCE':'color('+', '.join(n(t) for t in self.rgb())+')'}
        if self.mass is not None:props['MASS_OVERRIDE']=n(self.mass)+' * gram'
        for k,s in props.items():
            emit('setProperty(context, { "entities" : finished, "propertyType" : PropertyType.'+k+', "value" : '+s+' });')
        for i,(org,z,x) in enumerate(self.connectors):
            emit(f'opMateConnector(context, id + "mc{i}", {{ "owner" : finished, "coordSystem" : coordSystem({v(org)} * millimeter, {v(x)}, {v(z)}) }});')
        if test:emit('println(evVolume(context, { "entities" : finished }) / millimeter ^ 3);')
        label_ascii=self.name.replace('·','/').replace('×','x').replace('Ø','D').encode('ascii','replace').decode()
        return '\n'.join(['// '+self.note,
          'annotation { "Feature Type Name" : '+json.dumps(label_ascii)+' }',
          'export const '+self.feature+' = defineFeature(function(context is Context, id is Id, definition is map)',
          '    precondition','    {',*pre,'    }','    {',*lines,'    }, { '+', '.join(defaults)+' });',''])

HEADER='FeatureScript 3149;\nimport(path : "onshape/std/common.fs", version : "3149.0");\n\n'
def fs_file(parts,test=False):
    return HEADER+'\n'.join(p.fs(test) for p in parts)

def brep(g):
    """Independently evaluate the feature primitives with OpenCascade."""
    import cadquery as cq
    k,*a=g
    if k in ('U','D'):
        shapes=[brep(t) for t in a]
        b=shapes[0]
        if k=='D':b=b.cut(*shapes[1:])
        else:b=b.fuse(*shapes[1:])
        # Keep tangent window and pocket faces separate. Unification can create invalid edges.
        return b if any(t[0]=='A' for t in a) else b.clean()
    if k=='NB':
        x,y,z=a
        return brep(slab(0,0,-z/2,x,y,z))
    if k=='A':
        start,segments,lo,hi=a
        wire=cq.Workplane('XY').workplane(offset=float(lo)).moveTo(*xyz(start))
        for seg in segments:
            wire=wire.lineTo(*xyz(seg[0])) if len(seg)==1 else wire.threePointArc(*map(xyz,seg))
        return wire.close().extrude(float(hi-lo)).val()
    if k=='P':
        pts,lo,hi=a
        return cq.Workplane('XY').workplane(offset=float(lo)).polyline([xyz(pt) for pt in pts]).close().extrude(float(hi-lo)).val()
    if k=='N':return brep(cyl(*a))
    if k=='B':
        lo,hi=map(xyz,a)
        return cq.Solid.makeBox(*(b-a for a,b in zip(lo,hi)),pnt=lo)
    if k=='S':return cq.Solid.makeSphere(float(a[1]),xyz(a[0]),angleDegrees1=-90,angleDegrees2=90)
    if k in ('C','K'):
        p,q=map(xyz,a[:2])
        delta=cq.Vector(*q).sub(cq.Vector(*p))
        if k=='K':return cq.Solid.makeCone(float(a[2]),float(a[3]),delta.Length,p,delta.normalized())
        return cq.Solid.makeCylinder(float(a[2]),delta.Length,p,delta.normalized())
    raise ValueError(k)

def check(key):
    part=PARTS[key]
    obj=brep(part.solid)
    box=obj.BoundingBox()
    print('%s | %.3f mm3 | %.3f x %.3f x %.3f | %d solid(s) | valid %s'%(key,obj.Volume(),
        box.xlen,box.ylen,box.zlen,len(obj.Solids()),obj.isValid()),flush=True)
    assert obj.isValid() and len(obj.Solids())==1
    return obj

def output(key):
    part=PARTS[key]
    (INPUT/(key+'-test.fs')).write_text(fs_file([part],True),encoding='utf8')
    (INPUT/(key+'.fs')).write_text(fs_file([part]),encoding='utf8')
    (INPUT/(key+'.json')).write_text(json.dumps(part.body('EID','MID'),ensure_ascii=False),encoding='utf8')
    return check(key)
