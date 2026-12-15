from pathlib import Path
import json,hashlib,re,subprocess
root=Path(__file__).resolve().parents[3];ev=root/'docs/AnimationRefresh/Evidence';backup=Path('D:/Projects/SantaEndless_Backups/BeforeSmoothAnimation_20261215_1226Z')
original=json.loads((backup/'Project_Inputs_Before.json').read_text());sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()if p.is_file()else'MISSING'
allowed={'Assets/3D Runner Engine/Scripts/Gameplay/D3AnimationManager.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs','Assets/Runner/Scripts/SantaPreviewCamera.cs','Assets/SantaUI/Runtime/SantaMainUI.cs','Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller','Assets/Runner/Characters/Santa/Player(1).prefab','Assets/SantaUI/Scenes/MainScene.unity',*[f'Assets/3D Runner Engine/Prefabs/Character/Player({n}).prefab'for n in range(2,9)],*[f'Assets/SantaUI/Animation/{n}.fbx.meta'for n in ['Happy Idle','Running','Walking','Running Jump','Running Slide','Running Forward Flip']]}
changed=[];protected=[];source=[]
for r in original:
 p=root/r['path'];value=sha(p);same=value==r['sha256']
 if not same:changed.append(dict(path=r['path'],before=r['sha256'],after=value,authorized=r['path']in allowed))
 if p.suffix.lower()in ['.fbx','.png','.mat','.shader','.cginc','.anim','.asset','.wav','.mp3','.spriteatlasv2']and r['path']not in allowed:protected.append(dict(path=r['path'],sha256=value,same=same))
 if r['path'].startswith('Assets/SantaUI/Animation/')and p.suffix.lower()=='.fbx':source.append(dict(path=r['path'],sha256=value,bytes=p.stat().st_size,same=same))
base={r['path']for r in original};new=[p.relative_to(root).as_posix()for directory in ['Assets','Packages','ProjectSettings']for p in(root/directory).rglob('*')if p.is_file()and p.relative_to(root).as_posix()not in base]
before=json.loads((ev/'NATIVE_INTAKE.json').read_text());after=json.loads((ev/'NATIVE_FINAL.json').read_text());roster=[]
for a,b in zip(before['roster'],after['roster']):
 fields=['Name','ID','catalogIndex','prefab','rootPosition','rootScale','avatar','controller','applyRootMotion','cullingMode','updateMode','physics','renderers'];diff=[k for k in fields if a[k]!=b[k]];roster.append(dict(character=a['Name'],differences=diff));assert not diff,(a['Name'],diff)
oldnames={s['name']for s in before['controllers'][0]['states']};newnames={s['name']for s in after['controllers'][0]['states']};assert oldnames==newnames
prefabDiff=[]
for n in range(2,9):
 p=f'Assets/3D Runner Engine/Prefabs/Character/Player({n}).prefab';diff=subprocess.check_output(['git','diff','--numstat','--',p],cwd=root,text=True).strip();assert diff.startswith('3\t0\t'),diff;prefabDiff.append(dict(path=p,addedLines=3,removedLines=0))
bad=[r for r in changed if not r['authorized']];report=dict(status='PASS'if not bad and not new and all(r['same']for r in protected)else'FAIL',baseline='991d325ce083c6d84a1a1191a5a911f50ac5e590',originalFiles=len(original),changed=changed,unexpectedChanges=bad,newGameFiles=new,protectedFiles=len(protected),protectedMismatches=[r for r in protected if not r['same']],sixFbxSources=source,roster=roster,stateNamesPreserved=sorted(oldnames),prefabDiff=prefabDiff,scope='Exact fresh task-start bytes including owner instancing/render/economy/pipeline/snow/source models and textures. Native roster comparison covers root, physics, Avatar, controller GUID path and complete renderer/material data. Seven original YAML prefabs add only three animation fields each.')
(ev/'PRESERVATION_SOURCE_HASHES.json').write_text(json.dumps(report,indent=2));print(json.dumps({k:report[k]for k in ['status','originalFiles','protectedFiles','unexpectedChanges','newGameFiles','protectedMismatches']}));assert report['status']=='PASS'
