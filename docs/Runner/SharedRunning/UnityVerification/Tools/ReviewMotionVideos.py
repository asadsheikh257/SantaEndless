"""Extract actual decoded jump, flip and lane/slide frames from recorded state timelines."""
import csv,json,math,subprocess,sys
from pathlib import Path
from PIL import Image,ImageDraw
root=Path("docs/Runner/SharedRunning/UnityVerification")
temp=Path("Temp/SharedRunningQA")
encoder=(temp/"Encoder.txt").read_text().strip()
out=root/"VideoReview";out.mkdir(exist_ok=True)
summaries=[]
for name in sys.argv[1:]:
    csv_path=root/"Videos"/(name+".csv")
    metadata=json.loads((root/"Videos"/(name+".json")).read_text())
    with csv_path.open() as stream: rows=list(csv.DictReader(stream))
    fps=metadata["fps"]
    path=root/"Videos"/(name+".mp4")
    if not path.exists():continue
    states={}
    for r in rows:
        state=r.get("state","")
        states[state]=states.get(state,0)+1
    events=[]
    for state in ("Jump","SantaRunningFlip","JumpSecond","Sliding","Left","Right","HoverBoardRum","Floating"):
        indexes=[i for i,r in enumerate(rows) if r.get("state")==state]
        if not indexes:continue
        start=indexes[0];end=start
        while end+1<len(rows) and rows[end+1].get("state")==state:end+=1
        frames=sorted(set([max(0,start-2),start,round(start+(end-start)*.25),round((start+end)/2),round(start+(end-start)*.75),end,min(len(rows)-1,end+3)]))
        events.append({"state":state,"start":start,"end":end,"frames":frames})
    for event in events:
        images=event["frames"];w,h=180,320;columns=4
        sheet=Image.new("RGB",(columns*(w+10)+10,math.ceil(len(images)/columns)*(h+24)+10),"#14232d")
        draw=ImageDraw.Draw(sheet)
        for j,i in enumerate(images):
            png=temp/f"{name}-{event['state']}-{j}.png"
            subprocess.run([encoder,"-v","error","-y","-ss",f"{i/fps:.6f}","-i",str(path),"-frames:v","1",str(png)],check=True)
            with Image.open(png) as img:
                img.thumbnail((w,h));x=10+j%columns*(w+10);y=10+j//columns*(h+24);sheet.paste(img,(x,y));draw.text((x,y+h+2),f"{i/fps:.3f}s   {rows[i]['state']}",fill="#fff")
            png.unlink()
        sheet.save(out/f"{name}-{event['state']}.jpg",quality=91)
    running=[r for r in rows if r["state"]!="SantaRunIntro" and r.get("pause","False")=="False"]
    first=next((r for r in rows if float(r.get("distance",0))>0),None)
    result={"name":name,"fps":fps,"frames":len(rows),"states":states,"firstDistanceFrame":first,"events":events}
    if running and "z" in running[0] and "speed" in running[0]:
        result["authoritySpeedMin"]=min(float(r["speed"]) for r in running)
        result["authoritySpeedMax"]=max(float(r["speed"]) for r in running)
        result["travel"]=float(running[-1]["z"])-float(running[0]["z"])
    summaries.append(result)
(root/"VideoReview"/"MotionTimeline.json").write_text(json.dumps(summaries,indent=2)+"\n")
print([(r["name"],r["states"].get("SantaRunningFlip",0)) for r in summaries])
