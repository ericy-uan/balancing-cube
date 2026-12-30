FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Single printed frame proposed. Outer rails set the contact planes. Thread reservations require inserts or a validated tapping process.
annotation { "Feature Type Name" : "Frame | twelve contact rails" }
export const cubeFrame = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Panel recess depth" }
        isLength(definition.seatDepth, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Opening between backing ledges" }
        isLength(definition.aperture, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Face pocket width" }
        isLength(definition.panelPocket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const seatDepth = definition.seatDepth / millimeter;
        const aperture = definition.aperture / millimeter;
        const panelPocket = definition.panelPocket / millimeter;
        const stock = qNthElement(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), 0);
        opTransform(context, id + "s2", { "bodies" : stock, "transform" : transform(vector(0, 0, -75) * millimeter) });
        fCuboid(context, id + "s3", { "corner1" : vector((-((panelPocket) / 2)), (-((panelPocket) / 2)), (-((panelPocket) / 2))) * millimeter, "corner2" : vector(((panelPocket) / 2), ((panelPocket) / 2), ((panelPocket) / 2)) * millimeter });
        fCuboid(context, id + "s4", { "corner1" : vector((-((panelPocket) / 2)), (-((panelPocket) / 2)), -76) * millimeter, "corner2" : vector(((panelPocket) / 2), ((panelPocket) / 2), ((seatDepth) + -75)) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-58.5, -58.5, -65.9) * millimeter, "topCenter" : vector(-58.5, -58.5, -72) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(-58.5, 58.5, -65.9) * millimeter, "topCenter" : vector(-58.5, 58.5, -72) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(58.5, -58.5, -65.9) * millimeter, "topCenter" : vector(58.5, -58.5, -72) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(58.5, 58.5, -65.9) * millimeter, "topCenter" : vector(58.5, 58.5, -72) * millimeter, "radius" : 1.52 * millimeter });
        fCuboid(context, id + "s9", { "corner1" : vector((-((panelPocket) / 2)), (-((panelPocket) / 2)), (75 - (seatDepth))) * millimeter, "corner2" : vector(((panelPocket) / 2), ((panelPocket) / 2), 76) * millimeter });
        fCuboid(context, id + "s10", { "corner1" : vector((-((aperture) / 2)), -53, -76) * millimeter, "corner2" : vector(((aperture) / 2), 53, 76) * millimeter });
        fCuboid(context, id + "s11", { "corner1" : vector(-53, (-((aperture) / 2)), -76) * millimeter, "corner2" : vector(53, ((aperture) / 2), 76) * millimeter });
        fCylinder(context, id + "s12", { "bottomCenter" : vector(-58.5, -58.5, 65.9) * millimeter, "topCenter" : vector(-58.5, -58.5, 72) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s13", { "bottomCenter" : vector(-58.5, 58.5, 65.9) * millimeter, "topCenter" : vector(-58.5, 58.5, 72) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s14", { "bottomCenter" : vector(58.5, -58.5, 65.9) * millimeter, "topCenter" : vector(58.5, -58.5, 72) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s15", { "bottomCenter" : vector(58.5, 58.5, 65.9) * millimeter, "topCenter" : vector(58.5, 58.5, 72) * millimeter, "radius" : 1.52 * millimeter });
        fCuboid(context, id + "s16", { "corner1" : vector(-76, (-((panelPocket) / 2)), (-((panelPocket) / 2))) * millimeter, "corner2" : vector(((seatDepth) + -75), ((panelPocket) / 2), ((panelPocket) / 2)) * millimeter });
        fCylinder(context, id + "s17", { "bottomCenter" : vector(-65.9, -58.5, -58.5) * millimeter, "topCenter" : vector(-72, -58.5, -58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s18", { "bottomCenter" : vector(-65.9, -58.5, 58.5) * millimeter, "topCenter" : vector(-72, -58.5, 58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s19", { "bottomCenter" : vector(-65.9, 58.5, -58.5) * millimeter, "topCenter" : vector(-72, 58.5, -58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s20", { "bottomCenter" : vector(-65.9, 58.5, 58.5) * millimeter, "topCenter" : vector(-72, 58.5, 58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCuboid(context, id + "s21", { "corner1" : vector((75 - (seatDepth)), (-((panelPocket) / 2)), (-((panelPocket) / 2))) * millimeter, "corner2" : vector(76, ((panelPocket) / 2), ((panelPocket) / 2)) * millimeter });
        fCuboid(context, id + "s22", { "corner1" : vector(-76, (-((aperture) / 2)), -53) * millimeter, "corner2" : vector(76, ((aperture) / 2), 53) * millimeter });
        fCuboid(context, id + "s23", { "corner1" : vector(-76, -53, (-((aperture) / 2))) * millimeter, "corner2" : vector(76, 53, ((aperture) / 2)) * millimeter });
        fCylinder(context, id + "s24", { "bottomCenter" : vector(65.9, -58.5, -58.5) * millimeter, "topCenter" : vector(72, -58.5, -58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s25", { "bottomCenter" : vector(65.9, -58.5, 58.5) * millimeter, "topCenter" : vector(72, -58.5, 58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s26", { "bottomCenter" : vector(65.9, 58.5, -58.5) * millimeter, "topCenter" : vector(72, 58.5, -58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s27", { "bottomCenter" : vector(65.9, 58.5, 58.5) * millimeter, "topCenter" : vector(72, 58.5, 58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCuboid(context, id + "s28", { "corner1" : vector((-((panelPocket) / 2)), -76, (-((panelPocket) / 2))) * millimeter, "corner2" : vector(((panelPocket) / 2), ((seatDepth) + -75), ((panelPocket) / 2)) * millimeter });
        fCylinder(context, id + "s29", { "bottomCenter" : vector(-58.5, -65.9, -58.5) * millimeter, "topCenter" : vector(-58.5, -72, -58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s30", { "bottomCenter" : vector(58.5, -65.9, -58.5) * millimeter, "topCenter" : vector(58.5, -72, -58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s31", { "bottomCenter" : vector(-58.5, -65.9, 58.5) * millimeter, "topCenter" : vector(-58.5, -72, 58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s32", { "bottomCenter" : vector(58.5, -65.9, 58.5) * millimeter, "topCenter" : vector(58.5, -72, 58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCuboid(context, id + "s33", { "corner1" : vector((-((panelPocket) / 2)), (75 - (seatDepth)), (-((panelPocket) / 2))) * millimeter, "corner2" : vector(((panelPocket) / 2), 76, ((panelPocket) / 2)) * millimeter });
        fCuboid(context, id + "s34", { "corner1" : vector(-53, -76, (-((aperture) / 2))) * millimeter, "corner2" : vector(53, 76, ((aperture) / 2)) * millimeter });
        fCuboid(context, id + "s35", { "corner1" : vector((-((aperture) / 2)), -76, -53) * millimeter, "corner2" : vector(((aperture) / 2), 76, 53) * millimeter });
        fCylinder(context, id + "s36", { "bottomCenter" : vector(-58.5, 65.9, -58.5) * millimeter, "topCenter" : vector(-58.5, 72, -58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s37", { "bottomCenter" : vector(58.5, 65.9, -58.5) * millimeter, "topCenter" : vector(58.5, 72, -58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s38", { "bottomCenter" : vector(-58.5, 65.9, 58.5) * millimeter, "topCenter" : vector(-58.5, 72, 58.5) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s39", { "bottomCenter" : vector(58.5, 65.9, 58.5) * millimeter, "topCenter" : vector(58.5, 72, 58.5) * millimeter, "radius" : 1.52 * millimeter });
        opBoolean(context, id + "s1", { "targets" : stock, "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY), qCreatedBy(id + "s20", EntityType.BODY), qCreatedBy(id + "s21", EntityType.BODY), qCreatedBy(id + "s22", EntityType.BODY), qCreatedBy(id + "s23", EntityType.BODY), qCreatedBy(id + "s24", EntityType.BODY), qCreatedBy(id + "s25", EntityType.BODY), qCreatedBy(id + "s26", EntityType.BODY), qCreatedBy(id + "s27", EntityType.BODY), qCreatedBy(id + "s28", EntityType.BODY), qCreatedBy(id + "s29", EntityType.BODY), qCreatedBy(id + "s30", EntityType.BODY), qCreatedBy(id + "s31", EntityType.BODY), qCreatedBy(id + "s32", EntityType.BODY), qCreatedBy(id + "s33", EntityType.BODY), qCreatedBy(id + "s34", EntityType.BODY), qCreatedBy(id + "s35", EntityType.BODY), qCreatedBy(id + "s36", EntityType.BODY), qCreatedBy(id + "s37", EntityType.BODY), qCreatedBy(id + "s38", EntityType.BODY), qCreatedBy(id + "s39", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = stock;
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Frame | twelve contact rails" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Frame" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Single printed frame proposed. Outer rails set the contact planes. Thread reservations require inserts or a validated tapping process." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("PLA | bulk reference", 1.24 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.090196078, 0.207843137, 0.258823529) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(-6, -6, 53) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(53, -6, -6) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector(-6, 53, -6) * millimeter, vector(0, 0, 1), vector(0, 1, 0)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, -71.5) * millimeter, vector(1, 0, 0), vector(0, 0, -1)) });
        opMateConnector(context, id + "mc4", { "owner" : finished, "coordSystem" : coordSystem(vector(-71.5, 0, 0) * millimeter, vector(0, 1, 0), vector(-1, 0, 0)) });
        opMateConnector(context, id + "mc5", { "owner" : finished, "coordSystem" : coordSystem(vector(0, -71.5, 0) * millimeter, vector(0, 0, 1), vector(0, -1, 0)) });
        opMateConnector(context, id + "mc6", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "seatDepth" : 3.5 * millimeter, "aperture" : 125.6 * millimeter, "panelPocket" : 133 * millimeter });

// Transparent polycarbonate face proposal with flush fasteners. Verify impact, edge distance, preload and local bearing stresses.
annotation { "Feature Type Name" : "Window | recessed drive face" }
export const cubeWindow = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Window thickness" }
        isLength(definition.thickness, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const thickness = definition.thickness / millimeter;
        fCuboid(context, id + "s3", { "corner1" : vector(-56, -60, 71.5) * millimeter, "corner2" : vector(68, 72, ((thickness) + 71.5)) * millimeter });
        fCuboid(context, id + "s4", { "corner1" : vector(-60, -56, 71.5) * millimeter, "corner2" : vector(72, 68, ((thickness) + 71.5)) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-56, -56, 71.5) * millimeter, "topCenter" : vector(-56, -56, ((thickness) + 71.5)) * millimeter, "radius" : 4 * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(-56, 68, 71.5) * millimeter, "topCenter" : vector(-56, 68, ((thickness) + 71.5)) * millimeter, "radius" : 4 * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(68, -56, 71.5) * millimeter, "topCenter" : vector(68, -56, ((thickness) + 71.5)) * millimeter, "radius" : 4 * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(68, 68, 71.5) * millimeter, "topCenter" : vector(68, 68, ((thickness) + 71.5)) * millimeter, "radius" : 4 * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(-52.5, -52.5, 71.3) * millimeter, "topCenter" : vector(-52.5, -52.5, (((thickness) + 71.5) + 0.1)) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s11", { "bottomCenter" : vector(-52.5, -52.5, (((thickness) + 71.5) - 1.55)) * millimeter, "topCenter" : vector(-52.5, -52.5, (((thickness) + 71.5) + 0.1)) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s9", { "tools" : qUnion([qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s13", { "bottomCenter" : vector(-52.5, 64.5, 71.3) * millimeter, "topCenter" : vector(-52.5, 64.5, (((thickness) + 71.5) + 0.1)) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s14", { "bottomCenter" : vector(-52.5, 64.5, (((thickness) + 71.5) - 1.55)) * millimeter, "topCenter" : vector(-52.5, 64.5, (((thickness) + 71.5) + 0.1)) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s12", { "tools" : qUnion([qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s16", { "bottomCenter" : vector(64.5, -52.5, 71.3) * millimeter, "topCenter" : vector(64.5, -52.5, (((thickness) + 71.5) + 0.1)) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s17", { "bottomCenter" : vector(64.5, -52.5, (((thickness) + 71.5) - 1.55)) * millimeter, "topCenter" : vector(64.5, -52.5, (((thickness) + 71.5) + 0.1)) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s15", { "tools" : qUnion([qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s19", { "bottomCenter" : vector(64.5, 64.5, 71.3) * millimeter, "topCenter" : vector(64.5, 64.5, (((thickness) + 71.5) + 0.1)) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s20", { "bottomCenter" : vector(64.5, 64.5, (((thickness) + 71.5) - 1.55)) * millimeter, "topCenter" : vector(64.5, 64.5, (((thickness) + 71.5) + 0.1)) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s18", { "tools" : qUnion([qCreatedBy(id + "s19", EntityType.BODY), qCreatedBy(id + "s20", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s22", { "bottomCenter" : vector(-42.5, -42.5, 71.3) * millimeter, "topCenter" : vector(-42.5, -42.5, (((thickness) + 71.5) + 0.1)) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s23", { "bottomCenter" : vector(-42.5, -42.5, (((thickness) + 71.5) - 1.55)) * millimeter, "topCenter" : vector(-42.5, -42.5, (((thickness) + 71.5) + 0.1)) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s21", { "tools" : qUnion([qCreatedBy(id + "s22", EntityType.BODY), qCreatedBy(id + "s23", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s25", { "bottomCenter" : vector(-42.5, 42.5, 71.3) * millimeter, "topCenter" : vector(-42.5, 42.5, (((thickness) + 71.5) + 0.1)) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s26", { "bottomCenter" : vector(-42.5, 42.5, (((thickness) + 71.5) - 1.55)) * millimeter, "topCenter" : vector(-42.5, 42.5, (((thickness) + 71.5) + 0.1)) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s24", { "tools" : qUnion([qCreatedBy(id + "s25", EntityType.BODY), qCreatedBy(id + "s26", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s28", { "bottomCenter" : vector(42.5, -42.5, 71.3) * millimeter, "topCenter" : vector(42.5, -42.5, (((thickness) + 71.5) + 0.1)) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s29", { "bottomCenter" : vector(42.5, -42.5, (((thickness) + 71.5) - 1.55)) * millimeter, "topCenter" : vector(42.5, -42.5, (((thickness) + 71.5) + 0.1)) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s27", { "tools" : qUnion([qCreatedBy(id + "s28", EntityType.BODY), qCreatedBy(id + "s29", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s31", { "bottomCenter" : vector(42.5, 42.5, 71.3) * millimeter, "topCenter" : vector(42.5, 42.5, (((thickness) + 71.5) + 0.1)) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s32", { "bottomCenter" : vector(42.5, 42.5, (((thickness) + 71.5) - 1.55)) * millimeter, "topCenter" : vector(42.5, 42.5, (((thickness) + 71.5) + 0.1)) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s30", { "tools" : qUnion([qCreatedBy(id + "s31", EntityType.BODY), qCreatedBy(id + "s32", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY), qCreatedBy(id + "s22", EntityType.BODY), qCreatedBy(id + "s25", EntityType.BODY), qCreatedBy(id + "s28", EntityType.BODY), qCreatedBy(id + "s31", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Window | recessed drive face" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Window" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Transparent polycarbonate face proposal with flush fasteners. Verify impact, edge distance, preload and local bearing stresses." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Polycarbonate | guard candidate", 1.2 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.717647059, 0.854901961, 0.91372549, 0.258823529) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 53) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(-52.5, -52.5, ((thickness) + 71.5)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector(-52.5, 64.5, ((thickness) + 71.5)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector(64.5, -52.5, ((thickness) + 71.5)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc4", { "owner" : finished, "coordSystem" : coordSystem(vector(64.5, 64.5, ((thickness) + 71.5)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc5", { "owner" : finished, "coordSystem" : coordSystem(vector(-42.5, -42.5, ((thickness) + 71.5)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc6", { "owner" : finished, "coordSystem" : coordSystem(vector(-42.5, 42.5, ((thickness) + 71.5)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc7", { "owner" : finished, "coordSystem" : coordSystem(vector(42.5, -42.5, ((thickness) + 71.5)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc8", { "owner" : finished, "coordSystem" : coordSystem(vector(42.5, 42.5, ((thickness) + 71.5)) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc9", { "owner" : finished, "coordSystem" : coordSystem(vector(-42.5, -42.5, 53) * millimeter, vector(1, 0, 0), vector(0, 0, -1)) });
        opMateConnector(context, id + "mc10", { "owner" : finished, "coordSystem" : coordSystem(vector(-42.5, 42.5, 53) * millimeter, vector(1, 0, 0), vector(0, 0, -1)) });
        opMateConnector(context, id + "mc11", { "owner" : finished, "coordSystem" : coordSystem(vector(42.5, -42.5, 53) * millimeter, vector(1, 0, 0), vector(0, 0, -1)) });
        opMateConnector(context, id + "mc12", { "owner" : finished, "coordSystem" : coordSystem(vector(42.5, 42.5, 53) * millimeter, vector(1, 0, 0), vector(0, 0, -1)) });
    }, { "thickness" : 3 * millimeter });
