# Rotor study · boundary conditions

## Configuration evidence, 31 December 2026

The [installed CAD record](../cad/variants/v1.json) covers 138 occurrences. Each 87.85424 g wheel is part of a 113.88045 g rotating stack with axial inertia 0.00014991507 kg m². A wheel comparison keeps the six M3 seats on a 31 mm pitch circle, the 24.2 mm opening, the 41 mm diameter central pad, its Z = 60.5 to 65.5 mm clamp faces, the ±50 mm maximum radius, 9 mm blank and existing guard. These are design choices. The 6 mm motor shaft, tapped holes and power limits are provisional.

The [frozen simulator inputs](https://github.com/ericy-uan/balancing-cube/blob/c23a90e2726b9d00383362818f6ff949a3f72649/sim/plant.py) give a 24 V working hypothesis of 5,250 rpm unloaded, 0.094 N·m at 2,983 rpm continuous, 0.085 N·m at 4,550 rpm rated, and a separate peak torque of 0.630 N·m. The earlier [manufacturer image](https://www.wheeltec.net/kindeditor/attached/image/20251121/20251121171027_25351.jpg) is for 12 V. The [catalogue](https://www.jd.com/chanpin/132450.html) distinguishes standard 24 V motors from geared variants, but does not supply a complete curve. No revision-matched shaft loads, rotor inertia, bidirectional current limits or burst duration were confirmed. No assumption here qualifies a real speed, torque or brake event.

Use 5,250 rpm for comparison only. For sensitivity use 5,250 × 1.10 × 25.2/24 = 6,063.75 rpm, extrapolating the [prior model's speed tolerance](https://github.com/ericy-uan/balancing-cube/blob/c23a90e2726b9d00383362818f6ff949a3f72649/sim/web/index.html) and [pack voltage](https://www.wheeltec.net/24-DC.pdf#page=12). This is an uncertainty case in software. It is neither a demonstrated speed ceiling nor a test instruction. Peak torque and peak power cannot be combined at will. No peak duration or regeneration allowance is inferred.

Compare the bearing load due to gravity at the motor face, the residual centrifugal force at the modeled COM offset and the gyroscopic moment per unit transverse frame rate. Bearing spacing, shaft flat, clamp slip, actual imbalance, motor rotor properties, shock, shaft dynamics and duty cycle remain unknown. Preserve the V1 radial clearance of 3.5 mm to the 107 mm shroud and 2 mm to the cover. Keep a separate physical verification gate for runout, bending, bolt engagement, fatigue, containment and loss of retention.

## Materials and safety evidence, 31 December 2026

| Candidate | Nominal density (g/cm³) | Source and use |
| --- | ---: | --- |
| 6061-T6 | 2.70 | [Kaiser 6061 plate](https://online.kaiseraluminum.com/depot/PublicProductInformation/Document/1015/Kaiser_Aluminum_6061_Sheet_Coil_and_Plate.pdf), typical modulus 68.3 GPa. Same mass basis as V1. |
| 7075 | 2.80 | [Kaiser 7075 plate](https://online.kaiseraluminum.com/depot/PublicProductInformation/Document/1017/Kaiser_Aluminum_7075_Sheet_Coil_and_Plate.pdf). Compare at identical shape and at the same mass budget. No strength credit for an unknown temper. |
| Ti-6Al-4V | 4.43 | [Acnis Grade 5 data](https://acnis-titanium.com/wp-content/uploads/2020/06/UK-TA6VGrade5_-FT008.pdf#page=2). Density comparison only. |
| Steel | 7.85 | Existing nominal hardware density from [CAD](../cad/geometry.py). A hypothetical dense rim needs its own validated retention, thermal expansion and fracture analysis. |

For a uniform material, shape fixes J/m. Changing density scales both quantities equally. Include the shaft, hub and fasteners in the second metric, J_stack/m_stack. Use Jω for angular momentum and ½Jω² for stored energy. A thin, free, continuous ring has a hoop stress scale ρ(ωr)². It cannot predict the stress at the holes, reliefs, spoke roots or contact faces. See [Sandia's flywheel chapter](https://www.sandia.gov/ess-ssl/publications/SAND2015-3976.pdf#page=8).

[Sandia's recommended practices](https://www.osti.gov/servlets/purl/1331512#page=10) distinguish losing support of a largely intact wheel from fragmentation. Retaining the present protective geometry does not demonstrate either capability. Before operation, obtain competent engineering review of the complete load path, material traceability, runout and dynamic balance, cyclic loads, vibration modes, speed control faults, and a qualified independent containment and rotor assessment. Do not use the numeric screening cases as operating instructions.
