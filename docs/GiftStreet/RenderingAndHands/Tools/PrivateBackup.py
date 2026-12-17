"""Create and verify the local GUID-preserving correction archive. Never stage it."""
from pathlib import Path
import json, hashlib, zipfile, sys

project=Path.cwd();backup=Path(sys.argv[1]).resolve()
paths=[]
for folder in ['Assets/Runner','Assets/SantaGiftStreet','Assets/URPDefaultResources','Assets/3D Runner Engine/CurvedWorld','docs/GiftStreet/RenderingAndHands/Tools']:
    paths += [p for p in (project/folder).rglob('*') if p.is_file()]
    meta=project/(folder+'.meta')
    if meta.exists():paths.append(meta)
for rel in ['Assets/SantaUI/Runtime/SantaMainUI.cs','Assets/SantaUI/Runtime/SantaMainUI.cs.meta','Assets/SantaUI/Runtime/SantaGameUI.cs','Assets/SantaUI/Runtime/SantaGameUI.cs.meta','Assets/SantaUI/Scenes/MainScene.unity','Assets/SantaUI/Scenes/MainScene.unity.meta','ProjectSettings/GraphicsSettings.asset','ProjectSettings/QualitySettings.asset']:
    paths.append(project/rel)
paths=sorted(set(paths));archive=backup/'Street_RenderingHands_Local_Final_2026-12-17.zip'
if archive.exists():raise FileExistsError(archive)
manifest=[dict(path=p.relative_to(project).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest(),bytes=p.stat().st_size)for p in paths]
with zipfile.ZipFile(archive,'x',zipfile.ZIP_DEFLATED,compresslevel=3)as z:
    for row in manifest:z.write(project/row['path'],row['path'])
    z.writestr('RESTORE_README.txt','Private local correction overlay. Stop Unity. Keep the existing licensed project and RequiredAssets. Verify manifest hashes and archive hash before restoring members at these relative paths. Back up any newer local work first. This overlay includes private Santa appearance and Gift Street meshes/bindings/clips. Never publish this ZIP or original save snapshots. Reopen with Unity 6000.6.12f1. Validate GiftStage.Problem()==null, fittedPalms=true and Permit.approved=true before running. Do not rerun the whole-street builder or Seed over the fitted archive. Reimport only restored assets as needed.\n')
with zipfile.ZipFile(archive)as z:
    assert z.testzip()is None
    for row in manifest:assert hashlib.sha256(z.read(row['path'])).hexdigest()==row['sha256']
(backup/(archive.stem+'_Manifest.json')).write_text(json.dumps(manifest,indent=2)+'\n')
record=dict(name=archive.name,verified_files=len(manifest),archive_bytes=archive.stat().st_size,sha256=hashlib.sha256(archive.read_bytes()).hexdigest(),all_member_hashes_verified=True,local_only=True,requires_existing_licensed_project_and_RequiredAssets=True,includes_original_saves=False)
(project/'docs/GiftStreet/RenderingAndHands/LOCAL_BACKUP.json').write_text(json.dumps(record,indent=2)+'\n')
print(json.dumps(record,indent=2))
