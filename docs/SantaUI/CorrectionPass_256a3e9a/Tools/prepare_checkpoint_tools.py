from pathlib import Path
import json
root=Path(__file__).resolve().parents[4];doc=root/'docs/SantaUI/CorrectionPass_256a3e9a';old=root/'docs/SantaUI/Tools'
backup='D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z'
mapping={'D:/Projects/SantaEndless_Backups/BeforeSantaUI_20261214_104928Z':backup,'docs/SantaUI/Evidence/':'docs/SantaUI/CorrectionPass_256a3e9a/Evidence/'}
for name in ['checkpoint.py','CaptureBaseline.cs','RestoreDiagnostics.cs','RestoreExtraState.cs','VerifySceneAndMaterials.cs']:
    text=(old/name).read_text(encoding='utf-8-sig')
    for a,b in mapping.items():text=text.replace(a,b)
    if name=='checkpoint.py':text=text.replace('parents[3]','parents[4]')
    (doc/'Tools'/name).write_text(text,encoding='utf-8')
(doc/'Tools/BACKUP_LOCATION.json').write_text(json.dumps(dict(path=backup),indent=2),encoding='utf-8')
manifest=json.loads((doc/'Inputs/Manifest.json').read_text())
import hashlib
errors=[]
for row in manifest['files']:
    p=doc/'Inputs'/row['path'];data=p.read_bytes()
    if len(data)!=row['bytes']or hashlib.sha256(data).hexdigest()!=row['sha256']:errors.append(row['path'])
if errors:raise RuntimeError(errors)
print(json.dumps(dict(backup=backup,manifestEntries=len(manifest['files']),manifestPass=True)))
