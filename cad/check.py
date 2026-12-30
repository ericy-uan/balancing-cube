"""Run the independent solid checks for named parts or for every definition."""
import sys
from pathlib import Path
import importlib
from geometry import PARTS, output

for source in ('drive','hardware','structure','equipment','supports','harness'):
    if Path(__file__).with_name(source+'.py').exists():
        importlib.import_module(source)
if __name__=='__main__':
    for name in sys.argv[1:] or PARTS:
        output(name)
