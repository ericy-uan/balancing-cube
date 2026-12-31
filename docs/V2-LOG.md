# V2 · brake-free transition study

The [V1 design](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/c052fb369c80a7398e9f57dc/e/a2084b790cf7301ee7638760) and [Git baseline](https://github.com/ericy-uan/balancing-cube/tree/c23a90e2726b9d00383362818f6ff949a3f72649) are frozen inputs. This branch keeps the full V1 inertia record in [variants/v1.json](../cad/variants/v1.json). The CAD baseline has 138 occurrences. Existing hardware, materials and wiring include the allowances in [SOURCES.md](SOURCES.md).

1. Compare rim distribution, specific axial inertia, total angular momentum, rotating loads, operating envelope and manufacturing risks. Keep the shaft, flange, countersunk bolt pattern and guard fixed for the isolated wheel study.
2. Reduce fixed mass and COM offset. Retest the same V1 and new wheels against a common assembly. Preserve fastener seats, shielding and contact geometry. Obtain new rigid-body tensors from CAD.
3. Test flat starts from rest using all three BM50 drives and real contact dynamics. Require a sustained edge, then sustained vertex in the same run. Track stops, currents, wheel limits, recovery, wall-clock independent integration and rejected attempts. Never substitute a state reset, hand torque, pivot constraint or artificial kick for a transition.
4. Investigate a hardware change only after the preceding test results. Model any conditional hardware separately from the installed kit. Require drive, energy absorption, current, voltage, mass and packaging evidence.

All results are computational screening. No powered hardware testing, purchase, production release or change to V1. The order below follows the Git history. Workspace links record where each change is based. Local analyses do not change Onshape.

## Checkpoints
- [docs: freeze V1 mass properties and define brake-free validation order](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/c052fb369c80a7398e9f57dc/e/a2084b790cf7301ee7638760) — No change to Main. Candidate data must stay separate from the baseline.
- [research: separate BM50 speed assumptions from shaft and guard requirements](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/c052fb369c80a7398e9f57dc/e/a2084b790cf7301ee7638760) — Pinned the input data, fixed shaft and guard envelope, speed sensitivity case and missing mechanical limits.
- [research: bound wheel material and containment comparisons](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/c052fb369c80a7398e9f57dc/e/a2084b790cf7301ee7638760) — 6061, 7075, Ti-6Al-4V and nominal steel density cases. No strength credit from density or a nominal shell.
- [verify: recover V1 flywheel mass and inertia independently from its section](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/c052fb369c80a7398e9f57dc/e/18bad0e519749e0b5fe12325) — Integrated the pad, countersinks, radial web, six circular openings and chamfered rim. The OpenCascade wheel agrees within 1e-7 relative. The reference stack has J = 0.00014991507 kg m².
