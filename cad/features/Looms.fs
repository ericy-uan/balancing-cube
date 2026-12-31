FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "Z drive | seven-way loom" }
export const cubeLeadZ = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCuboid(context, id + "s2", { "corner1" : vector(17.8, -13.7, 47.4) * millimeter, "corner2" : vector(24, 1.7, 50.6) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(22, -6, 49) * millimeter, "topCenter" : vector(27, -6, 49) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(27, -6, 49) * millimeter, "topCenter" : vector(31, -10, 48) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(31, -10, 48) * millimeter, "topCenter" : vector(31, -28, 44) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(31, -28, 44) * millimeter, "topCenter" : vector(23, -36, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(23, -36, 40) * millimeter, "topCenter" : vector(-23, -36, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(-23, -36, 40) * millimeter, "topCenter" : vector(-32, -31.5, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(-32, -31.5, 40) * millimeter, "topCenter" : vector(-40, -31.5, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s11", { "center" : vector(27, -6, 49) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s12", { "center" : vector(31, -10, 48) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s13", { "center" : vector(31, -28, 44) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s14", { "center" : vector(23, -36, 40) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s15", { "center" : vector(-23, -36, 40) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s16", { "center" : vector(-32, -31.5, 40) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s3", { "tools" : qUnion([qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Z drive | seven-way loom" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-LeadZ" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.101960784, 0.549019608, 0.670588235) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 4 * millimeter });

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "X drive | seven-way loom" }
export const cubeLeadX = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCuboid(context, id + "s2", { "corner1" : vector(47.4, 17.8, -13.7) * millimeter, "corner2" : vector(50.6, 24, 1.7) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(49, 22, -6) * millimeter, "topCenter" : vector(49, 29, -6) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(49, 29, -6) * millimeter, "topCenter" : vector(46, 34, 0) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(46, 34, 0) * millimeter, "topCenter" : vector(42, 34, 19) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(42, 34, 19) * millimeter, "topCenter" : vector(34, 29, 28) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(34, 29, 28) * millimeter, "topCenter" : vector(22, 24, 32) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s9", { "bottomCenter" : vector(22, 24, 32) * millimeter, "topCenter" : vector(-18, 24, 32) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s10", { "bottomCenter" : vector(-18, 24, 32) * millimeter, "topCenter" : vector(-26, 21, 36) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s11", { "bottomCenter" : vector(-26, 21, 36) * millimeter, "topCenter" : vector(-33, 10.5, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s12", { "bottomCenter" : vector(-33, 10.5, 40) * millimeter, "topCenter" : vector(-40, 10.5, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s13", { "center" : vector(49, 29, -6) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s14", { "center" : vector(46, 34, 0) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s15", { "center" : vector(42, 34, 19) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s16", { "center" : vector(34, 29, 28) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s17", { "center" : vector(22, 24, 32) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s18", { "center" : vector(-18, 24, 32) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s19", { "center" : vector(-26, 21, 36) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s20", { "center" : vector(-33, 10.5, 40) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s3", { "tools" : qUnion([qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY), qCreatedBy(id + "s13", EntityType.BODY), qCreatedBy(id + "s14", EntityType.BODY), qCreatedBy(id + "s15", EntityType.BODY), qCreatedBy(id + "s16", EntityType.BODY), qCreatedBy(id + "s17", EntityType.BODY), qCreatedBy(id + "s18", EntityType.BODY), qCreatedBy(id + "s19", EntityType.BODY), qCreatedBy(id + "s20", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "X drive | seven-way loom" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-LeadX" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.894117647, 0.603921569, 0.254901961) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 4 * millimeter });

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "Y drive | seven-way loom" }
export const cubeLeadY = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCuboid(context, id + "s2", { "corner1" : vector(-13.7, 47.4, 17.8) * millimeter, "corner2" : vector(1.7, 50.6, 24) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(-6, 49, 22) * millimeter, "topCenter" : vector(-6, 49, 28) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(-6, 49, 28) * millimeter, "topCenter" : vector(-13, 47, 35) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(-13, 47, 35) * millimeter, "topCenter" : vector(-26, 39, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(-26, 39, 40) * millimeter, "topCenter" : vector(-34, 31.5, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s8", { "bottomCenter" : vector(-34, 31.5, 40) * millimeter, "topCenter" : vector(-40, 31.5, 40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s9", { "center" : vector(-6, 49, 28) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s10", { "center" : vector(-13, 47, 35) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s11", { "center" : vector(-26, 39, 40) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s12", { "center" : vector(-34, 31.5, 40) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s3", { "tools" : qUnion([qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Y drive | seven-way loom" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-LeadY" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.682352941, 0.439215686, 0.850980392) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 4 * millimeter });

// DC 5.5 x 2.1 system. Assumed right-angle overmould and strain relief. Verify insertion depth, taper, polarity and current.
annotation { "Feature Type Name" : "Battery | barrel plug allowance" }
export const cubePlug = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed barrel diameter" }
        isLength(definition.barrelOD, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed insertion depth" }
        isLength(definition.insertion, NONNEGATIVE_LENGTH_BOUNDS);
        annotation { "Name" : "Assumed overmould width" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const barrelOD = definition.barrelOD / millimeter;
        const insertion = definition.insertion / millimeter;
        const jacket = definition.jacket / millimeter;
        fCuboid(context, id + "s2", { "corner1" : vector((4 - ((jacket) / 2)), 9.1, -42) * millimeter, "corner2" : vector((((jacket) / 2) + 4), 25, -32) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(4, (9.1 - (insertion)), -37) * millimeter, "topCenter" : vector(4, 10, -37) * millimeter, "radius" : ((barrelOD) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(4, (9 - (insertion)), -37) * millimeter, "topCenter" : vector(4, 10.1, -37) * millimeter, "radius" : 1.05 * millimeter });
        opBoolean(context, id + "s3", { "targets" : qCreatedBy(id + "s4", EntityType.BODY), "tools" : qUnion([qCreatedBy(id + "s5", EntityType.BODY)]), "operationType" : BooleanOperationType.SUBTRACTION });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Battery | barrel plug allowance" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Plug" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "DC 5.5 x 2.1 system. Assumed right-angle overmould and strain relief. Verify insertion depth, taper, polarity and current." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("ABS | housing proxy", 1.05 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.223529412, 0.274509804, 0.317647059) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
        opMateConnector(context, id + "mc1", { "owner" : finished, "coordSystem" : coordSystem(vector(4, 9.1, -37) * millimeter, vector(0, 0, 1), vector(0, 1, 0)) });
    }, { "barrelOD" : 5.4 * millimeter, "insertion" : 8 * millimeter, "jacket" : 10 * millimeter });

// Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings.
annotation { "Feature Type Name" : "Pack feed | holder input" }
export const cubeFeed = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Assumed outside diameter" }
        isLength(definition.jacket, NONNEGATIVE_LENGTH_BOUNDS);
    }
    {
        const jacket = definition.jacket / millimeter;
        fCylinder(context, id + "s2", { "bottomCenter" : vector(9, 22, -37) * millimeter, "topCenter" : vector(36, 22, -37) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s3", { "bottomCenter" : vector(36, 22, -37) * millimeter, "topCenter" : vector(43, 26, -40) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s4", { "bottomCenter" : vector(43, 26, -40) * millimeter, "topCenter" : vector(46, 33, -45) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s5", { "bottomCenter" : vector(46, 33, -45) * millimeter, "topCenter" : vector(46, 39, -48) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s6", { "bottomCenter" : vector(46, 39, -48) * millimeter, "topCenter" : vector(43, 43.4, -49) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fCylinder(context, id + "s7", { "bottomCenter" : vector(43, 43.4, -49) * millimeter, "topCenter" : vector(40, 43.4, -49) * millimeter, "radius" : ((jacket) / 2) * millimeter });
        fEllipsoid(context, id + "s8", { "center" : vector(36, 22, -37) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s9", { "center" : vector(43, 26, -40) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s10", { "center" : vector(46, 33, -45) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s11", { "center" : vector(46, 39, -48) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        fEllipsoid(context, id + "s12", { "center" : vector(43, 43.4, -49) * millimeter, "radius" : vector(((jacket) / 2), ((jacket) / 2), ((jacket) / 2)) * millimeter });
        opBoolean(context, id + "s1", { "tools" : qUnion([qCreatedBy(id + "s2", EntityType.BODY), qCreatedBy(id + "s3", EntityType.BODY), qCreatedBy(id + "s4", EntityType.BODY), qCreatedBy(id + "s5", EntityType.BODY), qCreatedBy(id + "s6", EntityType.BODY), qCreatedBy(id + "s7", EntityType.BODY), qCreatedBy(id + "s8", EntityType.BODY), qCreatedBy(id + "s9", EntityType.BODY), qCreatedBy(id + "s10", EntityType.BODY), qCreatedBy(id + "s11", EntityType.BODY), qCreatedBy(id + "s12", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
        const finished = qCreatedBy(id + "s2", EntityType.BODY);
        if (size(evaluateQuery(context, finished)) != 1) throw regenError("Expected one finished body");
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.NAME, "value" : "Pack feed | holder input" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Feed" });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.DESCRIPTION, "value" : "Assumed insulated route. Corners show space allocation only. Verify actual end bodies, bend radius, slack, restraint, polarity and ratings." });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.MATERIAL, "value" : material("Insulated harness | effective estimate", 2.35 * gram / centimeter ^ 3) });
        setProperty(context, { "entities" : finished, "propertyType" : PropertyType.APPEARANCE, "value" : color(0.725490196, 0.2, 0.203921569) });
        opMateConnector(context, id + "mc0", { "owner" : finished, "coordSystem" : coordSystem(vector(0, 0, 0) * millimeter, vector(1, 0, 0), vector(0, 0, 1)) });
    }, { "jacket" : 3.2 * millimeter });
