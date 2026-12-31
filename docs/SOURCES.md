# Source manifest

Record official dimensions separately from supplier advertisements, user references and design allowances. A model may be derived from a dimensioned drawing without including the vendor file. Do not mirror third-party files without redistribution rights.

The project brief specifies a 150 mm closed assembly and three 24 V standard BM50 units, C58A, kit battery, custom wheels and DC protection. No part has been measured in hand. Dates below refer to source access unless marked otherwise.

## M · WHEELTEC BM50 standard 24 V

[Specified motor](https://item.jd.com/10193211249493.html) · [WHEELTEC sheet](https://www.wheeltec.net/kindeditor/attached/image/20251121/20251121171027_25351.jpg) · [Family drawing](https://gw.alicdn.com/imgextra/i3/723377223/O1CN01fCAfYs23EBtt70chc_!!723377223.jpg_q90.jpg) · [Packing sheet](https://gw.alicdn.com/imgextra/i2/723377223/O1CN01apW3cZ23EBv70IdP3_!!723377223.jpg_q90.jpg)

The linked motor specification is for 12 V. Its rounded 48 × 28 mm, shaft Ø6 × 15 mm and 174 g are reference values only for this build. JD did not expose a readable technical drawing. The family packing image shows both standard 12 and 24 V variants. The upper standard drawing, revision unstated, shows Ø48, 49.8 across the connector, 27.4 axial case, 1.2 rear projection and Ø6 × 14.5 projecting shaft with a flat. The total axial stack is 43.1. Use the detailed drawing as the parametric reference, pending model-specific inspection. Do not use the lower stock wheel.

Three M3 tapped positions are evenly spaced on a Ø41 pitch circle. Three M4 countersunk positions on Ø25 appear to be existing case screws. Exclude them from the mounting pattern. Confirm tapped depth, safe screw projection, face datum, rear boss, flat dimensions, shaft end retention, runout, plug orientation and rotating surfaces on receipt. No revision-matched public STEP was verified.

## WH · BM50 motor leads

The [standard pack contents](https://gw.alicdn.com/imgextra/i2/723377223/O1CN01apW3cZ23EBv70IdP3_!!723377223.jpg_q90.jpg) show one 20 cm single-ended XH2.54 7-pin lead for each standard motor. Verify end termination, wiring order, gauge, bend allowance, motor-side plug height, board sockets and connector current limits. Seven conductors do not establish a pinout. Do not infer that a matching controller plug is supplied.

## BT · WHEELTEC E626S

[Specified bundle](https://item.jd.com/10193211249495.html) · [24 V battery kit contents](https://gw.alicdn.com/imgextra/i1/723377223/O1CN018OfAMt23EBv7CikKX_!!723377223.jpg_q90.jpg) · [WHEELTEC 24-DC, pp. 12–13](https://www.wheeltec.net/24-DC.pdf#page=12)

The kit illustration identifies E626S for the 24 V 2550 mAh option. Match the delivered label before release. WHEELTEC gives a plastic case 85.6 × 61.6 × 42 mm, 337 g, 22.2 V nominal, 25.2 V fully charged, 18 V cutoff, 6 A continuous and 13 A instantaneous discharge. The duration of that peak is unspecified. The shared charging and discharge port is a DC 5.5 × 2.1 mm female socket. Its exact location, polarity, plug envelope, cable length and strain relief need inspection. Keep the charger external. Allow non-crushing retention, thermal separation and removal. Do not use the 13 A value as a design current.

## C · WHEELTEC C58A

[Specified C58A SKU](https://item.jd.com/10193211249497.html) · [Matching product family listing](https://tao.hooos.com/goods_djoe4e42FZt3vvmyg4QhjoZset3-vz2ooBsB2RRBywJSp.html)

User identification and advertisement give STM32F407VET6, an onboard nine-axis sensor, an OLED, four motor connections and 56 g. No reliable board outline, exact mounting coordinates, connector pinout, voltage input specification, IMU orientation or public CAD for this revision has yet been verified. Do not substitute a C15A board. Use an adjustable board reservation and hole-free edge support until the actual board, both sides and fully inserted plugs can be measured. Keep the IMU tied rigidly to the frame and document its axes after inspection.

## J · WAGO 221-415

[Manufacturer CAD selector, project 0221-0415_0999-0962](https://wago-embedded.customer-domain.wago.com/3d-cad-models/?info=wago%2Fpg07%2Fserie221%2F0221-0415_0999-0962.prj) · [Product page](https://www.wago.com/global/p/221-415)

The manufacturer's high-detail CAD listing specifies 29.80 width × 18.30 depth × 8.15 height, 4.048 g and 11 mm strip length. Reserve separate housings for positive and return if this topology is needed. Avoid exposed moving parts and allow lever operation before fitting the service cover. The listed 32 A and 450 V do not establish harness, DC interruption or battery ratings. Use an original dimensional proxy pending exact vendor CAD and clearance checks.

## AUX · Existing ESP32-WROOM board

[Official V4 guide](https://docs.espressif.com/projects/esp-dev-kits/en/latest/esp32/esp32-devkitc/user_guide.html) · [Official dimension DXF](https://dl.espressif.com/dl/schematics/esp32_devkitc_v4_dimensions.dxf)

Retrieved the DXF for reference only. The module name does not identify the existing carrier revision. The user-supplied DevKitC V4 comparison is 48.2 × 27.9 and 54.4 overall. Obtain board markings and a photo or measurements before using that outline. No wireless feature is needed for the agreed mechanical stage. Quantity zero, no duplicate IMU.

## DC · DearRoad converter

[8–40 V to 5 V, advertised 10 A](https://item.jd.com/54284108709.html). JD did not expose a verifiable outline or datasheet. No separate 5 V load is established here. Leave this module offboard. Check the controller input range and any regulator requirements before electrical integration. If needed, confirm the actual case, cooling, conductor exits and mounting holes, then reopen the packaging review.

## SW · NKK S1A cutoff candidate

[Manufacturer and 3D CAD selector](https://www.nkkswitches.com/wp-content/themes/impress-blank/search/inc/part.php?part_no=S1A) · [Series S drawing, p. 3](https://www.nkk.com/pdf/toggle_S.pdf#page=3)

S1A is a maintained SPST ON–OFF toggle with solder lugs, Ø12.5 panel hole, M12 × 1 bush, 17.5 actuator and 25° total travel. The family drawing indicates an 18 × 30 footprint, 23.7 body, 5.7 terminal projection and 10 mm bush. Confirm the current outline and insulation boots before machining. Recess the control to protect it while leaving room to reach it.

The published 20 A at 30 V DC is a resistive rating. That voltage exceeds the 25.2 V full static battery voltage by 4.8 V. The rating alone does not verify opening a live motor bus, controller inrush, arc endurance, transient margin or regeneration. Require DC load approval and fault checks before use.

## F · Littelfuse 0297005.H MINI candidate

[297 MINI 32 V series, pp. 1–2, rev. 2024-09-27](https://www.littelfuse.com/assetdocs/littelfuse_datasheet_297_mini32v.pdf?assetguid=42c9dd21-a88e-4328-8e67-2f832444faf1) · [5 A ordering variant](https://www.digikey.com/en/products/detail/littelfuse-inc/0297005-H/3996936)

The shared MINI envelope is 10.9 × 3.8 with 8.8 body and 7.5 projected blades. A 5 A geometrical candidate is rated 32 V DC, above 25.2 V. This is not a selected trip threshold. Check normal current, startup, duty, ambient derating, time-current curve, conductor and connector ampacity, prospective short-circuit current, interrupt rating and BMS behaviour. An ampere label alone does not protect a pack or controller.

## FH · Littelfuse 0FHM0001ZXJ-RED holder candidate

[Manufacturer drawing OL-0FHM0001ZXJ-RED Rev D, 2022-03-11](https://www.littelfuse.com/assetdocs/ol0fhm0001zxjredd-2d-print?assetguid=e2d6b038-2b1c-4cc0-8c72-5019ee7f7e65)

The drawing lists 20 A maximum at 58 V DC and red 14 AWG GXL leads of 94 ± 5 mm each. The moulded span is 56 ± 1.5, centre 17 ± 0.25, with 22 ± 0.25 height and 15.4 ± 0.25 across the detail. Use a conservative space for the boot, service and blade extraction. Actual routes require final termination and bend checks. Put protection close to the pack. Do not confuse this holder limit with a fuse rating.

## HW · M3 countersunk head

[ISO 10642:2013 dimensions, secondary table](https://www.globalfastener.com/standards/detail.php?sid=NTQ0MQ%3D%3D). M3 × 0.5, theoretical maximum head Ø6.72, height 1.86 maximum, 2 mm hex drive. Use the ideal maximum cone, 90° included, and an unthreaded Ø3 envelope for steel screws. Length includes the head. A Ø6.50 nominal mouth leaves the theoretical cone 0.11 mm proud. The installed faces remain recessed relative to the 150 mm frame. Confirm head form, thread class, contact pressure and drive access before selecting 6, 8 or 25 mm lengths.

## HW · M3 clamp screw

[Würth ISO 4762 M3 × 10](https://eshop.wuerth.com.mt/hexagon-socket-head-cap-screw-122) lists Ø5.5 head, 0.5 pitch, 2.5 drive. Model the 10 mm length from the head shoulder and reserve 3 mm head height. Thread engagement, clamp force and imbalance remain open.

## HW · M3 nut

[RECA DIN 934 M3, steel](https://shop.reca.fr/Hexagon-nut-DIN-934-strength-class-8/03103.sku/en/US/EUR/) lists 5.5 across flats and 2.4 thickness. Reserve this volume on the inside of the carrier. Plain hardware gives no credit for vibration locking or preload retention.
