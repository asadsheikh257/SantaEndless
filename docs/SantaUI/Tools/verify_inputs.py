from pathlib import Path
import json,hashlib
root=Path(__file__).resolve().parents[3];backup=Path('D:/Projects/SantaEndless_Backups/BeforeSantaUI_20261214_104928Z')
before=json.loads((backup/'Project_Inputs_Before.json').read_text())
changed=[];protected=[]
for row in before:
    p=root/row['path'];sha=hashlib.sha256(p.read_bytes()).hexdigest()if p.exists()else'MISSING'
    if sha!=row['sha256']:changed.append(dict(path=row['path'],before=row['sha256'],after=sha))
    if p.suffix.lower()in['.fbx','.png','.psd','.mat','.shader','.cginc','.wav','.mp3','.controller','.anim','.prefab','.unity']:
        protected.append(dict(path=row['path'],same=sha==row['sha256']))
report=dict(originalInputs=len(before),changed=changed,protectedFiles=len(protected),protectedMismatches=[p for p in protected if not p['same']])
(root/'docs/SantaUI/Evidence/ORIGINAL_INPUT_INTEGRITY.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(dict(originalInputs=len(before),changedPaths=[p['path']for p in changed],protectedFiles=len(protected),protectedMismatches=report['protectedMismatches'])))
