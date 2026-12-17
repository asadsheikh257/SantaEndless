"""Create and verify a private, GUID-preserving restoration archive of the local feature."""
from pathlib import Path
import json,hashlib,zipfile,sys
project=Path.cwd()
ext=Path(sys.argv[1]).resolve()
doc=project/'docs/GiftStreet/V1'
paths=[p for p in (project/'Assets/SantaGiftStreet').rglob('*') if p.is_file()]
paths += [project/'Assets/SantaGiftStreet.meta',project/'Assets/SantaUI/Runtime/SantaMainUI.cs',project/'Assets/SantaUI/Runtime/SantaGameUI.cs',project/'Assets/SantaUI/Scenes/MainScene.unity']
paths += [p for p in (project/'docs/GiftStreet/V1/Tools').glob('*') if p.is_file()]
name='Street_Local_Bindings_V1.zip'
archive=ext/name
if archive.exists():raise FileExistsError(archive)
manifest=[dict(path=p.relative_to(project).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),bytes=p.stat().st_size)for p in paths]
with zipfile.ZipFile(archive,'x',zipfile.ZIP_DEFLATED,compresslevel=3) as z:
 for p in paths:z.write(p,p.relative_to(project).as_posix())
with zipfile.ZipFile(archive)as z:
 assert z.testzip()is None
 for row in manifest:assert hashlib.sha256(z.read(row['path'])).hexdigest()==row['sha256']
(ext/'Street_Local_Manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
record=dict(name=name,location='External owner backup directory, excluded from Git',verified_files=len(paths),bytes=archive.stat().st_size,sha256=hashlib.sha256(archive.read_bytes()).hexdigest(),full_member_hash_verification=True,requires_existing_Santa_project=True)
(doc/'LOCAL_BACKUP.json').write_text(json.dumps(record,indent=2)+'\n')
print(record)
