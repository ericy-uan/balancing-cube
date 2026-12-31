FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Rigid edge landing proposal with rear clearance. Verify snap travel, IMU axes, access and actual board edge keep-outs.
annotation { "Feature Type Name" : "Instrument tray | edge clips" }
export const cubeTray = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Separation from service panel" }
        isLength(definition.depth, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Board lateral allowance per side" }
        isLength(definition.edge, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Back plate thickness" }
        isLength(definition.thickness, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const depth = definition.depth / millimeter;
        const edge = definition.edge / millimeter;
        const thickness = definition.thickness / millimeter;
        fCuboid(context, id + "s3", { "corner1" : vector(((depth) + -71.5), -52.5, -13) * millimeter, "corner2" : vector((((depth) + -71.5) + (thickness)), 52.5, 52.5) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-71.5, -49, -4) * millimeter, "topCenter" : vector((((depth) + -71.5) + 1), -49, -4) * millimeter, "radius" : 3.5 * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-71.5, -49, 52) * millimeter, "topCenter" : vector((((depth) + -71.5) + 1), -49, 52) * millimeter, "radius" : 3.5 * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(-71.5, 49, -4) * millimeter, "topCenter" : vector((((depth) + -71.5) + 1), 49, -4) * millimeter, "radius" : 3.5 * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(-71.5, 49, 52) * millimeter, "topCenter" : vector((((depth) + -71.5) + 1), 49, 52) * millimeter, "radius" : 3.5 * millimeter });
        fCuboid(context, id + "s8", { "corner1" : vector(((((depth) + -71.5) + (thickness)) - 0.2), -45.5, -11) * millimeter, "corner2" : vector(-54, -40, 51) * millimeter });
        fCuboid(context, id + "s9", { "corner1" : vector(-55, -45.5, -5) * millimeter, "corner2" : vector(-50.5, (((edge) + 43) * -1), 4) * millimeter });
        fCuboid(context, id + "s10", { "corner1" : vector(-52.15, -45.5, -5) * millimeter, "corner2" : vector(-50.5, -40, 4) * millimeter });
        fCuboid(context, id + "s11", { "corner1" : vector(-55, -45.5, 23) * millimeter, "corner2" : vector(-50.5, (((edge) + 43) * -1), 32) * millimeter });
        fCuboid(context, id + "s12", { "corner1" : vector(-52.15, -45.5, 23) * millimeter, "corner2" : vector(-50.5, -40, 32) * millimeter });
        fCuboid(context, id + "s13", { "corner1" : vector(((((depth) + -71.5) + (thickness)) - 0.2), 40, -11) * millimeter, "corner2" : vector(-54, 45.5, 51) * millimeter });
        fCuboid(context, id + "s14", { "corner1" : vector(-55, (((edge) + 43) * 1), -5) * millimeter, "corner2" : vector(-50.5, 45.5, 4) * millimeter });
        fCuboid(context, id + "s15", { "corner1" : vector(-52.15, 40, -5) * millimeter, "corner2" : vector(-50.5, 45.5, 4) * millimeter });
        fCuboid(context, id + "s16", { "corner1" : vector(-55, (((edge) + 43) * 1), 23) * millimeter, "corner2" : vector(-50.5, 45.5, 32) * millimeter });
        fCuboid(context, id + "s17", { "corner1" : vector(-52.15, 40, 23) * millimeter, "corner2" : vector(-50.5, 45.5, 32) * millimeter });
        fCuboid(context, id + "s18", { "corner1" : vector(-58, -39, -13) * millimeter, "corner2" : vector(-52, 39, -11.2) * millimeter });
        fCuboid(context, id + "s19", { "corner1" : vector(-58, -39, 51.2) * millimeter, "corner2" : vector(-52, 39, 52.5) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s20", { "bottomCenter" : vector(-72, -49, -4) * millimeter, "topCenter" : vector(-65.5, -49, -4) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s21", { "bottomCenter" : vector(-72, -49, 52) * millimeter, "topCenter" : vector(-65.5, -49, 52) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s22", { "bottomCenter" : vector(-72, 49, -4) * millimeter, "topCenter" : vector(-65.5, 49, -4) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s23", { "bottomCenter" : vector(-72, 49, 52) * millimeter, "topCenter" : vector(-65.5, 49, 52) * millimeter, "radius" : 1.52 * millimeter });
        fCuboid(context, id + "s24", { "corner1" : vector((((depth) + -71.5) - 1), -34, -6) * millimeter, "corner2" : vector(((((depth) + -71.5) + (thickness)) + 1), -18, 46) * millimeter });
        fCuboid(context, id + "s25", { "corner1" : vector((((depth) + -71.5) - 1), -8, -6) * millimeter, "corner2" : vector(((((depth) + -71.5) + (thickness)) + 1), 8, 46) * millimeter });
        fCuboid(context, id + "s26", { "corner1" : vector((((depth) + -71.5) - 1), 18, -6) * millimeter, "corner2" : vector(((((depth) + -71.5) + (thickness)) + 1), 34, 46) * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s20", EntityType.BODY), qCreatedBy(id + "s21", EntityType.BODY), qCreatedBy(id + "s22", EntityType.BODY), qCreatedBy(id + "s23", EntityType.BODY), qCreatedBy(id + "s24", EntityType.BODY), qCreatedBy(id + "s25", EntityType.BODY), qCreatedBy(id + "s26", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Instrument tray | edge clips" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Tray" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Rigid edge landing proposal with rear clearance. Verify snap travel, IMU axes, access and actual board edge keep-outs." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("PLA | bulk reference", 1.24 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.090196078, 0.490196078, 0.501960784) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(-54, 0, 20) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
    }, { "depth" : 11.5 * millimeter, "edge" : 0.3 * millimeter, "thickness" : 2.5 * millimeter });

// Lower tray, side lips and twin strap grooves. Allow for case movement, temperature and cable withdrawal. Do not preload cells.
annotation { "Feature Type Name" : "Battery cradle | twin strap channels" }
export const cubeCradle = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Side lip above shelf" }
        isLength(definition.rise, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Strap slot width" }
        isLength(definition.slot, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const rise = definition.rise / millimeter;
        const slot = definition.slot / millimeter;
        fCuboid(context, id + "s3", { "corner1" : vector(-62.5, -54, -64) * millimeter, "corner2" : vector(26.5, 10.7, -62) * millimeter });
        fCuboid(context, id + "s4", { "corner1" : vector(-62.5, -53, -63) * millimeter, "corner2" : vector(-61.1, 10, ((rise) + -62)) * millimeter });
        fCuboid(context, id + "s5", { "corner1" : vector(24.9, -53, -63) * millimeter, "corner2" : vector(26.5, 10, ((rise) + -62)) * millimeter });
        fCuboid(context, id + "s6", { "corner1" : vector(-61.5, -54, -63) * millimeter, "corner2" : vector(25.5, -52.7, ((rise) + -62)) * millimeter });
        fCuboid(context, id + "s7", { "corner1" : vector(-61.5, 9.3, -63) * millimeter, "corner2" : vector(25.5, 10.7, ((rise) + -62)) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(-48, -49, -71.5) * millimeter, "topCenter" : vector(-48, -49, -63) * millimeter, "radius" : 3.65 * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(-48, -10, -71.5) * millimeter, "topCenter" : vector(-48, -10, -63) * millimeter, "radius" : 3.65 * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(7, -49, -71.5) * millimeter, "topCenter" : vector(7, -49, -63) * millimeter, "radius" : 3.65 * millimeter });
        fCylinder(context, id + "s11", { "bottomCenter" : vector(7, -10, -71.5) * millimeter, "topCenter" : vector(7, -10, -63) * millimeter, "radius" : 3.65 * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s12", { "bottomCenter" : vector(-48, -49, -72) * millimeter, "topCenter" : vector(-48, -49, -65.8) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s13", { "bottomCenter" : vector(-48, -10, -72) * millimeter, "topCenter" : vector(-48, -10, -65.8) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s14", { "bottomCenter" : vector(7, -49, -72) * millimeter, "topCenter" : vector(7, -49, -65.8) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s15", { "bottomCenter" : vector(7, -10, -72) * millimeter, "topCenter" : vector(7, -10, -65.8) * millimeter, "radius" : 1.52 * millimeter });
        fCuboid(context, id + "s16", { "corner1" : vector((-33 - ((slot) / 2)), -55, -65) * millimeter, "corner2" : vector((((slot) / 2) + -33), -52.45, -56) * millimeter });
        fCuboid(context, id + "s17", { "corner1" : vector((-33 - ((slot) / 2)), 9.05, -65) * millimeter, "corner2" : vector((((slot) / 2) + -33), 11, -56) * millimeter });
        fCuboid(context, id + "s18", { "corner1" : vector((-8 - ((slot) / 2)), -55, -65) * millimeter, "corner2" : vector((((slot) / 2) + -8), -52.45, -56) * millimeter });
        fCuboid(context, id + "s19", { "corner1" : vector((-8 - ((slot) / 2)), 9.05, -65) * millimeter, "corner2" : vector((((slot) / 2) + -8), 11, -56) * millimeter });
        fCuboid(context, id + "s20", { "corner1" : vector(-20, 9.2, -66) * millimeter, "corner2" : vector(-12.5, 12, -55) * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY), qCreatedBy(id + "s20", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Battery cradle | twin strap channels" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Cradle" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Lower tray, side lips and twin strap grooves. Allow for case movement, temperature and cable withdrawal. Do not preload cells." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("PLA | bulk reference", 1.24 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.121568627, 0.466666667, 0.501960784) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(3.1, 7.5, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector(-33, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector(-8, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "rise" : 5 * millimeter, "slot" : 9 * millimeter });

// Woven webbing proxy. The overlap, closure and permissible case pressure need verification with the physical pack.
annotation { "Feature Type Name" : "Pack strap | removable loop" }
export const cubeStrap = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Webbing width" }
        isLength(definition.width, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Webbing thickness" }
        isLength(definition.thickness, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const width = definition.width / millimeter;
        const thickness = definition.thickness / millimeter;
        fCuboid(context, id + "s2", { "corner1" : vector((-33 - ((width) / 2)), (-52.5 - (thickness)), (-64 - (thickness))) * millimeter, "corner2" : vector((((width) / 2) + -33), ((thickness) + 9.1), ((thickness) + -20)) * millimeter });
        fCuboid(context, id + "s3", { "corner1" : vector((-33 - (width)), -52.5, -64) * millimeter, "corner2" : vector(((width) + -33), 9.1, -20) * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s2", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Pack strap | removable loop" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Strap" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Woven webbing proxy. The overlap, closure and permissible case pressure need verification with the physical pack." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Woven strap | effective estimate", 0.8 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.882352941, 0.607843137, 0.254901961) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(-33, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "width" : 8 * millimeter, "thickness" : 0.9 * millimeter });

// Two closed lever seats and inline fuse cradle. Confirm clip retention, cable route and access with the panel out.
annotation { "Feature Type Name" : "Power tray | terminal and fuse seats" }
export const cubeDeck = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Shelf thickness" }
        isLength(definition.floorThickness, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Clip height" }
        isLength(definition.clipDepth, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const floorThickness = definition.floorThickness / millimeter;
        const clipDepth = definition.clipDepth / millimeter;
        fCuboid(context, id + "s3", { "corner1" : vector(-20, 11, (-55 - (floorThickness))) * millimeter, "corner2" : vector(52, 52.5, -55) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-16, 13, -71.5) * millimeter, "topCenter" : vector(-16, 13, -56) * millimeter, "radius" : 3.4 * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-16, 56, -71.5) * millimeter, "topCenter" : vector(-16, 56, -64) * millimeter, "radius" : 3.4 * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(48, 13, -71.5) * millimeter, "topCenter" : vector(48, 13, -56) * millimeter, "radius" : 3.4 * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(48, 56, -71.5) * millimeter, "topCenter" : vector(48, 56, -64) * millimeter, "radius" : 3.4 * millimeter });
        fCuboid(context, id + "s8", { "corner1" : vector(-19.75, 44, -67) * millimeter, "corner2" : vector(-12.25, 60, -63.25) * millimeter });
        fCuboid(context, id + "s9", { "corner1" : vector(44.25, 44, -67) * millimeter, "corner2" : vector(51.75, 60, -63.25) * millimeter });
        fCuboid(context, id + "s10", { "corner1" : vector(-19.75, 44, -66) * millimeter, "corner2" : vector(-12.25, 52, -56) * millimeter });
        fCuboid(context, id + "s11", { "corner1" : vector(44.25, 44, -66) * millimeter, "corner2" : vector(51.75, 52, -56) * millimeter });
        fCuboid(context, id + "s12", { "corner1" : vector(-16.8, 34.05, -56) * millimeter, "corner2" : vector(16.6, 35.5, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s13", { "corner1" : vector(-16.8, 16, -56) * millimeter, "corner2" : vector(-15.25, 34.4, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s14", { "corner1" : vector(15.05, 16, -56) * millimeter, "corner2" : vector(16.6, 34.4, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s15", { "corner1" : vector(-15, 13.9, -56) * millimeter, "corner2" : vector(-13.65, 15.25, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s16", { "corner1" : vector(13.45, 13.9, -56) * millimeter, "corner2" : vector(14.8, 15.25, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s17", { "corner1" : vector(-16.8, 21, -56) * millimeter, "corner2" : vector(-15.25, 27, -45.5) * millimeter });
        fCuboid(context, id + "s18", { "corner1" : vector(-16.8, 21, -46.6) * millimeter, "corner2" : vector(-14, 27, -45.5) * millimeter });
        fCuboid(context, id + "s19", { "corner1" : vector(15.05, 21, -56) * millimeter, "corner2" : vector(16.6, 27, -45.5) * millimeter });
        fCuboid(context, id + "s20", { "corner1" : vector(13.8, 21, -46.6) * millimeter, "corner2" : vector(16.6, 27, -45.5) * millimeter });
        fCuboid(context, id + "s21", { "corner1" : vector(17.2, 34.05, -56) * millimeter, "corner2" : vector(50.6, 35.5, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s22", { "corner1" : vector(17.2, 16, -56) * millimeter, "corner2" : vector(18.75, 34.4, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s23", { "corner1" : vector(49.05, 16, -56) * millimeter, "corner2" : vector(50.6, 34.4, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s24", { "corner1" : vector(19, 13.9, -56) * millimeter, "corner2" : vector(20.35, 15.25, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s25", { "corner1" : vector(47.45, 13.9, -56) * millimeter, "corner2" : vector(48.8, 15.25, ((clipDepth) + -55)) * millimeter });
        fCuboid(context, id + "s26", { "corner1" : vector(17.2, 21, -56) * millimeter, "corner2" : vector(18.75, 27, -45.5) * millimeter });
        fCuboid(context, id + "s27", { "corner1" : vector(17.2, 21, -46.6) * millimeter, "corner2" : vector(20, 27, -45.5) * millimeter });
        fCuboid(context, id + "s28", { "corner1" : vector(49.05, 21, -56) * millimeter, "corner2" : vector(50.6, 27, -45.5) * millimeter });
        fCuboid(context, id + "s29", { "corner1" : vector(47.8, 21, -46.6) * millimeter, "corner2" : vector(50.6, 27, -45.5) * millimeter });
        fCuboid(context, id + "s30", { "corner1" : vector(3, 34.1, -56) * millimeter, "corner2" : vector(21, 35.35, -41) * millimeter });
        fCuboid(context, id + "s31", { "corner1" : vector(3, 51.25, -56) * millimeter, "corner2" : vector(21, 52.5, -41) * millimeter });
        fCuboid(context, id + "s32", { "corner1" : vector(1.8, 36.2, -56) * millimeter, "corner2" : vector(3.2, 39.2, -45) * millimeter });
        fCuboid(context, id + "s33", { "corner1" : vector(1.8, 47.8, -56) * millimeter, "corner2" : vector(3.2, 50.8, -45) * millimeter });
        fCuboid(context, id + "s34", { "corner1" : vector(20.8, 36.2, -56) * millimeter, "corner2" : vector(22.2, 39.2, -45) * millimeter });
        fCuboid(context, id + "s35", { "corner1" : vector(20.8, 47.8, -56) * millimeter, "corner2" : vector(22.2, 50.8, -45) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY), qCreatedBy(id + "s20", EntityType.BODY), qCreatedBy(id + "s21", EntityType.BODY), qCreatedBy(id + "s22", EntityType.BODY), qCreatedBy(id + "s23", EntityType.BODY), qCreatedBy(id + "s24", EntityType.BODY), qCreatedBy(id + "s25", EntityType.BODY), qCreatedBy(id + "s26", EntityType.BODY), qCreatedBy(id + "s27", EntityType.BODY), qCreatedBy(id + "s28", EntityType.BODY), qCreatedBy(id + "s29", EntityType.BODY), qCreatedBy(id + "s30", EntityType.BODY), qCreatedBy(id + "s31", EntityType.BODY), qCreatedBy(id + "s32", EntityType.BODY), qCreatedBy(id + "s33", EntityType.BODY), qCreatedBy(id + "s34", EntityType.BODY), qCreatedBy(id + "s35", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s36", { "bottomCenter" : vector(-16, 13, -72) * millimeter, "topCenter" : vector(-16, 13, -65.6) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s37", { "bottomCenter" : vector(-16, 56, -72) * millimeter, "topCenter" : vector(-16, 56, -65.6) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s38", { "bottomCenter" : vector(48, 13, -72) * millimeter, "topCenter" : vector(48, 13, -65.6) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s39", { "bottomCenter" : vector(48, 56, -72) * millimeter, "topCenter" : vector(48, 56, -65.6) * millimeter, "radius" : 1.52 * millimeter });
        fCuboid(context, id + "s40", { "corner1" : vector(28, 40, -62) * millimeter, "corner2" : vector(43, 51, -54) * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s36", EntityType.BODY), qCreatedBy(id + "s37", EntityType.BODY), qCreatedBy(id + "s38", EntityType.BODY), qCreatedBy(id + "s39", EntityType.BODY), qCreatedBy(id + "s40", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Power tray | terminal and fuse seats" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Deck" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Two closed lever seats and inline fuse cradle. Confirm clip retention, cable route and access with the panel out." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("PLA | bulk reference", 1.24 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.08627451, 0.517647059, 0.533333333) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(-15, 15.5, -55) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector(19, 15.5, -55) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector(0, -1.6, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "floorThickness" : 2.4 * millimeter, "clipDepth" : 5 * millimeter });
