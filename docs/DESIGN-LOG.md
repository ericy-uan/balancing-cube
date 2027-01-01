# 6061-T6 flywheel and ASA Aero service covers

This design branch is based on [c23a90e](https://github.com/ericy-uan/balancing-cube/tree/c23a90e2726b9d00383362818f6ff949a3f72649). The [V1 assembly](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/c052fb369c80a7398e9f57dc/e/a2084b790cf7301ee7638760) and the [earlier 7075 study](https://github.com/ericy-uan/balancing-cube/tree/5e08d760cf5f7649f02d7796bbe5557924564ce5) remain intact. On 1 January 2027 the live Main sources for Drive, Covers, Chassis and Equipment matched the four Feature Studio files in c23a90e after normalising line endings.

Only the shared flywheel and the three service panels are in scope. In particular the three transparent drive faces and their radial guards, hub, rails, mounting seats, battery representation, electronics and simulator are unchanged. Check actual native instance positions and dimensions before transferring the alternatives. Use the supplied schematic only as design intent.

1. Compare 3, 4, 5, 6 and 8 tapered biconvex spokes at a common 6061-T6 envelope and interface. Evaluate centrifugal, transient, static and modal response, fatigue limitations, windage and machining constraints.
2. Compare ribbed panel designs against like-for-like ASA Aero controls. Retain all interfaces, vents, protection and service travel.
3. Verify the replacement in isolation before updating the assembly in a separate workspace. Record the material, mass, access, tolerance, balance and containment assumptions.
4. Publish review drawings, exchange files and the final checks. No part is cleared for fabrication or high-speed use. External review and tests remain separate gates.

## Chronology
- [docs: freeze the actual 6061-T6 baseline and limit the design scope](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/c052fb369c80a7398e9f57dc/e/a2084b790cf7301ee7638760) — Baseline inputs for identical-interface comparisons. The 145 g sliced print total and 186 g battery quote will be tracked separately from CAD estimates.
- [cad: snapshot Main and identify both live flywheel bodies](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/2d8e513380ed0aa8d62a671a/e/a2084b790cf7301ee7638760) — [Archived Main](https://cad.onshape.com/documents/c01e48482e4472887532f473/v/5c96bb01815f7e0e6747c628/e/18bad0e519749e0b5fe12325) includes a later Ø99 mm untapped, plain-hole study. The assembly still references the Ø100 mm countersunk JHD. Use its interface and sweep. Retain both histories. Latest native mass is 2208.507 g, including the original pack and PLA. The isolated design workspace starts at this version.
