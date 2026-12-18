"""Summarize the isolated actual Unity profiles, native roots and allocation controls."""
import csv
import json
import statistics
from pathlib import Path

ROOT = Path("docs/Runner/SharedRunning/ContactAndMemory")
LABELS = ("HistoricalNative", "Before", "After")
MIB = 2 ** 20


def read(label, file):
    path = ROOT / label / "Performance" / file
    return json.loads(path.read_text(encoding="utf-8-sig")) if path.is_file() else None


def checkpoint_summary(rows):
    if not rows:
        return None
    indices = {r["label"]: r for r in rows}
    def point(label):
        r = indices[label]
        return dict(used_MiB=r["used"]/MIB, reserved_MiB=r["reserved"]/MIB,
                    managed_MiB=r["managed"]/MIB, heap_MiB=r["heap"]/MIB,
                    gfx_MiB=r["gfx"]/MIB, private_MiB=r["privateBytes"]/MIB if r["privateBytes"]>0 else None,
                    pid=r["pid"], uptime_s=r["uptimeSeconds"],
                    scene_referenced=r["sceneReferenced"], owners=r["ownerState"],
                    cameras=r["activeCameras"], scenes=r["scenes"], listeners=r["activeListeners"])
    warm, first, last = point("warmHome"), point("home-1"), point("home-5")
    return {"warm_home":warm, "home_after_first_retry":first,"home_after_fifth_retry":last,
            "retry_used_delta_MiB":last["used_MiB"]-first["used_MiB"],
            "warm_to_final_used_delta_MiB":last["used_MiB"]-warm["used_MiB"]}


def cpu_rows(label, speed):
    path=ROOT/label/"Performance"/f"RealTime-{speed}.csv"
    with path.open() as stream:
        return list(csv.DictReader(stream))


def distance_matched(before, after):
    # Use distance bins in the common interval to limit route and camera displacement.
    # This is still a procedural Editor run, not a frozen pixel-identical scene.
    first=max(float(before[0]["distance"]),float(after[0]["distance"]))
    last=min(float(before[-1]["distance"]),float(after[-1]["distance"]))
    bins=[]
    for values in (before,after):
        grouped={}
        for row in values:
            distance=float(row["distance"])
            if not first<=distance<=last:
                continue
            grouped.setdefault(int(distance//5),[]).append(row)
        bins.append(grouped)
    common=sorted(set(bins[0])&set(bins[1]))
    fields=("frame_ms","draws","triangles","gc_bytes","used_bytes")
    result={"common_distance_start":first,"common_distance_end":last,"common_5m_bins":len(common)}
    for field in fields:
        result[field]={"before":statistics.mean(statistics.mean(float(row[field]) for row in bins[0][b]) for b in common),
                       "after":statistics.mean(statistics.mean(float(row[field]) for row in bins[1][b]) for b in common)}
    return result


def roots(s):
    if not s:
        return None
    named={(r["area"],r["name"]):r["bytes"]/MIB for r in s["groups"]}
    areas={r["area"]:r["bytes"]/MIB for r in s["areas"]}
    return {"measured_used_MiB":s["used"]/MIB,"root_records":s["records"],"raw_capture_bytes":s["rawSnapshotBytes"],
            "mono_VM_MiB":named.get(("Managers","Mono VM")), "profiler_session_MiB":named.get(("Profiling","ProfilerSession"),0),
            "profiler_MiB":areas.get("Profiling"),"native_object_roots_MiB":areas.get("Objects"),
            "asset_database_MiB":areas.get("AssetDatabase"),"regions":areas}


def allocations(s):
    if not s:
        return None
    paths = s["direct"]
    def sum_for(fragment):
        return sum(v for path,v in paths.items() if fragment in path)
    return {"frames":len(s["frames"]), "direct_player_loop_bytes":sum(paths.values()),
            "item_update_bytes":sum_for("D3Item.Update()"),"item_start_bytes":sum_for("D3Item.Start()"),
            "item_trigger_bytes":sum_for("D3Item.OnTriggerEnter()"),
            "coin_rotation_trigger_bytes":sum_for("D3CoinRotation.OnTriggerEnter()"),
            "animation_manager_bytes":sum_for("D3AnimationManager.LateUpdate()"),
            "animation_manager_ms":next((v for k,v in s["componentTimes"].items() if "D3AnimationManager.LateUpdate()" in k),None)}


def main():
    data={}
    for label in LABELS:
        conditions=read(label,"Conditions.json")
        rows=read(label,"Checkpoints.json")
        if not conditions or not rows:
            continue
        data[label]={"conditions":conditions,"memory":checkpoint_summary(rows),
                     "real_time":{speed:read(label,f"RealTime-{speed}.json") for speed in ("7","12p5","18")},
                     "native_roots":roots(read(label,"NativeMemoryAreas.json")),
                     "allocation_paths":allocations(read(label,"NativeAllocations.json")),
                     "item_control":read(label,"ItemAllocationControl.json")}
    owner=roots(read("OwnerLongSession","NativeMemoryAreas.json"))
    result={"versions":data,"long_running_owner_failure_panel":owner,
            "original_reported_editor_delta_MiB":318.795795440674,
            "scope":"Native snapshots, frame counters and call stacks from Unity Editor. Native roots, aggregate profiler totals and graphics counters describe overlapping sets and cannot be summed as a reconciliation."}
    condition_keys=("width","height","vSyncCount","targetFrameRate","captureFramerate","unityVersion","gpu","api","quality","shadowDistance","pipeline","seed","startDistance","duration")
    if "Before" in data and "After" in data:
        result["conditions_match"]={k:data["Before"]["conditions"][k]==data["After"]["conditions"][k] for k in condition_keys}
        result["matched_distance_bins"]={speed:distance_matched(cpu_rows("Before",speed),cpu_rows("After",speed)) for speed in ("7","12p5","18")}
    if "HistoricalNative" in data and "Before" in data:
        result["historical_fresh_warm_home_delta_MiB"]=data["Before"]["memory"]["warm_home"]["used_MiB"]-data["HistoricalNative"]["memory"]["warm_home"]["used_MiB"]
        result["historical_conditions_match"]={k:data["HistoricalNative"]["conditions"][k]==data["Before"]["conditions"][k] for k in condition_keys}
    (ROOT/"MatchedPerformance.json").write_text(json.dumps(result,indent=2)+"\n")
    for label,v in data.items():
        print(label,"warm",v["memory"]["warm_home"]["used_MiB"],"post5",v["memory"]["home_after_fifth_retry"]["used_MiB"],
              "roots",v["native_roots"],"allocations",v["allocation_paths"])


if __name__=="__main__":
    main()
