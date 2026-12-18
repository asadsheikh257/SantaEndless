import csv, json, math, statistics, sys
from pathlib import Path
from PIL import Image,ImageDraw
base=Path("docs/Runner/SharedRunning/UnityVerification")
label=sys.argv[1] if len(sys.argv)>1 else "Raw"
rows=[]
for f in sorted((base/"Gait").glob(label+"-*.csv")):
    _,char,speed=f.stem.split("-")
    for side in (0,1):
        with f.open() as source:
            data=[r for r in csv.DictReader(source) if r["side"]==str(side) and r["state"]=="Rum" and r["transition"]=="0" and r["grounded"]=="1"]
        if len(data)<3: continue
        def col(k):return [float(r[k]) for r in data]
        ground=col("sole_mm")
        foot_up=col("foot_up_dot")
        near=[];flat=[]
        for a,b in zip(data,data[1:]):
            dt=float(b["time"])-float(a["time"])
            if dt<=0 or int(b["frame"])-int(a["frame"])!=1:continue
            dz=abs(float(b["heel_z"])-float(a["heel_z"]))/dt
            if max(float(a["sole_mm"]),float(b["sole_mm"]))<25:near.append(dz)
            if max(float(a["sole_mm"]),float(b["sole_mm"]))<12 and min(float(a["foot_up_dot"]),float(b["foot_up_dot"]))>.90:flat.append(dz)
        contact=[(float(r["phase"])%1, float(r["sole_mm"]),float(r["ankle_z"]),float(r["foot_up_dot"])) for r in data]
        min_phase=sorted(contact,key=lambda r:r[1])[:max(3,len(contact)//16)]
        angle=math.atan2(sum(math.sin(t[0]*math.tau) for t in min_phase),sum(math.cos(t[0]*math.tau) for t in min_phase))/math.tau%1
        phase=col("phase");times=col("time");root=col("root_z")
        rows.append(dict(character=int(char),speed=speed,side=side,frames=len(data),sole_min_mm=min(ground),sole_max_mm=max(ground),
            penetration_frames=sum(x< -2 for x in ground),inversion_frames=sum(x<0 for x in foot_up),foot_up_min=min(foot_up),
            knee_min=min(col("knee_bend")),knee_max=max(col("knee_bend")),cadence=(phase[-1]-phase[0])/(times[-1]-times[0]),root_mps=(root[-1]-root[0])/(times[-1]-times[0]),near_contacts=len(near),near_heel_mps=statistics.median(near) if near else None,flat_pairs=len(flat),flat_heel_mps=statistics.median(flat) if flat else None,approx_low_contact_phase=angle,average_low_ankle_z=statistics.mean(t[2] for t in min_phase)))
if rows:
    out=base/"Gait"/(label+"Summary.csv")
    with out.open("w",newline="") as stream:
        writer=csv.DictWriter(stream,fieldnames=list(rows[0]));writer.writeheader();writer.writerows(rows)
    print("\n".join(f'{r["character"]} {r["speed"]} {r["side"]} min={r["sole_min_mm"]:.1f} inv={r["inversion_frames"]} cadence={r["cadence"]:.2f} phase={r["approx_low_contact_phase"]:.2f} ankleZ={r["average_low_ankle_z"]:.2f} near={r["near_heel_mps"]}' for r in rows))
def sheet(paths,dest,columns=4,w=240,h=240):
    if not paths:return
    im=Image.new("RGB",(columns*(w+8)+8,math.ceil(len(paths)/columns)*(h+28)+8),"#12202b")
    d=ImageDraw.Draw(im)
    for j,p in enumerate(paths):
        with Image.open(p) as src:
            src.thumbnail((w,h));x=8+j%columns*(w+8);y=8+j//columns*(h+28);im.paste(src,(x,y));d.text((x,y+h+2),p.stem.replace(label+"-",""),fill="white")
    im.save(dest,quality=92)
for char in sorted({r["character"] for r in rows}):
    p=base/"Gait"
    paths=[p/f"{label}-{char}-{speed}-{n}-side.jpg" for speed in ("7","12p5","18") for n in (6,18,30,42)]
    sheet([x for x in paths if x.exists()],p/f"{label}-{char}-GaitSheet.jpg")
    p=base/"Roster"
    paths=[p/f"{label}-{char}-Turn{n}-side.jpg" for n in range(4)]
    sheet([x for x in paths if x.exists()],p/f"{label}-{char}-TurnSheet.jpg")
