FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// ISO 10642 envelope with ideal maximum cone. Check installed head and thread engagement.
annotation { "Feature Type Name" : "M3 x 6 | countersunk" }
export const cubeCS6 = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Length including head" }
        isLength(definition.overall, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Maximum ideal cone" }
        isLength(definition.headOD, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const overall = definition.overall / millimeter;
        const headOD = definition.headOD / millimeter;
        fCylinder(context, id + "s3", { "bottomCenter" : vector(0, 0, ((((headOD) / 2) - 3.25) - (overall))) * millimeter, "topCenter" : vector(0, 0, -1.6) * millimeter, "radius" : 1.5 * millimeter });
        fCone(context, id + "s4", { "bottomCenter" : vector(0, 0, -1.75) * millimeter, "topCenter" : vector(0, 0, (((headOD) / 2) - 3.25)) * millimeter, "bottomRadius" : 1.5 * millimeter, "topRadius" : ((headOD) / 2) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        var profile5 = newSketchOnPlane(context, id + "p5", { "sketchPlane" : plane(vector(0, 0, ((((headOD) / 2) - 3.25) - 1.1)) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) });
        skPolyline(profile5, "boundary", { "points" : [vector(1.154700538, 0) * millimeter, vector(0.577350269, 1) * millimeter, vector(-0.577350269, 1) * millimeter, vector(-1.154700538, 0) * millimeter, vector(-0.577350269, -1) * millimeter, vector(0.577350269, -1) * millimeter, vector(1.154700538, 0) * millimeter] });
        skSolve(profile5);
        opExtrude(context, id + "s5", { "entities" : qSketchRegion(id + "p5"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : (((((headOD) / 2) - 3.25) + 1) - ((((headOD) / 2) - 3.25) - 1.1)) * millimeter });
        opDeleteBodies(context, id + "clean5", { "entities" : qCreatedBy(id + "p5", EntityType.BODY) });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s5", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "M3 × 6 | countersunk" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-CS6" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "ISO 10642 envelope with ideal maximum cone. Check installed head and thread engagement." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Steel | nominal", 7.85 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.537254902, 0.611764706, 0.658823529) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "overall" : 6 * millimeter, "headOD" : 6.72 * millimeter });

// ISO 10642 envelope with ideal maximum cone. Check installed head and thread engagement.
annotation { "Feature Type Name" : "M3 x 8 | countersunk" }
export const cubeCS8 = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Length including head" }
        isLength(definition.overall, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Maximum ideal cone" }
        isLength(definition.headOD, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const overall = definition.overall / millimeter;
        const headOD = definition.headOD / millimeter;
        fCylinder(context, id + "s3", { "bottomCenter" : vector(10, 0, ((((headOD) / 2) - 3.25) - (overall))) * millimeter, "topCenter" : vector(10, 0, -1.6) * millimeter, "radius" : 1.5 * millimeter });
        fCone(context, id + "s4", { "bottomCenter" : vector(10, 0, -1.75) * millimeter, "topCenter" : vector(10, 0, (((headOD) / 2) - 3.25)) * millimeter, "bottomRadius" : 1.5 * millimeter, "topRadius" : ((headOD) / 2) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        var profile5 = newSketchOnPlane(context, id + "p5", { "sketchPlane" : plane(vector(0, 0, ((((headOD) / 2) - 3.25) - 1.1)) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) });
        skPolyline(profile5, "boundary", { "points" : [vector(11.154700538, 0) * millimeter, vector(10.577350269, 1) * millimeter, vector(9.422649731, 1) * millimeter, vector(8.845299462, 0) * millimeter, vector(9.422649731, -1) * millimeter, vector(10.577350269, -1) * millimeter, vector(11.154700538, 0) * millimeter] });
        skSolve(profile5);
        opExtrude(context, id + "s5", { "entities" : qSketchRegion(id + "p5"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : (((((headOD) / 2) - 3.25) + 1) - ((((headOD) / 2) - 3.25) - 1.1)) * millimeter });
        opDeleteBodies(context, id + "clean5", { "entities" : qCreatedBy(id + "p5", EntityType.BODY) });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s5", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "M3 × 8 | countersunk" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-CS8" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "ISO 10642 envelope with ideal maximum cone. Check installed head and thread engagement." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Steel | nominal", 7.85 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.537254902, 0.611764706, 0.658823529) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(10, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "overall" : 8 * millimeter, "headOD" : 6.72 * millimeter });

// ISO 10642 envelope with ideal maximum cone. Check installed head and thread engagement.
annotation { "Feature Type Name" : "M3 x 25 | countersunk" }
export const cubeCS25 = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Length including head" }
        isLength(definition.overall, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Maximum ideal cone" }
        isLength(definition.headOD, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const overall = definition.overall / millimeter;
        const headOD = definition.headOD / millimeter;
        fCylinder(context, id + "s3", { "bottomCenter" : vector(20, 0, ((((headOD) / 2) - 3.25) - (overall))) * millimeter, "topCenter" : vector(20, 0, -1.6) * millimeter, "radius" : 1.5 * millimeter });
        fCone(context, id + "s4", { "bottomCenter" : vector(20, 0, -1.75) * millimeter, "topCenter" : vector(20, 0, (((headOD) / 2) - 3.25)) * millimeter, "bottomRadius" : 1.5 * millimeter, "topRadius" : ((headOD) / 2) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        var profile5 = newSketchOnPlane(context, id + "p5", { "sketchPlane" : plane(vector(0, 0, ((((headOD) / 2) - 3.25) - 1.1)) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) });
        skPolyline(profile5, "boundary", { "points" : [vector(21.154700538, 0) * millimeter, vector(20.577350269, 1) * millimeter, vector(19.422649731, 1) * millimeter, vector(18.845299462, 0) * millimeter, vector(19.422649731, -1) * millimeter, vector(20.577350269, -1) * millimeter, vector(21.154700538, 0) * millimeter] });
        skSolve(profile5);
        opExtrude(context, id + "s5", { "entities" : qSketchRegion(id + "p5"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : (((((headOD) / 2) - 3.25) + 1) - ((((headOD) / 2) - 3.25) - 1.1)) * millimeter });
        opDeleteBodies(context, id + "clean5", { "entities" : qCreatedBy(id + "p5", EntityType.BODY) });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s5", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "M3 × 25 | countersunk" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-CS25" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "ISO 10642 envelope with ideal maximum cone. Check installed head and thread engagement." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Steel | nominal", 7.85 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.537254902, 0.611764706, 0.658823529) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(20, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "overall" : 25 * millimeter, "headOD" : 6.72 * millimeter });

// DIN 934 space claim. Screw and nut use a small radial gap in place of threads.
annotation { "Feature Type Name" : "M3 | hex nut 5.5 AF" }
export const cubeNut = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Width across flats" }
        isLength(definition.across, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Height" }
        isLength(definition.height, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const across = definition.across / millimeter;
        const height = definition.height / millimeter;
        var profile2 = newSketchOnPlane(context, id + "p2", { "sketchPlane" : plane(vector(0, 0, 0) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) });
        skPolyline(profile2, "boundary", { "points" : [vector(((((across) / 1.732050808) * 1) + 30), (((across) / 1.732050808) * 0)) * millimeter, vector(((((across) / 1.732050808) * 0.5) + 30), (((across) / 1.732050808) * 0.866025404)) * millimeter, vector(((((across) / 1.732050808) * -0.5) + 30), (((across) / 1.732050808) * 0.866025404)) * millimeter, vector(((((across) / 1.732050808) * -1) + 30), (((across) / 1.732050808) * 0)) * millimeter, vector(((((across) / 1.732050808) * -0.5) + 30), (((across) / 1.732050808) * -0.866025404)) * millimeter, vector(((((across) / 1.732050808) * 0.5) + 30), (((across) / 1.732050808) * -0.866025404)) * millimeter, vector(((((across) / 1.732050808) * 1) + 30), (((across) / 1.732050808) * 0)) * millimeter] });
        skSolve(profile2);
        opExtrude(context, id + "s2", { "entities" : qSketchRegion(id + "p2"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : ((height) - 0) * millimeter });
        opDeleteBodies(context, id + "clean2", { "entities" : qCreatedBy(id + "p2", EntityType.BODY) });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(30, 0, -1) * millimeter, "topCenter" : vector(30, 0, ((height) + 1)) * millimeter, "radius" : 1.52 * millimeter });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s2", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "M3 | hex nut 5.5 AF" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Nut" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "DIN 934 space claim. Screw and nut use a small radial gap in place of threads." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Steel | nominal", 7.85 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.564705882, 0.643137255, 0.68627451) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(30, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "across" : 5.5 * millimeter, "height" : 2.4 * millimeter });

// ISO 4762 socket cap envelope. Confirm the split hub can close and be balanced before use.
annotation { "Feature Type Name" : "M3 x 10 | clamp cap screw" }
export const cubeCap = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Length below head" }
        isLength(definition.reach, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Head diameter" }
        isLength(definition.headDia, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const reach = definition.reach / millimeter;
        const headDia = definition.headDia / millimeter;
        fCylinder(context, id + "s3", { "bottomCenter" : vector(40, 0, (-(reach))) * millimeter, "topCenter" : vector(40, 0, 0.2) * millimeter, "radius" : 1.5 * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(40, 0, 0) * millimeter, "topCenter" : vector(40, 0, 3) * millimeter, "radius" : ((headDia) / 2) * millimeter });
        opBoolean(context, id + "s2", { "tools" : qUnion([qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        var profile5 = newSketchOnPlane(context, id + "p5", { "sketchPlane" : plane(vector(0, 0, 1.5) * millimeter, vector(0, 0, 1), vector(1, 0, 0)) });
        skPolyline(profile5, "boundary", { "points" : [vector(41.443375673, 0) * millimeter, vector(40.721687836, 1.25) * millimeter, vector(39.278312164, 1.25) * millimeter, vector(38.556624327, 0) * millimeter, vector(39.278312164, -1.25) * millimeter, vector(40.721687836, -1.25) * millimeter, vector(41.443375673, 0) * millimeter] });
        skSolve(profile5);
        opExtrude(context, id + "s5", { "entities" : qSketchRegion(id + "p5"), "direction" : vector(0, 0, 1), "endBound" : BoundingType.BLIND, "endDepth" : 2.5 * millimeter });
        opDeleteBodies(context, id + "clean5", { "entities" : qCreatedBy(id + "p5", EntityType.BODY) });
        opBoolean(context, id + "s1", { "targets" : qCreatedBy(id + "s3", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s5", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        const finished = qCreatedBy(id + "s3", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "M3 × 10 | clamp cap screw" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Cap" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "ISO 4762 socket cap envelope. Confirm the split hub can close and be balanced before use." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Steel | nominal", 7.85 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.254901961, 0.329411765, 0.384313725) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(40, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "reach" : 10 * millimeter, "headDia" : 5.5 * millimeter });
