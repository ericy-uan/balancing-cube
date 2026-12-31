# BC-150 motion lab

Run **Start simulator.cmd** from the project root on Windows with Python 3.12 available. The first run may install MuJoCo and NumPy into the local Cube150 virtual environment. The lab opens at a loopback address and stops when the console closes. No CAD software, cloud account or Node installation is needed to run the saved viewer.

On other systems use Python 3.11 or newer in a virtual environment. Run these commands from the repository root with that environment active.

    python -m pip install -r sim/requirements.txt
    python sim/serve.py

One local lab serves one experiment. Keep one controller tab open. A refresh starts a new experiment. The clock stops when the tab is hidden. For a fixed address use the optional arguments `--port 52741 --no-browser`. Playback speed sets the target pacing. Slow rendering or suspended tabs can reduce elapsed simulation time per second of wall time. Trust the displayed simulation time and CSV timestamps.

## First experiment

1. With **Vertex** and **Floor contact** selected, press **Space** to release the hand-positioned model at 1.5°. Watch tilt and select **Speed**. X, Y and Z are orange, green and blue. The coloured segments rotate with the corresponding wheel. At high rates use signed telemetry because frame sampling aliases the visible rotation.
2. Press **→** to apply a positive angular impulse. The default is 4 mN·m·s. Press **Space** to pause, **.** for a 10 ms step and **R** to restart with the same parameters. Arrow keys apply an impulse and resume if paused.
3. Adjust Kp, Ki and Kd live. To isolate the proportional and derivative response, set Ki and wheel-speed feedback to zero. Start with a small lean, compare settling and speed buildup, then test the torque and speed ceilings. No test value is a command for a physical motor.
4. Compare **Edge**, which drives X only, with **Vertex**, which uses three torques. Switch off the controller to see a passive fall. In **Fixed pivot** the run stops at a second ground contact. In **Floor contact** the cube can slip, lose contact and fall onto another face.
5. Drag to orbit, scroll to zoom, use **H** to centre and **E** to explode. **Covers** hides the panels, shrouds and carrier plates. **COM** marks the current mass centre. Exploded offsets and axis graphics only change the display.
6. Save the JSON preset and export CSV before restarting. Telemetry samples every 10 ms from reset. CSV includes time, absolute tilt, signed lean along the impulse axis, body rates, signed wheel speeds, applied torque, relative wheel angles, position, scalar-first quaternion, sampled saturation flag and contact count. Save separate presets for every change you want to reproduce. The preset does not contain a history of manual impulses or live edits.

## Physics

[MuJoCo](https://mujoco.readthedocs.io/en/stable/computation/index.html) integrates one chassis and three spinning bodies using SI units. The [MJCF reference](https://mujoco.readthedocs.io/en/stable/XMLreference.html) describes the joints, full inertia tensors, armature and contact solver. The [ETH Zürich Cubli model](https://ethz.ch/content/dam/ethz/special-interest/mavt/dynamic-systems-n-control/idsc-dam/Research_DAndrea/Cubli/Cubli_ECC2013.pdf) is a reference for coupled reaction-wheel dynamics. All geometry, inertias and controller code here are project-specific.

- `cad/mass.json` separates the chassis from the X, Y and Z stacks. Each stack contains a shaft, split hub, pinch screw, CNC wheel and six flange bolts. The inertial frame uses the CAD centre, including transverse offsets and non-diagonal terms. There is no duplicate wheel mass. A joint motor transfers torque internally between the chassis and its wheel. World +Z points upward.
- The reference corner is the negative X, Y, Z vertex. The reference edge runs parallel to X on the negative Y and Z faces. The nominal local vertical points from the contact towards the estimated mass centre, projected normal to the edge for edge mode. A nonzero azimuth rotates the vertex impulse direction about that vertical.
- The fixed-support model uses a ball or hinge and RK4. Floor mode uses a free body, the 150 mm external box, an elliptic friction cone and implicitfast integration. The collision surface idealises the exterior rails. Solver contact compliance and the plane differ from an actual floor. Both modes use 0.5 ms steps.
- Tilt error is the rotation vector from sensed upward direction to the target. Positive motor torque reacts negatively on the frame. The proportional and integral terms use angular error in radians. Derivative feedback uses body rate. A first-order filter acts on sampled signals. There is a separate yaw rate term. Projected wheel speed feedback allows a small corrective lean to shed stored momentum. Integral action is clamped with conditional anti-windup.
- Torque follows a first-order response with its interval mean applied to dynamics. The torque limit decreases towards zero at the configured no-load speed in the driving direction. Opposing torque remains bounded. Overspeed from external motion is possible. No battery current, regeneration or voltage protection is simulated. Nominal controller timing is 4 ms. Delay rounds to whole samples, using the first measurement during initial fill.
- The initial gains, 0.25 N·m limit, 3200 rpm no-load speed, 8 ms response, joint losses and sensor parameters are **experimental assumptions**. The BM50 internal rotor is absent from measured data. Extra reflected inertia uses the solver's joint armature approximation. A COM adjustment shifts the fixed centroid to move the whole assembly by the entered displacement while keeping its centroidal tensor unchanged.

## Reproduce and calibrate

Run `python sim/test_dynamics.py` for the independent edge acceleration equation, free angular momentum, step convergence, gain response, impulse recovery, saturation and validation tests. These check the implemented equations. No test correlates this model to a physical wheel.

Resolve component geometry first. Weigh the complete chassis and stacks separately, measure COM and inertias, identify installed IMU orientation and bias, and obtain validated actuator torque versus speed, actual limits, delay and friction. Compare the sensor timestamps, wheel speeds and tilt trace with controlled measurements only after independent mechanical, rotor-containment and electrical approval. Calibrate the frictional contact against the actual surface. The model omits flex, thermal change, power electronics, electrical cross-coupling, the harness motion and driver protection. It cannot certify stability or safe limits.

Regenerate mass and visual data together after changing the source geometry with `python cad/mass.py` and `python cad/scene.py` in the CAD environment. The mesh uses one indexed definition per part and the fitted instance transforms. To change the renderer, run `npm ci` and `npm run build` in `sim/`. The checked-in bundle includes Three.js. See [licenses](licenses) for Three.js and IBM Plex font terms.
