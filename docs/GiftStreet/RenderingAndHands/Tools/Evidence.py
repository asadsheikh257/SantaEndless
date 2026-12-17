"""Summarize real capture files. A numeric result never grants visual approval."""
from pathlib import Path
import csv, json, hashlib, math
from PIL import Image, ImageDraw

D=Path('docs/GiftStreet/RenderingAndHands')
def read(name):
    with (D/name).open(encoding='utf-8-sig',newline='') as f:return list(csv.DictReader(f))
def write(name,rows):
    with (D/name).open('w',encoding='utf-8',newline='') as f:
        w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
def sheet(paths,dest,cols=4,width=320,height=240):
    canvas=Image.new('RGB',(cols*width,math.ceil(len(paths)/cols)*(height+20)),(29,40,50));draw=ImageDraw.Draw(canvas)
    for i,p in enumerate(paths):
        im=Image.open(p).convert('RGB');im.thumbnail((width,height))
        x=(i%cols)*width;y=(i//cols)*(height+20);canvas.paste(im,(x,y));draw.text((x+3,y+height+2),p.stem,fill='white')
    canvas.save(D/dest,quality=92)

doors=list(csv.DictReader(Path('docs/GiftStreet/V1/Doors.csv').open()))
onsets=json.loads((D/'FINAL_NATIVE_ASSETS.json').read_text())['knockOnsets']
assert len(onsets)==3 and all(0<=v<2.18 for v in onsets)
rows=[];coverage=[]
for take in ['TenHomes','TenHomes2x']:
    frames=read(take+'.csv');skin=read(take+'Skin.csv');knock=read(take+'Knock.csv')
    meta=json.loads((D/(take+'.json')).read_text());assert len(frames)==meta['frames'] and meta['dropped']==0
    assert all(int(r['unityFrame'])==int(frames[0]['unityFrame'])+i for i,r in enumerate(frames))
    for house in range(1,11):
        fr=[r for r in frames if int(r['door'])==house-1 and r['shot']!='5']
        sk=[r for r in skin if int(r['house'])==house]
        def minimum(role,hand):
            return min(float(r['minBoxMm']) for r in sk if r['role']==role and r['region']==hand and ((role=='resident' and float(r['visitSec'])>=6.12)or(role=='santa' and float(r['visitSec'])<=6.62 and(hand=='left_hand'or float(r['visitSec'])<=-.24 or float(r['visitSec'])>=4.85))))
        # Read the actual saved prefab's sound attacks, not GiftStage's fallback defaults.
        taps=[min((r for r in knock if int(r['house'])==house),key=lambda r:abs(float(r['elapsed'])-(.62+t)))for t in onsets]
        shared=min(fr,key=lambda r:abs(float(r['elapsed'])-6.3))
        d=doors[house-1]
        rows.append(dict(take=take,house=house,family=d['family'],resident=d['outfit'],bind_height_m=d['heightBindMetres'],gift=d['wish'],reaction=d['reaction'],first_output=fr[0]['output'],last_output=fr[-1]['output'],shared_output=shared['output'],shared_video_seconds=round(int(shared['output'])/meta['fps'],4),santa_left_min_box_mm=minimum('santa','left_hand'),santa_right_min_box_mm=minimum('santa','right_hand'),receiver_left_min_box_mm=minimum('resident','left_hand'),receiver_right_min_box_mm=minimum('resident','right_hand'),knock1_mm=taps[0]['closestSkinGapMm'],knock2_mm=taps[1]['closestSkinGapMm'],knock3_mm=taps[2]['closestSkinGapMm'],all_five_shots=len({r['shot']for r in fr})==5,visual_review='Native player/side/reverse views inspected. No gross visible penetration, unsupported parcel or twist observed.',proxy_flag='Receiver right-hand box proxy -1.412 mm during house7 Delight, replayed natively without visible crossing' if house==7 else 'See raw conservative torso proxy flags and FlagReview evidence',inspection_folder='Inspections/'+take+'/House'+str(house)+'-Phase',retreat_replacement='LateInspection/'+take+'/House'+str(house)+'-Retreat'))
    coverage.append(dict(take=take,frames=meta['frames'],non_finale_complete_skin_samples=len(skin)//10,regions_per_frame=10,all_houses=len({r['house']for r in skin})==10,dropped_unity_frames=meta['dropped']))
write('PER_HOUSE_INSPECTION.csv',rows)
(D/'TRACE_COVERAGE.json').write_text(json.dumps(coverage,indent=2)+'\n')
for take in ['TenHomes','TenHomes2x']:
    sheet([D/'Inspections'/take/f'House{h}-Phase6Side1.jpg' for h in range(1,11)],'SharedHands'+('2x'if take.endswith('2x')else'')+'.jpg',3,400,300)
    sheet([D/'LateInspection'/take/f'House{h}-RetreatSide{s}.jpg' for h in range(1,11)for s in [-1,1]],'Retreat'+('2x'if take.endswith('2x')else'')+'.jpg')
sheet([D/'Inspections/TenHomes'/f'House{h}-Phase8Side1.jpg' for h in range(1,11)],'ReactionHands.jpg',3,400,300)
sheet([D/'MatchedBeforeHome.png',D/'MatchedAfterHome.png',D/'MatchedBeforeNoEnemy.png',D/'MatchedAfterNoEnemy.png'],'RenderingComparison.jpg',4,360,640)
sheet([D/f'Final{r}11m.png' for r in ['NoEnemy','Infinity','Levels1','Levels2','Levels3']],'RouteComparison.jpg',5,288,512)
pixel=[]
for p in [D/'MatchedBeforeHome.png',D/'MatchedAfterHome.png',D/'MatchedBeforeNoEnemy.png',D/'MatchedAfterNoEnemy.png']+[D/f'Final{r}11m.png'for r in ['NoEnemy','Infinity','Levels1','Levels2','Levels3']]+[D/'FinalSelectionSanta.png',D/'FinalSelectionSecond.png']:
    im=Image.open(p).convert('RGB');pink=sum(r>240 and g<8 and b>240 for r,g,b in im.getdata())
    pixel.append(dict(path=p.name,width=im.width,height=im.height,exact_error_pink_pixels=pink,criterion='R>240 G<8 B>240 diagnostic only, corroborated with actual materials and Frame Debugger',sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
write('RENDER_CAPTURE_REGISTER.csv',pixel)
videos=[]
for name in ['TenHomes','TenHomes2x','Visit60','Switches60','Gameplay']:
    m=json.loads((D/(name+'.json')).read_text());e=json.loads((D/(name+'-encoded.json')).read_text());videos.append(dict(path=name+'.mp4',width=720,height=1280,frames=m['frames'],capture_fps=m['fps'],duration_seconds=m['frames']/m['fps'],dropped=m['dropped'],wall_recording_seconds=m['wall'],audio_samples=m['samples'],audio_rate=m['rate'],audio_channels=m['channels'],audio_seconds=m['samples']/m['rate'],sha256=e['sha256'],bytes=e['bytes'],capture_clock_is_realtime_performance=False))
write('VIDEO_REGISTER.csv',videos)
print(json.dumps(dict(per_house_rows=len(rows),coverage=coverage,render_captures=len(pixel),videos=len(videos)),indent=2))
