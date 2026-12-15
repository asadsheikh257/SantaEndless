from pathlib import Path
import json,hashlib,collections
root=Path(__file__).resolve().parents[4];doc=root/'docs/SantaUI/CorrectionPass_256a3e9a';ev=doc/'Evidence';backup=Path('D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z')
original=json.loads((backup/'Project_Inputs_Before.json').read_text())
allowed={
'Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs','Assets/3D Runner Engine/Scripts/Level Manager/D3LevelSystemManager.cs','Assets/Runner/Scripts/SantaPreviewCamera.cs',
*[f'Assets/SantaUI/Runtime/{s}.cs'for s in ['SantaFlow','SantaGameUI','SantaLoader','SantaMainUI','SantaSettings','SantaUpgrades']],
*[f'Assets/SantaUI/Prefabs/Panels/{s}.prefab'for s in ['SettingsPanel','UpgradesPanel','GameplayHUD']],
'Assets/SantaUI/Prefabs/InitialLoadingPanel.prefab','Assets/SantaUI/Resources/SantaUI/TransitionLoadingPanel.prefab','Assets/SantaUI/Scenes/MainScene.unity'}
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()if path.is_file()else'MISSING'
changed=[];protected=[]
for row in original:
    value=sha(root/row['path']);same=value==row['sha256']
    if not same:changed.append(dict(path=row['path'],before=row['sha256'],after=value,authorized=row['path']in allowed))
    if (root/row['path']).suffix.lower()in ['.fbx','.png','.psd','.mat','.shader','.cginc','.wav','.mp3','.controller','.anim','.spriteatlas','.asset']and row['path']not in allowed:protected.append(dict(path=row['path'],sha256=value,same=same))
unexpected=[r for r in changed if not r['authorized']]
basePaths={r['path']for r in original};new=[]
for directory in ['Assets','Packages','ProjectSettings']:
 for path in (root/directory).rglob('*'):
  if path.is_file()and path.relative_to(root).as_posix()not in basePaths:new.append(path.relative_to(root).as_posix())
allowedNew={f'Assets/SantaUI/Runtime/{name}{suffix}'for name in ['SantaOwnerState','SantaSlicedFill']for suffix in ['.cs','.cs.meta']}
missingMeta=[];guids=collections.defaultdict(list)
for path in (root/'Assets/SantaUI').rglob('*'):
 if path.name.endswith('.meta'):continue
 meta=path.with_name(path.name+'.meta')
 if not meta.exists():missingMeta.append(path.relative_to(root).as_posix());continue
 for line in meta.read_text(encoding='utf-8-sig').splitlines():
  if line.startswith('guid: '):guids[line[6:]].append(path.relative_to(root).as_posix())
duplicates={key:value for key,value in guids.items()if len(value)>1}
report=dict(status='PASS'if not unexpected and not(set(new)-allowedNew)and not missingMeta and not duplicates else'FAIL',baseline='256a3e9a61a5a202b35bc9a768897a57c4a38917',freshOriginalFiles=len(original),changed=changed,unexpectedChanges=unexpected,newFiles=new,unexpectedNewFiles=sorted(set(new)-allowedNew),protectedFiles=len(protected),protectedMismatches=[r for r in protected if not r['same']],protected=protected,missingMeta=missingMeta,duplicateGuids=duplicates,scope='Compared to the fresh task-start checkpoint, including owner local instancing, Packages, TimeManager and source scene edits. Existing unrelated bytes must remain identical. Only nine existing scripts/six native assets plus two new runtime scripts/metas are authorized.')
(ev/'PRESERVATION_SOURCE_HASHES.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps({key:report[key]for key in ['status','freshOriginalFiles','protectedFiles','unexpectedChanges','unexpectedNewFiles','missingMeta','duplicateGuids']}));assert report['status']=='PASS'
