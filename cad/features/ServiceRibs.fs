FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

// Inner coordinates u,v run along +Y,+Z on -X, +Z,+X on -Y, +X,+Y on -Z.
// Each feature only accepts one of the original BC-150 service covers.
// Suppress to restore the complete original part. No drive face is selected.
function panelXYZ(u, v, w, k)
{
    if (k == 1)
        return vector(w,u,v);
    if (k == 2)
        return vector(v,w,u);
    return vector(u,v,w);
}

function pocketCutter(context is Context, id is Id, k, cell, depth, corner, blend)
{
    const floorZ = -71.5 * millimeter - depth;
    const axis = panelXYZ(0,0,1,k);
    fCuboid(context, id + "blank", {
        "corner1" : panelXYZ(cell[0] * millimeter,cell[1] * millimeter,floorZ,k),
        "corner2" : panelXYZ(cell[2] * millimeter,cell[3] * millimeter,-70.5 * millimeter,k) });
    const body = qCreatedBy(id + "blank", EntityType.BODY);
    const edges = qOwnedByBody(body, EntityType.EDGE);
    var uprights = [];
    for (var edge in evaluateQuery(context, edges))
    {
        const line = evEdgeTangentLine(context, { "edge" : edge, "parameter" : 0.5 });
        if (abs(dot(line.direction,axis)) > 0.9999)
            uprights = append(uprights, edge);
    }
    if (size(uprights) != 4)
        throw regenError("The pocket blank has changed.");
    opFillet(context, id + "plan", { "entities" : qUnion(uprights), "radius" : corner });
    var roots = [];
    for (var edge in evaluateQuery(context, edges))
    {
        const p = evEdgeTangentLine(context, { "edge" : edge, "parameter" : 0.5 }).origin;
        if (abs(dot(p,axis) - floorZ) < 0.001 * millimeter)
            roots = append(roots, edge);
    }
    if (size(roots) != 8)
        throw regenError("The floor perimeter has changed.");
    opFillet(context, id + "blend", { "entities" : qUnion(roots), "radius" : blend, "tangentPropagation" : true });
    return body;
}

function ribbedPanel(context is Context, id is Id, definition is map, k, volume, cells, name, partNumber)
{
    const target = qContainsPoint(qBodyType(qEverything(EntityType.BODY), BodyType.SOLID),
        panelXYZ(0,64,-73,k) * millimeter);
    if (size(evaluateQuery(context, target)) != 1 ||
        abs(evVolume(context, { "entities" : target }) / millimeter ^ 3 - volume) > 0.1)
        throw regenError("Check the original BC-150 service panel and switch opening.");
    if (definition.root >= definition.depth)
        throw regenError("Reduce the floor blend below the pocket depth.");
    var cutters = [];
    for (var i = 0; i < size(cells); i += 1)
        cutters = append(cutters, pocketCutter(context, id + ("cell" ~ i), k, cells[i], definition.depth, definition.corner, definition.root));
    opBoolean(context, id + "relief", { "targets" : target, "tools" : qUnion(cutters),
        "operationType" : BooleanOperationType.SUBTRACTION });
    setProperty(context, { "entities" : target, "propertyType" : PropertyType.NAME, "value" : name });
    setProperty(context, { "entities" : target, "propertyType" : PropertyType.PART_NUMBER, "value" : partNumber });
    setProperty(context, { "entities" : target, "propertyType" : PropertyType.DESCRIPTION,
        "value" : "Exterior on bed. Confirm XY shrinkage, Z adhesion, flatness and mass by test. Keep the guards separate." });
    setProperty(context, { "entities" : target, "propertyType" : PropertyType.MATERIAL,
        "value" : material("ASA Aero | raw filament reference", 0.99 * gram / centimeter ^ 3) });
}

annotation { "Feature Type Name" : "BC-150 | Logic panel ribs" }
export const bcLogicRibs = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Depth from inside" }
        isLength(definition.depth, { (millimeter) : [1.2, 1.8, 1.8] } as LengthBoundSpec);
        annotation { "Name" : "Plan corners" }
        isLength(definition.corner, { (millimeter) : [2.5, 3, 4] } as LengthBoundSpec);
        annotation { "Name" : "Rib to floor radius" }
        isLength(definition.root, { (millimeter) : [0.6, 0.8, 1] } as LengthBoundSpec);
    }
    {
        ribbedPanel(context, id + "pockets", definition, 1, 49621.404117,
            [[24,20,36,38],[46,20,58,38],[-36,20,-24,38],[-58,20,-46,38]],
            "Port | ribbed instrument panel", "BC-Logic-R1");
    }, { "depth" : 1.8 * millimeter, "corner" : 3 * millimeter, "root" : 0.8 * millimeter });

annotation { "Feature Type Name" : "BC-150 | Rear panel ribs" }
export const bcRearRibs = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Depth from inside" }
        isLength(definition.depth, { (millimeter) : [1.2, 1.8, 1.8] } as LengthBoundSpec);
        annotation { "Name" : "Plan corners" }
        isLength(definition.corner, { (millimeter) : [2.5, 3, 4] } as LengthBoundSpec);
        annotation { "Name" : "Rib to floor radius" }
        isLength(definition.root, { (millimeter) : [0.6, 0.8, 1] } as LengthBoundSpec);
    }
    {
        ribbedPanel(context, id + "pockets", definition, 2, 46819.631277,
            [[24,-14,44,-3],[24,3,44,14],[-44,-14,-24,-3],[-44,3,-24,14]],
            "Rear | ribbed service panel", "BC-Rear-R1");
    }, { "depth" : 1.8 * millimeter, "corner" : 3 * millimeter, "root" : 0.8 * millimeter });

annotation { "Feature Type Name" : "BC-150 | Power panel ribs" }
export const bcPowerRibs = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Depth from inside" }
        isLength(definition.depth, { (millimeter) : [1.2, 1.8, 1.8] } as LengthBoundSpec);
        annotation { "Name" : "Plan corners" }
        isLength(definition.corner, { (millimeter) : [2.5, 3, 4] } as LengthBoundSpec);
        annotation { "Name" : "Rib to floor radius" }
        isLength(definition.root, { (millimeter) : [0.6, 0.8, 1] } as LengthBoundSpec);
    }
    {
        ribbedPanel(context, id + "pockets", definition, 0, 58403.021568,
            [[40,20,60,29],[40,35,60,44],[40,-46,60,-35],[40,-21,60,-10]],
            "Base | ribbed isolator panel", "BC-Power-R1");
    }, { "depth" : 1.8 * millimeter, "corner" : 3 * millimeter, "root" : 0.8 * millimeter });
