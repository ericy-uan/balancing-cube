# CAD history

[Target workspace](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a91594b41908d80c6858b48f) · [Commit history](https://github.com/ericy-uan/balancing-cube/commits/main/)

## 2026-12-30

- Established the design brief, controlled scope, initial BOM and source policy. The repository had no existing commits. No geometry was changed at this checkpoint.
- distinguish the BM50 standard family drawing from 24 V confirmation. See the source manifest under M.
- record the 200 mm seven-way motor lead and open terminations. See the source manifest under WH.
- match the 2550 mAh kit to the E626S case and limits. See the source manifest under BT.
- record the C58A revision and isolate unknown connector dimensions. See the source manifest under C.
- verify WAGO 221-415 manufacturer dimensions and mass. See the source manifest under J.
- archive the Espressif DXF link and exclude the unneeded radio. See the source manifest under AUX.
- record the optional converter without inventing a footprint. See the source manifest under DC.
- [cad: name the master layout Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a91594b41908d80c6858b48f) — Reused empty Part Studio 1. Confirmed zero user features and no prior assembly instances. Read back the new tab name.

- [assembly: designate the original assembly as the Stage 1 root](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a2084b790cf7301ee7638760) — Confirmed the root was empty and retained its existing element ID. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/c1f26fbe2f77af5cb562f532/e/a2084b790cf7301ee7638760).

- [cad: create BM50 · Motor reference Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/edca9e7fc8a3cd087f59bcbb) — Allocate shared standard motor body and rotating shaft references. Keep the 24 V interface provisional. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/ef3be3cafdb62c80f3a6f1db/e/edca9e7fc8a3cd087f59bcbb).

- [cad: create Flywheel · 6061-T6 Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/18bad0e519749e0b5fe12325) — Reserve one shared CNC rotor definition for the X, Y and Z instances. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/603563e9ca7597e7fd1581a6/e/18bad0e519749e0b5fe12325).

- [cad: create Shaft interface · Clamp hub Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/66f43b852f4d14599391370b) — Isolate hub engagement, bore and retention from the wheel definition for later measurement. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/e2c7c0f8a292d860ace7d4aa/e/66f43b852f4d14599391370b).

- [cad: create Motor mount · Carrier Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/216659202a37ceb94d32c2f3) — Separate the stationary mounting plate and its bolt pattern from the motor. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/6976790ea8dadcc5155b4ae0/e/216659202a37ceb94d32c2f3).

- [cad: create Frame · Contact edges Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/0c3d5ea5eae29eee067fc549) — Use the structural frame to define the envelope and edge and vertex support contacts. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/b6796594fd2ca5985f1b155c/e/0c3d5ea5eae29eee067fc549).

- [cad: create Guards · Rotor perimeter Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/ec41be33a7578d51c1491bc5) — Keep perimeter shields independently editable for a containment review. No impact rating is claimed. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/724acc88fcd4bfca3ee7364c/e/ec41be33a7578d51c1491bc5).

- [cad: create Panels · Drive and service Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/e9940414f36c759a1e11f5d1) — Define removable faces independently of the frame, with access and recessed heads inside the cube. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/2fecd2f456083d126f2ea635/e/e9940414f36c759a1e11f5d1).

- [cad: create C58A · Controller reference Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/dcf38075ff7e2fb8df1f3906) — Carry the controller, onboard IMU and connector spaces without assuming a hole pattern. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/6af05289c1238dec5f164c34/e/dcf38075ff7e2fb8df1f3906).

- [cad: create E626S · Kit battery Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/adc284a1de49b75849f69d18) — Separate the documented 85.6 × 61.6 × 42 mm E626S from its removable supports. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/1f5d7b9a54e02e6ab0070609/e/adc284a1de49b75849f69d18).

- [cad: create Power · Switch, fuse and distribution Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/ee96cb27c3ec67ea12d94771) — Reserve separate purchasable switch, fuse, holder and distribution models. Ratings require system verification. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/fbad0143b29bb60a2c0adbeb/e/ee96cb27c3ec67ea12d94771).

- [cad: create Wiring · Harness routes Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/19023d192c35509be14f3277) — Represent supply and signal paths as physical routing reservations for clearance checks. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/80354219302e61ebc09bd37c/e/19023d192c35509be14f3277).

- [cad: create Hardware · Fasteners Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/87feb530e752a639d6993aba) — Organise standard fasteners by shared definition and reserve installation space. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/a7ea14cd3aa167cf5504778c/e/87feb530e752a639d6993aba).

- [cad: create Battery · Cradle and retention Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/3ae28e434e18419be4f20178) — Separate the battery restraint from the E626S case, including service removal. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/022f3b8c06e4c589ebd59ba8/e/3ae28e434e18419be4f20178).

- [cad: create Electronics · Tray and supports Part Studio](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5917add5532dec0af65f12c5) — Keep the adjustable controller tray and accessory support interfaces separate from bought parts. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/9e7f49a4153c690972855b0e/e/5917add5532dec0af65f12c5).
- screen a recessed NKK S1A against the full pack voltage. See the source manifest under SW.
- bound a MINI blade fuse and leave trip coordination open. See the source manifest under F.
- check the inline MINI holder body, cable exits and DC rating. See the source manifest under FH.
- [cad: define native constrained profile and circular datum inputs](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a91594b41908d80c6858b48f) — Added a square with a driving length, coincident endpoints, perpendicular sides, equal edge lengths and a fixed reference corner. Native feature readback to follow.

- [cad: constrain the native 150 mm contact square](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a91594b41908d80c6858b48f) — Onshape reports OK for four edges and eleven constraints. The edge length reads 150 mm. Feature FqkGYrBokGbsh0m_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/d859a0888d75bf6ceebe3761/e/a91594b41908d80c6858b48f).

- [cad: locate the first 100 mm sweep at the offset axis](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/a91594b41908d80c6858b48f) — The Z wheel centre is 6 mm towards each negative in-plane direction. The dimension controls the nominal rim circle. Feature FQ77Y135uUoIUXx_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/0baea69319c6fed1014aa127/e/a91594b41908d80c6858b48f).

- [cad: add the native diameter-driven BM50 profile](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/edca9e7fc8a3cd087f59bcbb) — Ø48 mm, with a fixed centre and a diameter dimension. Reference applies to the standard family. Feature FjBOww5d3sdDuP6_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/1e659283a3ab3818b82f34f4/e/edca9e7fc8a3cd087f59bcbb).

- [cad: extrude the 48 mm motor casing from its local profile](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/edca9e7fc8a3cd087f59bcbb) — Corrected a cross-studio sketch reference in place. Onshape returned one solid, 48 × 48 × 27.4 mm. Feature F4pc20ZSu9uXQHJ_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/1e659283a3ab3818b82f34f4/e/edca9e7fc8a3cd087f59bcbb).

- [cad: constrain the 100 mm wheel blank](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/18bad0e519749e0b5fe12325) — The CNC blank uses a native centre constraint and diameter. This is a packaging choice, subject to rotor review. Feature FSTyXEbJqsDrq6u_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/0519599bde5544e0aa5fba85/e/18bad0e519749e0b5fe12325).

- [cad: extrude the common flywheel stock](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/18bad0e519749e0b5fe12325) — Native 9 mm solid extrusion. Profiling, six balanced openings and hub details follow. Feature FJHxNiaU2sz3qfP_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/0baea69319c6fed1014aa127/e/18bad0e519749e0b5fe12325).
- [cad: reconstruct the BM50 family housing and independent shaft](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/edca9e7fc8a3cd087f59bcbb) — Local solid checks passed. The annular seams, connector recess, thread depth and boss diameter are provisional. The shaft stays round until its flat is measured. See cad/drive.py.
- [cad: profile the six-window 100 mm aluminium wheel](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/18bad0e519749e0b5fe12325) — Retain a 9 mm rim, 3 mm web, central land and six countersunk positions on a 31 mm pitch circle. Both outside rim edges have a nominal 0.5 mm edge break. Solid validity passed. No rotor rating.
- [cad: add the recessed split clamp and six-hole flange](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/66f43b852f4d14599391370b) — The adjustable shaft seat has a 6.05 mm nominal reservation, radial slit and transverse clamp screw recess. Verify preload, shaft contact, slip, balance and axial retention before manufacture.
- [cad: add the stationary motor carrier with recessed seats](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/216659202a37ceb94d32c2f3) — A 3.5 mm back plate locates the motor at the 53 mm datum. Eight shallow pockets leave a continuous back wall. Four shared lugs connect the guard and cover.
- [cad: close the perimeter around each wheel](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/ec41be33a7578d51c1491bc5) — A continuous 107 mm ID guard gives 3.5 mm nominal radial clearance around the 100 mm rim. The radial barrier is a packaging proposal, with no impact qualification.
- [cad: publish Drive features to Onshape](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/469e9451c900c63cdbf4f7ba) — Read back the published Feature Studio source and compared it with cad/features/Drive.fs. See the linked Part Studios for instances and regeneration checks.
- [fix: use printable ASCII in the drive feature type annotations](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/469e9451c900c63cdbf4f7ba) — Read back the published Feature Studio source and compared it with cad/features/Drive.fs. See the linked Part Studios for instances and regeneration checks.

- [cad: detail the provisional 24 V BM50 body in Onshape](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/edca9e7fc8a3cd087f59bcbb) — Applied the family mounting pattern, rear boss, socket, seams, material and mass allowance to the native stock. Feature FWIqY9Mrr8BewMR_1. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/f63cced14a8b0a1125d4a651/e/edca9e7fc8a3cd087f59bcbb).

- [cad: separate the revolving BM50 output shaft](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/edca9e7fc8a3cd087f59bcbb) — Added a steel shaft with editable diameter and projection and its own axis connector. Flat and end retention remain open. Feature Fx0wZYL32Mn1x34_1. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/5c5565220029b7f1ce656b24/e/edca9e7fc8a3cd087f59bcbb).

- [cad: machine the native wheel stock into the six-window rotor](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/18bad0e519749e0b5fe12325) — Revolved mass distribution approximated by concentric lands and balanced circular cutouts. Added source 6061-T6 and an axis connector. Feature FcqO4xA2ZJwzRlA_1. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/18f05eb84b4c1cc2befad395/e/18bad0e519749e0b5fe12325).

- [cad: install the adjustable split hub definition](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/66f43b852f4d14599391370b) — The 31 mm pattern matches the rotor. The bore, split, counterbore and screw access remain adjustable and unqualified. Feature FNUPTD0FUGmwzSG_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/1298dd791f3244eb3aa11159/e/66f43b852f4d14599391370b).

- [cad: add the shared PLA motor carrier to Main](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/216659202a37ceb94d32c2f3) — Three motor seats and four cartridge lugs share the stationary back plate. The PLA material uses nominal bulk density. Feature FkTcoDgjj2jM24h_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/f360aeb19780fef9e8f38680/e/216659202a37ceb94d32c2f3).

- [cad: add the continuous polycarbonate shroud to Main](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/ec41be33a7578d51c1491bc5) — Shared annular guard plus four mounting ears. The selected material is a proposal, without any certified containment performance. Feature FsobypN7pyl0ZW1_0. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/15685d1b302b195608b02925/e/ec41be33a7578d51c1491bc5).

- [assembly: create a reusable single-axis drive cartridge](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5f9228ecb4440063ec6ec4e2) — The three occurrences will share the same drive geometry. Each requires one independent revolute motion. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/395bf24e6da56fca96ab5b4e/e/5f9228ecb4440063ec6ec4e2).

- [assembly: insert six shared drive components](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5f9228ecb4440063ec6ec4e2) — Confirmed six occurrences with individual source mate connectors. The shaft is separate from the housing. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/9529335770c950c294ce73d7/e/5f9228ecb4440063ec6ec4e2).

- [assembly: fasten the BM50 case to the carrier](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5f9228ecb4440063ec6ec4e2) — Fastened mate 01 solved with both part transforms at their design coordinates. Feature MtNFiAZML/gOwtxbE. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/60a4f32e5fc5b6ed63d9d4f5/e/5f9228ecb4440063ec6ec4e2).

- [assembly: allow shaft rotation about the bearing axis](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5f9228ecb4440063ec6ec4e2) — Revolute joint 02 uses the common motor and shaft origins at local Z = 53 mm. Feature MXBv7iT9U9uEALjLr. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/8a8357a235106d3a45dd9873/e/5f9228ecb4440063ec6ec4e2).

- [assembly: fasten the clamp to the output shaft](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5f9228ecb4440063ec6ec4e2) — Joint 03 represents the intended rigid connection. It does not validate a clamp load or torque capacity. Feature MDkXXLEIbVGOvovvz. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/84b7aa25efe10f133418c09e/e/5f9228ecb4440063ec6ec4e2).

- [assembly: fasten the CNC reaction wheel to the hub](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5f9228ecb4440063ec6ec4e2) — Joint 04 transfers the shaft rotation to the wheel. The six bolt positions remain aligned. Feature MIMbGbCubwuPvmrBE. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/b2e8408071b9fbfe69dc7677/e/5f9228ecb4440063ec6ec4e2).

- [assembly: fasten the guard ring to the carrier](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5f9228ecb4440063ec6ec4e2) — Joint 05 locates the shroud independently of shaft rotation. All five drive feature states read OK. Feature MZPNQp4gS6z3jge3j. [Snapshot](https://cad.onshape.com/documents/c01e48482e4472887532f473/m/7e33964b7ff4bf6ad35f8865/e/5f9228ecb4440063ec6ec4e2).
- [export: round-trip the six-body drive core as a STEP milestone](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/5f9228ecb4440063ec6ec4e2) — The independent STEP build uses the same primitive definitions as the six verified Onshape bodies. Re-opened all six solids and checked validity and aggregate volume. Hardware and panels follow.
- [cad: cut six recessed windows into the 150 mm contact frame](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/0c3d5ea5eae29eee067fc549) — Keep the outer edge rails and corner seats integral. The 133 mm pockets, 125.6 mm clear spans, 24 panel screw reservations and six mounting datums are explicit.
- [cad: design the recessed polycarbonate drive window](https://cad.onshape.com/documents/c01e48482e4472887532f473/w/df8f05b147c78bf705bac47f/e/e9940414f36c759a1e11f5d1) — One 132 mm cover has a half millimetre pocket gap per side. The 3 mm sheet leaves the outside face 0.5 mm below the rails. Attachments seat at all four carrier lugs and frame corners.
