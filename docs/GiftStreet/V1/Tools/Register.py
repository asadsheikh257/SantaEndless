"""Register the selected private bindings without publishing source asset data."""
from pathlib import Path
import csv,hashlib,re
root=Path('Assets/SantaGiftStreet')
doc=Path('docs/GiftStreet/V1')
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def guid(p):
 m=Path(str(p)+'.meta')
 if not m.exists():return ''
 match=re.search(r'^guid: (\w+)',m.read_text(),re.M)
 return match[1] if match else ''
def row(p,source,license,local,use):
 return [p.as_posix(),guid(p),digest(p),source,license,'LOCAL ONLY' if local else 'SCOPED PUBLIC',use]
rows=[]
for p in sorted((root/'Private').glob('*')):
 if p.suffix=='.meta' or p.is_dir():continue
 n=p.name
 if 'Superhero_' in n or 'Hair_' in n or 'Eye' in n or 'Eyebrows' in n:
  src='Universal Base Characters Standard / pack_02'
  license='CC0 as stated in supplied License_Standard.txt'
  use='Humanoid resident bodies, faces and hairstyles. New winter mesh and shader in Generated.'
 elif 'UAL1' in n:
  src='Universal Animation Library Standard / pack_01'
  license='CC0 as stated in supplied License.txt'
  use='Retargeted in-place resident idle and steps. Duplicated editable muscle reactions.'
 else:
  src='KayKit Holiday Bits FREE / pack_00'
  license='No redistribution license was present in the supplied ZIP. Kept local.'
  use='Six wrapped gifts, recognisable tags and festive street decoration'
 rows.append(row(p,src,license,True,use))
for p in sorted((root/'Art').glob('*')):
 if p.suffix=='.meta' or p.is_dir():continue
 rows.append(row(p,'Gift Street handoff / Overlay','Supplied original artwork authorized for this implementation',False,'NorthStar sack and parcel, hinged WinterEntrance and shared UV palette'))
for p in sorted((root/'Sounds').glob('*')):
 if p.suffix=='.meta' or p.is_dir():continue
 rows.append(row(p,'Gift Street handoff / Overlay','Supplied original audio authorized for this implementation',False,'Latch, illumination and finale cues'))
for path,use in [
 ('Assets/RequiredAssets/Environment City/Animation/new york city.prefab','City source hierarchy and world transforms'),
 ('Assets/RequiredAssets/Environment City/Mesh2/Combined Mesh (root scene) 9.obj','Extracted real 126.53-unit block. UV0 retained. Local new mesh asset.'),
 ('Assets/RequiredAssets/Environment City/Mesh2/Materials/updated/NewYorkAtlas1.jpg','Shared facade atlas for cropped city'),
 ('Assets/RequiredAssets/237937__jankooiker__knock-on-door.wav','One three-tap sample. Measured onsets 0.0649, 0.2694, 0.5039 seconds'),
 ('Assets/Runner/Characters/Santa/Player(1).prefab','Copy only SantaVisual and original Avatar. Remove equipment and gameplay components on copy.'),
 ('Assets/SantaUI/Animation/Walking.fbx','Santa source walk duplicated for delivery controller'),
 ('Assets/SantaUI/Animation/Happy Idle.fbx','Santa idle and base for dedicated delivery muscle clips'),
 ('Assets/Runner/Shaders/SantaSurface.cginc','Local Santa enhancements included by local portrait shader'),
 ('Assets/Runner/Resources/SantaFolds.png','Original enhancement occlusion and embroidery mask'),
 ('Assets/Art/Themes/SantaSnow/Textures/RoadAndPavement/Road(1)_Snow.png','Reused approved snow-road texture'),
 ('Assets/SantaUI/Art/Backgrounds/background_snow_street.png','Existing shared loading-cover illustration'),
 ('Assets/SantaUI/Art/Sprites/core/button_primary.png','Shared Run button'),
 ('Assets/SantaUI/Art/Sprites/core/button_secondary.png','Shared header, speed and Skip'),
 ('Assets/SantaUI/Generated/Fonts/Santa_Display.asset','Existing live editable TMP display text'),
 ('Assets/SantaUI/Generated/Fonts/Santa_Body.asset','Existing live editable TMP body text'),
]:
 p=Path(path)
 if p.exists():
  r=row(p,'Existing owner project','Existing asset rights. Unmodified.',True,use)
  r[5]='EXISTING ASSET, UNCHANGED'
  r[1]=r[2]='retained privately'
  rows.append(r)
 else:raise FileNotFoundError(path)
p=root/'Footfall.wav'
rows.append(row(p,'Original synthesized snow/boot foley, Select.py','Authored for this task',False,'Event-synchronized walking impacts'))
with (doc/'ASSET_REGISTER.csv').open('w',newline='',encoding='utf8') as f:
 w=csv.writer(f);w.writerow(['project_path','guid','sha256','source','license_basis','publication','use']);w.writerows([r if r[5]!='LOCAL ONLY' else [r[0],'retained privately','retained privately',*r[3:]] for r in rows])
rows=[]
for p in sorted((root/'Generated').rglob('*')):
 if p.is_file() and p.suffix!='.meta':rows.append([p.as_posix(),guid(p),digest(p),'LOCAL ONLY','Village.cs or Raise.cs authoring'])
for p in sorted((root/'Resources').rglob('*')):
 if p.is_file() and p.suffix!='.meta':rows.append([p.as_posix(),guid(p),digest(p),'LOCAL ONLY','PorchUI.Enable validates saved private Street then enables Permit'])
with Path('Temp/GiftPrivateBindings.csv').open('w',newline='') as f:
 w=csv.writer(f);w.writerow(['path','guid','sha256','publication','authoring']);w.writerows(rows)
print(len(rows),'derived bindings recorded')
