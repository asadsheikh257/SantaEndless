from pathlib import Path
import json,subprocess,numpy as np
from PIL import Image,ImageDraw
ROOT=Path.cwd();DOC=ROOT/'docs/SantaCorrections';ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
rows=json.loads((DOC/'Evidence/Clips_Capture_0_-1.json').read_text());out=DOC/'Evidence/ClipReview';out.mkdir(exist_ok=True);index=[]
for row in rows:
 n=row['frameCount'];uniform=set(round(v)for v in np.linspace(0,n-1,8));obs=row['observations'];extra=[]
 for limb,axis in [('leftHand',1),('rightHand',1),('leftFoot',1),('rightFoot',1)]:extra.append(max(obs,key=lambda o:o[limb][axis])['frame'])
 ids=sorted(uniform|set(extra));expr='+'.join(f'eq(n,{i})'for i in ids);p=subprocess.run([str(ff),'-hide_banner','-loglevel','error','-i',str(DOC/row['video']),'-vf',f"select='{expr}'",'-fps_mode','passthrough','-pix_fmt','rgb24','-f','rawvideo','pipe:1'],capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW);assert p.returncode==0,p.stderr;frames=np.frombuffer(p.stdout,dtype=np.uint8).reshape((-1,640,1152,3));assert len(frames)==len(ids)
 sheet=Image.new('RGB',(1728,4*350+48),(245,245,245));draw=ImageDraw.Draw(sheet);draw.text((8,8),f"DIRECT CLIP INSPECTION / {row['index']:02d} {row['name']} / FRONT | SIDE | REAR / full playback {row['duration']:.3f}s @24fps",fill='black')
 for j,(f,num)in enumerate(zip(frames,ids)):
  x=(j%3)*576;y=48+(j//3)*350;sheet.paste(Image.fromarray(f).resize((576,320)),(x,y));draw.text((x+4,y+322),f"frame {num}/{n-1}  t={min(row['duration'],num/24):.3f}s",fill='black')
 path=out/f"C{row['index']:02d}_{row['name']}.jpg";sheet.save(path,quality=92);index.append(dict(index=row['index'],name=row['name'],sheet=path.relative_to(DOC).as_posix(),reviewedFrameIndices=ids,video=row['video'],status='PENDING_VISUAL_REVIEW'))
(DOC/'Evidence/CLIP_REVIEW_INDEX.json').write_text(json.dumps(index,indent=2))
ui={}
for key,names in dict(idle=['MaxIdle-TypeA'],run=['MaxFree-Run'],loss=['MaxFeel-Lose'],win=['MaxFeel-Win']).items():
 r=[r for r in rows if r['name']in names];ui[key]=dict(min=np.min([a['envelope']['min']for a in r],axis=0).tolist(),max=np.max([a['envelope']['max']for a in r],axis=0).tolist())
(DOC/'Evidence/UI_ANIMATION_ENVELOPES.json').write_text(json.dumps(ui,indent=2));print(json.dumps(dict(clips=len(rows),sheets=len(index),envelopes=ui)))
