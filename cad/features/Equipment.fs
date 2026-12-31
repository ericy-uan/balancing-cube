FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Space claim only. FR-4 substrate with component and plug reservations. Confirm PCB edges, holes, underside, IMU axes, screen and connectors.
annotation { "Feature Type Name" : "C58A | UNMEASURED board and plugs" }
export const cubeBoard = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed board width along Y" }
        isLength(definition.pcbY, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed board height along Z" }
        isLength(definition.pcbZ, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed board thickness" }
        isLength(definition.pcbT, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed mated plug projection" }
        isLength(definition.plug, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed motor connector spacing" }
        isLength(definition.pitch, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const pcbY = definition.pcbY / millimeter;
        const pcbZ = definition.pcbZ / millimeter;
        const pcbT = definition.pcbT / millimeter;
        const plug = definition.plug / millimeter;
        const pitch = definition.pitch / millimeter;
        fCuboid(context, id + "s2", { "corner1" : vector(-54, ((-(pcbY)) / 2), (20 - ((pcbZ) / 2))) * millimeter, "corner2" : vector(((pcbT) + -54), ((pcbY) / 2), (((pcbZ) / 2) + 20)) * millimeter });
        fCuboid(context, id + "s3", { "corner1" : vector((((pcbT) + -54) - 0.1), (((pitch) * -1.5) - 9.5), 36) * millimeter, "corner2" : vector((((pcbT) + -54) + (plug)), (((pitch) * -1.5) + 9.5), 44) * millimeter });
        fCuboid(context, id + "s4", { "corner1" : vector((((pcbT) + -54) - 0.1), (((pitch) * -0.5) - 9.5), 36) * millimeter, "corner2" : vector((((pcbT) + -54) + (plug)), (((pitch) * -0.5) + 9.5), 44) * millimeter });
        fCuboid(context, id + "s5", { "corner1" : vector((((pcbT) + -54) - 0.1), (((pitch) * 0.5) - 9.5), 36) * millimeter, "corner2" : vector((((pcbT) + -54) + (plug)), (((pitch) * 0.5) + 9.5), 44) * millimeter });
        fCuboid(context, id + "s6", { "corner1" : vector((((pcbT) + -54) - 0.1), (((pitch) * 1.5) - 9.5), 36) * millimeter, "corner2" : vector((((pcbT) + -54) + (plug)), (((pitch) * 1.5) + 9.5), 44) * millimeter });
        fCuboid(context, id + "s7", { "corner1" : vector((((pcbT) + -54) - 0.1), -39, 0) * millimeter, "corner2" : vector((((pcbT) + -54) + (plug)), -25, 10) * millimeter });
        fCuboid(context, id + "s8", { "corner1" : vector((((pcbT) + -54) - 0.1), 1, 2) * millimeter, "corner2" : vector((((pcbT) + -54) + 6.2), 32, 22) * millimeter });
        fCuboid(context, id + "s9", { "corner1" : vector((((pcbT) + -54) - 0.1), -20, 12) * millimeter, "corner2" : vector((((pcbT) + -54) + 4.5), -4, 28) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "C58A | UNMEASURED board and plugs" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Board" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Space claim only. FR-4 substrate with component and plug reservations. Confirm PCB edges, holes, underside, IMU axes, screen and connectors." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("FR-4 | board reference", 1.85 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.078431373, 0.411764706, 0.341176471) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MASS_OVERRIDE, "value" : 56 * gram });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(-54, 0, 20) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector((((pcbT) + -54) + (plug)), ((pitch) * -1.5), 40) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector((((pcbT) + -54) + (plug)), ((pitch) * -0.5), 40) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
        opMateConnector(context, id + "mc4", { "owner" : finished, "coordSystem" : coordSystem(vector((((pcbT) + -54) + (plug)), ((pitch) * 0.5), 40) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
        opMateConnector(context, id + "mc5", { "owner" : finished, "coordSystem" : coordSystem(vector((((pcbT) + -54) + (plug)), ((pitch) * 1.5), 40) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
        opMateConnector(context, id + "mc6", { "owner" : finished, "coordSystem" : coordSystem(vector((((pcbT) + -54) + (plug)), -32, 5) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
    }, { "pcbY" : 86 * millimeter, "pcbZ" : 62 * millimeter, "pcbT" : 1.6 * millimeter, "plug" : 12.4 * millimeter, "pitch" : 21 * millimeter });

// WHEELTEC 24-DC pack. Model the case as plastic with published assembly mass. Verify jack position, orientation and plug body.
annotation { "Feature Type Name" : "E626S | pack and assumed port" }
export const cubeBattery = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Case length" }
        isLength(definition.lengthX, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Case width" }
        isLength(definition.widthY, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Case height" }
        isLength(definition.heightZ, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed corner radius" }
        isLength(definition.corner, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed port X from left" }
        isLength(definition.jackX, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed port Z above base" }
        isLength(definition.jackZ, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const lengthX = definition.lengthX / millimeter;
        const widthY = definition.widthY / millimeter;
        const heightZ = definition.heightZ / millimeter;
        const corner = definition.corner / millimeter;
        const jackX = definition.jackX / millimeter;
        const jackZ = definition.jackZ / millimeter;
        fCuboid(context, id + "s3", { "corner1" : vector(((((lengthX) / 2) + -64) - (((lengthX) - ((corner) * 2)) / 2)), ((((widthY) / 2) + -60) - ((widthY) / 2)), -62) * millimeter, "corner2" : vector(((((lengthX) / 2) + -64) + (((lengthX) - ((corner) * 2)) / 2)), ((((widthY) / 2) + -60) + ((widthY) / 2)), ((heightZ) + -62)) * millimeter });
        fCuboid(context, id + "s4", { "corner1" : vector(((((lengthX) / 2) + -64) - ((lengthX) / 2)), ((((widthY) / 2) + -60) - (((widthY) - ((corner) * 2)) / 2)), -62) * millimeter, "corner2" : vector(((((lengthX) / 2) + -64) + ((lengthX) / 2)), ((((widthY) / 2) + -60) + (((widthY) - ((corner) * 2)) / 2)), ((heightZ) + -62)) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(((((lengthX) / 2) + -64) + ((((lengthX) / 2) - (corner)) * -1)), ((((widthY) / 2) + -60) + ((((widthY) / 2) - (corner)) * -1)), -62) * millimeter, "topCenter" : vector(((((lengthX) / 2) + -64) + ((((lengthX) / 2) - (corner)) * -1)), ((((widthY) / 2) + -60) + ((((widthY) / 2) - (corner)) * -1)), ((heightZ) + -62)) * millimeter, "radius" : (corner) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(((((lengthX) / 2) + -64) + ((((lengthX) / 2) - (corner)) * -1)), ((((widthY) / 2) + -60) + ((((widthY) / 2) - (corner)) * 1)), -62) * millimeter, "topCenter" : vector(((((lengthX) / 2) + -64) + ((((lengthX) / 2) - (corner)) * -1)), ((((widthY) / 2) + -60) + ((((widthY) / 2) - (corner)) * 1)), ((heightZ) + -62)) * millimeter, "radius" : (corner) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(((((lengthX) / 2) + -64) + ((((lengthX) / 2) - (corner)) * 1)), ((((widthY) / 2) + -60) + ((((widthY) / 2) - (corner)) * -1)), -62) * millimeter, "topCenter" : vector(((((lengthX) / 2) + -64) + ((((lengthX) / 2) - (corner)) * 1)), ((((widthY) / 2) + -60) + ((((widthY) / 2) - (corner)) * -1)), ((heightZ) + -62)) * millimeter, "radius" : (corner) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(((((lengthX) / 2) + -64) + ((((lengthX) / 2) - (corner)) * 1)), ((((widthY) / 2) + -60) + ((((widthY) / 2) - (corner)) * 1)), -62) * millimeter, "topCenter" : vector(((((lengthX) / 2) + -64) + ((((lengthX) / 2) - (corner)) * 1)), ((((widthY) / 2) + -60) + ((((widthY) / 2) - (corner)) * 1)), ((heightZ) + -62)) * millimeter, "radius" : (corner) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(((jackX) + -64), (((widthY) + -60) - 10), ((jackZ) + -62)) * millimeter, "topCenter" : vector(((jackX) + -64), (((widthY) + -60) + 0.1), ((jackZ) + -62)) * millimeter, "radius" : 2.75 * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s9", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "E626S | pack and assumed port" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Battery" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "WHEELTEC 24-DC pack. Model the case as plastic with published assembly mass. Verify jack position, orientation and plug body." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("ABS | housing proxy", 1.05 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.141176471, 0.188235294, 0.262745098) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MASS_OVERRIDE, "value" : 337 * gram });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(((jackX) + -64), ((widthY) + -60), ((jackZ) + -62)) * millimeter, vector(0, 0, 1), vector(0, 1, 0)) });
    }, { "lengthX" : 85.6 * millimeter, "widthY" : 61.6 * millimeter, "heightZ" : 42 * millimeter, "corner" : 2 * millimeter, "jackX" : 24 * millimeter, "jackZ" : 21 * millimeter });

// Original closed-lever proxy with five wire openings. Verify terminal position and lever sweep from the supplied connector.
annotation { "Feature Type Name" : "221-415 | five-way envelope" }
export const cubeWago = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Width" }
        isLength(definition.width, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Depth" }
        isLength(definition.depth, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Closed height" }
        isLength(definition.height, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed terminal pitch" }
        isLength(definition.spacing, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const width = definition.width / millimeter;
        const depth = definition.depth / millimeter;
        const height = definition.height / millimeter;
        const spacing = definition.spacing / millimeter;
        fCuboid(context, id + "s3", { "corner1" : vector(-15, 15.5, -55) * millimeter, "corner2" : vector(((width) + -15), ((depth) + 15.5), (((height) + -55) - 1.6)) * millimeter });
        fCuboid(context, id + "s4", { "corner1" : vector((((((width) / 2) + -15) + ((spacing) * -2)) - 2.35), 19.5, (((height) + -55) - 2)) * millimeter, "corner2" : vector((((((width) / 2) + -15) + ((spacing) * -2)) + 2.35), (((depth) + 15.5) - 1), ((height) + -55)) * millimeter });
        fCuboid(context, id + "s5", { "corner1" : vector((((((width) / 2) + -15) + ((spacing) * -1)) - 2.35), 19.5, (((height) + -55) - 2)) * millimeter, "corner2" : vector((((((width) / 2) + -15) + ((spacing) * -1)) + 2.35), (((depth) + 15.5) - 1), ((height) + -55)) * millimeter });
        fCuboid(context, id + "s6", { "corner1" : vector((((((width) / 2) + -15) + ((spacing) * 0)) - 2.35), 19.5, (((height) + -55) - 2)) * millimeter, "corner2" : vector((((((width) / 2) + -15) + ((spacing) * 0)) + 2.35), (((depth) + 15.5) - 1), ((height) + -55)) * millimeter });
        fCuboid(context, id + "s7", { "corner1" : vector((((((width) / 2) + -15) + ((spacing) * 1)) - 2.35), 19.5, (((height) + -55) - 2)) * millimeter, "corner2" : vector((((((width) / 2) + -15) + ((spacing) * 1)) + 2.35), (((depth) + 15.5) - 1), ((height) + -55)) * millimeter });
        fCuboid(context, id + "s8", { "corner1" : vector((((((width) / 2) + -15) + ((spacing) * 2)) - 2.35), 19.5, (((height) + -55) - 2)) * millimeter, "corner2" : vector((((((width) / 2) + -15) + ((spacing) * 2)) + 2.35), (((depth) + 15.5) - 1), ((height) + -55)) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(((((width) / 2) + -15) + ((spacing) * -2)), 14.5, -51.6) * millimeter, "topCenter" : vector(((((width) / 2) + -15) + ((spacing) * -2)), 26.5, -51.6) * millimeter, "radius" : 1.65 * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(((((width) / 2) + -15) + ((spacing) * -1)), 14.5, -51.6) * millimeter, "topCenter" : vector(((((width) / 2) + -15) + ((spacing) * -1)), 26.5, -51.6) * millimeter, "radius" : 1.65 * millimeter });
        fCylinder(context, id + "s11", { "bottomCenter" : vector(((((width) / 2) + -15) + ((spacing) * 0)), 14.5, -51.6) * millimeter, "topCenter" : vector(((((width) / 2) + -15) + ((spacing) * 0)), 26.5, -51.6) * millimeter, "radius" : 1.65 * millimeter });
        fCylinder(context, id + "s12", { "bottomCenter" : vector(((((width) / 2) + -15) + ((spacing) * 1)), 14.5, -51.6) * millimeter, "topCenter" : vector(((((width) / 2) + -15) + ((spacing) * 1)), 26.5, -51.6) * millimeter, "radius" : 1.65 * millimeter });
        fCylinder(context, id + "s13", { "bottomCenter" : vector(((((width) / 2) + -15) + ((spacing) * 2)), 14.5, -51.6) * millimeter, "topCenter" : vector(((((width) / 2) + -15) + ((spacing) * 2)), 26.5, -51.6) * millimeter, "radius" : 1.65 * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "221-415 | five-way envelope" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Wago" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Original closed-lever proxy with five wire openings. Verify terminal position and lever sweep from the supplied connector." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Polyamide | insulation proxy", 1.14 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.97254902, 0.584313725, 0.211764706) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MASS_OVERRIDE, "value" : 4.048 * gram });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(-15, 15.5, -55) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(((((width) / 2) + -15) + ((spacing) * -2)), 15.5, -51.6) * millimeter, vector(1, 0, 0), vector(0, -1, 0)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector(((((width) / 2) + -15) + ((spacing) * -1)), 15.5, -51.6) * millimeter, vector(1, 0, 0), vector(0, -1, 0)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector(((((width) / 2) + -15) + ((spacing) * 0)), 15.5, -51.6) * millimeter, vector(1, 0, 0), vector(0, -1, 0)) });
        opMateConnector(context, id + "mc4", { "owner" : finished, "coordSystem" : coordSystem(vector(((((width) / 2) + -15) + ((spacing) * 1)), 15.5, -51.6) * millimeter, vector(1, 0, 0), vector(0, -1, 0)) });
        opMateConnector(context, id + "mc5", { "owner" : finished, "coordSystem" : coordSystem(vector(((((width) / 2) + -15) + ((spacing) * 2)), 15.5, -51.6) * millimeter, vector(1, 0, 0), vector(0, -1, 0)) });
    }, { "width" : 29.8 * millimeter, "depth" : 18.3 * millimeter, "height" : 8.15 * millimeter, "spacing" : 5.8 * millimeter });

// NKK S1A dimensional model. Lever shown upright at mid-travel. Verify load type, isolation, nut, anti-rotation and insulated lugs.
annotation { "Feature Type Name" : "S1A | recessed cutoff candidate" }
export const cubeSwitch = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Case width" }
        isLength(definition.bodyWidth, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Case length" }
        isLength(definition.bodyLength, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Case height" }
        isLength(definition.bodyHeight, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Threaded bush length" }
        isLength(definition.bushing, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Lever projection" }
        isLength(definition.arm, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Tab height" }
        isLength(definition.lug, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const bodyWidth = definition.bodyWidth / millimeter;
        const bodyLength = definition.bodyLength / millimeter;
        const bodyHeight = definition.bodyHeight / millimeter;
        const bushing = definition.bushing / millimeter;
        const arm = definition.arm / millimeter;
        const lug = definition.lug / millimeter;
        fCuboid(context, id + "s2", { "corner1" : vector((-38 - ((bodyWidth) / 2)), (30.5 - ((bodyLength) / 2)), -43) * millimeter, "corner2" : vector((((bodyWidth) / 2) + -38), (((bodyLength) / 2) + 30.5), ((bodyHeight) + -43)) * millimeter });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(-38, 30.5, (-43 - (bushing))) * millimeter, "topCenter" : vector(-38, 30.5, -42.75) * millimeter, "radius" : 6 * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-38, 30.5, ((-43 - (bushing)) - (arm))) * millimeter, "topCenter" : vector(-38, 30.5, ((-43 - (bushing)) + 0.1)) * millimeter, "radius" : 2.5 * millimeter });
        fCuboid(context, id + "s5", { "corner1" : vector(-41, 21.9, (((bodyHeight) + -43) - 0.1)) * millimeter, "corner2" : vector(-35, 23.1, ((((bodyHeight) + -43) - 0.1) + ((lug) + 0.1))) * millimeter });
        fCuboid(context, id + "s6", { "corner1" : vector(-41, 37.9, (((bodyHeight) + -43) - 0.1)) * millimeter, "corner2" : vector(-35, 39.1, ((((bodyHeight) + -43) - 0.1) + ((lug) + 0.1))) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "S1A | recessed cutoff candidate" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Switch" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "NKK S1A dimensional model. Lever shown upright at mid-travel. Verify load type, isolation, nut, anti-rotation and insulated lugs." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("ABS | housing proxy", 1.05 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.329411765, 0.37254902, 0.392156863) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(-38, 30.5, -46) * millimeter, vector(1, 0, 0), vector(0, 0, -1)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector(-38, 22.5, (((bodyHeight) + -43) + (lug))) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector(-38, 38.5, (((bodyHeight) + -43) + (lug))) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "bodyWidth" : 18 * millimeter, "bodyLength" : 30 * millimeter, "bodyHeight" : 23.7 * millimeter, "bushing" : 10 * millimeter, "arm" : 17.5 * millimeter, "lug" : 5.7 * millimeter });

// Provisional plated brass nut space. Check supplied hardware, thread projection and anti-rotation.
annotation { "Feature Type Name" : "S1A | panel nut allowance" }
export const cubeSwitchNut = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed nut width" }
        isLength(definition.flats, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed nut thickness" }
        isLength(definition.height, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const flats = definition.flats / millimeter;
        const height = definition.height / millimeter;
        var profile2 = newSketchOnPlane(context, id + "p2", { "sketchPlane" : plane(vector(0, 0, (-46 - (height))) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) });
        skPolyline(profile2, "boundary", { "points" : [vector(((((flats) / 1.732050808) * 1) + -38), ((((flats) / 1.732050808) * 0) + 30.5)) * millimeter, vector(((((flats) / 1.732050808) * 0.5) + -38), ((((flats) / 1.732050808) * 0.866025404) + 30.5)) * millimeter, vector(((((flats) / 1.732050808) * -0.5) + -38), ((((flats) / 1.732050808) * 0.866025404) + 30.5)) * millimeter, vector(((((flats) / 1.732050808) * -1) + -38), ((((flats) / 1.732050808) * 0) + 30.5)) * millimeter, vector(((((flats) / 1.732050808) * -0.5) + -38), ((((flats) / 1.732050808) * -0.866025404) + 30.5)) * millimeter, vector(((((flats) / 1.732050808) * 0.5) + -38), ((((flats) / 1.732050808) * -0.866025404) + 30.5)) * millimeter, vector(((((flats) / 1.732050808) * 1) + -38), ((((flats) / 1.732050808) * 0) + 30.5)) * millimeter] });
        skSolve(profile2);
        opExtrude(context, id + "s2", { "entities" : qSketchRegion(id + "p2"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : (-46 - (-46 - (height))) * millimeter });
        opDeleteBodies(context, id + "clean2", { "entities" : qCreatedBy(id + "p2", EntityType.BODY) });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(-38, 30.5, (-47 - (height))) * millimeter, "topCenter" : vector(-38, 30.5, -45) * millimeter, "radius" : 6.1 * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s2", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "S1A | panel nut allowance" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-SwitchNut" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Provisional plated brass nut space. Check supplied hardware, thread projection and anti-rotation." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Brass | nominal", 8.5 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.77254902, 0.596078431, 0.333333333) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(-38, 30.5, -46) * millimeter, vector(1, 0, 0), vector(0, 0, -1)) });
    }, { "flats" : 17 * millimeter, "height" : 3 * millimeter });

// Rev D outer dimensions. Boot, insertion cavity and lead relief profiles are approximate. Verify installed sealing and cooling.
annotation { "Feature Type Name" : "0FHM0001ZXJ-RED | MINI holder" }
export const cubeHolder = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Overall moulded length" }
        isLength(definition.total, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Centre length" }
        isLength(definition.body, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Depth" }
        isLength(definition.depth, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Centre height" }
        isLength(definition.height, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed lead boss diameter" }
        isLength(definition.boot, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const total = definition.total / millimeter;
        const body = definition.body / millimeter;
        const depth = definition.depth / millimeter;
        const height = definition.height / millimeter;
        const boot = definition.boot / millimeter;
        fCuboid(context, id + "s4", { "corner1" : vector((12 - (((body) - 3) / 2)), (45 - ((depth) / 2)), -55) * millimeter, "corner2" : vector(((((body) - 3) / 2) + 12), (((depth) / 2) + 45), ((height) + -55)) * millimeter });
        fCuboid(context, id + "s5", { "corner1" : vector((12 - ((body) / 2)), (45 - (((depth) - 3) / 2)), -55) * millimeter, "corner2" : vector((((body) / 2) + 12), ((((depth) - 3) / 2) + 45), ((height) + -55)) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector((((((body) / 2) - 1.5) * -1) + 12), (((((depth) / 2) - 1.5) * -1) + 45), -55) * millimeter, "topCenter" : vector((((((body) / 2) - 1.5) * -1) + 12), (((((depth) / 2) - 1.5) * -1) + 45), ((height) + -55)) * millimeter, "radius" : 1.5 * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector((((((body) / 2) - 1.5) * -1) + 12), (((((depth) / 2) - 1.5) * 1) + 45), -55) * millimeter, "topCenter" : vector((((((body) / 2) - 1.5) * -1) + 12), (((((depth) / 2) - 1.5) * 1) + 45), ((height) + -55)) * millimeter, "radius" : 1.5 * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector((((((body) / 2) - 1.5) * 1) + 12), (((((depth) / 2) - 1.5) * -1) + 45), -55) * millimeter, "topCenter" : vector((((((body) / 2) - 1.5) * 1) + 12), (((((depth) / 2) - 1.5) * -1) + 45), ((height) + -55)) * millimeter, "radius" : 1.5 * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector((((((body) / 2) - 1.5) * 1) + 12), (((((depth) / 2) - 1.5) * 1) + 45), -55) * millimeter, "topCenter" : vector((((((body) / 2) - 1.5) * 1) + 12), (((((depth) / 2) - 1.5) * 1) + 45), ((height) + -55)) * millimeter, "radius" : 1.5 * millimeter });
        opBoolean(context, id + "s3", { "tools" : qUnion([qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s10", { "bottomCenter" : vector((12 - ((total) / 2)), 45, -49) * millimeter, "topCenter" : vector((((total) / 2) + 12), 45, -49) * millimeter, "radius" : ((boot) / 2) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCuboid(context, id + "s11", { "corner1" : vector(6.3, 42.8, (((height) + -55) - 17)) * millimeter, "corner2" : vector(17.7, 47.2, ((((height) + -55) - 17) + 18)) * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s4", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s11", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s4", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "0FHM0001ZXJ-RED | MINI holder" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Holder" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Rev D outer dimensions. Boot, insertion cavity and lead relief profiles are approximate. Verify installed sealing and cooling." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("TPV | holder proxy", 1 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.674509804, 0.203921569, 0.203921569) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(12, 45, ((height) + -55)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector((12 - ((total) / 2)), 45, -49) * millimeter, vector(0, 0, 1), vector(-1, 0, 0)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector((((total) / 2) + 12), 45, -49) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
    }, { "total" : 56 * millimeter, "body" : 17 * millimeter, "depth" : 15.4 * millimeter, "height" : 22 * millimeter, "boot" : 7 * millimeter });

// Candidate envelope only. Coordination with pack, wire and motor load unresolved. Assumed dielectric and blade distribution.
annotation { "Feature Type Name" : "0297005.H | MINI size candidate" }
export const cubeFuse = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Width" }
        isLength(definition.width, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Thickness" }
        isLength(definition.thickness, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Body height" }
        isLength(definition.height, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Blade length" }
        isLength(definition.blades, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const width = definition.width / millimeter;
        const thickness = definition.thickness / millimeter;
        const height = definition.height / millimeter;
        const blades = definition.blades / millimeter;
        fCuboid(context, id + "s2", { "corner1" : vector((12 - ((width) / 2)), (45 - ((thickness) / 2)), (-33 - (height))) * millimeter, "corner2" : vector((((width) / 2) + 12), (((thickness) / 2) + 45), ((-33 - (height)) + (height))) * millimeter });
        fCuboid(context, id + "s3", { "corner1" : vector(6.7, 44.6, ((-33 - (height)) - (blades))) * millimeter, "corner2" : vector(9.5, 45.4, (((-33 - (height)) - (blades)) + ((blades) + 0.2))) * millimeter });
        fCuboid(context, id + "s4", { "corner1" : vector(14.5, 44.6, ((-33 - (height)) - (blades))) * millimeter, "corner2" : vector(17.3, 45.4, (((-33 - (height)) - (blades)) + ((blades) + 0.2))) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "0297005.H | MINI size candidate" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Fuse" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Candidate envelope only. Coordination with pack, wire and motor load unresolved. Assumed dielectric and blade distribution." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Polyamide | insulation proxy", 1.14 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.82745098, 0.68627451, 0.509803922) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(12, 45, -33) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "width" : 10.9 * millimeter, "thickness" : 3.8 * millimeter, "height" : 8.8 * millimeter, "blades" : 7.5 * millimeter });
