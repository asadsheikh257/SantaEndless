from pathlib import Path
import json,subprocess,hashlib
from PIL import Image
root=Path(__file__).resolve().parents[3];doc=root/'docs/AnimationRefresh';ev=doc/'Evidence';out=ev/'MotionMedia';out.mkdir(exist_ok=True)
ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
rows=json.loads((ev/'LiveRoster/Verified/LIVE_MOTION_PROGRESS.json').read_text())['captures']
concat=out/'RosterFrames.ffconcat';lines=['ffconcat version 1.0'];segments=[];time=0
for i,row in enumerate(rows):
    duration=max(.001,min(.3,(rows[i+1]['time']-row['time'])if i+1<len(rows)else .08))
    path=(root/row['image']).resolve();assert path.is_file()
    lines+=['file '+"'"+path.as_posix().replace("'","'\\''")+"'",'option framerate 1000','duration '+str(duration)]
    segments.append(dict(videoStart=time,duration=duration,source=row['image'],sourceFrame=row['frame'],sourceTime=row['time'],view=row['view'],sha256=row['sha256']));time+=duration
concat.write_text('\n'.join(lines)+'\n',encoding='utf-8')
video=out/'AllRoster_LiveMotion_RGB.mp4'
cmd=[str(ff),'-hide_banner','-loglevel','error','-y','-safe','0','-i',str(concat),'-fps_mode','vfr','-c:v','libx264rgb','-crf','0','-preset','fast','-pix_fmt','rgb24','-color_range','pc','-colorspace','rgb','-color_primaries','bt709','-color_trc','iec61966-2-1','-movflags','+faststart',str(video)]
p=subprocess.run(cmd,capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW);assert p.returncode==0,p.stderr
checks=[]
for i in [0,33,132,263]:
    p=subprocess.run([str(ff),'-hide_banner','-loglevel','error','-i',str(video),'-vf',f'select=eq(n\\,{i})','-fps_mode','vfr','-frames:v','1','-pix_fmt','rgb24','-f','rawvideo','pipe:1'],capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW)
    source=Image.open(root/rows[i]['image']).convert('RGB').tobytes();checks.append(dict(frame=i,exactRgb=source==p.stdout,source=rows[i]['image'],decodedBytes=len(p.stdout)));assert checks[-1]['exactRgb']
(out/'VIDEO_MANIFEST.json').write_text(json.dumps(dict(video=video.name,sha256=hashlib.sha256(video.read_bytes()).hexdigest(),bytes=video.stat().st_size,codec='Lossless RGB H.264, original native pixels, VFR from game timestamps, no interpolation/no recoloring/no audio',frames=len(rows),duration=time,decodedPixelChecks=checks,segments=segments),indent=2))
print(json.dumps(dict(video=str(video),frames=len(rows),duration=time,bytes=video.stat().st_size,decodedRgbExact=True)))
