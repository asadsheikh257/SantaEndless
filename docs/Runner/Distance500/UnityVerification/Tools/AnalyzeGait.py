"""Summarize native baked dressed-boot vertices, cadence and planted contact."""
import csv
import json
import statistics
from pathlib import Path

folder = Path("docs/Runner/Distance500/UnityVerification/Gait")


def gait(label, speed, side):
    with (folder / f"{label}-{speed}.csv").open() as stream:
        rows = [r for r in csv.DictReader(stream)
                if r["side"] == str(side) and r["state"] == "Rum" and r["transition"] == "0"]
    sole = [float(r["sole_mm"]) for r in rows]
    foot = [float(r["foot_up_dot"]) for r in rows]
    toe = [float(r["toe_up_dot"]) for r in rows]
    knee = [float(r["knee_bend"]) for r in rows]
    near, heels, toes = [], [], []
    for a, b in zip(rows, rows[1:]):
        elapsed = float(b["time"]) - float(a["time"])
        if elapsed <= 0 or int(b["frame"]) != int(a["frame"]) + 1:
            continue
        delta = (abs(float(b["heel_z"])-float(a["heel_z"]))/elapsed,
                 abs(float(b["tip_z"])-float(a["tip_z"]))/elapsed)
        if max(float(a["sole_mm"]), float(b["sole_mm"])) < 22:
            near.extend(delta)
        if max(float(a["sole_mm"]), float(b["sole_mm"])) <= 8 and min(float(a["foot_up_dot"]), float(b["foot_up_dot"])) > .995:
            heels.append(delta[0])
            toes.append(delta[1])
    def med(xs):
        return statistics.median(xs) if xs else None
    elapsed = float(rows[-1]["time"]) - float(rows[0]["time"])
    return dict(label=label, speed=speed, side="left" if side == 0 else "right",
                frames=len(rows), min_sole_mm=min(sole), max_sole_mm=max(sole),
                sole_penetrating_frames=sum(s < 0 for s in sole),
                foot_up_min=min(foot), toe_up_min=min(toe), inverted_frames=sum(f < 0 for f in foot),
                knee_min=min(knee), knee_max=max(knee),
                cycles_hz=(float(rows[-1]["phase"])-float(rows[0]["phase"]))/elapsed,
                measured_root_mps=(float(rows[-1]["root_z"])-float(rows[0]["root_z"]))/elapsed,
                near_road_marker_median_mps=med(near), flat_support_pairs=len(heels),
                flat_heel_median_mps=med(heels), flat_heel_max_mps=max(heels) if heels else None,
                flat_tip_median_mps=med(toes))


results = [gait(label, speed, side) for label in ("Before", "Grounded", "BootFit", "FinalSkin")
           for speed in ("7", "12p5", "18") for side in range(2)]
(folder / "GaitSummary.json").write_text(json.dumps(results, indent=2) + "\n")
with (folder / "GaitSummary.csv").open("w", newline="") as stream:
    out = csv.DictWriter(stream, results[0].keys())
    out.writeheader()
    out.writerows(results)
print("Actual live measurements; flat support uses sole <= 8 mm and foot up dot > .995 on adjacent frames.")
for r in results:
    if r["label"] in ("Before","FinalSkin"):
        print(r["label"], r["speed"], r["side"], "sole min", round(r["min_sole_mm"],3),
              "inverted", r["inverted_frames"], "flat heel", r["flat_heel_median_mps"])
