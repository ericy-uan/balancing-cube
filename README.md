# 150 mm balancing cube

Stage 1 mechanical development for manual edge and vertex balancing. Three standard 24 V WHEELTEC BM50 units drive independent, mutually perpendicular aluminium reaction wheels. The WHEELTEC C58A carries the IMU.

[Onshape working document](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a91594b41908d80c6858b48f) · [Plan](docs/PLAN.md) · [BOM](docs/BOM.csv) · [Sources](docs/SOURCES.md) · [CAD history](docs/PROGRESS.md)

**Development model. Do not manufacture, energise or spin from these files.** Fit, containment, attachment integrity, material properties, balance and electrical compatibility need independent verification. The project contains no firmware, jump mechanism, brake, servo or custom PCB.

## Assembled checkpoint

[Open Onshape V1 · Stage 1 assembled · 138 parts](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/c052fb369c80a7398e9f57dc/e/a2084b790cf7301ee7638760) or [edit the current workspace](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a2084b790cf7301ee7638760). Main has 51 direct parts and three instances of a shared 29-part drive. The frame is grounded. Each drive includes a revolute shaft and 27 fastened mates. The top assembly has 53 fastened mates.

Onshape detected no interferences at the installed wheel angles with standard content included and nested instances checked. The [Onshape mass and inertia record](cad/native-mass.json) gives 2,208.507 g, 0.002 g above the independent solid calculation. Both give the same centre to three decimal places in millimetres. This agreement checks the digital model. Measure actual components and validate materials before hardware decisions.

## Interactive simulator

Start [the Windows launcher](Start%20simulator.cmd) from a local checkout, or see the [lab guide](sim/README.md). Adjust PID gains, change the contact model, apply an impulse and export the resulting telemetry. The [mass and inertia file](cad/mass.json) comes from 138 CAD occurrences. Motor and sensor settings still need measurement.

[Onshape V1 STEP](exports/05-onshape-v1-assembled.step) · [Independent assembled STEP](exports/03-cube-stage-1.step) · [Exploded STEP](exports/04-cube-exploded.step) · [Drive module](exports/02-drive-module.step) · [Computed clearances](cad/verification.json) · [Live assembly](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a2084b790cf7301ee7638760)

## Geometry and service checks

The local model and its STEP exports use 37 shared definitions. The [BOM](docs/BOM.csv) counts installed occurrences. A shaft belongs to its motor and the holder leads belong to their holder. The cable lengths follow the nominal routes and exclude spare slack. The [Onshape history](docs/PROGRESS.md) tracks live installation separately.

The frame spans −75 to +75 mm about the origin. The nominal model weighs 2.209 kg with its centre of mass at (+1.316, +3.884, −0.952) mm. Solid PLA, advertised masses and uniform-density proxies limit accuracy. The moving assembly on each axis has an estimated inertia of 1.49915 × 10⁻⁴ kg m² about its shaft, excluding unknown internal rotor inertia.

The [solid checks](cad/verification.json) found no positive-volume intersections in 473 candidate pairs. Continuous rotation envelopes leave 3.50 mm radial, 2.00 mm to the outer window, 0.50 mm to the carrier and **0.39 mm to the nearest screw head**. Check runout, shaft play, hardware, tolerances and deflection before accepting any of these gaps.

The [service check](cad/service.json) tested 48 external Ø4 × 25 mm driver approaches. With the four corner screws removed from each panel, the following straight pulls clear the model by at least 5 mm beyond the frame plane.

| Order | Panel and attached parts | Direction | Travel |
| --- | --- | --- | ---: |
| 1 | Rear inspection cover | −Y | 8.5 mm |
| 2 | Controller tray and C58A | −X | 40.0 mm |
| 3 | Power tray, pack and distribution | −Z | 74.4 mm |

This sequence assumes the three motor looms and two board leads can be disconnected and stowed after rear access. Confirm reach, connector withdrawal, lever movement and strain relief on a de-energised mock-up. The exploded STEP illustrates component groups independently of this sequence.

Reproduce the checks from the project root with Python 3.12, CadQuery 2.8.0 and NumPy 2.5.5. These scripts regenerate local reports without modifying Onshape.

```sh
python cad/verify.py
python cad/service.py
python cad/mass.py
python cad/bom.py
```
