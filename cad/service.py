"""Conservative straight removal paths in the installed design, all dimensions in mm."""
import json
import cadquery as cq
from assembly import installed, location, PARTS
from geometry import ROOT, brep
from interference import bounds, overlap

def additive(node):
    if node[0] == 'D':
        yield from additive(node[1])
    elif node[0] == 'U':
        for child in node[1:]:
            yield from additive(child)
    else:
        yield node

def verify():
    parts = installed()
    instances = {p.ref: p for p in parts}
    shapes = {p.ref: p.shape() for p in parts}
    limits = {ref: bounds(s) for ref, s in shapes.items()}

    def hits(tool, excluded):
        extent = bounds(tool)
        return [ref for ref, s in shapes.items() if ref not in excluded
                and overlap(extent, limits[ref])
                and sum(v.Volume() for v in tool.intersect(s).Solids()) > 1e-5]

    # Model the tool nose outside each head, not the handle, driver engagement or approach angle.
    accessible = 0
    for p in parts:
        if 'Cover bolt' not in p.ref and ' / Corner ' not in p.ref and ' / Lug ' not in p.ref:
            continue
        axis = p.mat[:3, 2]
        face = p.mat[:3, :3] @ PARTS[p.key].connectors[0][0] + p.mat[:3, 3]
        assert face @ axis > 74
        tool = cq.Solid.makeCylinder(2, 25, tuple(face + axis * .11), tuple(axis))
        obstacles = hits(tool, {p.ref})
        assert not obstacles, (p.ref, obstacles)
        accessible += 1
    assert accessible == 48

    removed = set()
    paths = {}
    for name, axis, items in [
        ('RearCover', 1, set()),
        ('LogicCover', 0, {'Tray', 'Board'}),
        ('PowerCover', 2, {'Cradle', 'Battery', 'Strap', 'Deck', 'Switch', 'SwitchNut',
                           'Holder', 'Fuse', 'Plug', 'Wago', 'Feed', 'Fused', 'Return', 'Switched'})
    ]:
        if name == 'LogicCover':
            # Assumes access through the rear, unplugged controller leads and loose wires stowed clear.
            removed.update(['LeadX', 'LeadY', 'LeadZ', 'Plus', 'Minus'])
        # The four corner screws are removed first. Tray screws remain on their panel.
        corners = {f'{name} bolt {i:02}' for i in range(1, 5)}
        assert corners <= shapes.keys()
        removed.update(corners)
        moving = [p.ref for p in parts if (p.ref.startswith(name) or p.key in items)
                  and p.ref not in removed]
        removed.update(moving)
        boxes = []
        for ref in moving:
            if ref in {'Tray', 'Board', 'Deck', 'Holder', 'Fused'}:
                # Bound additive primitives separately. Holes only remove material.
                pose = location(instances[ref].mat)
                boxes.extend((ref, bounds(brep(item).moved(pose)))
                             for item in additive(PARTS[ref].solid))
            elif ref == 'PowerCover':
                # Separate the narrow switch well from the broad face at the seat plane.
                for lo, hi in [(-80, -71.5), (-71.5, 80)]:
                    clip = cq.Solid.makeBox(160, 160, hi-lo, (-80, -80, lo))
                    boxes.append((ref, bounds(shapes[ref].intersect(clip))))
            else:
                boxes.append((ref, limits[ref].copy()))
        stroke = max(b[1, axis] for _, b in boxes) + 80
        for ref, b in boxes:
            b[0, axis] -= stroke
            swept = cq.Solid.makeBox(*(b[1] - b[0]), tuple(b[0]))
            obstacles = hits(swept, removed)
            assert not obstacles, (ref, obstacles)
        paths[name] = dict(direction='-' + 'XYZ'[axis], travel_mm=round(float(stroke), 3),
                           moving=moving, swept_boxes=len(boxes))
    assert set(shapes) - removed == {'Frame'} | {p.ref for p in parts if ' / ' in p.ref}
    return dict(external_driver_paths=accessible, driver_diameter_mm=4, driver_reach_mm=25,
                assumptions=['Nominal rigid geometry. No position or manufacturing allowances.',
                             'Remove four corner screws before withdrawing each panel in listed order.',
                             'After rear access, assume all three motor looms and both board leads stowed clear.',
                             'Wire disconnection, human access and tool handle clearance remain unverified.'],
                panel_paths=paths)

if __name__ == '__main__':
    report = verify()
    (ROOT / 'cad' / 'service.json').write_text(json.dumps(report, indent=2)+'\n', encoding='utf8')
    print(report['external_driver_paths'], 'driver paths')
    for key, path in report['panel_paths'].items():
        print(key, path['direction'], path['travel_mm'], 'mm')
