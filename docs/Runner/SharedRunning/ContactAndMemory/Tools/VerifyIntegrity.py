"""Read the protected intake and compare unchanged game resources without exposing save values."""
import json, hashlib, subprocess
from pathlib import Path
repo=Path.cwd()
base=Path("D:/Projects/SantaEndless_Backups/Distance500_9c8cac0")
root=repo/"docs/Runner/SharedRunning/ContactAndMemory"
before=json.loads((base/"OriginalHashes.json").read_text(encoding="utf-8-sig"))
def sha(p):return hashlib.file_digest(p.open("rb"),"sha256").hexdigest()
changes=[];same=[]
for name,expected in before.items():
    p=repo/name
    if p.is_file() and sha(p)==expected:same.append(name)
    else:changes.append(name)
def check(prefixes=None,paths=None,contains=None):
    if paths is not None: names=[n for n in before if n in paths]
    elif contains is not None:names=[n for n in before if contains(n)]
    else:names=[n for n in before if n.startswith(tuple(prefixes))]
    return {"total":len(names),"exact":sum(n in same for n in names)}
categories={
 "original Santa FBX PNG MAT bytes":check(contains=lambda n:n.startswith("Assets/Ergin3d/Santa Claus/") and n.lower().endswith((".fbx",".png",".mat"))),
 "approved original animation imports":check(prefixes=["Assets/SantaUI/Animation/"]),
 "approved UI artwork atlases fonts":check(prefixes=["Assets/SantaUI/Art/","Assets/SantaUI/Generated/"]),
 "snow assets":check(contains=lambda n:n.startswith("Assets/") and ("_Snow" in n or "/Snow" in n)),
 "Gift Street":check(prefixes=["Assets/SantaGiftStreet/"]),
 "private required assets":check(prefixes=["Assets/RequiredAssets/"]),
 "camera/chaser/loading/game assets":check(paths=[
 "Assets/3D Runner Engine/Scripts/Gameplay/D3CameraFollow.cs",
 "Assets/3D Runner Engine/Scripts/Gameplay/D3EnemyController.cs",
 "Assets/Runner/Scripts/SantaPreviewCamera.cs",
 "Assets/SantaUI/Scenes/LoadingScene.unity","Assets/SantaUI/Scenes/GameScene.unity"]),
 "owner graphics/quality settings":check(paths=["ProjectSettings/GraphicsSettings.asset","ProjectSettings/QualitySettings.asset"]),
 "owner renderer shader/material edits":check(paths=["Assets/Runner/Shaders/CurvedCharacter.shader","Assets/Runner/Shaders/CurvedCharacterTransparent.shader","Assets/Runner/Scripts/SantaSurface.cs","Assets/Runner/Shaders/SantaSurface.cginc"])
}
metrics=json.loads((repo/"docs/Runner/SharedRunning/CLIP_METRICS.json").read_text())
fbx=[]
for source in metrics:
    asset=repo/"Assets/Runner/Characters/SharedMotion"/source["derived"]
    meta=asset.with_suffix(".fbx.meta")
    original_meta=subprocess.check_output(["git","show","9f82e1082953882acea8a717b1766affb8e1c4bd:"+meta.relative_to(repo).as_posix()]).decode()
    def guid(s):return next(line.split(":",1)[1].strip() for line in s.splitlines() if line.startswith("guid:"))
    fbx.append({"path":asset.relative_to(repo).as_posix(),"sha256":sha(asset),"expected":source["derived_sha256"],
                "bytes_match":sha(asset)==source["derived_sha256"],"guid":guid(meta.read_text()),"guid_match":guid(meta.read_text())==guid(original_meta)})
owner_game_controller=subprocess.check_output(["git","diff","6cd7cc8","--","Assets/3D Runner Engine/Scripts/Gameplay/D3GameController.cs"],text=True)
report={"intake_inventory":len(before),"exact":len(same),"categories":categories,"source_fbx":fbx,
        "intake_changed_public_paths":[n for n in changes if n.startswith(("Assets/","ProjectSettings/","UserSettings/")) and not n.startswith("Assets/RequiredAssets/")],
        "private_asset_differences":sum(n.startswith("Assets/RequiredAssets/") for n in changes),
        "owner_surface_application_preserved":"SantaEndlessRunner.SantaSurface.Apply(Player, false);" in owner_game_controller}
(root/"AssetIntegrity.json").write_text(json.dumps(report,indent=2)+"\n")
print(json.dumps({k:report[k] for k in ("intake_inventory","exact","categories","source_fbx","private_asset_differences","owner_surface_application_preserved")},indent=2))
