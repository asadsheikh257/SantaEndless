from pathlib import Path
import json,subprocess,numpy as np
from PIL import Image,ImageDraw
root=Path.cwd();doc=root/'docs/SantaCorrections';ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'));out=doc/'Evidence/LiveReview';out.mkdir(exist_ok=True)
for p in (doc/'Evidence/LivePose').glob('*.json'):
 row=json.loads(p.read_text());samples=row['samples'];n=len(samples);ids=sorted(set(round(v)for v in np.linspace(0,n-1,9)));expr='+'.join(f'eq(n,{i})'for i in ids)
 r=subprocess.run([str(ff),'-hide_banner','-loglevel','error','-i',str(p.with_suffix('.mp4')),'-vf',f"select='{expr}'",'-fps_mode','passthrough','-pix_fmt','rgb24','-f','rawvideo','pipe:1'],capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW);assert r.returncode==0,r.stderr
 frames=np.frombuffer(r.stdout,dtype=np.uint8).reshape((-1,640,1152,3));assert len(frames)==len(ids)
 sheet=Image.new('RGB',(1728,3*350+48),(245,245,245));d=ImageDraw.Draw(sheet);d.text((8,8),f"ACTUAL PLAY MODE / {p.stem} / FRONT | SIDE | REAR / source game-time labels",fill='black')
 for j,(f,num)in enumerate(zip(frames,ids)):
  x=(j%3)*576;y=48+(j//3)*350;sheet.paste(Image.fromarray(f).resize((576,320)),(x,y));d.text((x+4,y+322),f"frame {samples[num]['sourceFrame']} game t+{samples[num]['relative']:.3f}s normalized={samples[num]['normalizedTime']:.3f}",fill='black')
 sheet.save(out/(p.stem+'.jpg'),quality=92)
print('Built live-play temporal sheets')
