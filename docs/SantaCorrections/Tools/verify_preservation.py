from pathlib import Path
import json,hashlib,os,datetime
root=Path.cwd();doc=root/'docs/SantaCorrections';private=Path(os.environ['TEMP'])/'SantaCorrections_20261210/PrivateRecovery'
base=json.loads((private/'Project_Inputs_Before.json').read_text(encoding='utf-8-sig'));base={r['path']:r for r in base}
prior=json.loads((root/'docs/SantaConversion/Evidence/SOURCE_INTEGRITY.json').read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
rows=[]
for r in prior['files']:
 p=root/r['path'];current=sha(p);rows.append(dict(path=r['path'],bytes=p.stat().st_size,sha256=current,startingSha256=base[r['path']]['sha256'],reviewedSha256=r['sha256'],unchanged=current==base[r['path']]['sha256']==r['sha256']))
changed=[];missing=[]
for name,r in base.items():
 p=root/name
 if not p.is_file():missing.append(name)
 elif sha(p)!=r['sha256']:changed.append(name)
current={p.relative_to(root).as_posix()for folder in ['Assets','Packages','ProjectSettings']for p in (root/folder).rglob('*')if p.is_file()}
protected=['Assets/Runner/Characters/Santa/Player(1).prefab','Assets/Runner/Characters/Santa/SantaGameplayAvatar.asset','Assets/Runner/Scripts/SantaSaveCompatibility.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3GameController.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3GameAttribute.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3GUIManager.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3EnemyController.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3PatternSystem.cs']
result=dict(utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),sourceFiles=rows,approvedSourceBytesPreserved=all(r['unchanged']for r in rows),protectedFiles=[dict(path=p,unchanged=sha(root/p)==base[p]['sha256'],sha256=sha(root/p))for p in protected],startingFiles=len(base),changed=changed,missing=missing,added=sorted(current-base.keys()),packagesAndProjectSettingsUnchanged=not any(p.startswith(('Packages/','ProjectSettings/'))for p in changed+missing),initialUntrackedRecoveryPreserved=all(sha(root/p)==base[p]['sha256']for p in ['Assets/_Recovery/0 (3).unity','Assets/_Recovery/0 (3).unity.meta']),note='Preliminary byte comparison during Editor validation; repeat after final restoration. No private preference values included.')
(doc/'Evidence/PRESERVATION_FILES.json').write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print(json.dumps({k:v for k,v in result.items()if k in ['approvedSourceBytesPreserved','changed','missing','added','packagesAndProjectSettingsUnchanged','initialUntrackedRecoveryPreserved']},indent=2))
