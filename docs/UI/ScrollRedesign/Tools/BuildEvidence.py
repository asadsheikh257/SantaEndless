"""Generate CSV registers from the actual saved native reports and trace records."""
import csv
import json
import re
from pathlib import Path

root = Path("docs/UI/ScrollRedesign")


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


rows = []
for path in sorted((root / "Traces").glob("*.json")):
    data = read(path)
    if not isinstance(data, list):
        continue
    for row in data:
        if "test" not in row or "pass" not in row:
            continue
        result = "PASS" if row["pass"] else "FAIL"
        # The first native control did capture real profiler markers, but it
        # included Editor test lookups. The interrupted corrected control did
        # not establish direct production allocation totals.
        if path.stem == "HudRefreshAllocation":
            result = "LIMITED"
        rows.append([path.stem, row["test"], result, row["frame"], row["panel"],
                     path.relative_to(root).as_posix(), json.dumps(row.get("observation"), ensure_ascii=False)])
native = read(root / "NativeSavedValidation.json")
for result in native["results"]:
    rows.append(["SavedNative", result["name"] + " native references and missing scripts",
                 "PASS" if result["pass"] else "FAIL", "", "", "NativeSavedValidation.json",
                 json.dumps(result, ensure_ascii=False)])
for path in sorted((root / "VideoReview").glob("*.json")):
    result = read(path)
    rows.append(["DecodedVideo", result["video"] + " decoded frame continuity",
                 "PASS" if result["pass"] else "FAIL", "", "", path.relative_to(root).as_posix(),
                 json.dumps(result, ensure_ascii=False)])
rows.append(["Device", "Physical phone orientation, safe area, touch hardware and 30/60 FPS",
             "UNVERIFIED", "", "", "IMPLEMENTATION_REPORT.md", "Editor-only authorized. No build or physical-device test."])
with (root / "TEST_MATRIX.csv").open("w", encoding="utf-8", newline="") as f:
    writer = csv.writer(f)
    writer.writerow(["suite", "check", "result", "native_frame", "panel", "evidence", "observation"])
    writer.writerows(rows)

hierarchy = read(root / "AfterHierarchy.json")
assets = {}
for scene in hierarchy["scenes"]:
    for node in scene["nodes"]:
        image = node.get("image")
        if not image or not image["asset"]:
            continue
        assets.setdefault(image["asset"], set()).add(image["sprite"])
for font in hierarchy["fonts"]:
    assets.setdefault(font, set()).add("Approved TMP font")
for path in (
    "Assets/SantaUI/Generated/Fonts/Santa_Display_Cream.mat",
    "Assets/SantaUI/Generated/Fonts/Santa_Display_Gold.mat",
    "Assets/SantaUI/Generated/Fonts/Santa_Body_Cream.mat",
    "Assets/SantaUI/Generated/Atlases/Santa_core.spriteatlasv2",
    "Assets/SantaUI/Generated/Atlases/Santa_icons.spriteatlasv2",
    "Assets/SantaUI/Generated/Atlases/Santa_brand.spriteatlasv2",
):
    assets.setdefault(path, set()).add("Existing native material/atlas")
with (root / "ASSETS_REUSED.csv").open("w", encoding="utf-8", newline="") as f:
    writer = csv.writer(f)
    writer.writerow(["asset_path", "guid", "native_use", "disposition"])
    for path, uses in sorted(assets.items()):
        meta = Path(path + ".meta").read_text(encoding="utf-8-sig")
        guid = re.search(r"(?m)^guid: ([0-9a-f]+)$", meta).group(1)
        disposition = "Existing original asset"
        if path.endswith("/icon_gift_parcel.png"):
            disposition = "New unique transparent render of the actual NorthStarParcel, shared between Home and Gift Progress"
        elif path.endswith("/Santa_icons.spriteatlasv2"):
            disposition = "Existing atlas GUID preserved; one unique parcel added"
        writer.writerow([path, guid, ", ".join(sorted(uses)), disposition])
print(f"{sum(row[2] == 'PASS' for row in rows)} PASS rows; {sum(row[2] == 'LIMITED' for row in rows)} limited; "
      f"{sum(row[2] == 'FAIL' for row in rows)} final failures; {len(assets)} native asset references.")
