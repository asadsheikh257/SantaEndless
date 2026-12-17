from pathlib import Path
import csv,hashlib,json,subprocess
p=Path('docs/GiftStreet/V1')
allowed=set(subprocess.check_output(['git','diff','--cached','--name-only']).decode().splitlines())
if not allowed:allowed=set(subprocess.check_output(['git','ls-files']).decode().splitlines())
rows=[]
for f in sorted(p.glob('*')):
 if f.as_posix() in allowed and f.is_file() and f.suffix in ['.mp4','.png','.jpg','.csv','.json','.jsonl','.txt'] and f.name not in ['EVIDENCE_SHA256.csv','PRIVATE_BINDINGS.csv']:
  blob=subprocess.check_output(['git','show',':'+f.as_posix()])
  rows.append([f.name,f.stat().st_size,hashlib.sha256(f.read_bytes()).hexdigest(),hashlib.sha256(blob).hexdigest()])
with (p/'EVIDENCE_SHA256.csv').open('w',newline='')as h:
 w=csv.writer(h);w.writerow(['path','working_bytes','working_sha256','published_blob_sha256']);w.writerows(rows)
print('Evidence files',len(rows))
