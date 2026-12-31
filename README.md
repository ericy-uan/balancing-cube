# 150 mm balancing cube

Stage 1 mechanical development for manual edge and vertex balancing. Three standard 24 V WHEELTEC BM50 units drive independent, mutually perpendicular aluminium reaction wheels. The WHEELTEC C58A carries the IMU.

[Onshape working document](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a91594b41908d80c6858b48f) · [Plan](docs/PLAN.md) · [BOM](docs/BOM.csv) · [Sources](docs/SOURCES.md) · [CAD history](docs/PROGRESS.md)

**Development model. Do not manufacture, energise or spin from these files.** Fit, containment, attachment integrity, material properties, balance and electrical compatibility need independent verification. The project contains no firmware, jump mechanism, brake, servo or custom PCB.

## Interactive simulator

Start [the Windows launcher](Start%20simulator.cmd) from a local checkout, or see the [lab guide](sim/README.md). Adjust PID gains, change the contact model, apply an impulse and export the resulting telemetry. The [mass and inertia file](cad/mass.json) comes from 138 CAD occurrences. Motor and sensor settings still need measurement.

[Assembled STEP](exports/03-cube-stage-1.step) · [Exploded STEP](exports/04-cube-exploded.step) · [Drive module](exports/02-drive-module.step) · [Computed clearances](cad/verification.json) · [Live assembly](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a2084b790cf7301ee7638760)
