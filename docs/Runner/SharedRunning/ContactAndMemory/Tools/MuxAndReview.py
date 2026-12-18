"""Mux native Unity captures, verify unique frames and produce local review sheets.

The Unity Editor capture clock advances once per encoded frame. This is video
evidence, separate from the real-time ProfilerRecorder samples.
"""
import array
import csv
import hashlib
import json
import math
import subprocess
import sys
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageStat

root = Path("docs/Runner/SharedRunning/ContactAndMemory/After")
doc = root / "Videos"
temp = Path("Temp/FootContactQA")
encoder = (temp / "Encoder.txt").read_text(encoding="utf-8-sig").strip()
review = root / "VideoReview"
review.mkdir(exist_ok=True, parents=True)


def ffmpeg(*args, **kwargs):
    return subprocess.run([encoder, "-v", "error", *map(str, args)], check=True, **kwargs)


def sheet(path, name, seconds, metadata):
    if name.startswith("Boot_"):
        times = [0.15 + i * 0.30 for i in range(12)]
        width, height, columns = 240, 426, 4
    elif name.startswith("Power_"):
        values = [0.30, 0.85, 1.2, 1.6, 2.1, 3.0, 4.3, 5.9, 9.5,
                  seconds - 3.0, seconds - 1.8, seconds - 0.2]
        times = sorted(set(max(.05, min(seconds - .1, t)) for t in values))
        width, height, columns = 240, 426, 4
    else:
        times = [0.1, 0.55, 1.05, 1.5, 2.4, 3.4, 5, 8, seconds * .35, seconds * .5,
                 seconds * .65, seconds * .8, seconds * .9, seconds - .25]
        times = sorted(set(max(.05, min(seconds - .1, t)) for t in times))
        width, height, columns = 216, 384, 5
    pad = 10
    label_h = 23
    image = Image.new("RGB", (columns * (width+pad) + pad,
                            math.ceil(len(times)/columns)*(height+label_h+pad) + pad), "#111923")
    draw = ImageDraw.Draw(image)
    for index, stamp in enumerate(times):
        png = temp / f"{name}-review-{index}.png"
        ffmpeg("-y", "-ss", stamp, "-i", path, "-frames:v", 1, png)
        with Image.open(png) as frame:
            frame = frame.convert("RGB")
            frame.thumbnail((width, height), Image.Resampling.LANCZOS)
            x = pad + (index % columns) * (width+pad)
            y = pad + (index // columns) * (height+label_h+pad)
            image.paste(frame, (x, y))
            draw.text((x, y+height+3), f"{stamp:06.2f} s / {metadata['fps']} FPS", fill="#ffffff")
        png.unlink()
    image.save(review / (name+"-sheet.jpg"), quality=92)


def run(name):
    metadata = json.loads((doc / (name+".json")).read_text())
    rows_path = doc / (name+".csv")
    if not rows_path.exists():
        rows_path = root / "Levels" / (name+".csv")
    with rows_path.open(encoding="utf-8-sig") as stream:
        rows = list(csv.DictReader(stream))
    frames = metadata["frames"]
    frame_key = "unityFrame" if "unityFrame" in rows[0] else "frame"
    frame_ids = [int(row[frame_key]) for row in rows]
    assert len(rows) == frames and metadata["dropped"] == 0, (name, len(rows), metadata)
    assert all(b == a+1 for a,b in zip(frame_ids, frame_ids[1:])), name
    pcm = temp / (name+".f32")
    video = temp / (name+".mp4")
    path = doc / (name+".mp4")
    assert pcm.stat().st_size == metadata["samples"] * 8, name
    ffmpeg("-y", "-i", video, "-f", "f32le", "-ar", metadata["rate"], "-ac", 2,
           "-i", pcm, "-c:v", "copy", "-c:a", "aac", "-b:a", "160k",
           "-movflags", "+faststart", path)
    md5 = ffmpeg("-i", path, "-map", "0:v:0", "-f", "framemd5", "-", capture_output=True, text=True)
    decoded = [r for r in md5.stdout.splitlines() if r and not r.startswith("#")]
    assert len(decoded) == frames, (name, len(decoded), frames)
    ffmpeg("-i", path, "-map", "0:a:0", "-f", "null", "-")
    hashes = {r.get("rawSha256") for r in rows if r.get("rawSha256")}
    native = doc / (name+"-NativeFrame30.png")
    colour = None
    if native.exists():
        decoded_png = doc / (name+"-DecodedFrame30.png")
        ffmpeg("-y", "-i", path, "-vf", r"select=eq(n\,30)", "-fps_mode", "passthrough",
               "-frames:v", 1, decoded_png)
        with Image.open(native) as original, Image.open(decoded_png) as encoded:
            difference = ImageStat.Stat(ImageChops.difference(original.convert("RGB"), encoded.convert("RGB")))
            colour = {"mean_absolute_rgb": difference.mean, "rms_rgb": difference.rms}
    stats = {"bytes": path.stat().st_size, "sha256": hashlib.sha256(path.read_bytes()).hexdigest(),
             "decoded_frames": len(decoded), "decoded_unique_frames": len({r.rsplit(",", 1)[-1].strip() for r in decoded}),
             "native_unique_sample_hashes": len(hashes), "first_unity_frame": frame_ids[0],
             "last_unity_frame": frame_ids[-1], "fps": metadata["fps"], "seconds": metadata["seconds"],
             "audio_seconds": metadata["samples"]/metadata["rate"], "native_vs_encoded_frame_30":colour,
             "full_decode_passed": True}
    peak = 0.0
    energy, count = 0.0, 0
    with pcm.open("rb") as stream:
        while chunk := stream.read(96000):
            values = array.array("f", chunk)
            peak = max(peak, max(values), -min(values))
            energy += sum(v*v for v in values)
            count += len(values)
    stats["audio_peak"] = peak
    stats["audio_rms"] = math.sqrt(energy/count) if count else 0
    if "z" in rows[0] and "speed" in rows[0] and metadata.get("observations", {}).get("requestedHold") is not None:
        instantaneous = [(float(b["z"])-float(a["z"]))*metadata["fps"] for a,b in zip(rows, rows[1:])]
        stats["meter_per_second_from_root_mean"] = sum(instantaneous)/len(instantaneous)
        stats["actual_authority_speed_min"] = min(float(row["speed"]) for row in rows)
        stats["actual_authority_speed_max"] = max(float(row["speed"]) for row in rows)
    (doc / (name+"-encoded.json")).write_text(json.dumps(stats, indent=2)+"\n")
    sheet(path, name, metadata["seconds"], metadata)
    print(name, json.dumps(stats), flush=True)


for label in sys.argv[1:]:
    run(label)
