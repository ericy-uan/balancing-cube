"""Produce reviewable Onshape features and the corresponding request bodies."""
from check import PARTS
from geometry import HERE, INPUT, fs_file
import json, sys

def build(group,keys):
    parts=[PARTS[k] for k in keys]
    path=HERE/'features'/f'{group}.fs'
    path.write_text(fs_file(parts),encoding='utf8',newline='\n')
    for part in parts:
        (INPUT/(part.key+'.json')).write_text(json.dumps(part.body('EID','MID'),ensure_ascii=False),encoding='utf8')
    print(path.name,len(path.read_bytes()),'bytes for',', '.join(keys))

if __name__=='__main__':
    build(sys.argv[1],sys.argv[2:])
