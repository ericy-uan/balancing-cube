FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// BC-150 | downstream revision. Suppression restores the original countersunk wheel.
// Local Z is the shaft axis. This feature never selects the separate wheel at the origin.
function annularTool(context is Context, id is Id, r, bottom, top)
{
    fCylinder(context, id + "outer", { "bottomCenter" : vector(0,0,bottom) * millimeter,
        "topCenter" : vector(0,0,top) * millimeter, "radius" : r });
    fCylinder(context, id + "inner", { "bottomCenter" : vector(0,0,bottom-1) * millimeter,
        "topCenter" : vector(0,0,top+1) * millimeter, "radius" : 20.5 * millimeter });
    const sleeve = qCreatedBy(id + "outer", EntityType.BODY);
    opBoolean(context, id + "cut", { "targets" : sleeve, "tools" : qCreatedBy(id + "inner", EntityType.BODY),
        "operationType" : BooleanOperationType.SUBTRACTION });
    return sleeve;
}

function spokeProfile(context is Context, id is Id, x, z, w, t)
{
    const radial = vector(cos(30 * degree), sin(30 * degree), 0);
    const tangent = vector(-radial[1], radial[0], 0);
    var sketch = newSketchOnPlane(context, id, { "sketchPlane" :
        plane(radial * x + vector(0,0,1) * z, radial, tangent) });
    skEllipse(sketch, "section", { "center" : vector(0,0) * millimeter, "majorAxis" : vector(1,0),
        "majorRadius" : w/2, "minorRadius" : t/2 });
    skSolve(sketch);
    return qSketchRegion(id);
}

function blendRoots(context is Context, id is Id, wheel, r, radius, count)
{
    var roots = [];
    for (var edge in evaluateQuery(context, qOwnedByBody(wheel, EntityType.EDGE)))
    {
        const p = evEdgeTangentLine(context, { "edge" : edge, "parameter" : 0.5 }).origin;
        const rho = norm(vector(p[0],p[1]));
        if (abs(rho-r) < 0.001 * millimeter && p[2] > 60.51 * millimeter &&
            p[2] < 69.49 * millimeter && (r > 30 * millimeter || abs(p[2]-65.5*millimeter) > 0.001 * millimeter))
            roots = append(roots, edge);
    }
    if (size(roots) < count)
        throw regenError("Missing spoke intersections. Check blank and profile.");
    opFillet(context, id, { "entities" : qUnion(roots), "radius" : radius,
        "tangentPropagation" : true, "allowEdgeOverflow" : false });
}

annotation { "Feature Type Name" : "BC-150 | Biconvex wheel" }
export const bcLens = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Spokes (3, 4, 5, 6 or 8)" }
        isInteger(definition.count, { (unitless) : [3, 5, 8] } as IntegerBoundSpec);
        annotation { "Name" : "Rim inside radius" }
        isLength(definition.ri, { (millimeter) : [39, 40.25, 43] } as LengthBoundSpec);
        annotation { "Name" : "Width at X19" }
        isLength(definition.wa, { (millimeter) : [5.4, 6.8, 6.8] } as LengthBoundSpec);
        annotation { "Name" : "Thickness at X19" }
        isLength(definition.ta, { (millimeter) : [2.4, 2.7, 2.7] } as LengthBoundSpec);
        annotation { "Name" : "Width at rim radius + 1" }
        isLength(definition.wb, { (millimeter) : [9, 11.25, 11.25] } as LengthBoundSpec);
        annotation { "Name" : "Thickness at rim radius + 1" }
        isLength(definition.tb, { (millimeter) : [3.3, 4.4, 4.4] } as LengthBoundSpec);
        annotation { "Name" : "Hub blend" }
        isLength(definition.hubR, { (millimeter) : [0.85, 0.85, 1] } as LengthBoundSpec);
        annotation { "Name" : "Rim blend" }
        isLength(definition.rimR, { (millimeter) : [1.5, 1.6, 1.7] } as LengthBoundSpec);
    }
    {
        const wheel = qContainsPoint(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID), vector(0,47,64) * millimeter);
        if (size(evaluateQuery(context, wheel)) != 1 ||
            abs(evVolume(context, { "entities" : wheel }) / millimeter^3 - 32538.60635) > 0.1)
            throw regenError("Expected the installed BC-150 countersunk blank. Check upstream geometry.");
        if (definition.count == 7)
            throw regenError("Choose a study count.");
        for (var index = 0; index <= 24; index += 1)
        {
            const u = index/24;
            const w = (1-u) * definition.wa + u * definition.wb;
            const t = (1-u) * definition.ta + u * definition.tb;
            if (t*t/(2*w) < 0.5 * millimeter)
                throw regenError("The rounded nose would fall below the 0.50 mm design target.");
        }
        const insert = annularTool(context, id + "restore", 42.25 * millimeter, 60.5, 69.5);
        opBoolean(context, id + "blank", { "tools" : qUnion([wheel,insert]),
            "operationType" : BooleanOperationType.UNION });
        const voidTool = annularTool(context, id + "relief", definition.ri, 59, 71);
        const inner = spokeProfile(context, id + "inner", 19 * millimeter, 63 * millimeter, definition.wa, definition.ta);
        const outer = spokeProfile(context, id + "outer", definition.ri + millimeter, 64.5 * millimeter, definition.wb, definition.tb);
        const edgeA = qAdjacent(inner, AdjacencyType.EDGE, EntityType.EDGE);
        const edgeB = qAdjacent(outer, AdjacencyType.EDGE, EntityType.EDGE);
        // Match the four ellipse extremities explicitly. Free seams twist when the centres rise.
        var links = [];
        for (var station in [0,0.25,0.5,0.75])
            links = append(links, { "connectionEntities" : qUnion([edgeA,edgeB]),
                "connectionEdges" : [edgeA,edgeB], "connectionEdgeParameters" : [station,station] });
        opLoft(context, id + "arm", { "profileSubqueries" : [inner,outer], "bodyType" : ToolBodyType.SOLID,
            "connections" : links, "connectionsArcLengthParameterization" : false });
        opDeleteBodies(context, id + "cleanup", { "entities" : qUnion([qCreatedBy(id + "inner",EntityType.BODY),
            qCreatedBy(id + "outer",EntityType.BODY)]) });
        var rotations = [];
        var names = [];
        for (var k = 1; k < definition.count; k += 1)
        {
            rotations = append(rotations, rotationAround(line(vector(0,0,0) * millimeter, vector(0,0,1)),
                360 * degree * k / definition.count));
            names = append(names, "arm" ~ k);
        }
        const first = qCreatedBy(id + "arm", EntityType.BODY);
        opPattern(context, id + "pattern", { "entities" : first, "transforms" : rotations, "instanceNames" : names });
        opBoolean(context, id + "retain", { "targets" : voidTool,
            "tools" : qUnion([first, qCreatedBy(id + "pattern", EntityType.BODY)]),
            "operationType" : BooleanOperationType.SUBTRACTION });
        opBoolean(context, id + "pocket", { "targets" : wheel, "tools" : voidTool,
            "operationType" : BooleanOperationType.SUBTRACTION });
        blendRoots(context, id + "hubBlend", wheel, 20.5 * millimeter, definition.hubR, definition.count);
        blendRoots(context, id + "rimBlend", wheel, definition.ri, definition.rimR, definition.count);
        setProperty(context, { "entities" : wheel, "propertyType" : PropertyType.NAME,
            "value" : "Rotor | " ~ definition.count ~ " biconvex spokes" });
        setProperty(context, { "entities" : wheel, "propertyType" : PropertyType.PART_NUMBER, "value" : "BC-Rotor-R1" });
        setProperty(context, { "entities" : wheel, "propertyType" : PropertyType.DESCRIPTION,
            "value" : "6061-T6 design review only. Balance, retention, operating limits and containment unresolved." });
        setProperty(context, { "entities" : wheel, "propertyType" : PropertyType.MATERIAL,
            "value" : material("Aluminium 6061-T6 | candidate", 2.7 * gram / centimeter ^ 3) });
    }, { "count" : 5, "ri" : 40.25 * millimeter, "wa" : 6.8 * millimeter, "ta" : 2.7 * millimeter,
        "wb" : 11.25 * millimeter, "tb" : 4.4 * millimeter, "hubR" : 0.85 * millimeter, "rimR" : 1.6 * millimeter });
