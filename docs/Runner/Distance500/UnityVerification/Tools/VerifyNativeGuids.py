"""Read existing and new Unity GUIDs without rewriting any native asset."""
import json
import re
import subprocess
from pathlib import Path

base="9c8cac07e2aaf665820ad1dd927b0fa475aab35e"
paths=[
 "Assets/SantaUI/Scenes/MainScene.unity",
 "Assets/Runner/Characters/Santa/Player(1).prefab",
 "Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller",
 "Assets/Runner/Characters/Santa/Athletic/SantaAthletic.controller",
 "Assets/Runner/Characters/Santa/Athletic/Santa_EasyRun_7.anim",
 "Assets/Runner/Characters/Santa/Athletic/Santa_CruiseRun_12p5.anim",
 "Assets/Runner/Characters/Santa/Athletic/Santa_FastRun_18.anim",
 "Assets/Runner/Scripts/SantaAthleticRun.cs",
 "Assets/Runner/Scripts/SantaEquipmentVisuals.cs",
 "Assets/Runner/Characters/Santa/Athletic/SantaRunnerBootSkin.asset",
 "Assets/Runner/Characters/Santa/Athletic/Santa_EasyRun_7_Magnet.anim",
 "Assets/Runner/Characters/Santa/Athletic/Santa_CruiseRun_12p5_Magnet.anim",
 "Assets/Runner/Characters/Santa/Athletic/Santa_FastRun_18_Magnet.anim"
]
results=[]
for name in paths:
    previous=subprocess.run(["git","show",base+":"+name+".meta"],capture_output=True,text=True,encoding="utf-8")
    old=re.search(r"^guid:\s*([a-f0-9]+)",previous.stdout,re.M) if previous.returncode==0 else None
    new=re.search(r"^guid:\s*([a-f0-9]+)",Path(name+".meta").read_text(encoding="utf-8-sig"),re.M)
    assert new and (old is None or old.group(1)==new.group(1)),name
    results.append({"path":name,"old":old.group(1) if old else None,"current":new.group(1)})
assert len({r["current"] for r in results})==len(results)
root=Path("docs/Runner/Distance500/UnityVerification")
(root/"NativeGuids.json").write_text(json.dumps(results,indent=2)+"\n")
print("Existing GUIDs preserved and five new asset GUIDs are distinct.")
