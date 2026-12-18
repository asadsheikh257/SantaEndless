"""Verify the protected intake's game asset bytes without publishing private paths."""
import hashlib
import json
import subprocess
from pathlib import Path

repo = Path.cwd()
backup = Path("D:/Projects/SantaEndless_Backups/Distance500_9c8cac0")
docs = repo / "docs/Runner/Distance500/UnityVerification"
before = json.loads((backup / "OriginalHashes.json").read_text(encoding="utf-8-sig"))
old = "1938e397abe19315b1c596e09dca33df350c983d"
review = "9c8cac07e2aaf665820ad1dd927b0fa475aab35e"
incoming = set(subprocess.check_output(["git","-c","core.quotepath=false","diff","--name-only",old,review],
                                      text=True, encoding="utf-8").splitlines())
authorized = {
    "Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller",
    "Assets/3D Runner Engine/Scripts/Gameplay/D3AnimationManager.cs",
    "Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs",
    "Assets/3D Runner Engine/Scripts/Gameplay/D3GUIManager.cs",
    "Assets/3D Runner Engine/Scripts/Gameplay/D3GameAttribute.cs",
    "Assets/3D Runner Engine/Scripts/Gameplay/D3GameController.cs",
    "Assets/Runner/Characters/Santa/Athletic/SantaAthletic.controller",
    "Assets/Runner/Characters/Santa/Athletic/Santa_EasyRun_7.anim",
    "Assets/Runner/Characters/Santa/Athletic/Santa_CruiseRun_12p5.anim",
    "Assets/Runner/Characters/Santa/Athletic/Santa_FastRun_18.anim",
    "Assets/Runner/Characters/Santa/Player(1).prefab",
    "Assets/Runner/Scripts/SantaAthleticRun.cs",
    "Assets/SantaUI/Runtime/SantaGameUI.cs",
    "Assets/SantaUI/Runtime/SantaMainUI.cs",
    "Assets/SantaUI/Runtime/SantaDistanceLevelMenu.cs",
    "Assets/SantaUI/Scenes/MainScene.unity",
}
preserved = []
changed = []
missing = []
for name, expected in before.items():
    path = repo / name
    if not path.is_file():
        missing.append(name)
        continue
    with path.open("rb") as source:
        actual = hashlib.file_digest(source, "sha256").hexdigest()
    if actual == expected:
        preserved.append(name)
    else:
        changed.append(name)
unexpected = [p for p in changed + missing if p not in incoming and p not in authorized]
santa_original = [p for p in before if p.startswith("Assets/Ergin3d/Santa Claus/") and
                  (p.lower().endswith(".fbx") or p.lower().endswith(".png") or p.lower().endswith(".mat"))]
protected_categories = {
    "Santa imported FBX, textures and materials": santa_original,
    "Imported Santa animation clips": [p for p in before if p.startswith("Assets/SantaUI/Animation/")],
    "UI artwork, atlases and fonts": [p for p in before if p.startswith(("Assets/SantaUI/Art/","Assets/SantaUI/Generated/"))],
    "Snow theme asset paths": [p for p in before if p.startswith("Assets/") and ("_Snow" in p or "/Snow" in p)],
    "Gift Street package": [p for p in before if p.startswith("Assets/SantaGiftStreet/")],
    "Local required-assets files": [p for p in before if p.startswith("Assets/RequiredAssets/")],
    "Approved camera, chaser and shared loading/game scenes": [
        p for p in before if p in (
            "Assets/3D Runner Engine/Scripts/Gameplay/D3CameraFollow.cs",
            "Assets/3D Runner Engine/Scripts/Gameplay/D3EnemyController.cs",
            "Assets/Runner/Scripts/SantaPreviewCamera.cs",
            "Assets/SantaUI/Scenes/LoadingScene.unity","Assets/SantaUI/Scenes/GameScene.unity")
    ],
    "Rendering and quality project settings": [
        p for p in before if p in ("ProjectSettings/GraphicsSettings.asset","ProjectSettings/QualitySettings.asset")
    ],
}
summary = {
    "reviewed_base": review, "intake_revision": old,
    "intake_files_hashed": len(before), "same_bytes": len(preserved),
    "incoming_revision_differences": sorted(p for p in changed+missing if p in incoming),
    "scoped_native_differences": sorted(p for p in changed+missing if p in authorized),
    "other_differences": sorted(p for p in unexpected if not p.startswith("Assets/RequiredAssets/")),
    "private_required_asset_unexpected_changes": sum(p.startswith("Assets/RequiredAssets/") for p in unexpected),
    "categories": {key: {"total": len(paths), "same": sum(p in preserved for p in paths)}
                   for key,paths in protected_categories.items()},
    "santa_import_file_hashes": {p: before[p] for p in santa_original if p in preserved},
}
(docs / "AssetIntegrity.json").write_text(json.dumps(summary, indent=2) + "\n")
print(json.dumps({key:value for key,value in summary.items() if key not in ("santa_import_file_hashes","incoming_revision_differences","scoped_native_differences")}, indent=2))
