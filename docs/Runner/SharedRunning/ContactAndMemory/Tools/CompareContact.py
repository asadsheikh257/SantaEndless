"""Compare native baked-shoe measurements without estimating contact from bones alone."""
import csv
import json
import math
import statistics
from pathlib import Path

ROOT = Path("docs/Runner/SharedRunning/ContactAndMemory")


def median(values):
    return statistics.median(values) if values else None


def percentile(values, p):
    return sorted(values)[int((len(values) - 1) * p)] if values else None


def analyze(folder):
    results = {}
    for path in sorted((folder / "Gait").glob("*.csv")):
        player, speed, clock = path.stem.split("-")
        with path.open(encoding="utf-8-sig") as stream:
            rows = list(csv.DictReader(stream))
        for side in ("0", "1"):
            selected = [r for r in rows if r["side"] == side]
            if len(selected) < 2:
                continue
            near, flat = [], []
            for a, b in zip(selected, selected[1:]):
                dt = float(b["time"]) - float(a["time"])
                if dt <= 0 or int(b["frame"]) - int(a["frame"]) != 1:
                    continue
                heel = abs(float(b["heel_z"]) - float(a["heel_z"])) / dt
                if max(float(a["sole_mm"]), float(b["sole_mm"])) < 25:
                    near.append(heel)
                if max(float(a["sole_mm"]), float(b["sole_mm"])) < 12 and min(float(a["foot_up_dot"]), float(b["foot_up_dot"])) > 0.90:
                    flat.append(heel)
            counts = [float(r["sole_mm"]) for r in selected]
            contact = {}
            for cutoff in ("12", "25"):
                pairs = [r for r in selected if int(r[f"contact{cutoff}_count"]) > 0]
                vertex_pairs = sum(int(r[f"contact{cutoff}_count"]) for r in pairs)
                contact[f"contact{cutoff}_frame_pairs"] = len(pairs)
                contact[f"contact{cutoff}_vertex_pairs"] = vertex_pairs
                contact[f"contact{cutoff}_weighted_mean_mps"] = (
                    sum(int(r[f"contact{cutoff}_count"]) * float(r[f"contact{cutoff}_mean_mps"]) for r in pairs) / vertex_pairs
                    if vertex_pairs else None
                )
                contact[f"contact{cutoff}_median_frame_mps"] = median([float(r[f"contact{cutoff}_mean_mps"]) for r in pairs])
                contact[f"contact{cutoff}_p95_frame_mps"] = percentile([float(r[f"contact{cutoff}_mean_mps"]) for r in pairs], .95)
            key = f"{player}-{speed}-{clock}-{side}"
            elapsed = float(selected[-1]["time"]) - float(selected[0]["time"])
            results[key] = dict(
                player=int(player), speed=speed, clock=int(clock), side=int(side), frames=len(selected),
                min_sole_mm=min(counts), max_sole_mm=max(counts),
                ground_frames_12=sum(y < 12 for y in counts),
                ground_frames_25=sum(y < 25 for y in counts),
                penetration_frames=sum(y < -2 for y in counts),
                inversion_frames=sum(float(r["foot_up_dot"]) < 0 for r in selected),
                min_bend=min(float(r["knee_bend"]) for r in selected),
                max_bend=max(float(r["knee_bend"]) for r in selected),
                root_mps=(float(selected[-1]["root_z"])-float(selected[0]["root_z"]))/elapsed,
                cycles_per_second=(float(selected[-1]["phase"])-float(selected[0]["phase"]))/elapsed,
                near_heel_median_mps=median(near), near_heel_pairs=len(near),
                flat_heel_median_mps=median(flat), flat_heel_pairs=len(flat),
                upper_length_range=max(float(r["upper_length"]) for r in selected)-min(float(r["upper_length"]) for r in selected),
                lower_length_range=max(float(r["lower_length"]) for r in selected)-min(float(r["lower_length"]) for r in selected),
                **contact,
            )
    return results


def main():
    import sys
    label = sys.argv[1] if len(sys.argv) > 1 else "After"
    before = analyze(ROOT / "Before")
    after = analyze(ROOT / label)
    if before:
        (ROOT / "Before" / "GaitSummary.json").write_text(json.dumps(list(before.values()), indent=2) + "\n")
    if label == "Before":
        print(f"Baseline: {len(before)} actual foot/clock rows")
        return
    if not after:
        print("No candidate samples yet")
        return
    (ROOT / label / "GaitSummary.json").write_text(json.dumps(list(after.values()), indent=2) + "\n")
    matched = []
    for key, a in after.items():
        if key not in before:
            continue
        b = before[key]
        row = {k:a[k] for k in ("player","speed","clock","side")}
        for name in (
            "min_sole_mm", "ground_frames_12","ground_frames_25","penetration_frames","inversion_frames",
            "contact12_weighted_mean_mps","contact25_weighted_mean_mps","contact12_frame_pairs","contact25_frame_pairs",
            "contact12_median_frame_mps","contact12_p95_frame_mps","contact25_median_frame_mps","contact25_p95_frame_mps",
            "near_heel_median_mps","flat_heel_median_mps","near_heel_pairs","flat_heel_pairs","root_mps","cycles_per_second",
        ):
            row[name+"_before"],row[name+"_after"]=b[name],a[name]
        matched.append(row)
        if a["speed"] == "18":
            print(key, "near25", b["contact25_weighted_mean_mps"], "->", a["contact25_weighted_mean_mps"], "near12",
                  b["contact12_weighted_mean_mps"], "->", a["contact12_weighted_mean_mps"], "frames12", a["ground_frames_12"], "sole", a["min_sole_mm"])
    if matched:
        with (ROOT / f"FootContactComparison-{label}.csv").open("w", newline="") as stream:
            writer=csv.DictWriter(stream,fieldnames=list(matched[0]))
            writer.writeheader()
            writer.writerows(matched)


if __name__ == "__main__":
    main()
