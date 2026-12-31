"""Repeatable offline gain comparison on the contact model. No settings are written."""
from concurrent.futures import ProcessPoolExecutor
from itertools import product
from controller import Run
from plant import GAINS, RPM, np

def score(candidate):
    mode,kp,ki,kd,feedback=candidate
    prefix='edge_' if mode=='edge' else ''
    gains=dict(zip((prefix+k for k in GAINS),(kp,ki,kd,feedback*1e-6)))
    scores=[]
    for case,push in [({},.004), (dict(angle=-1.5,delay=4.,lag=10.,azimuth=45.),-.004),
                      (dict(angle=1.25,duty='rated',noise=.01,azimuth=90.),-.004)]:
        run=Run(dict(mode=mode,**gains,**case))
        cost=settled=0.
        for i in range(125):
            if i==50:run.push(run.axis*push)
            run.step(40)
            error=run.tilt()
            if error>4:return float('inf'),candidate
            rpm=np.linalg.norm(run.d.qvel[-3:])*RPM
            cost+=error+.00015*rpm+.03*np.linalg.norm(run.d.ctrl)/.094
            if i>=105:settled+=2*error+.0002*rpm
        scores.append(cost/125+settled/20)
    return float(sum(scores)/len(scores)),candidate

if __name__=='__main__':
    with ProcessPoolExecutor(max_workers=8) as pool:
        for mode in ('edge','vertex'):
            candidates=product([mode],[7,8,9,10,11,12,14,16],[0,1,2,4],
                               [.76,.88,1.,1.12,1.24,1.36],[400,650,800,1000,1200,1450,1700,2000])
            results=sorted(pool.map(score,candidates))
            print(mode,'best scores (Kp, Ki, Kd, wheel feedback in micro units)',flush=True)
            for row in results[:8]:print(row,flush=True)
            print('Previous gains:',score((mode,8,0,.88,100)),flush=True)
