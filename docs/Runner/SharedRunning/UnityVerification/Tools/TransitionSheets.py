"""Inspect exact transition frames selected from real power timer/state traces."""
import csv
import json
import subprocess
from pathlib import Path
from PIL import Image, ImageDraw

root=Path("docs/Runner/SharedRunning/UnityVerification")
temp=Path("Temp/SharedRunningQA")
encoder=(temp/"Encoder.txt").read_text(encoding="utf-8-sig").strip()
for name in ("Power_Rocket_60","Power_Special_60","Power_Buffs_Board_60"):
    file=root/"Videos"/(name+".csv")
    path=root/"Videos"/(name+".mp4")
    if not file.exists() or not path.exists():
        continue
    with file.open() as stream:
        rows=list(csv.DictReader(stream))
    metadata=json.loads((root/"Videos"/(name+".json")).read_text())
    fps=metadata["fps"]
    def on(row,key):
        value=row[key]
        return value.lower()=="true" if value.lower() in ("true","false") else float(value)>0
    events=[]
    for key in ("mounting","rocket_prop","special_prop","magnet_collider","shield","board","jump","multiply"):
        for i in range(1,len(rows)):
            if on(rows[i-1],key)!=on(rows[i],key):
                events.append((i,key+" "+("on" if on(rows[i],key) else "off")))
    for i in range(1,len(rows)):
        if rows[i]["state"] in ("Floating","JumpSecond","Sliding") and rows[i]["state"]!=rows[i-1]["state"]:
            events.append((i,rows[i]["state"]))
    events.sort()
    details=[]
    for idx,label in events:
        for offset in (-5,0,8,16):
            frame=max(0,min(len(rows)-1,idx+offset))
            details.append((frame,label,offset))
    if not details:
        continue
    # Paginate so each pose remains legible; exact decoded frame time is written on every tile.
    for page in range(0,len(details),16):
        window=details[page:page+16]
        page_image=Image.new("RGB",(960,((len(window)+3)//4)*454),"#14262e")
        draw=ImageDraw.Draw(page_image)
        for j,(frame,label,offset) in enumerate(window):
            png=temp/f"{name}-transition-{frame}.png"
            subprocess.run([encoder,"-v","error","-y","-ss",str(frame/fps),"-i",str(path),"-frames:v","1",str(png)],check=True)
            with Image.open(png) as image:
                thumb=image.resize((235,417),Image.Resampling.LANCZOS)
                x=j%4*240;y=j//4*454
                page_image.paste(thumb,(x,y))
                draw.text((x+4,y+419),f"{frame/fps:.3f}s  {label}  {offset:+d}",fill="white")
                draw.text((x+4,y+434),f"{rows[frame]['state']}  {rows[frame]['speed']} u/s",fill="white")
            png.unlink()
        page_image.save(root/"VideoReview"/f"{name}-Transitions-{page//16+1}.jpg",quality=90)
    (root/"VideoReview"/f"{name}-Events.json").write_text(json.dumps(
        [{"frame":i,"seconds":i/fps,"event":label,"row":rows[i]} for i,label in events],indent=2)+"\n")
