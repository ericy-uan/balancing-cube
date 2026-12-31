# BC-150 motion lab

Run **Start simulator.cmd** from the project root on Windows with Python 3.12 available. The first run may install MuJoCo and NumPy into the local Cube150 virtual environment. The lab opens at a loopback address and stops when the console closes. No CAD software, cloud account or Node installation is needed to run the saved viewer.

On other systems use Python 3.11 or newer in a virtual environment. Run these commands from the repository root with that environment active.

    python -m pip install -r sim/requirements.txt
    python sim/serve.py

One local lab serves one experiment. Keep one controller tab open. A refresh starts a new experiment. The clock stops when the tab is hidden. For a fixed address use the optional arguments `--port 52741 --no-browser`. Playback speed sets the target pacing. Slow rendering or suspended tabs can reduce elapsed simulation time per second of wall time. Trust the displayed simulation time and CSV timestamps.

## First experiment

- **Assist demo** starts flat. A finite, explicitly reported external hand-model torque tips the cube to within one degree of each target; the X wheel catches the edge and all three wheels catch the vertex. No pose or wheel speed is teleported. The highlighted portions of the trace show external assistance. This is not autonomous swing-up.
- **Motor only** is an unassisted flat-start X-wheel experiment: accelerate towards 90% of the selected speed cap, then electrically decelerate within the selected operating point and settle. No external impulses are accepted. It reports peak inclination and contact count; the current CAD and conservative drive limits fail to lift. It is not exhaustive trajectory optimisation. Peak torque bursts are excluded because their allowed duration is unknown.
- **Edge** and **Vertex** start near the balance point. Choose table contact or fixed pivot. Table contact permits slipping, falling and changing support. Fixed pivot ends at another contact. Adjust separate tuned PID gains, sensor timing and hardware constraints, or disable the loop to observe passive motion.
- Press Space to run/pause, R to reset, period for a 10 ms step. Arrow keys apply a configurable angular impulse in manual balance modes; motor-only disables impulses. Drag to orbit, scroll to zoom, H to centre, E to explode, W to isolate the wheels. The view controls do not modify the physics.
- Export CSV and save a JSON preset to reproduce settings. Samples contain phase, external torque, inclination, peak inclination, encoder and true rpm, torque, estimated current, wheel energy, speed and torque limits, in addition to pose and contact information. Presets do not record the history of impulses or live edits.

## Physics

[MuJoCo](https://mujoco.readthedocs.io/en/stable/computation/index.html) integrates one chassis and three spinning bodies using SI units. The [MJCF reference](https://mujoco.readthedocs.io/en/stable/XMLreference.html) describes the joints, full inertia tensors, armature and contact solver. The [ETH Zürich Cubli model](https://ethz.ch/content/dam/ethz/special-interest/mavt/dynamic-systems-n-control/idsc-dam/Research_DAndrea/Cubli/Cubli_ECC2013.pdf) is a reference for coupled reaction-wheel dynamics. All geometry, inertias and controller code here are project-specific.

- `cad/mass.json` separates the chassis from the X, Y and Z stacks. Each stack contains a shaft, split hub, pinch screw, CNC wheel and six flange bolts. The inertial frame uses the CAD centre, including transverse offsets and non-diagonal terms. There is no duplicate wheel mass. A joint motor transfers torque internally between the chassis and its wheel. World +Z points upward.
- The reference corner is the negative X, Y, Z vertex. The reference edge runs parallel to X on the negative Y and Z faces. The nominal local vertical points from the contact towards the estimated mass centre, projected normal to the edge for edge mode. A nonzero azimuth rotates the vertex impulse direction about that vertical.
- The fixed-support model uses a ball or hinge and RK4. Floor mode uses a free body, the 150 mm external box, an elliptic friction cone and implicitfast integration. The collision surface idealises the exterior rails. Solver contact compliance and the plane differ from an actual floor. Both modes use 0.5 ms steps.
- Tilt error is the rotation vector from sensed upward direction to the target. Positive motor torque reacts negatively on the frame. The proportional and integral terms use angular error in radians. Derivative feedback uses body rate. A first-order filter acts on sampled signals. There is a separate yaw rate term. Projected wheel speed feedback allows a small corrective lean to shed stored momentum. Integral action is clamped with conditional anti-windup.
- The model uses the supplied 24 V BM50 rated and continuous operating points, with a provisional torque-speed curve. Motor torque and power are capped per operating point; the E626S current budget is shared between all three axes. The no-load speed scales with pack voltage; at or below 18 V the actuator is disabled. Internal motor response, viscous losses, encoder timing, friction and actual bus behaviour remain assumptions. Braking receives no energy credit. Peak burst duration, voltage transients, temperature and regenerative current are not physically validated.
- The default gains were selected by an offline sweep using the simulated encoder and contact model. Edge Kp/Ki/Kd = 10/0/1.12; vertex = 12/0/1.36. The motor-only phase uses simulated shaft speed for switching; a physical implementation would need verified encoder and driver timing. No simulation value is an approved operating limit.
- Extra reflected inertia uses the solver's joint armature approximation. A COM adjustment moves the fixed centroid while preserving its centroidal tensor.

## Reproduce and calibrate

Run `python sim/test_dynamics.py` for the independent edge acceleration equation, free angular momentum, step convergence, gain response, impulse recovery, saturation, assisted transitions, motor-only spin-up/braking and validation tests. These check the implemented equations. No test correlates this model to a physical wheel.

Resolve component geometry first. Weigh the complete chassis and stacks separately, measure COM and inertias, identify installed IMU orientation and bias, and obtain validated actuator torque versus speed, actual limits, delay and friction. Compare the sensor timestamps, wheel speeds and tilt trace with controlled measurements only after independent mechanical, rotor-containment and electrical approval. Calibrate the frictional contact against the actual surface. The model omits flex, thermal change, power electronics, electrical cross-coupling, the harness motion and driver protection. It cannot certify stability or safe limits.

Regenerate mass and visual data together after changing the source geometry with `python cad/mass.py` and `python cad/scene.py` in the CAD environment. The mesh uses one indexed definition per part and the fitted instance transforms. To change the renderer, run `npm ci` and `npm run build` in `sim/`. The checked-in bundle includes Three.js. See [licenses](licenses) for Three.js and IBM Plex font terms.
