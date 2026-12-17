"""Protect the actual owner checkout. Private snapshots never belong in Git."""
from pathlib import Path
import hashlib,json,zipfile,sys
root=Path.cwd();out=Path(sys.argv[1]).resolve();assert out.is_dir()
def digest(p):
    h=hashlib.sha256()
    with p.open('rb')as f:
        for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
    return h.hexdigest()
inputs=[]
for name in ['Assets','ProjectSettings','UserSettings','Packages']:
    inputs.extend(p for p in(root/name).rglob('*')if p.is_file())
original={p.relative_to(root).as_posix():digest(p)for p in sorted(inputs)}
(out/'OriginalHashes.json').write_text(json.dumps(original,indent=2)+'\n')
affected=[]
for name in ['Assets/Runner','Assets/SantaGiftStreet','Assets/SantaUI','Assets/3D Runner Engine/Scripts','Assets/3D Runner Engine/Prefab','Assets/3D Runner Engine/Prefabs','ProjectSettings','UserSettings','Packages']:
    folder=root/name
    if folder.exists():affected.extend(p for p in folder.rglob('*')if p.is_file())
    meta=root/(name+'.meta')
    if meta.exists():affected.append(meta)
affected=sorted(set(affected));manifest=[dict(path=p.relative_to(root).as_posix(),bytes=p.stat().st_size,sha256=digest(p))for p in affected]
archive=out/'Before.zip';assert not archive.exists()
with zipfile.ZipFile(archive,'x',zipfile.ZIP_DEFLATED,compresslevel=3)as z:
    for r in manifest:z.write(root/r['path'],r['path'])
    z.writestr('MANIFEST.json',json.dumps(manifest,indent=2)+'\n')
with zipfile.ZipFile(archive)as z:
    assert z.testzip()is None
    for r in manifest:assert hashlib.sha256(z.read(r['path'])).hexdigest()==r['sha256']
(out/'BeforeManifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
record=dict(reference='29e7fb905c7240403c01d53a653825887d725a1d',input_files_hashed=len(original),protected_affected_files=len(manifest),archive_bytes=archive.stat().st_size,archive_sha256=digest(archive),all_members_verified=True,private_original_preferences='External private snapshot, never staged')
Path('docs/GiftStreet/RunnerAndDeliveryV2/PROTECTED_BASELINE.json').write_text(json.dumps(record,indent=2)+'\n')
print(json.dumps(record,indent=2))
