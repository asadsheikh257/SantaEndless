"""Read-only preservation evidence against the privately verified input manifest."""
import hashlib,json,csv,re
from pathlib import Path
root=Path.cwd();doc=root/'docs/GiftStreet/RunnerAndDeliveryV2'
private=Path('D:/Projects/SantaEndless_Backups/FullUpdate_29e7fb9_20261217')
original=json.loads((private/'OriginalHashes.json').read_text())
def digest(path):return hashlib.sha256(path.read_bytes()).hexdigest()
owner=['Assets/3D Runner Engine/Scripts/Gameplay/D3GameController.cs','Assets/Runner/Scripts/SantaPreviewCamera.cs','Assets/Runner/Shaders/CurvedCharacter.shader','Assets/Runner/Shaders/CurvedCharacterTransparent.shader','ProjectSettings/GraphicsSettings.asset','ProjectSettings/Packages/com.unity.ai.assistant/Settings.json','ProjectSettings/QualitySettings.asset']
owner += [p for p in original if p in ['Assets/Runner/Scripts/SantaSurface.cs','Assets/Runner/Shaders/SantaSurface.cginc']or p.startswith(('Assets/Runner/Resources/','Assets/URPDefaultResources/','Assets/Resources/GDKEditionAutoGen/'))]
allowed={'Assets/3D Runner Engine/Scripts/Gameplay/D3AnimationManager.cs','Assets/Runner/Characters/Santa/Player(1).prefab','Assets/Runner/Shaders/SantaCurvedURP.hlsl','Assets/SantaGiftStreet/.gitignore','Assets/SantaGiftStreet/Editor/GiftAuthoring.cs','Assets/SantaGiftStreet/Editor/GiftChecks.cs','Assets/SantaGiftStreet/Generated/GS Sandstone.mat','Assets/SantaGiftStreet/Resources/GiftStreet/Permit.asset','Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab','Assets/SantaUI/Runtime/SantaGameUI.cs','Assets/SantaUI/Runtime/SantaMainUI.cs','Assets/SantaUI/Scenes/MainScene.unity'}
allowed.update('Assets/SantaGiftStreet/Runtime/'+n+'.cs'for n in ['GiftActor','GiftBook','GiftDoor','GiftHome','GiftPermit','GiftStage','GiftWallet'])
allowed.update('Assets/SantaUI/Resources/Routes/'+n+'.prefab'for n in ['Infinity','NoEnemy','Levels1','Levels2','Levels3'])
allowed.update('Assets/SantaGiftStreet/Generated/GS Neighbour'+n+'.anim'for n in ['Back','Delight','Happy','Idle','Nod','Receive','Step','Surprise','ThankYou'])
files=[];changed=[]
for path,before in original.items():
 target=root/path;after=digest(target)if target.is_file()else None
 if before!=after:changed.append(dict(path=path,before=before,after=after))
 if path not in allowed:
  files.append(dict(path=path,before_sha256=before,after_sha256=after,status='preserved'if before==after else 'changed',owner_local=path in owner))
with(doc/'SOURCE_PRESERVATION.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=files[0]);w.writeheader();w.writerows(files)
summary=dict(reference='29e7fb905c7240403c01d53a653825887d725a1d plus protected owner local inputs',protected_assets=len(files),preserved=sum(r['status']=='preserved'for r in files),unexpected_protected_changes=[r['path']for r in files if r['status']!='preserved'],changed_original_files=changed,owner_local_bytes_preserved=all((root/p).is_file()and digest(root/p)==original[p]for p in owner),city_still_present=(root/'Assets/RequiredAssets/Environment City').is_dir(),source_model_texture_audio_bytes_preserved=all(r['status']=='preserved'for r in files if r['path'].lower().endswith(('.fbx','.png','.jpg','.jpeg','.wav','.ogg','.mp3'))))
(doc/'SOURCE_PRESERVATION.json').write_text(json.dumps(summary,indent=2)+'\n')
print(json.dumps({k:v for k,v in summary.items()if k!='changed_original_files'},indent=2))
