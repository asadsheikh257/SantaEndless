"""Lossless frame selection for visual review; labels never replace native imagery."""
from pathlib import Path
import json,csv,subprocess,sys
from PIL import Image,ImageDraw
d=Path('docs/GiftStreet/RunnerAndDeliveryV2');ff=Path('Temp/FullUpdate/Encoder.txt').read_text(encoding='utf-8-sig').strip()
for name in sys.argv[1:]:
 meta=json.loads((d/'Videos'/f'{name}.json').read_text());rows=list(csv.DictReader((d/'Videos'/f'{name}.csv').open()))
 pages=[]
 for h in range(1,11):
  group=[r for r in rows if r.get('house')==str(h)and r.get('phase')=='delivery']
  if not group:continue
  picks=[min(group,key=lambda r:abs(float(r['visitSeconds'])-t))for t in [.71,3.67,6.35,6.85,8.85,12.5]]
  pages.append((h,picks))
 ids=sorted({int(r['output'])for h,picks in pages for r in picks});assert ids
 out=Path('Temp/FullUpdate/Review')/name;out.mkdir(parents=True,exist_ok=True)
 select='+'.join(f'eq(n\\,{i})'for i in ids)
 subprocess.run([ff,'-v','error','-y','-i',str(d/'Videos'/f'{name}.mp4'),'-vf','select='+select,'-fps_mode','passthrough',str(out/'Frame%03d.png')],check=True)
 files={i:out/f'Frame{k+1:03}.png'for k,i in enumerate(ids)};dest=d/'ReviewSheets'/name;dest.mkdir(parents=True,exist_ok=True)
 index=[]
 for h,picks in pages:
  sheet=Image.new('RGB',(1440,460),(15,31,40));draw=ImageDraw.Draw(sheet)
  for k,r in enumerate(picks):
   image=Image.open(files[int(r['output'])]).convert('RGB');image.thumbnail((240,427));sheet.paste(image,(k*240,33))
   draw.text((k*240+3,2),f"H{h} f{r['output']} {float(r['seconds']):.3f}s",fill='white')
   draw.text((k*240+3,17),f"visit {float(r['visitSeconds']):.3f} shot {r['shot']}",fill='white')
  path=dest/f'H{h:02}.jpg';sheet.save(path,quality=95)
  index.append(dict(house=h,image=path.relative_to(d).as_posix(),frames=[dict(output=r['output'],unityFrame=r['unityFrame'],seconds=r['seconds'],visit=r['visitSeconds'],shot=r['shot'])for r in picks]))
 (dest/'INDEX.json').write_text(json.dumps(dict(video=name,method='Selected decoded native frames, resized with surrounding labels only. Full-resolution native contacts are separate. No composited environment or pose substitution.',houses=index),indent=2)+'\n')
 print(name,len(pages),'house sheets')
