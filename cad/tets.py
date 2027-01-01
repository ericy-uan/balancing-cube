"""Mesh one local STEP solid in mm. Runs separately from the CAD kernel."""
from pathlib import Path
import gmsh
import numpy as np

def tetrahedra(step, h, *, web=None, stitch_mm=None):
    gmsh.initialize()
    try:
        gmsh.option.setNumber('General.Terminal',0)
        gmsh.option.setNumber('General.NumThreads',1)
        gmsh.model.add(Path(step).stem)
        gmsh.model.occ.importShapes(str(step))
        if stitch_mm is not None:
            # Analysis copy only. Collapse sub-mesh seam fragments on the imported loft fillets.
            assert 0<stitch_mm<=.003
            gmsh.model.occ.healShapes(tolerance=stitch_mm,fixDegenerated=True,fixSmallEdges=True,
                                      fixSmallFaces=True,sewFaces=True,makeSolids=True)
        gmsh.model.occ.synchronize()
        entities=gmsh.model.getEntities(3)
        assert len(entities)==1,entities
        expected=gmsh.model.occ.getMass(*entities[0])
        gmsh.option.setNumber('Mesh.MeshSizeMin', .5*h if web is None else web[0])
        if web is not None:
            fine,ri=web
            assert 0<fine<h and 39<=ri<=43
            field=gmsh.model.mesh.field
            size=field.add('MathEval')
            field.setString(size,'F',f'{fine}+0.40*Max(0,Max(18.5-Sqrt(x*x+y*y),Sqrt(x*x+y*y)-{ri}))')
            field.setAsBackgroundMesh(size)
            gmsh.option.setNumber('Mesh.MeshSizeExtendFromBoundary',0)
        gmsh.option.setNumber('Mesh.MeshSizeMax', h)
        gmsh.option.setNumber('Mesh.ElementOrder', 1)
        gmsh.option.setNumber('Mesh.MinimumCirclePoints', 16)
        gmsh.model.mesh.generate(3)
        tags,xyz,_=gmsh.model.mesh.getNodes()
        kinds,element_tags,connectivity=gmsh.model.mesh.getElements(3)
        if stitch_mm:
            quality=gmsh.model.mesh.getElementQualities(element_tags[0],'minSICN')
            print('Tetra quality min, p1 and median',np.percentile(quality,[0,1,50]),flush=True)
            assert min(quality)>0
        assert list(kinds)==[4],kinds
        used,idx=np.unique(connectivity[0],return_inverse=True)
        order=np.argsort(tags)
        take=order[np.searchsorted(tags[order],used)]
        assert np.array_equal(tags[take],used)
        points=xyz.reshape(-1,3)[take]
        cells=idx.reshape(-1,4)
        volumes=volumes_mm3(points,cells)
        assert len(cells) and np.all(volumes>1.e-10)
        error=volumes.sum()/expected-1
        assert abs(error)<.025,('mesh volume deviation',error)
        return points,cells,float(error)
    finally:
        gmsh.finalize()

def volumes_mm3(x,t):
    return np.abs(np.linalg.det(x[t[:,1:]]-x[t[:,0,None]]))/6.

if __name__=='__main__':
    import sys
    p,c,e=tetrahedra(sys.argv[1],float(sys.argv[2]))
    print(len(p),'nodes',len(c),'cells',round(e*100,4),'% deviation',p.min(0),p.max(0))
