"""Generate the design BOM from the same occurrence list as STEP and simulation."""
from collections import Counter
import csv
import json

from assembly import PARTS, installed
from geometry import ROOT, MATERIALS
from harness import ROUTES

# Keep purchasing boundaries explicit for parts split at a revolute joint or cable end.
NOTES = {
    'Motor': 'M|Driver and encoder included. 174 g family estimate less the modeled shaft. Check 24 V unit.',
    'Shaft': 'M|Included in motor. Check flat, runout, projection and retention.',
    'Rotor': 'W|CNC candidate. Require stress, balance, speed and containment qualification.',
    'Hub': 'H|Check fit, retention, torque transmission and clamp imbalance.',
    'Carrier': 'MT|Check tapped depth, plug clocking and drive access.',
    'Frame': 'FR|One frame. Verify build process, joint strength and contact geometry.',
    'Shield': 'G|Guard concept. No containment rating.',
    'Window': 'G|Removable guard face. No containment rating.',
    'LogicCover RearCover PowerCover': 'PA|Removable. Check attachment and service paths.',
    'CS6': 'HW|Motor seats. Verify permitted intrusion into case.',
    'CS8': 'HW|18 rotor, 12 drive corner and 24 service panel screws. Joint specifications open.',
    'CS25 Nut': 'HW|Drive lugs. Verify thread engagement and locking.',
    'Cap': 'HW|Rotating hub clamp. Check preload and balance.',
    'Board': 'C|Includes assumed plug space. Advertised mass. Measure outline, sockets, IMU axes and holes.',
    'Battery': 'BT|Kit candidate. Verify case, port, polarity and pack label.',
    'Cradle Strap': 'TR|Check clearance and non-crushing retention with actual pack.',
    'Deck Tray': 'TR|Check attachment, electrical separation and component retention.',
    'Wago': 'J|One positive and one return. Verify lever access and termination.',
    'Switch': 'SW|Provisional. Verify DC load type, interruption and fault conditions.',
    'SwitchNut': 'SW|Panel hardware allowance. Check supply with switch.',
    'Holder': 'F|Includes two leads represented separately by Feed and Fused.',
    'Fuse': 'F|5 A candidate only. Fault interruption and coordination unresolved.',
    'LeadX LeadY LeadZ': 'WH|Supplied lead reference. Check end fittings, slack, gauge and bend radius.',
    'Plug': 'PW|Right-angle allowance. Verify mating and strain relief.',
    'Feed Fused': 'PW|Holder lead path. Allow for termination and excess cable.',
    'Switched Return Plus Minus': 'PW|Routing allowance. Verify gauge, insulation, termination and slack.'
}
OFFBOARD = [
    ('CH', 'External charger', 'Offboard kit accessory'),
    ('AUX', 'ESP32-WROOM board', 'Optional wireless board excluded'),
    ('DC', 'DearRoad 5 V converter', 'No confirmed auxiliary load')
]

def generate():
    directory = ROOT / 'cad'
    report = json.loads((directory / 'mass.json').read_text(encoding='utf8'))
    elements = json.loads((directory / 'onshape.json').read_text(encoding='utf8'))['elements']
    studios = {int(e['name'][:2]): e['url'] for e in elements.values() if e['kind'] == 'PARTSTUDIO'}
    counts = Counter(inst.key for inst in installed())
    notes = {key: note.split('|') for keys, note in NOTES.items() for key in keys.split()}
    grams = report['component_g']
    assert counts.keys() == notes.keys() == grams.keys()
    assert sum(counts.values()) == report['count'] == 138
    assert abs(sum(q * grams[k] for k, q in counts.items()) - report['total']['kg'] * 1000) < .0001
    assert counts['CS8'] == 18 + 12 + 24
    assert abs(grams['Motor'] + grams['Shaft'] - 174) < .001
    fields = ['ref', 'key', 'qty', 'item', 'material_basis', 'density_g_cm3', 'mass_basis',
              'each_g', 'subtotal_g', 'route_mm', 'status', 'source_studio']
    rows = []
    for k in sorted(counts, key=lambda k: (PARTS[k].studio, k)):
        ref, note = notes[k]
        part = PARTS[k]
        material, density = MATERIALS[part.mat]
        route = round(ROUTES[k]['mm'], 3) if k in ROUTES else ''
        rows.append([ref, k, counts[k], part.name, material, density,
                     'mass override' if part.mass is not None else 'solid × density',
                     round(grams[k], 5), round(grams[k] * counts[k], 5), route, note, studios[part.studio]])
    for ref, name, note in OFFBOARD:
        rows.append([ref, '', 0, name, '', '', '', '', '', '', note, ''])
    assert all(len(row) == len(fields) for row in rows)
    with (ROOT / 'docs' / 'BOM.csv').open('w', newline='', encoding='utf8') as stream:
        writer = csv.writer(stream, lineterminator='\n')
        writer.writerow(fields)
        writer.writerows(rows)
    print(len(counts), 'definitions,', sum(counts.values()), 'occurrences,',
          round(sum(row[8] or 0 for row in rows), 3), 'g')

if __name__ == '__main__':
    generate()
