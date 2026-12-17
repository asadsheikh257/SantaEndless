"""Hash the exact staged repository evidence bytes, including Git text normalization."""
from pathlib import Path
import csv,hashlib,subprocess

root='docs/GiftStreet/RenderingAndHands/'
entries=subprocess.check_output(['git','ls-files','--stage','-z','--',root]).split(b'\0')
rows=[]
with subprocess.Popen(['git','cat-file','--batch'],stdin=subprocess.PIPE,stdout=subprocess.PIPE)as pipe:
    for entry in entries:
        if not entry:continue
        info,path=entry.split(b'\t',1);mode,oid,stage=info.split();name=path.decode()
        assert stage==b'0' and name.startswith(root)
        if name==root+'EVIDENCE_SHA256.csv':continue
        pipe.stdin.write(oid+b'\n');pipe.stdin.flush()
        header=pipe.stdout.readline().split();assert header[1]==b'blob'
        size=int(header[2]);remaining=size;h=hashlib.sha256()
        while remaining:
            chunk=pipe.stdout.read(min(1048576,remaining));assert chunk
            remaining-=len(chunk);h.update(chunk)
        assert pipe.stdout.read(1)==b'\n'
        rows.append(dict(path=name[len(root):],bytes=size,sha256=h.hexdigest(),basis='Exact staged Git blob. Text line endings normalized by existing Git configuration.'))
    pipe.stdin.close();assert pipe.wait()==0
with Path(root+'EVIDENCE_SHA256.csv').open('w',newline='',encoding='utf-8')as f:
    w=csv.DictWriter(f,fieldnames=list(rows[0]),lineterminator='\n');w.writeheader();w.writerows(rows)
print(dict(exact_staged_files_hashed=len(rows),bytes=sum(r['bytes']for r in rows)))
