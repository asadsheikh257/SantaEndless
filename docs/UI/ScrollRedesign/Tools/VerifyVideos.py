"""Decode the native Editor videos and make review sheets without changing them."""
import csv
import hashlib
import json
import math
import subprocess
from pathlib import Path

from PIL import Image, ImageDraw

root = Path("docs/UI/ScrollRedesign")
temp = Path("Temp/OptionBQA")
encoder = (temp / "Encoder.txt").read_text(encoding="utf-8-sig").strip()
review = root / "VideoReview"
review.mkdir(exist_ok=True)

for path in sorted((root / "Videos").glob("*.mp4")):
    metadata = json.loads(path.with_suffix(".json").read_text(encoding="utf-8-sig"))
    rows = list(csv.DictReader(path.with_suffix(".csv").open(encoding="utf-8-sig")))
    decoded = subprocess.check_output(
        [encoder, "-v", "error", "-i", str(path), "-map", "0:v:0", "-f", "framemd5", "-"],
        text=True,
    )
    checksums = [line.split(",")[-1].strip() for line in decoded.splitlines()
                 if line and not line.startswith("#")]
    frames = [int(row["unity_frame"]) for row in rows]
    result = {
        "video": path.name,
        "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
        "native_frames": metadata["frames"],
        "decoded_frames": len(checksums),
        "trace_frames": len(frames),
        "distinct_decoded_images": len(set(checksums)),
        "contiguous_unity_frames": all(b == a + 1 for a, b in zip(frames, frames[1:])),
        "native_skipped_frames": metadata["skipped"],
        "fps": metadata["fps"],
        "observed_panels": sorted(set(row["panel"] for row in rows)),
    }
    result["pass"] = (result["native_frames"] == result["decoded_frames"] == result["trace_frames"]
                      and result["contiguous_unity_frames"] and result["native_skipped_frames"] == 0)
    (review / (path.stem + ".json")).write_text(json.dumps(result, indent=2), encoding="utf-8")
    if not result["pass"]:
        raise RuntimeError(result)
    stamps = [(metadata["seconds"] - 1 / metadata["fps"]) * i / 11 for i in range(12)]
    w, h, pad = 240, 426, 10
    sheet = Image.new("RGB", (4 * (w + pad) + pad, 3 * (h + 30 + pad) + pad), "#14242e")
    draw = ImageDraw.Draw(sheet)
    for i, stamp in enumerate(stamps):
        png = temp / f"review-{path.stem}-{i}.png"
        subprocess.run([encoder, "-v", "error", "-y", "-ss", str(stamp), "-i", str(path),
                        "-frames:v", "1", "-vf", f"scale={w}:{h}", str(png)], check=True)
        with Image.open(png) as frame:
            x, y = pad + (i % 4) * (w + pad), pad + (i // 4) * (h + 30 + pad)
            sheet.paste(frame.convert("RGB"), (x, y))
            draw.text((x, y + h + 5), f"{stamp:05.2f}s / actual Editor", fill="white")
    sheet.save(review / (path.stem + "-sheet.jpg"), quality=92)
    print(f"{path.name}: {len(checksums)} decoded frames, {len(frames)} traced native frames, no gaps")
