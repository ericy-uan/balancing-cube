FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Standard family case. The mass estimate excludes the separate shaft. Check the 24 V variant and safe screw engagement.
annotation { "Feature Type Name" : "BM50 | housing / 24 V provisional" }
export const cubeMotor = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "M3 pitch circle | verify" }
        isLength(definition.mountPitch, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Width including socket | verify" }
        isLength(definition.socketReach, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Thread reservation only" }
        isLength(definition.tapDepth, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Rear projection" }
        isLength(definition.bossDepth, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const mountPitch = definition.mountPitch / millimeter;
        const socketReach = definition.socketReach / millimeter;
        const tapDepth = definition.tapDepth / millimeter;
        const bossDepth = definition.bossDepth / millimeter;
        const stock = qNthElement(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), 0);
        opTransform(context, id + "s3", { "bodies" : stock, "transform" : transform(vector(0, 0, 25.6) * millimeter) });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(0, 0, (25.6 - (bossDepth))) * millimeter, "topCenter" : vector(0, 0, 25.8) * millimeter, "radius" : 7 * millimeter });
        fCuboid(context, id + "s5", { "corner1" : vector(19, -9, 46.5) * millimeter, "corner2" : vector(((socketReach) - 24), 9, 51.5) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([stock, qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(0, 0, 35.2) * millimeter, "topCenter" : vector(0, 0, 35.7) * millimeter, "radius" : 25 * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(0, 0, 34.2) * millimeter, "topCenter" : vector(0, 0, 36.7) * millimeter, "radius" : 23 * millimeter });
        opBoolean(context, id + "s6", { "targets" : qCreatedBy(id + "s7", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s8", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(0, 0, 43.8) * millimeter, "topCenter" : vector(0, 0, 44.5) * millimeter, "radius" : 25 * millimeter });
        fCylinder(context, id + "s11", { "bottomCenter" : vector(0, 0, 42.8) * millimeter, "topCenter" : vector(0, 0, 45.5) * millimeter, "radius" : 23.3 * millimeter });
        opBoolean(context, id + "s9", { "targets" : qCreatedBy(id + "s10", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s11", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        fCuboid(context, id + "s12", { "corner1" : vector((((socketReach) - 24) - 3), -8, 47.25) * millimeter, "corner2" : vector((((socketReach) - 24) + 1), 8, 50.75) * millimeter });
        fCylinder(context, id + "s13", { "bottomCenter" : vector((((mountPitch) / 2) * -1), (((mountPitch) / 2) * 0), (53 - (tapDepth))) * millimeter, "topCenter" : vector((((mountPitch) / 2) * -1), (((mountPitch) / 2) * 0), 54) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s14", { "bottomCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * -0.866025404), (53 - (tapDepth))) * millimeter, "topCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * -0.866025404), 54) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s15", { "bottomCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * 0.866025404), (53 - (tapDepth))) * millimeter, "topCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * 0.866025404), 54) * millimeter, "radius" : 1.52 * millimeter });
        fCone(context, id + "s16", { "bottomCenter" : vector(-12.5, 0, 51.8) * millimeter, "topCenter" : vector(-12.5, 0, 53.2) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.1 * millimeter });
        fCone(context, id + "s17", { "bottomCenter" : vector(6.25, -10.82531755, 51.8) * millimeter, "topCenter" : vector(6.25, -10.82531755, 53.2) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.1 * millimeter });
        fCone(context, id + "s18", { "bottomCenter" : vector(6.25, 10.82531755, 51.8) * millimeter, "topCenter" : vector(6.25, 10.82531755, 53.2) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.1 * millimeter });
        fCylinder(context, id + "s19", { "bottomCenter" : vector(0, 0, 52.1) * millimeter, "topCenter" : vector(0, 0, 54) * millimeter, "radius" : 3.16 * millimeter });
        opBoolean(context, id + "s1", { "targets" : stock, "tools" : qUnion([qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = stock;
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "BM50 | housing · 24 V provisional" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Motor" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Standard family case. The mass estimate excludes the separate shaft. Check the 24 V variant and safe screw engagement." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Aluminium 6061-T6 | candidate", 2.7 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.160784314, 0.223529412, 0.278431373) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MASS_OVERRIDE, "value" : 170.781673945 * gram });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 53) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "mountPitch" : 41 * millimeter, "socketReach" : 49.8 * millimeter, "tapDepth" : 4.5 * millimeter, "bossDepth" : 1.2 * millimeter });

// Nominal steel shaft. The undimensioned D-flat, fillet, end form and allowable loads require inspection.
annotation { "Feature Type Name" : "BM50 | output shaft / verify flat" }
export const cubeShaft = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Shaft diameter" }
        isLength(definition.shaftDia, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Projection from face" }
        isLength(definition.projection, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const shaftDia = definition.shaftDia / millimeter;
        const projection = definition.projection / millimeter;
        fCylinder(context, id + "s1", { "bottomCenter" : vector(0, 0, 53) * millimeter, "topCenter" : vector(0, 0, ((projection) + 53)) * millimeter, "radius" : ((shaftDia) / 2) * millimeter });
        const finished = qCreatedBy(id + "s1", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "BM50 | output shaft · verify flat" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Shaft" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Nominal steel shaft. The undimensioned D-flat, fillet, end form and allowable loads require inspection." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Steel | nominal", 7.85 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.709803922, 0.760784314, 0.780392157) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 53) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "shaftDia" : 6 * millimeter, "projection" : 14.5 * millimeter });

// Candidate 6061-T6 blank. Concentric relief with six equal windows. Review stress, finish, balance and containment before manufacture.
annotation { "Feature Type Name" : "Rotor | six-window CNC wheel" }
export const cubeRotor = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Rim inner diameter" }
        isLength(definition.pocketDiameter, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Hub clearance diameter" }
        isLength(definition.pilotClear, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Web window diameter" }
        isLength(definition.windowBore, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Interface pitch circle" }
        isLength(definition.boltPitch, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Web window pitch circle" }
        isLength(definition.windowPitch, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const pocketDiameter = definition.pocketDiameter / millimeter;
        const pilotClear = definition.pilotClear / millimeter;
        const windowBore = definition.windowBore / millimeter;
        const boltPitch = definition.boltPitch / millimeter;
        const windowPitch = definition.windowPitch / millimeter;
        const stock = qNthElement(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), 0);
        opTransform(context, id + "s2", { "bodies" : stock, "transform" : transform(vector(0, 0, 60.5) * millimeter) });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(0, 0, 59) * millimeter, "topCenter" : vector(0, 0, 71) * millimeter, "radius" : ((pilotClear) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(0, 0, 59.5) * millimeter, "topCenter" : vector(0, 0, 62.5) * millimeter, "radius" : ((pocketDiameter) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(0, 0, 58.5) * millimeter, "topCenter" : vector(0, 0, 63.5) * millimeter, "radius" : 20.5 * millimeter });
        opBoolean(context, id + "s4", { "targets" : qCreatedBy(id + "s5", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s6", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(0, 0, 65.5) * millimeter, "topCenter" : vector(0, 0, 71) * millimeter, "radius" : ((pocketDiameter) / 2) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector((((windowPitch) / 2) * 0.866025404), (((windowPitch) / 2) * 0.5), 59) * millimeter, "topCenter" : vector((((windowPitch) / 2) * 0.866025404), (((windowPitch) / 2) * 0.5), 71) * millimeter, "radius" : ((windowBore) / 2) * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector((((windowPitch) / 2) * 0), (((windowPitch) / 2) * 1), 59) * millimeter, "topCenter" : vector((((windowPitch) / 2) * 0), (((windowPitch) / 2) * 1), 71) * millimeter, "radius" : ((windowBore) / 2) * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector((((windowPitch) / 2) * -0.866025404), (((windowPitch) / 2) * 0.5), 59) * millimeter, "topCenter" : vector((((windowPitch) / 2) * -0.866025404), (((windowPitch) / 2) * 0.5), 71) * millimeter, "radius" : ((windowBore) / 2) * millimeter });
        fCylinder(context, id + "s11", { "bottomCenter" : vector((((windowPitch) / 2) * -0.866025404), (((windowPitch) / 2) * -0.5), 59) * millimeter, "topCenter" : vector((((windowPitch) / 2) * -0.866025404), (((windowPitch) / 2) * -0.5), 71) * millimeter, "radius" : ((windowBore) / 2) * millimeter });
        fCylinder(context, id + "s12", { "bottomCenter" : vector((((windowPitch) / 2) * -0), (((windowPitch) / 2) * -1), 59) * millimeter, "topCenter" : vector((((windowPitch) / 2) * -0), (((windowPitch) / 2) * -1), 71) * millimeter, "radius" : ((windowBore) / 2) * millimeter });
        fCylinder(context, id + "s13", { "bottomCenter" : vector((((windowPitch) / 2) * 0.866025404), (((windowPitch) / 2) * -0.5), 59) * millimeter, "topCenter" : vector((((windowPitch) / 2) * 0.866025404), (((windowPitch) / 2) * -0.5), 71) * millimeter, "radius" : ((windowBore) / 2) * millimeter });
        fCylinder(context, id + "s15", { "bottomCenter" : vector((((boltPitch) / 2) * 1), (((boltPitch) / 2) * 0), 60.3) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 1), (((boltPitch) / 2) * 0), 65.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s16", { "bottomCenter" : vector((((boltPitch) / 2) * 1), (((boltPitch) / 2) * 0), 63.95) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 1), (((boltPitch) / 2) * 0), 65.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s14", { "tools" : qUnion([qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s18", { "bottomCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * 0.866025404), 60.3) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * 0.866025404), 65.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s19", { "bottomCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * 0.866025404), 63.95) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * 0.866025404), 65.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s17", { "tools" : qUnion([qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s21", { "bottomCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * 0.866025404), 60.3) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * 0.866025404), 65.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s22", { "bottomCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * 0.866025404), 63.95) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * 0.866025404), 65.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s20", { "tools" : qUnion([qCreatedBy(id + "s21", EntityType.BODY), qCreatedBy(id + "s22", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s24", { "bottomCenter" : vector((((boltPitch) / 2) * -1), (((boltPitch) / 2) * 0), 60.3) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -1), (((boltPitch) / 2) * 0), 65.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s25", { "bottomCenter" : vector((((boltPitch) / 2) * -1), (((boltPitch) / 2) * 0), 63.95) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -1), (((boltPitch) / 2) * 0), 65.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s23", { "tools" : qUnion([qCreatedBy(id + "s24", EntityType.BODY), qCreatedBy(id + "s25", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s27", { "bottomCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * -0.866025404), 60.3) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * -0.866025404), 65.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s28", { "bottomCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * -0.866025404), 63.95) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * -0.866025404), 65.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s26", { "tools" : qUnion([qCreatedBy(id + "s27", EntityType.BODY), qCreatedBy(id + "s28", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s30", { "bottomCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * -0.866025404), 60.3) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * -0.866025404), 65.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s31", { "bottomCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * -0.866025404), 63.95) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * -0.866025404), 65.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s29", { "tools" : qUnion([qCreatedBy(id + "s30", EntityType.BODY), qCreatedBy(id + "s31", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s33", { "bottomCenter" : vector(0, 0, 68.8) * millimeter, "topCenter" : vector(0, 0, 70) * millimeter, "radius" : 51 * millimeter });
        fCone(context, id + "s34", { "bottomCenter" : vector(0, 0, 68.8) * millimeter, "topCenter" : vector(0, 0, 70) * millimeter, "bottomRadius" : 50.2 * millimeter, "topRadius" : 49 * millimeter });
        opBoolean(context, id + "s32", { "targets" : qCreatedBy(id + "s33", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s34", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        fCylinder(context, id + "s36", { "bottomCenter" : vector(0, 0, 60) * millimeter, "topCenter" : vector(0, 0, 61.2) * millimeter, "radius" : 51 * millimeter });
        fCone(context, id + "s37", { "bottomCenter" : vector(0, 0, 60) * millimeter, "topCenter" : vector(0, 0, 61.2) * millimeter, "bottomRadius" : 49 * millimeter, "topRadius" : 50.2 * millimeter });
        opBoolean(context, id + "s35", { "targets" : qCreatedBy(id + "s36", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s37", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        opBoolean(context, id + "s1", { "targets" : stock, "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s21", EntityType.BODY), qCreatedBy(id + "s24", EntityType.BODY), qCreatedBy(id + "s27", EntityType.BODY), qCreatedBy(id + "s30", EntityType.BODY), qCreatedBy(id + "s33", EntityType.BODY), qCreatedBy(id + "s36", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = stock;
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Rotor | six-window CNC wheel" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Rotor" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Candidate 6061-T6 blank. Concentric relief with six equal windows. Review stress, finish, balance and containment before manufacture." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Aluminium 6061-T6 | candidate", 2.7 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.717647059, 0.784313725, 0.819607843) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 53) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(15.5, 0, 65.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector(7.75, 13.423393762, 65.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector(-7.75, 13.423393762, 65.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc4", { "owner" : finished, "coordSystem" : coordSystem(vector(-15.5, 0, 65.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc5", { "owner" : finished, "coordSystem" : coordSystem(vector(-7.75, -13.423393762, 65.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc6", { "owner" : finished, "coordSystem" : coordSystem(vector(7.75, -13.423393762, 65.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "pocketDiameter" : 84 * millimeter, "pilotClear" : 24.2 * millimeter, "windowBore" : 18.4 * millimeter, "boltPitch" : 31 * millimeter, "windowPitch" : 62 * millimeter });

// Concept clamp. Bore fit, D-flat, hub slip capacity, bolt preload, residual imbalance and axial retention are unresolved.
annotation { "Feature Type Name" : "Split flange | provisional shaft clamp" }
export const cubeHub = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Nominal bore reservation" }
        isLength(definition.shaftHole, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Sleeve diameter" }
        isLength(definition.registerOD, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Rotor bolt pitch diameter" }
        isLength(definition.boltPitch, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Split width" }
        isLength(definition.slotWidth, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const shaftHole = definition.shaftHole / millimeter;
        const registerOD = definition.registerOD / millimeter;
        const boltPitch = definition.boltPitch / millimeter;
        const slotWidth = definition.slotWidth / millimeter;
        fCylinder(context, id + "s3", { "bottomCenter" : vector(0, 0, 57) * millimeter, "topCenter" : vector(0, 0, 60.5) * millimeter, "radius" : 18.5 * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(0, 0, 60) * millimeter, "topCenter" : vector(0, 0, 69.25) * millimeter, "radius" : ((registerOD) / 2) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(0, 0, 56) * millimeter, "topCenter" : vector(0, 0, 70) * millimeter, "radius" : ((shaftHole) / 2) * millimeter });
        fCuboid(context, id + "s6", { "corner1" : vector(((-(slotWidth)) / 2), 0, 56) * millimeter, "corner2" : vector(((slotWidth) / 2), 20, 70) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(-14, 7.2, 64) * millimeter, "topCenter" : vector(14, 7.2, 64) * millimeter, "radius" : 1.55 * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(3.5, 7.2, 64) * millimeter, "topCenter" : vector(14, 7.2, 64) * millimeter, "radius" : 2.95 * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector((((boltPitch) / 2) * 1), (((boltPitch) / 2) * 0), 56.8) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 1), (((boltPitch) / 2) * 0), 61) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * 0.866025404), 56.8) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * 0.866025404), 61) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s11", { "bottomCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * 0.866025404), 56.8) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * 0.866025404), 61) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s12", { "bottomCenter" : vector((((boltPitch) / 2) * -1), (((boltPitch) / 2) * 0), 56.8) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -1), (((boltPitch) / 2) * 0), 61) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s13", { "bottomCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * -0.866025404), 56.8) * millimeter, "topCenter" : vector((((boltPitch) / 2) * -0.5), (((boltPitch) / 2) * -0.866025404), 61) * millimeter, "radius" : 1.52 * millimeter });
        fCylinder(context, id + "s14", { "bottomCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * -0.866025404), 56.8) * millimeter, "topCenter" : vector((((boltPitch) / 2) * 0.5), (((boltPitch) / 2) * -0.866025404), 61) * millimeter, "radius" : 1.52 * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Split flange | provisional shaft clamp" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Hub" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Concept clamp. Bore fit, D-flat, hub slip capacity, bolt preload, residual imbalance and axial retention are unresolved." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Aluminium 6061-T6 | candidate", 2.7 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.870588235, 0.529411765, 0.258823529) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 53) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(3.5, 7.2, 64) * millimeter, vector(0, 1, 0), vector(1, 0, 0)) });
    }, { "shaftHole" : 6.05 * millimeter, "registerOD" : 23.6 * millimeter, "boltPitch" : 31 * millimeter, "slotWidth" : 0.8 * millimeter });

// Stationary back plate. M3 positions use the standard family illustration. Verify printed seats, screw depth and thermal behaviour.
annotation { "Feature Type Name" : "Stationary carrier | M3 x 3" }
export const cubeCarrier = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Motor bolt circle | verify" }
        isLength(definition.mountPitch, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Central opening" }
        isLength(definition.throat, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const mountPitch = definition.mountPitch / millimeter;
        const throat = definition.throat / millimeter;
        fCylinder(context, id + "s3", { "bottomCenter" : vector(0, 0, 53) * millimeter, "topCenter" : vector(0, 0, 56.5) * millimeter, "radius" : 55.5 * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-42.5, -42.5, 53) * millimeter, "topCenter" : vector(-42.5, -42.5, 56.5) * millimeter, "radius" : 6.5 * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-42.5, 42.5, 53) * millimeter, "topCenter" : vector(-42.5, 42.5, 56.5) * millimeter, "radius" : 6.5 * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(42.5, -42.5, 53) * millimeter, "topCenter" : vector(42.5, -42.5, 56.5) * millimeter, "radius" : 6.5 * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(42.5, 42.5, 53) * millimeter, "topCenter" : vector(42.5, 42.5, 56.5) * millimeter, "radius" : 6.5 * millimeter });
        fCuboid(context, id + "s8", { "corner1" : vector(-44.95, -44.95, 53) * millimeter, "corner2" : vector(-34.95, -34.95, 56.5) * millimeter });
        fCuboid(context, id + "s9", { "corner1" : vector(-44.95, 34.95, 53) * millimeter, "corner2" : vector(-34.95, 44.95, 56.5) * millimeter });
        fCuboid(context, id + "s10", { "corner1" : vector(34.95, -44.95, 53) * millimeter, "corner2" : vector(44.95, -34.95, 56.5) * millimeter });
        fCuboid(context, id + "s11", { "corner1" : vector(34.95, 34.95, 53) * millimeter, "corner2" : vector(44.95, 44.95, 56.5) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s12", { "bottomCenter" : vector(0, 0, 52) * millimeter, "topCenter" : vector(0, 0, 57) * millimeter, "radius" : ((throat) / 2) * millimeter });
        fCylinder(context, id + "s14", { "bottomCenter" : vector((((mountPitch) / 2) * -1), (((mountPitch) / 2) * 0), 52.8) * millimeter, "topCenter" : vector((((mountPitch) / 2) * -1), (((mountPitch) / 2) * 0), 56.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s15", { "bottomCenter" : vector((((mountPitch) / 2) * -1), (((mountPitch) / 2) * 0), 54.95) * millimeter, "topCenter" : vector((((mountPitch) / 2) * -1), (((mountPitch) / 2) * 0), 56.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s13", { "tools" : qUnion([qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s17", { "bottomCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * -0.866025404), 52.8) * millimeter, "topCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * -0.866025404), 56.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s18", { "bottomCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * -0.866025404), 54.95) * millimeter, "topCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * -0.866025404), 56.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s16", { "tools" : qUnion([qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s20", { "bottomCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * 0.866025404), 52.8) * millimeter, "topCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * 0.866025404), 56.6) * millimeter, "radius" : 1.7 * millimeter });
        fCone(context, id + "s21", { "bottomCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * 0.866025404), 54.95) * millimeter, "topCenter" : vector((((mountPitch) / 2) * 0.5), (((mountPitch) / 2) * 0.866025404), 56.6) * millimeter, "bottomRadius" : 1.7 * millimeter, "topRadius" : 3.35 * millimeter });
        opBoolean(context, id + "s19", { "tools" : qUnion([qCreatedBy(id + "s20", EntityType.BODY), qCreatedBy(id + "s21", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s22", { "bottomCenter" : vector(-42.5, -42.5, 52.8) * millimeter, "topCenter" : vector(-42.5, -42.5, 57) * millimeter, "radius" : 1.72 * millimeter });
        fCylinder(context, id + "s23", { "bottomCenter" : vector(-42.5, 42.5, 52.8) * millimeter, "topCenter" : vector(-42.5, 42.5, 57) * millimeter, "radius" : 1.72 * millimeter });
        fCylinder(context, id + "s24", { "bottomCenter" : vector(42.5, -42.5, 52.8) * millimeter, "topCenter" : vector(42.5, -42.5, 57) * millimeter, "radius" : 1.72 * millimeter });
        fCylinder(context, id + "s25", { "bottomCenter" : vector(42.5, 42.5, 52.8) * millimeter, "topCenter" : vector(42.5, 42.5, 57) * millimeter, "radius" : 1.72 * millimeter });
        fCylinder(context, id + "s26", { "bottomCenter" : vector(35.107422254, 14.541970416, 55.4) * millimeter, "topCenter" : vector(35.107422254, 14.541970416, 57) * millimeter, "radius" : 11 * millimeter });
        fCylinder(context, id + "s27", { "bottomCenter" : vector(14.541970416, 35.107422254, 55.4) * millimeter, "topCenter" : vector(14.541970416, 35.107422254, 57) * millimeter, "radius" : 11 * millimeter });
        fCylinder(context, id + "s28", { "bottomCenter" : vector(-14.541970416, 35.107422254, 55.4) * millimeter, "topCenter" : vector(-14.541970416, 35.107422254, 57) * millimeter, "radius" : 11 * millimeter });
        fCylinder(context, id + "s29", { "bottomCenter" : vector(-35.107422254, 14.541970416, 55.4) * millimeter, "topCenter" : vector(-35.107422254, 14.541970416, 57) * millimeter, "radius" : 11 * millimeter });
        fCylinder(context, id + "s30", { "bottomCenter" : vector(-35.107422254, -14.541970416, 55.4) * millimeter, "topCenter" : vector(-35.107422254, -14.541970416, 57) * millimeter, "radius" : 11 * millimeter });
        fCylinder(context, id + "s31", { "bottomCenter" : vector(-14.541970416, -35.107422254, 55.4) * millimeter, "topCenter" : vector(-14.541970416, -35.107422254, 57) * millimeter, "radius" : 11 * millimeter });
        fCylinder(context, id + "s32", { "bottomCenter" : vector(14.541970416, -35.107422254, 55.4) * millimeter, "topCenter" : vector(14.541970416, -35.107422254, 57) * millimeter, "radius" : 11 * millimeter });
        fCylinder(context, id + "s33", { "bottomCenter" : vector(35.107422254, -14.541970416, 55.4) * millimeter, "topCenter" : vector(35.107422254, -14.541970416, 57) * millimeter, "radius" : 11 * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s20", EntityType.BODY), qCreatedBy(id + "s22", EntityType.BODY), qCreatedBy(id + "s23", EntityType.BODY), qCreatedBy(id + "s24", EntityType.BODY), qCreatedBy(id + "s25", EntityType.BODY), qCreatedBy(id + "s26", EntityType.BODY), qCreatedBy(id + "s27", EntityType.BODY), qCreatedBy(id + "s28", EntityType.BODY), qCreatedBy(id + "s29", EntityType.BODY), qCreatedBy(id + "s30", EntityType.BODY), qCreatedBy(id + "s31", EntityType.BODY), qCreatedBy(id + "s32", EntityType.BODY), qCreatedBy(id + "s33", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Stationary carrier | M3 × 3" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Carrier" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Stationary back plate. M3 positions use the standard family illustration. Verify printed seats, screw depth and thermal behaviour." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("PLA | bulk reference", 1.24 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.105882353, 0.207843137, 0.254901961) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 53) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(-20.5, 0, 56.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc2", { "owner" : finished, "coordSystem" : coordSystem(vector(10.25, -17.753520782, 56.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc3", { "owner" : finished, "coordSystem" : coordSystem(vector(10.25, 17.753520782, 56.5) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "mountPitch" : 41 * millimeter, "throat" : 16 * millimeter });

// Proposed polycarbonate radial barrier and spacer. Containment, fragment impact and mounting strength require independent qualification.
annotation { "Feature Type Name" : "Shroud | continuous radial guard" }
export const cubeShield = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Guard inside diameter" }
        isLength(definition.shellBore, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Outer diameter before lugs" }
        isLength(definition.shellOD, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const shellBore = definition.shellBore / millimeter;
        const shellOD = definition.shellOD / millimeter;
        fCylinder(context, id + "s3", { "bottomCenter" : vector(0, 0, 56.5) * millimeter, "topCenter" : vector(0, 0, 71.5) * millimeter, "radius" : ((shellOD) / 2) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-42.5, -42.5, 56.5) * millimeter, "topCenter" : vector(-42.5, -42.5, 71.5) * millimeter, "radius" : 6.5 * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-42.5, 42.5, 56.5) * millimeter, "topCenter" : vector(-42.5, 42.5, 71.5) * millimeter, "radius" : 6.5 * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(42.5, -42.5, 56.5) * millimeter, "topCenter" : vector(42.5, -42.5, 71.5) * millimeter, "radius" : 6.5 * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(42.5, 42.5, 56.5) * millimeter, "topCenter" : vector(42.5, 42.5, 71.5) * millimeter, "radius" : 6.5 * millimeter });
        fCuboid(context, id + "s8", { "corner1" : vector(-44.95, -44.95, 56.5) * millimeter, "corner2" : vector(-34.95, -34.95, 71.5) * millimeter });
        fCuboid(context, id + "s9", { "corner1" : vector(-44.95, 34.95, 56.5) * millimeter, "corner2" : vector(-34.95, 44.95, 71.5) * millimeter });
        fCuboid(context, id + "s10", { "corner1" : vector(34.95, -44.95, 56.5) * millimeter, "corner2" : vector(44.95, -34.95, 71.5) * millimeter });
        fCuboid(context, id + "s11", { "corner1" : vector(34.95, 34.95, 56.5) * millimeter, "corner2" : vector(44.95, 44.95, 71.5) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        fCylinder(context, id + "s12", { "bottomCenter" : vector(0, 0, 56) * millimeter, "topCenter" : vector(0, 0, 72) * millimeter, "radius" : ((shellBore) / 2) * millimeter });
        fCylinder(context, id + "s13", { "bottomCenter" : vector(-42.5, -42.5, 56) * millimeter, "topCenter" : vector(-42.5, -42.5, 72) * millimeter, "radius" : 1.72 * millimeter });
        fCylinder(context, id + "s14", { "bottomCenter" : vector(-42.5, 42.5, 56) * millimeter, "topCenter" : vector(-42.5, 42.5, 72) * millimeter, "radius" : 1.72 * millimeter });
        fCylinder(context, id + "s15", { "bottomCenter" : vector(42.5, -42.5, 56) * millimeter, "topCenter" : vector(42.5, -42.5, 72) * millimeter, "radius" : 1.72 * millimeter });
        fCylinder(context, id + "s16", { "bottomCenter" : vector(42.5, 42.5, 56) * millimeter, "topCenter" : vector(42.5, 42.5, 72) * millimeter, "radius" : 1.72 * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Shroud | continuous radial guard" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Shield" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Proposed polycarbonate radial barrier and spacer. Containment, fragment impact and mounting strength require independent qualification." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Polycarbonate | guard candidate", 1.2 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.752941176, 0.470588235, 0.196078431) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 53) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "shellBore" : 107 * millimeter, "shellOD" : 113 * millimeter });
