from pathlib import Path
import zipfile,hashlib,json,shutil
root=Path(__file__).resolve().parents[4];out=root/'docs/SantaUI/CorrectionPass_256a3e9a/Evidence/Profiler';private=Path('D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z/RawProfilerCaptures');private.mkdir(exist_ok=True)
rows=[]
for path in out.glob('*.data'):
 data=path.read_bytes();digest=hashlib.sha256(data).hexdigest();destination=private/path.name
 if destination.exists():assert hashlib.sha256(destination.read_bytes()).hexdigest()==digest
 else:shutil.copyfile(path,destination)
 archive=path.with_suffix('.data.zip')
 with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=6)as z:z.writestr(path.name,data)
 with zipfile.ZipFile(archive)as z:assert z.testzip()is None and hashlib.sha256(z.read(path.name)).hexdigest()==digest
 rows.append(dict(file=path.name,bytes=len(data),sha256=digest,archive=archive.name,archiveBytes=archive.stat().st_size,archiveSha256=hashlib.sha256(archive.read_bytes()).hexdigest(),verified=True))
 # Only this task's raw captures are removed after both copies are verified.
 assert path.resolve().is_relative_to(out.resolve());path.unlink()
(out/'RAW_CAPTURE_ARCHIVES.json').write_text(json.dumps(rows,indent=2),encoding='utf-8');print(json.dumps(dict(captures=len(rows),rawBytes=sum(r['bytes']for r in rows),archiveBytes=sum(r['archiveBytes']for r in rows),verified=True)))
