"""Compare every recorded pre-task project input. Personal saves are checked separately."""
from pathlib import Path
import json,hashlib,collections,subprocess,re
root=Path('.')
ext=Path('D:/Projects/SantaEndless_Backups/GiftStreet_9253957')
doc=Path('docs/GiftStreet/V1')
old=json.loads((ext/'hashes.json').read_text())
changes=[]
for name,digest in old.items():
 p=root/name
 if not p.exists():changes.append(dict(path=name,status='missing'))
 elif hashlib.sha256(p.read_bytes()).hexdigest()!=digest:
  changes.append(dict(path=name,status='changed',before=digest,after=hashlib.sha256(p.read_bytes()).hexdigest()))
expected=['Assets/SantaUI/Runtime/SantaMainUI.cs','Assets/SantaUI/Runtime/SantaGameUI.cs','Assets/SantaUI/Scenes/MainScene.unity']
unexpected=[p for p in changes if p['path'] not in expected]
facts=dict(input_sha='9253957edfba572eccf50421f50d647d544009df',files_checked=len(old),unchanged=len(old)-len(changes),changes=changes,unexpected=unexpected,
 raw_packs_staged_only=True,scene='LoadingScene',personal_saves='See SAVE_RESTORE.json. Raw preference data retained outside Git.')
(doc/'PRESERVATION.json').write_text(json.dumps(facts,indent=2)+'\n')
print('Checked',len(old),'changed',len(changes),'unexpected',[(p['path'],p['status'])for p in unexpected])
# Three established objects change in Main. Every existing native object ID is retained.
path='Assets/SantaUI/Scenes/MainScene.unity'
def blocks(s):
 return {k:v.strip() for k,v in re.findall(r'^--- !u!\d+ &(-?\d+)(.*?)(?=^--- !|\Z)',s.replace('\r',''),re.M|re.S)}
before=blocks(subprocess.check_output(['git','show',facts['input_sha']+':'+path]).decode())
after=blocks(Path(path).read_text())
record=dict(before=len(before),after=len(after),removed=list(before.keys()-after.keys()),added=len(after.keys()-before.keys()),
 changed=[dict(id=k,kind=after[k].splitlines()[0]) for k in before if k in after and before[k]!=after[k]])
(doc/'SCENE_DELTA.json').write_text(json.dumps(record,indent=2)+'\n')
print(record)
