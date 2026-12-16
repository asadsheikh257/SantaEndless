from pathlib import Path
import json,hashlib,subprocess
P=Path('docs/AnimationPolish')
B=Path('D:/Projects/SantaEndless_Backups/Polish_f11a1dd_0828')
def h(path):return hashlib.sha256(path.read_bytes()).hexdigest()
manifest=json.loads((B/'Project_Inputs_Before.json').read_text())
allowed=['Assets/3D Runner Engine/Scripts/Gameplay/D3'+x+'.cs' for x in ['AnimationManager','CameraFollow','EnemyController']]+['Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller']
files={p.as_posix()for root in ['Assets','ProjectSettings','Packages']for p in Path(root).rglob('*')if p.is_file()}
expected={row['path']for row in manifest}
delta=[]
for row in manifest:
 path=Path(row['path'])
 if not path.is_file():continue
 now=h(path)
 if now!=row['sha256']:delta.append(dict(path=row['path'],prior=row['sha256'],current=now))
result=dict(files=len(manifest),base=json.loads((B/'Git_Before.json').read_text())['base'],diff=delta,added=sorted(files-expected),missing=sorted(expected-files),unexpected=[r['path'] for r in delta if r['path']not in allowed],modelsAndArt=sum(r['path'].lower().endswith(('.fbx','.png','.mat','.shader','.avatar'))for r in manifest),sceneCount=sum(r['path'].startswith('Assets/SantaUI/Scenes/')and r['path'].endswith('.unity')for r in manifest))
result['status']='PASS'if not (result['unexpected']or result['added']or result['missing'])and len(delta)==4 else 'FAIL'
print(result)
(P/'Evidence/Preservation.json').write_text(json.dumps(result,indent=2))
