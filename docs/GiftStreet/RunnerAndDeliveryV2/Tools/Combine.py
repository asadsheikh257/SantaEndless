"""Combine isolated C# helper files into one in-memory Editor script compilation."""
from pathlib import Path
import re,sys
using=[];parts=[]
for name in sys.argv[2:]:
    source=Path(name).read_text(encoding='utf-8-sig')
    for directive in re.findall(r'^using [^\n]+;',source,re.M):
        if directive not in using:using.append(directive)
    parts.append(re.sub(r'^using [^\n]+;\s*\n','',source,flags=re.M))
Path(sys.argv[1]).write_text('\n'.join(using)+'\n'+'\n'.join(parts))
