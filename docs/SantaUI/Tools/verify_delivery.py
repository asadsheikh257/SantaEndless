from pathlib import Path
import json,hashlib,collections,zipfile
root=Path(__file__).resolve().parents[3];doc=root/'docs/SantaUI';ev=doc/'Evidence'
package=Path('D:/Projects/Santa_UI_Atlas_Package')
manifest=json.loads((package/'Manifest.json').read_text(encoding='utf-8-sig'))
mismatches=[]
for row in manifest['files']:
    p=package/row['path']
    if not p.exists() or len(p.read_bytes())!=row['bytes'] or hashlib.sha256(p.read_bytes()).hexdigest()!=row['sha256']:mismatches.append(row['path'])
out=dict(package=str(package),entries=len(manifest['files']),mismatches=mismatches,packageOutsideAssets=not package.is_relative_to(root/'Assets'),zipSha256=hashlib.sha256(Path('C:/Users/Free Soul/Downloads/Santa_UI_Atlas_Package.zip').read_bytes()).hexdigest())
(ev/'PACKAGE_MANIFEST_VERIFICATION.json').write_text(json.dumps(out,indent=2),encoding='utf-8')
assert not mismatches
assets=root/'Assets/SantaUI';missing=[];guids=collections.defaultdict(list)
for p in [assets]+list(assets.rglob('*')):
    if p.name.endswith('.meta'):continue
    meta=p.with_name(p.name+'.meta')
    if not meta.exists():missing.append(p.relative_to(root).as_posix())
    else:
        for line in meta.read_text(encoding='utf-8-sig').splitlines():
            if line.startswith('guid: '):guids[line.split(': ',1)[1]].append(p.relative_to(root).as_posix())
duplicates={g:p for g,p in guids.items()if len(p)>1}
integrity=json.loads((ev/'ORIGINAL_INPUT_INTEGRITY.json').read_text())
allowed={'Assets/3D Runner Engine/Scripts/Gameplay/'+n+'.cs'for n in ['D3Controller','D3GUIManager','D3GameAttribute','D3GameController','D3HeroController']}
allowed|={'Assets/3D Runner Engine/Scripts/Shop/D3ShopCharacter.cs','Assets/3D Runner Engine/Scripts/Title/D3TitleCharacter.cs','ProjectSettings/EditorBuildSettings.asset','ProjectSettings/EditorSettings.asset','Packages/manifest.json','Packages/packages-lock.json'}
unexpected=[r['path']for r in integrity['changed']if r['path']not in allowed]
with zipfile.ZipFile('D:/Projects/SantaEndless_Backups/BeforeSantaUI_20261214_104928Z/Project_Before_UI.zip')as archive:
    old=archive.read('ProjectSettings/EditorSettings.asset');new=(root/'ProjectSettings/EditorSettings.asset').read_bytes()
    settingsDiff=dict(bytesBefore=len(old),bytesAfter=len(new),changedBytes=[dict(offset=i,before=a,after=b)for i,(a,b)in enumerate(zip(old,new))if a!=b])
report=dict(status='PASS'if not missing and not duplicates and not unexpected and not integrity['protectedMismatches']else'FAIL',newMetaFiles=len(guids),missingMeta=missing,duplicateNewGuids=duplicates,unexpectedOriginalInputChanges=unexpected,protectedOriginalFiles=integrity['protectedFiles'],editorSettingsBinaryDifference=settingsDiff,scope='Read-only source checks. Owner Packages updates are permitted here only to preserve/exclude them from the task commit. Native asset/reference checks are recorded separately.')
(ev/'DELIVERY_SOURCE_CHECKS.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(dict(manifestEntries=out['entries'],manifestMismatches=len(mismatches),**report)))
assert report['status']=='PASS'
