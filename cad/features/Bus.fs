FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "Holder | isolator input" }
export const cubeFused = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCylinder(context, id + "s2", { "bottomCenter" : vector(-16, 43.4, -49) * millimeter, "topCenter" : vector(-20.7, 43.4, -49) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(-20.7, 43.4, -49) * millimeter, "topCenter" : vector(-21, 44, -38) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-21, 44, -38) * millimeter, "topCenter" : vector(-23, 48.5, -33) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-23, 48.5, -33) * millimeter, "topCenter" : vector(-32, 48.5, -31) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(-32, 48.5, -31) * millimeter, "topCenter" : vector(-38, 48.5, -24) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(-38, 48.5, -24) * millimeter, "topCenter" : vector(-38, 48.5, -14) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(-38, 48.5, -14) * millimeter, "topCenter" : vector(-38, 45, -10) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(-38, 45, -10) * millimeter, "topCenter" : vector(-38, 40, -10) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(-38, 40, -10) * millimeter, "topCenter" : vector(-38, 38.5, -11.5) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s11", { "bottomCenter" : vector(-38, 38.5, -11.5) * millimeter, "topCenter" : vector(-38, 38.5, -13.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s12", { "center" : vector(-20.7, 43.4, -49) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s13", { "center" : vector(-21, 44, -38) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s14", { "center" : vector(-23, 48.5, -33) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s15", { "center" : vector(-32, 48.5, -31) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s16", { "center" : vector(-38, 48.5, -24) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s17", { "center" : vector(-38, 48.5, -14) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s18", { "center" : vector(-38, 45, -10) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s19", { "center" : vector(-38, 40, -10) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s20", { "center" : vector(-38, 38.5, -11.5) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY), qCreatedBy(id + "s20", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Holder | isolator input" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Fused" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.88627451, 0.349019608, 0.266666667) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 3.2 * millimeter });

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "Isolator output | positive junction" }
export const cubeSwitched = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCylinder(context, id + "s2", { "bottomCenter" : vector(-38, 22.5, -13.6) * millimeter, "topCenter" : vector(-38, 22.5, -9) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(-38, 22.5, -9) * millimeter, "topCenter" : vector(-34, 18, -7) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-34, 18, -7) * millimeter, "topCenter" : vector(-24, 12, -10) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-24, 12, -10) * millimeter, "topCenter" : vector(-15, 12.4, -11) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(-15, 12.4, -11) * millimeter, "topCenter" : vector(-11.7, 12.4, -15) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(-11.7, 12.4, -15) * millimeter, "topCenter" : vector(-11.7, 12.4, -49) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(-11.7, 12.4, -49) * millimeter, "topCenter" : vector(-11.7, 13.5, -51.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(-11.7, 13.5, -51.6) * millimeter, "topCenter" : vector(-11.7, 15.5, -51.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s10", { "center" : vector(-38, 22.5, -9) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s11", { "center" : vector(-34, 18, -7) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s12", { "center" : vector(-24, 12, -10) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s13", { "center" : vector(-15, 12.4, -11) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s14", { "center" : vector(-11.7, 12.4, -15) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s15", { "center" : vector(-11.7, 12.4, -49) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s16", { "center" : vector(-11.7, 13.5, -51.6) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Isolator output | positive junction" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Switched" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.803921569, 0.282352941, 0.270588235) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 2.8 * millimeter });

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "Pack return | negative junction" }
export const cubeReturn = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCylinder(context, id + "s2", { "bottomCenter" : vector(9, 17, -37) * millimeter, "topCenter" : vector(24, 17, -37) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(24, 17, -37) * millimeter, "topCenter" : vector(30, 13, -38) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(30, 13, -38) * millimeter, "topCenter" : vector(31, 8, -42) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(31, 8, -42) * millimeter, "topCenter" : vector(31, 7, -48) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(31, 7, -48) * millimeter, "topCenter" : vector(28.1, 10, -51.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(28.1, 10, -51.6) * millimeter, "topCenter" : vector(28.1, 15.5, -51.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s8", { "center" : vector(24, 17, -37) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s9", { "center" : vector(30, 13, -38) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s10", { "center" : vector(31, 8, -42) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s11", { "center" : vector(31, 7, -48) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s12", { "center" : vector(28.1, 10, -51.6) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Pack return | negative junction" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Return" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.152941176, 0.207843137, 0.254901961) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 2.8 * millimeter });

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "Positive junction | board supply" }
export const cubePlus = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCylinder(context, id + "s2", { "bottomCenter" : vector(-40, -35, 5) * millimeter, "topCenter" : vector(-35, -35, 5) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(-35, -35, 5) * millimeter, "topCenter" : vector(-28, -29, -4) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-28, -29, -4) * millimeter, "topCenter" : vector(-20, -15, -10) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-20, -15, -10) * millimeter, "topCenter" : vector(-10, -5, -11) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(-10, -5, -11) * millimeter, "topCenter" : vector(-5.9, 3, -12) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(-5.9, 3, -12) * millimeter, "topCenter" : vector(-5.9, 10, -14) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(-5.9, 10, -14) * millimeter, "topCenter" : vector(-5.9, 12.4, -18) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(-5.9, 12.4, -18) * millimeter, "topCenter" : vector(-5.9, 12.4, -49) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(-5.9, 12.4, -49) * millimeter, "topCenter" : vector(-5.9, 13.6, -51.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s11", { "bottomCenter" : vector(-5.9, 13.6, -51.6) * millimeter, "topCenter" : vector(-5.9, 15.5, -51.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s12", { "center" : vector(-35, -35, 5) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s13", { "center" : vector(-28, -29, -4) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s14", { "center" : vector(-20, -15, -10) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s15", { "center" : vector(-10, -5, -11) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s16", { "center" : vector(-5.9, 3, -12) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s17", { "center" : vector(-5.9, 10, -14) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s18", { "center" : vector(-5.9, 12.4, -18) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s19", { "center" : vector(-5.9, 12.4, -49) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s20", { "center" : vector(-5.9, 13.6, -51.6) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY), qCreatedBy(id + "s20", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Positive junction | board supply" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Plus" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.780392157, 0.278431373, 0.266666667) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 2.8 * millimeter });

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "Return junction | board return" }
export const cubeMinus = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCylinder(context, id + "s2", { "bottomCenter" : vector(-40, -29, 5) * millimeter, "topCenter" : vector(-35, -29, 5) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(-35, -29, 5) * millimeter, "topCenter" : vector(-25, -18, 1) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-25, -18, 1) * millimeter, "topCenter" : vector(-8, -6, 0) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-8, -6, 0) * millimeter, "topCenter" : vector(14, 2, -6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(14, 2, -6) * millimeter, "topCenter" : vector(22.3, 9, -12) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(22.3, 9, -12) * millimeter, "topCenter" : vector(22.3, 12.4, -18) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(22.3, 12.4, -18) * millimeter, "topCenter" : vector(22.3, 12.4, -49) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(22.3, 12.4, -49) * millimeter, "topCenter" : vector(22.3, 13.6, -51.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(22.3, 13.6, -51.6) * millimeter, "topCenter" : vector(22.3, 15.5, -51.6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s11", { "center" : vector(-35, -29, 5) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s12", { "center" : vector(-25, -18, 1) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s13", { "center" : vector(-8, -6, 0) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s14", { "center" : vector(14, 2, -6) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s15", { "center" : vector(22.3, 9, -12) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s16", { "center" : vector(22.3, 12.4, -18) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s17", { "center" : vector(22.3, 12.4, -49) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s18", { "center" : vector(22.3, 13.6, -51.6) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Return junction | board return" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Minus" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.149019608, 0.219607843, 0.294117647) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 2.8 * millimeter });
