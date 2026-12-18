"""Side-by-side native stills with measured phase labels, no frame alteration."""
import csv
from pathlib import Path
from PIL import Image, ImageDraw

root = Path("docs/Runner/Distance500/UnityVerification")
gait = root / "Gait"
output = root / "BeforeAfter"
output.mkdir(exist_ok=True)

def rows(label, speed):
    with (gait/f"{label}-{speed}.csv").open() as stream:
        return list(csv.DictReader(stream))

def phase(r, index):
    return float(r[index*2]["phase"]) % 1

def circular(a,b):
    return abs((a-b+.5)%1-.5)

def compare(speed, camera, left="Before", right="FinalSkin"):
    aa, bb = rows(left,speed), rows(right,speed)
    indices = (12,24,36,48,60,72) if camera=="side" else (24,48)
    # Use the closest sampled phase available across the two actual runs.
    a,b = min(((i,j) for i in indices for j in indices),
              key=lambda x:circular(phase(aa,x[0]),phase(bb,x[1])))
    sources = [gait/f"{left}-{speed}-{a}-{camera}.jpg",
               gait/f"{right}-{speed}-{b}-{camera}.jpg"]
    im=Image.new("RGB",(1280,680),"#14262e")
    draw=ImageDraw.Draw(im)
    for i,(path,label,index,data) in enumerate(zip(sources,(left,right),(a,b),(aa,bb))):
        with Image.open(path) as native:
            im.paste(native.convert("RGB"),(640*i,32))
        draw.text((640*i+12,10),f"{label} | {speed.replace('p','.')} u/s | phase {phase(data,index):.3f}",fill="white")
    im.save(output/f"{left}-{right}-{speed}-{camera}.jpg",quality=93)

for speed in ("7","12p5","18"):
    for camera in ("side","front"):
        compare(speed,camera)
compare("18","side","BootFit","FinalSkin")

im=Image.new("RGB",(720,680),"#14262e")
draw=ImageDraw.Draw(im)
for i,(caption,name) in enumerate((("Reviewed level grid","Before-Levels.png"),("Native verified grid","Levels-720x1280-first.png"))):
    with Image.open(root/"Screens"/name) as picture:
        im.paste(picture.resize((360,640),Image.Resampling.LANCZOS),(360*i,30))
    draw.text((360*i+10,9),caption,fill="white")
im.save(output/"LevelGrid720.jpg",quality=94)
