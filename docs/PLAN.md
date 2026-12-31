# Execution and acceptance

Keep every installed item, including guards, screw heads and contacts, inside the closed 150 mm cube. Use the centre as the assembly origin. Each face is 75 mm from it. Use millimetres, grams and degrees unless marked otherwise.

1. Identify each purchased variant and record drawings, revision, dimensions, mounting points, travel, terminals and mass. Tag unconfirmed features. Use adjustable design spaces and preserve the measurement list.
2. Lay out three wheel planes normal to X, Y and Z. Verify the full swept volumes against each other, static structure, wiring and installed hardware. Reserve tool access and extraction paths.
3. Maintain separate Onshape Part Studios for motor, flywheel, hub, mount, frame, guard, panel, controller, battery, power components, wiring, fasteners and equipment supports. Reuse definitions by instance. Keep native features editable. Use FeatureScript for repeatable operations.
4. Assemble a fixed frame, three drive groups and the power and instrumentation bay. Fasten static members, connect each rotor stack rigidly to its shaft and allow only one rotation per drive. Name the three axes, define the IMU datum, make an exploded view.
5. Set physical materials in source parts. Use PLA for ordinary printed supports, candidate 6061-T6 for wheels, steel for applicable hardware and FR-4 for board substrate. Use measured or documented masses for composites where available. Audit instance quantities, mass, centre of mass and inertia separately from colours.
6. Check solid validity, interference, swept clearance, contacts, removability, harness paths and installed dimensions. Export and re-open STEP at useful milestones. Separate computed results from assumptions and unresolved hardware checks.
7. Record the source or Onshape element link, description, verification and limitations with each change. Commit and push each meaningful milestone separately. Release a reproducible CAD snapshot with its open issues.

## Scope limits

Stage 1 starts with manual placement. All structural PLA is provisional for load and temperature. No physical part is qualified here. Establish actual speed, loads, hub and bearing capacity, balance tolerance, fatigue margins, impact behaviour and containment by independent review before manufacture or operation. Do not infer a safe speed or a fuse rating from a model.

Use the supplied kit battery and harness, with the charger external. The C58A provides attitude sensing. Wireless and auxiliary 5 V equipment require a demonstrated need. Keep brakes, servos, automatic jump-up, firmware and custom boards out of the design.

## Simulation extension

Generate motion geometry and mass properties from the same part definitions used for CAD. Simulate manual placement on a corner or edge with three independently driven rotors. Expose the controller gains, sensor timing, torque and speed limits. Compare passive motion, angular momentum exchange, closed-loop disturbance recovery and simulation step convergence. Identify every unmeasured parameter and make calibration possible. Simulation is offboard only. Do not treat simulated set points or speeds as hardware ratings.
