"""Static linear elastic screening of a single STEP solid. SI inside the solver."""
import os
import numpy as np
from skfem import Basis, ElementTetP1, ElementVector, MeshTet
from skfem.models.elasticity import lame_parameters, linear_elasticity
from scipy.sparse.linalg import splu, eigsh, LinearOperator
from skfem import BilinearForm
from skfem.helpers import dot
from tets import volumes_mm3

def consistent(points, cells, force):
    """Nodal force from a linearly varying body load, force density in N/m³."""
    vol=volumes_mm3(points,cells)
    local=force[cells]
    f=np.zeros_like(force)
    nodal=(local+local.sum(axis=1,keepdims=True))*vol[:,None,None]/20
    np.add.at(f,cells.ravel(),nodal.reshape(-1,3))
    return f

@BilinearForm
def vector_mass(u,v,w):
    return dot(u,v)

def solve(x,t,clamp,forces,E,nu=.33,*,modal=None,rho=None):
    assert len(x)==len(clamp) and 3<=np.sum(clamp)<len(x)
    L,M=lame_parameters(E,nu)
    space=Basis(MeshTet(np.ascontiguousarray(x.T),np.ascontiguousarray(t.T)),ElementVector(ElementTetP1()))
    dofs=space.nodal_dofs.T
    K=linear_elasticity(L,M).assemble(space)
    load=np.zeros((K.shape[0],len(forces)))
    for i,f in enumerate(forces):
        load[dofs,i]=f
    free=dofs[~clamp].ravel()
    solution=np.zeros_like(load)
    k=K[free,:][:,free].tocsc()
    fast=os.environ.get('BC_SOLVER')=='pardiso'
    if fast:
        from pypardiso import PyPardisoSolver
        solver=PyPardisoSolver()
        matrix=k.tocsr()
        solver.factorize(matrix)
        def inverse_solve(b):
            return solver.solve(matrix,b)
    else:
        inverse_solve=splu(k,permc_spec='MMD_AT_PLUS_A').solve
    solution[free]=inverse_solve(load[free,:]).reshape(len(free),-1)
    if modal is not None:
        # Undamped, zero-speed modes at the same clamp. Share the static factorisation.
        m=rho*vector_mass.assemble(space)[free,:][:,free].tocsc()
        inverse=LinearOperator(k.shape,matvec=inverse_solve,matmat=inverse_solve,dtype=float)
        val,vec=eigsh(k,k=4,M=m,OPinv=inverse,sigma=0,which='LM',tol=1.e-7,
                      v0=np.random.default_rng(17).standard_normal(k.shape[0]))
        assert min(val)>0
        assert np.all(np.linalg.norm(k@vec-(m@vec)*val,axis=0)<1.e-5*np.linalg.norm(k@vec,axis=0))
        modal.extend(np.sqrt(val)/(2*np.pi))
    if fast:
        solver.free_memory(everything=True)
    residual=K@solution-load
    assert np.isfinite(solution).all()
    assert np.max(np.linalg.norm(residual[free],axis=0)/np.linalg.norm(load,axis=0))<1.e-6
    d=x[t[:,1:]]-x[t[:,0,None]]
    for i,f in enumerate(forces):
        u=solution[dofs,i]
        reaction=residual[dofs,i]*clamp[:,None]
        assert np.linalg.norm((f+reaction).sum(0))<np.linalg.norm(f,axis=1).sum()*1.e-6
        assert np.linalg.norm(np.cross(x,f+reaction).sum(0))<np.linalg.norm(f,axis=1).sum()*1.e-6
        # Constant displacement gradient on each linear tetrahedron.
        grad=np.linalg.solve(d,u[t[:,1:]]-u[t[:,0,None]])
        eps=(grad+grad.transpose(0,2,1))*.5
        dev=eps-np.trace(eps,axis1=1,axis2=2)[:,None,None]/3*np.eye(3)
        vm=2*M*np.sqrt(1.5*np.sum(dev*dev,axis=(1,2)))
        yield u,vm

def check():
    # Unit tetra under uniform rigid translation and a linear field of body forces.
    x=np.vstack([np.zeros(3),np.eye(3)])
    t=np.array([[0,1,2,3]])
    np.testing.assert_allclose(consistent(x,t,np.ones_like(x)),np.ones_like(x)/24)
    np.testing.assert_allclose(consistent(x,t,x).sum(axis=0),np.ones(3)/24)
    # Exact axial solution with zero Poisson ratio and only the z=1 node free.
    f=np.zeros_like(x)
    f[3,2]=1.
    u,vm=next(solve(x,t,np.array([True,True,True,False]),[f],1.e6,0.))
    np.testing.assert_allclose(u[3],[0,0,6.e-6],atol=1e-12)
    np.testing.assert_allclose(vm,[6.])
    print('Body-force and axial patch checks passed.')

if __name__=='__main__':check()
