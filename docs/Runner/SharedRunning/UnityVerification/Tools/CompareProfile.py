import csv,json,statistics
from pathlib import Path
before=Path("docs/Runner/Distance500/UnityVerification/Performance")
after=Path("docs/Runner/SharedRunning/UnityVerification/Performance")
def read(path):
    with path.open() as stream:return list(csv.DictReader(stream))
def ordinary(rows):
    begin=float(rows[0]["wall_s"])
    return [r for r in rows if float(r["wall_s"])-begin<=30 and r["normal"]=="True" and r["board"]=="False" and r["magnet"]=="False"]
def summary(rows):
    if not rows:return {"samples":0}
    times=sorted(float(r["frame_ms"]) for r in rows)
    return {"samples":len(rows),"mean_ms":statistics.mean(times),"p50_ms":times[int(.5*(len(times)-1))],
        "p95_ms":times[int(.95*(len(times)-1))],"p99_ms":times[int(.99*(len(times)-1))],
        "draws":statistics.mean(float(r["draws"]) for r in rows),
        "triangles":statistics.mean(float(r["triangles"]) for r in rows),
        "gc_bytes_per_frame":statistics.mean(float(r["gc_bytes"]) for r in rows),
        "allocated_MiB_mean":statistics.mean(float(r["used_bytes"])/2**20 for r in rows)}
b=json.loads((before/"Conditions.json").read_text());a=json.loads((after/"Conditions.json").read_text())
fields=["width","height","vSyncCount","targetFrameRate","captureFramerate","gpu","api","quality","pipeline"]
result={"conditions_before":b,"conditions_after":a,"same_capture_conditions":{k:b[k]==a[k] for k in fields},
        "scope":"Before = earlier native Distance500 controller. After = final SharedRunning, synchronized turn and bind-sole contact. First 30 elapsed seconds of each sample, ordinary no-board/no-magnet frames only. Procedural world and inputs can still diverge, and the Editor/harness costs remain included.",
        "windows":[]}
for speed in ("7","12p5","18"):
    b_rows=read(before/f"RealTime-{speed}.csv");a_rows=read(after/f"RealTime-{speed}.csv")
    result["windows"].append({"speed":speed,"before_ordinary":summary(ordinary(b_rows)),"after_ordinary":summary(ordinary(a_rows)),
        "before_full":json.loads((before/f"RealTime-{speed}.json").read_text()),"after_full":json.loads((after/f"RealTime-{speed}.json").read_text())})
result["memory_before"]=json.loads((before/"Checkpoints.json").read_text())
result["memory_after"]=json.loads((after/"Checkpoints.json").read_text())
(after/"MatchedComparison.json").write_text(json.dumps(result,indent=2)+"\n")
for w in result["windows"]:
    print(w["speed"],w["before_ordinary"],w["after_ordinary"])
print("conditions",result["same_capture_conditions"])
