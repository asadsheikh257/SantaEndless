"""Verify the committed Editor test traces and capture hashes with Python 3."""
from pathlib import Path
from hashlib import sha256
import json
import re
import struct

root = Path(__file__).resolve().parent

def read(name):
    return json.loads((root / name).read_text(encoding="utf-8-sig"))

def rect(value):
    values = tuple(float(n) for n in re.findall(r"[-+]?\d+(?:\.\d+)?", value))
    assert len(values) == 4, value
    return values

def vector(value):
    values = tuple(float(n) for n in re.findall(r"[-+]?\d+(?:\.\d+)?", value))
    assert len(values) == 2, value
    return values

def within(a, b):
    x, y, w, h = a
    bx, by, bw, bh = b
    return w > 0 and h > 0 and x >= bx - 1 and y >= by - 1 and x+w <= bx+bw+1 and y+h <= by+bh+1

traces = {}
for suite in ("Core", "Layout", "Tours", "Reload", "DeliveryViews"):
    rows = read(f"Traces/{suite}.json")
    assert rows[-1]["what"] == "Finished", suite
    checks = [r for r in rows if isinstance(r.get("detail"), dict) and "pass" in r["detail"]]
    assert all(r["detail"]["pass"] for r in checks), suite
    traces[suite] = len(checks)

scene = read("SceneVerification.json")
assert scene["hadLegacy"] == 1
assert scene["homeControlsAndLayoutPreserved"] and scene["secondInstallSame"] and scene["validatedTwice"]
assert scene["saved"]["homeEntryCount"] == scene["saved"]["purchaseButtonCount"] == 1
assert not scene["saved"]["oldHomeButton"] and not scene["saved"]["dirty"]
assert "553" in scene["accounting"] and "206" in scene["persistence"]

tour = read("Traces/Tours.json")
confirmations = [r for r in tour if r["what"].startswith("One confirmed delivery ")]
expected = [(name, i) for name in ("gift-street", "lantern-lane") for i in range(1, 11)]
actual = [(r["what"].split()[-3], int(r["what"].split()[-1])) for r in confirmations]
assert actual == expected, actual
assert tour[-1]["state"]["completed"] == 2 and tour[-1]["state"]["bank"] == 3738
reload = read("Traces/Reload.json")
assert reload[-1]["state"]["completed"] == 2 and reload[-1]["state"]["bank"] == 3738

capture_count = 0
layouts = set()
for image in sorted((root / "Screens").glob("*.png")):
    data = image.read_bytes()
    meta = read(f"Screens/{image.name}.capture.json")
    assert data[:8] == b"\x89PNG\r\n\x1a\n"
    width,height = struct.unpack(">II",data[16:24])
    assert (width,height) == (meta["width"],meta["height"])
    assert sha256(data).hexdigest() == meta["sha256"], image
    assert meta["state"]["panel"] == meta["panel"] and meta["state"]["frame"] == meta["frame"]
    if meta.get("geometry"):
        g=meta["geometry"]
        assert g["active"] == [meta["panel"]]
        content=rect(g["content"])
        safe=rect(g["screenRect"])
        assert within(content,safe), image
        reserved=safe[1]+safe[3]-(content[1]+content[3])
        assert abs(reserved-90*width/720)<=1.1, image
        for button in g["buttons"]:
            assert within(rect(button["bounds"]),content), image
        for label in g["texts"]:
            size,drawn=vector(label["rect"]),vector(label["rendered"])
            assert all(s>0 and d<=s+2 for s,d in zip(size,drawn)), image
        layouts.add((width,height))
    capture_count += 1
assert layouts == {(720,1280),(768,1024),(1080,2400),(360,640)}
restore=read("ProgressRestoration.json")
assert restore["restored"] == 39 and restore["rawKeyTypeValueDifferences"] == 0
preserved=read("Preservation.json")
assert preserved["other_differences"] == 0 and preserved["scene_guid_meta_intact"]
console=read("Console.json")
assert not console["newErrors"]
for line in (root/"SHA256SUMS.txt").read_text(encoding="utf-8").splitlines():
    digest, filename=line.split("  ",1)
    assert sha256((root/filename).read_bytes()).hexdigest()==digest, filename
print("Verified",capture_count,"native screenshots, 20 ordered confirmations, 5 completed test suites,",sum(traces.values()),"live assertions.")
print("Assertions by suite",traces)
print("Saved scene, 90-unit reservation, asset preservation and progress restoration verified.")
