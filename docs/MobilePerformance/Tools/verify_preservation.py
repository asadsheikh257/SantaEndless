from pathlib import Path
import json,hashlib,os,datetime,sys
ROOT=Path(__file__).resolve().parents[3];DOC=ROOT/'docs/MobilePerformance';PRIVATE=Path(os.environ['TEMP'])/'SantaMobilePerformance_20261212/PrivateRecovery'
baseline={r['path']:r for r in json.loads((PRIVATE/'Project_Inputs_Before.json').read_text(encoding='utf-8-sig'))}
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
review=json.loads((ROOT/'docs/SantaConversion/Evidence/SOURCE_INTEGRITY.json').read_text(encoding='utf-8-sig'))
source=[]
for r in review['files']:
    p=ROOT/r['path'];s=sha(p);source.append(dict(path=r['path'],sha256=s,startingSha256=baseline[r['path']]['sha256'],reviewedSha256=r['sha256'],unchanged=s==baseline[r['path']]['sha256']==r['sha256']))
changed=[];missing=[]
for name,r in baseline.items():
    p=ROOT/name
    if not p.is_file():missing.append(name)
    elif sha(p)!=r['sha256']:changed.append(name)
current={p.relative_to(ROOT).as_posix()for folder in ['Assets','Packages','ProjectSettings']for p in(ROOT/folder).rglob('*')if p.is_file()}
intended={'ProjectSettings/QualitySettings.asset','Assets/3D Runner Engine/Audio/bgm - Bounce_It.wav.meta','Assets/3D Runner Engine/Scripts/Ads/D3ADSManager.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3GUIManager.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3Item.cs','Assets/Runner/Scripts/SantaPreviewCamera.cs'}
protected=['Assets/Runner/Characters/Santa/Player(1).prefab','Assets/Runner/Characters/Santa/SantaGameplayAvatar.asset','Assets/Runner/Scripts/SantaSaveCompatibility.cs','Assets/Runner/Editor/SantaEditorPreferences.cs','Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller','Assets/3D Runner Engine/Scripts/Gameplay/D3AnimationManager.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3GameController.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3GameAttribute.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3EnemyController.cs','Assets/3D Runner Engine/Scripts/Gameplay/D3PatternSystem.cs']
materials=json.loads((DOC/'Evidence/INSTANCING_APPLIED.json').read_text())['materials']
result=dict(utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),startingSha='dfb1b8765e03f6db60fa0bb20df47d0eac6aca78',sourceFiles=source,approvedSourceBytesPreserved=all(r['unchanged']for r in source),protectedFiles=[dict(path=p,unchanged=sha(ROOT/p)==baseline[p]['sha256'],sha256=sha(ROOT/p))for p in protected],originalMaterialBinariesRestored=all(sha(ROOT/r['path'])==baseline[r['path']]['sha256']for r in materials),sourceWavUnchanged=sha(ROOT/'Assets/3D Runner Engine/Audio/bgm - Bounce_It.wav')==baseline['Assets/3D Runner Engine/Audio/bgm - Bounce_It.wav']['sha256'],changed=changed,missing=missing,added=sorted(current-baseline.keys()),unexpectedChanges=sorted(set(changed)-intended),packagesAndOtherProjectSettingsUnchanged=not any(p.startswith(('Packages/','ProjectSettings/'))and p!='ProjectSettings/QualitySettings.asset'for p in changed+missing),approvedShadowDistanceOnly=json.loads((DOC/'Evidence/SHADOW_DISTANCE_PERSISTED.json').read_text())['nativeDiskLogicalDiffOnlyShadowDistance150To60'],initialUntrackedRecoveryPreserved=all(sha(ROOT/p)==baseline[p]['sha256']for p in ['Assets/_Recovery/0 (3).unity','Assets/_Recovery/0 (3).unity.meta']))
(DOC/'Evidence/PRESERVATION_FILES.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps({k:v for k,v in result.items()if k not in ['sourceFiles','protectedFiles']},indent=2))
if '--final'in sys.argv:
    assert result['approvedSourceBytesPreserved']and result['originalMaterialBinariesRestored']and result['sourceWavUnchanged']and result['initialUntrackedRecoveryPreserved']and result['packagesAndOtherProjectSettingsUnchanged']and result['approvedShadowDistanceOnly']
    assert all(r['unchanged']for r in result['protectedFiles'])
    assert not result['unexpectedChanges']and not missing and not result['added']
