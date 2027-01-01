# BC-150 · Rotor engineering review R1

This is a comparative CAD and linear-elasticity study. Manufacturing release, operating speed, fatigue life, retention and containment remain open.

## Reference selection

[Main at the design fork](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/5c96bb01815f7e0e6747c628/e/18bad0e519749e0b5fe12325) contains two different solids. The 80 drive subassembly inserts JHD. Its 87.8542 g mass, 146.6901 × 10⁻⁶ kg·m² polar inertia and 1,669.70 mm² specific inertia set the reference. RFCD is a separate native sketch and four extrusions with an outer chamfer. It has six parallel-sided rectangular spokes, Ø99 OD, an 8 mm rim with 0.30 mm outside chamfers and a 6.5 mm pad without countersinks. Its mass of 65.8654 g and inertia of 107.2956 × 10⁻⁶ kg·m² assume 6061-T6 for comparison. Main assigns it no material. [Both reconstructions](../cad/reference/wheel-controls.json) agree with [measured Main volumes](../cad/reference/main-2027-01-01.json) within 0.0001 mm³.

The new feature runs downstream of both originals. It finds JHD by material location and checks the input volume. It fills the old recessed web and cuts an annular tool around a patterned set of lofts. The original mounting annulus, countersinks and outer edges remain. Suppressing the revision restores the installed shape. The native V1 sketch, blank and seven axial/bolt connectors remain upstream. Do not import RFCD as a drop-in wheel.

## Shape and objective

All lengths are in mm. The installed shaft axis is +Z. The seating face at Z60.5 is the axial datum. Ø100 × 9, the Ø41 × 5 pad, Ø24.2 clearance, 6 × Ø3.40 on Ø31 PCD with Ø6.50 × 90° seats and the two external 0.50 × 45° chamfers are invariant. Spoke 1 is clocked 30° from the +X mounting hole. Subsequent spokes are equally spaced by 360°/N. An ellipse sits normal to each radial centreline. Both faces curve and both tangential tips have finite curvature. The two tool planes extend into the material at each end.

For local radial distance x along a spoke, let u = (x − 19)/(Ri − 18). The ellipse centre rises from 2.5 to 4.0 above the seating face. Width w and axial thickness t both vary linearly between the two stations. In the free span the nominal equation is (2y/w)² + (2(z − 2.5 − 1.5u)/t)² = 1. Four matched extrema prevent automatic loft twist. The solid model defines the rolling-ball transitions into the pad and rim. The tip radius t²/(2w) is a curvature radius, independent of the end blends. Both directions present the same section. The geometry is suitable for two-sided evaluation with ball tools. Actual tool reach, scallops, minimum cutter, workholding, datum transfer and deburring require supplier confirmation.

The [255-point grid](../validation/rim/sweep.csv) uses 3, 4, 5, 6 and 8 spokes, Ri 39–43 in 0.25 increments, and three sections. Compute the hub and rim separately. Replicate a three-spoke increment for each nonoverlapping sector. The [15 rebuilt finalists](../validation/rim/shortlist.csv) check the additive model with independent full B-reps. For comparison, retain at least the original inertia at or below the original mass. This analyst-selected objective avoids sacrificing momentum at the same speed. It admits 49 points. The unrestricted maximum, three light spokes at Ri 42.5, reaches 1,807.20 mm² at only 120.002 × 10⁻⁶ kg·m². The reduction in absolute momentum is 18.2%. The [further 15 trials](../validation/rim/refined.csv) target 100.5% of installed J by varying both section axes and correcting Ri in 0.01 increments. This is a design reserve, unrelated to manufacturing tolerances.

| Family | Inner w × t | Outer w × t | Hub R | Rim R |
|---|---:|---:|---:|---:|
| Light | 5.4 × 2.4 | 9 × 3.3 | 1.00 | 1.60 |
| Medium | 6 × 2.5 | 10 × 3.8 | 0.95 | 1.60 |
| Stout | 6.8 × 2.7 | 11.25 × 4.4 | 0.85 | 1.60 |
| Deep | 5.4 × 2.7 | 9 × 4.4 | 0.85 | 1.60 |
| Fair | 5.4 × 2.6 | 9 × 4 | 0.90 | 1.60 |
| Oval | 5.8 × 2.7 | 10 × 4.4 | 0.85 | 1.60 |
| Tall | 6.25 × 2.7 | 10.75 × 4.4 | 0.85 | 1.60 |
| Slim | 5.4 × 2.5 | 9 × 3.75 | 0.95 | 1.60 |

## Material, speeds and transients

The nominal CAD density is 2,700 kg/m³. [Kaiser 6061 sheet and plate](https://online.kaiseraluminum.com/depot/PublicProductInformation/Document/1015/Kaiser_Aluminum_6061_Sheet_Coil_and_Plate.pdf#page=1) lists typical T6/T651 modulus 68.3 GPa, yield 276 MPa, ultimate 310 MPa and reversed coupon fatigue strength 97 MPa at 5 × 10⁸ cycles. The model assumes isotropic elasticity and ν = 0.33. Require 6061-T6 lot certification, grain direction, dimensions after machining, actual allowables for stock thickness and temper, traceable processes and defect inspection. Any substitution, including T651, needs review.

The [existing simulator](https://github.com/ericy-uan/balancing-cube/blob/c23a90e2726b9d00383362818f6ff949a3f72649/sim/plant.py) supplies provisional points. The [linked BM50 image](https://www.wheeltec.net/kindeditor/attached/image/20251121/20251121171027_25351.jpg) is the 12 V sheet. No confirmed 24 V torque-speed duty, rotor inertia, thrust, radial load, bearing spacing, safe overspeed or electrical braking curve is available. The following are software load cases. None is an operating instruction.

| Case | rpm | N·m | Frame rate rad/s | Axial g |
|---|---:|---:|---:|---:|
| Continuous | 2,983 | 0.094 | 1 | 1 |
| Rated | 4,550 | 0.085 | 1 | 1 |
| No load | 5,250 | 0 | 1 | 1 |
| Separate launch or reversal magnitude | 0 | 0.630 | 0 | 1 |
| Speed and attitude-rate sensitivity | 6,063.75 | 0 | 5 | 1 |
| Separate axial shock sensitivity | 0 | 0 | 0 | 10 |

The higher speed uses 5,250 × 1.10 × 25.2/24 from the prior sensitivity study. The 5 rad/s and 10g values are assumed probes. No motor torque at this speed, pulse duration or physical shock spectrum is inferred. Frame-rate and axial cases are quasi-static equivalents. Impact dynamics and contact preload require separate analysis.

## Structural method and limits

Gmsh imports each STEP as a single volume. Linear tetrahedra use consistent nodal body loads in SI. All translations of nodes on the rear seating face from radius 12.1 to 18.5 are constrained. RFCD uses its own rear face, as if coupled to an equivalent support. The ideal clamp can overstate stiffness. Contact opening, six bolt preloads, the hub split, shaft and bearing flexibility, thermal gradients, imbalance motion and machining residual stresses are absent. Do not read stresses at the restraint or sharp ideal corners as converged physical peaks.

The unit fields are centrifugal ω²(x,y,0), angular −α e_z × r with α = 0.630/(J + J_rest), axial gravity and the two axial gyroscopic accelerations −2ωx and −2ωy per rad/s of transverse rate. J_rest is the original shaft, clamp and fasteners. The solver checks the integrated torque, weight, gyroscopic moment, static equilibrium and eigenpair residuals. For superposed cases it adds per-element von Mises norms as a conservative bound within the linear model. The two orthogonal gyroscopic norms combine by root-sum-square for arbitrary in-plane orientation. The peak over the entire part and over r > 20.5 are distinct. The unit-load p99 column is an element percentile sensitive to mesh density.

Apparent torsional stiffness divides the integrated wheel torque by mean angular displacement of nodes at r ≥ 49. This distributed acceleration test differs from a pure end couple. The first four undamped modes solve Kφ = ω²Mφ with consistent mass at zero spin. Separately compare shaft and spoke-passage frequencies. A Campbell diagram, rotor-bearing modes, motor pole and commutation harmonics, gyroscopic splitting, stress stiffening and resonance dwell remain open.

The yield ratio divides typical yield by the largest scenario bound. The comparative coupon index uses (0.5σ_spin + σ_torque + 5σ_gyro + σ_gravity)/97 + 0.5σ_spin/310 with stress in MPa. This combines a 0-to-high spin range and independently reversed loads as an intentionally severe fatigue screen. It is neither a duty cycle nor a life prediction. No endurance limit is assigned. Finish, notch sensitivity, scatter, scratches, corrosion, fretting, proof loads and cumulative damage need measured inputs.

## Balance, loads and air

The symmetric evenly spaced model cancels radial first moments and products of inertia about the spin axis for all studied counts. Adaptive B-rep integration checks the small residual numerical offset. The separately modeled split clamp and screw leave about 0.56 g·mm static residual in the stack. The mass model excludes actual motor internals and runout. A perfect CAD centroid is insufficient for physical dynamic balance.

[Loads and windage](../validation/rim/loads-and-windage.csv) reports wheel and assembly Jω and ½Jω², mass moment at the motor face, residual force Uω² and gyroscopic torque per unit rate. RFCD receives no installed load credit. The air proxy integrates ½ρ C_d N ω³ ∫ t(r)r³ dr over interrupted material using 400 axial intersections through each representative spoke centreline including blends. A second 200-strip integration checks quadrature. V1 uses 21.8–40.2 across the window band. The other designs use 20.5–Ri. Air density 1.2 kg/m³ and initially stationary air are assumptions. The result in watts per unit drag coefficient scales with speed cubed in this model. The break-even coefficient ratio is the V1 value divided by the candidate value. See the [NASA drag equation](https://www1.grc.nasa.gov/beginners-guide-to-aeronautics/drag-equation/) and [enclosed flywheel CFD study](https://uhra.herts.ac.uk/id/eprint/14462/). Wake interaction, entrainment, drag coefficients, disk and rim friction, leakage, housing gap and heat make actual bidirectional windage uncertain. Measure both directions in a qualified enclosure.

## Hold before fabrication or operation

1. Resolve the 0.15 mm nominal bore-to-countersink ligament on the face. The ideal Ø6.72 head projects to within 0.04 mm of the bore and 0.11 above the pad. Confirm seating, tolerances, the 0.30 radial clearance at the nominal sleeve, actual concentric register, torque transfer, fastener engagement and loss of retention. Preserve the installed pattern pending that review.
2. Obtain supplier DFM, documented material, inspection of both faces, CNC surface and blend checks, dimensional metrology, part-specific load/fatigue review and traceable, assembled dynamic balance. A professional must classify rotor behaviour, select permissible residual and planes, and define rejection criteria. [ISO 21940-11](https://www.iso.org/standard/54074.html?browse=tc) addresses rigid behaviour only.
3. Require independent assessment of loose-rotor and fragment cases, guard impact and retention, wiring and mount failures, qualified overspeed protection and a controlled validation facility. [Sandia's recommended practices](https://www.osti.gov/servlets/purl/1331512#page=10) distinguish release of a rotor from burst hazards. The existing polycarbonate faces and shrouds are unchanged and unqualified. No spin tests, supplier approvals or certification are represented here.
