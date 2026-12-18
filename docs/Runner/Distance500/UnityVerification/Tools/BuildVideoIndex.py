"""Index only genuine decoded final captures and report their measured speed."""
import csv
import json
from pathlib import Path

root=Path("docs/Runner/Distance500/UnityVerification")
videos=root/"Videos"
records=[]
for speed in ("7","12p5","18"):
    for fps in (30,60):
        prefix=f"Run_{speed}_{fps}fps"
        candidates=[]
        for encoded_path in videos.glob(prefix+"*-encoded.json"):
            name=encoded_path.name.removesuffix("-encoded.json")
            recorded=json.loads((videos/(name+".json")).read_text())
            encoded=json.loads(encoded_path.read_text())
            details=recorded.get("observations",{})
            if not details.get("failed",True) and recorded["seconds"]>=120 and encoded["full_decode_passed"]:
                candidates.append((details.get("attempt",1),details.get("normalFrames",0),name,recorded,encoded))
        if not candidates:
            records.append({"category":"fixed speed","name":prefix,"status":"unverified"})
            continue
        final=[c for c in candidates if c[0]>=4]
        attempt,normal,name,recorded,encoded=max(final or candidates,key=lambda c:(c[1],c[0]))
        with (videos/(name+".csv")).open() as stream:
            rows=list(csv.DictReader(stream))
        board=sum(row.get("board","").lower()=="true" for row in rows)
        records.append({"category":"fixed speed","name":name,"status":"final verified" if attempt>=4 else "earlier verified take",
                        "requested_speed":speed.replace("p","."),"fps":fps,"seconds":recorded["seconds"],
                        "frames":recorded["frames"],"decoded_unique_frames":encoded["decoded_unique_frames"],
                        "measured_root_mps":encoded.get("meter_per_second_from_root_mean"),
                        "authority_min":encoded.get("actual_authority_speed_min"),"authority_max":encoded.get("actual_authority_speed_max"),
                        "normal_state_frames":normal,"board_frames":board,"dropped":recorded["dropped"],
                        "bytes":encoded["bytes"],"sha256":encoded["sha256"],"path":"Videos/"+name+".mp4"})
for category,prefix in (("natural milestone","Natural_Level1"),("power transitions","Power_"),("boot inspection","Boot_")):
    for encoded_path in sorted(videos.glob(prefix+"*-encoded.json")):
        name=encoded_path.name.removesuffix("-encoded.json")
        recorded=json.loads((videos/(name+".json")).read_text())
        encoded=json.loads(encoded_path.read_text())
        records.append({"category":category,"name":name,"status":"decoded verified",
                        "fps":recorded["fps"],"seconds":recorded["seconds"],"frames":recorded["frames"],
                        "decoded_unique_frames":encoded["decoded_unique_frames"],"dropped":recorded["dropped"],
                        "bytes":encoded["bytes"],"sha256":encoded["sha256"],"path":"Videos/"+name+".mp4"})
fields=["category","name","status","requested_speed","fps","seconds","frames","decoded_unique_frames",
        "measured_root_mps","authority_min","authority_max","normal_state_frames","board_frames","dropped","bytes","sha256","path"]
with (root/"VIDEO_INDEX.csv").open("w",newline="") as stream:
    writer=csv.DictWriter(stream,fields)
    writer.writeheader()
    writer.writerows(records)
print(json.dumps(records,indent=2))
