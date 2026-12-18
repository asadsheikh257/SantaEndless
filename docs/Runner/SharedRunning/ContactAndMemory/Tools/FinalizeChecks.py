"""Consolidate the observed final native results and verify required evidence."""
import csv
import hashlib
import json
from pathlib import Path

root=Path("docs/Runner/SharedRunning/ContactAndMemory")


def read(path):
    return json.loads((root/path).read_text(encoding="utf-8-sig"))


def finished(label, name):
    records=read(f"{label}/Traces/{name}.json")
    return bool(records and records[-1]["what"]=="Finished"),len(records)


checks={}
for label, name in [
    ("Before","FootRoster"),("After","FootRoster"),("After","HighSpeedRecovery"),
    ("After","HighSpeedFootFilm"),("After","HighSpeedFilms"),("After","ItemMotionAndVisibility"),
    ("HistoricalNative","MatchedProfile"),("Before","MatchedProfile"),("After","MatchedProfile"),
    ("HistoricalNative","ItemAllocationControl"),("After","ItemAllocationControl"),
    ("Before","AllocationProbe"),("After","AllocationProbe"),
]:
    ok,trace_entries=finished(label,name)
    checks[f"{label}/{name}"]={"pass":ok,"traceEntries":trace_entries}
for row in read("After/RegressionResults.json"):
    if row["name"]!="ItemMotionAndVisibility":
        checks[row["name"]]={"pass":row["pass"],"result":row["result"]}

with (root/"FootContactComparison-After.csv").open() as stream:
    contact=list(csv.DictReader(stream))
checks["Every shoe contact comparison"]={
    "pass":len(contact)==50 and all(
        float(r["penetration_frames_after"])==0 and float(r["inversion_frames_after"])==0
        and float(r["ground_frames_12_after"])>0 and float(r["contact25_weighted_mean_mps_after"])<float(r["contact25_weighted_mean_mps_before"])
        and float(r["contact12_weighted_mean_mps_after"])<float(r["contact12_weighted_mean_mps_before"])
        for r in contact),
    "rows":len(contact),
}
memory=read("MatchedPerformance.json")
checks["Matched conditions"]={"pass":all(memory["conditions_match"].values()) and all(memory["historical_conditions_match"].values()),"conditions":memory["conditions_match"]}
before=read("HistoricalNative/Performance/ItemAllocationControl.json")
after=read("After/Performance/ItemAllocationControl.json")
checks["Native allocation marker control"]={
    "pass":before["visibilityBytes"]==65536 and before["tagBytes"]==30720
    and after["visibilityBytes"]==0 and after["tagBytes"]==0
    and before["visibilitySamples"]==after["visibilitySamples"]==before["tagSamples"]==after["tagSamples"]==1
    and before["cycles"]==after["cycles"]==1024
    and before["realPooledItem"]==after["realPooledItem"] and before["children"]==after["children"]
    and before["actualTrigger"]==after["actualTrigger"] and after["finalChildrenVisible"],
    "originalBytes":before["visibilityBytes"]+before["tagBytes"],"correctedBytes":after["visibilityBytes"]+after["tagBytes"],
}
for name in ("Shared_Run_18_30fps","Shared_Run_18_60fps","HighSpeedFoot_18_60"):
    capture=read(f"After/Videos/{name}.json")
    encoded=read(f"After/Videos/{name}-encoded.json")
    path=root/f"After/Videos/{name}.mp4"
    checks[name]={"pass":capture["dropped"]==0 and capture["frames"]==encoded["decoded_frames"]==encoded["decoded_unique_frames"]
                  and encoded["full_decode_passed"] and hashlib.file_digest(path.open("rb"),"sha256").hexdigest()==encoded["sha256"],
                  "frames":capture["frames"],"fps":capture["fps"]}
preserved=read("AssetIntegrity.json")
checks["Asset preservation"]={"pass":all(row["total"]==row["exact"] for row in preserved["categories"].values())
                             and all(row["bytes_match"] and row["guid_match"] for row in preserved["source_fbx"])
                             and preserved["private_asset_differences"]==0 and preserved["owner_surface_application_preserved"]}
owner=read("OwnerPreservation.json")
checks["Owner restored"]={"pass":owner["rawProgressMatch"] and owner["rawKeyTypeValueDifferences"]==0 and owner["beforeKeys"]==owner["afterKeys"]==40 and owner["sceneMatched"] and owner["dirtyMatched"] and not owner["compilationFailed"] and owner["consoleErrors"]==0}
console=read("After/EditorConsole.json")["groundTruth"]
checks["Final private Editor console"]={"pass":console["consoleErrors"]==0 and not console["compilationFailed"],"consoleErrors":console["consoleErrors"],"consoleWarnings":console["consoleWarnings"]}
source_paths={
    "Assets/Runner/Scripts/SharedRunningContact.cs",
    "Assets/3D Runner Engine/Scripts/Gameplay/D3Item.cs",
    "Assets/3D Runner Engine/Scripts/Gameplay/D3CoinRotation.cs",
}
tested={r["path"]:r["sha256"] for r in read("FinalRevision.json")["assets"] if r["path"] in source_paths}
checks["Final native tested source bytes"]={"pass":set(tested)==source_paths and all(hashlib.file_digest(Path(path).open("rb"),"sha256").hexdigest()==sha for path,sha in tested.items()),"paths":sorted(tested)}
manifest=read("NativeSnapshotManifest.json")
checks["Private raw snapshot preservation"]={"pass":{row["file"] for row in manifest if row["verified"] and row["file"].endswith(".snap")}=={"OwnerLongSession.snap","Before.snap","HistoricalNative.snap","After.snap"},"files":len(manifest)}
report={"finalPass":all(row["pass"] for row in checks.values()),"checks":checks,
        "scope":"Consolidated from recorded native traces, actual per-vertex data, decoded frames, save/asset integrity, exact tested source and real profiler results. Initial harness failures are retained separately with their successful retests."}
(root/"FinalChecks.json").write_text(json.dumps(report,indent=2)+"\n")
failed=[key for key,row in checks.items() if not row["pass"]]
print(f"{len(checks)-len(failed)}/{len(checks)} consolidated checks verified")
if failed:
    raise SystemExit("Failed: "+", ".join(failed))
