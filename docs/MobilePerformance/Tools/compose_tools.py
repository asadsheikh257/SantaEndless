"""Combine Editor-only diagnostic fragments for Pipeline's single-file script runner."""
from pathlib import Path
import sys
root=Path(__file__).resolve().parent
files=[root/p for p in sys.argv[2:]]
headers=[];bodies=[]
for p in files:
    lines=p.read_text(encoding='utf-8-sig').splitlines()
    while lines and lines[0].startswith('using '):
        for item in lines.pop(0).split(';'):
            if item.strip() and item.strip() not in headers:headers.append(item.strip())
    bodies.append('\n'.join(lines))
(root/sys.argv[1]).write_text(';'.join(headers)+';\n'+'\n'.join(bodies)+'\n',encoding='utf-8')
