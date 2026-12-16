from pathlib import Path
import json,hashlib,zipfile,sys
root=Path('docs/AnimationPolish/Evidence/Profiler')
for fp in sorted(root.glob(sys.argv[1]+'*.data')):
 out=fp.with_suffix('.data.zip')
 with zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED,compresslevel=4) as z:z.write(fp,fp.name)
 with zipfile.ZipFile(out) as z:assert z.read(fp.name)==fp.read_bytes()
 print(fp.name,out.stat().st_size)
