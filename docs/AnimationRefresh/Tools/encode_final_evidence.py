from pathlib import Path
import json,subprocess,hashlib
from PIL import Image
root=Path(__file__).resolve().parents[3];doc=root/'docs/AnimationRefresh';ev=doc/'Evidence';out=ev/'MotionMedia';out.mkdir(exist_ok=True)
ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
def digest(b):return hashlib.sha256(b).hexdigest()
def verify(video,rows,w,h):
    cmd=[str(ff),'-hide_banner','-loglevel','error','-i',str(video),'-fps_mode','passthrough','-pix_fmt','rgb24','-f','rawvideo','pipe:1']
    p=subprocess.Popen(cmd,stdout=subprocess.PIPE,stderr=subprocess.PIPE,creationflags=subprocess.CREATE_NO_WINDOW)
    checks=[];n=w*h*3
    for i,row in enumerate(rows):
        b=b''
        while len(b)<n:
            chunk=p.stdout.read(n-len(b))
            if not chunk:break
            b+=chunk
        source=Image.open(doc/row['image']).convert('RGB').tobytes();assert b==source,(video,i,len(b))
        checks.append(dict(frame=i,source=row['image'],sourcePngSha256=digest((doc/row['image']).read_bytes()),sourceRgbSha256=digest(source),decodedRgbExact=True))
    assert not p.stdout.read(1);assert p.wait()==0,p.stderr.read()
    return checks
def encode(name,rows,w,h):
    lines=['ffconcat version 1.0'];segments=[];time=0
    for i,row in enumerate(rows):
        same=i+1<len(rows)and rows[i+1]['group']==row['group'];duration=max(.001,min(.5,rows[i+1]['time']-row['time']))if same else .09
        path=(doc/row['image']).resolve();assert path.is_file();lines+=['file '+"'"+path.as_posix().replace("'","'\\''")+"'",'option framerate 1000','duration '+str(duration)]
        segments.append(dict(row,videoStart=time,duration=duration));time+=duration
    concat=out/(name+'.ffconcat');concat.write_text('\n'.join(lines)+'\n')
    video=out/(name+'.mp4');cmd=[str(ff),'-hide_banner','-loglevel','error','-y','-safe','0','-i',str(concat),'-fps_mode','vfr','-c:v','libx264rgb','-crf','0','-preset','fast','-pix_fmt','rgb24','-color_range','pc','-colorspace','rgb','-color_primaries','bt709','-color_trc','iec61966-2-1','-movflags','+faststart',str(video)]
    p=subprocess.run(cmd,capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW);assert p.returncode==0,p.stderr
    checks=verify(video,rows,w,h)
    report=dict(video=video.relative_to(doc).as_posix(),sha256=digest(video.read_bytes()),bytes=video.stat().st_size,width=w,height=h,frames=len(rows),duration=time,codec='Lossless RGB H.264, no color conversion/interpolation/audio',scope='Encoded native frame sequences. View/motion groups are presented consecutively; within each group original game-time intervals are retained. PNGs/metadata and RGB hashes identify original rendered frames.',decodedPixelChecks=checks,segments=segments)
    (out/(name+'.manifest.json')).write_text(json.dumps(report,indent=2));print(json.dumps({k:report[k]for k in ['video','bytes','frames','duration']}),flush=True)
portrait=json.loads((ev/'FINAL_PORTRAIT_MOTION.json').read_text())['rows']
encode('Santa_Final_Portrait_RGB',[dict(image=r['capture']['image'],time=r['capture']['time'],group=r['motion'],sourceFrame=r['capture']['frame'],state=r['state'],normalizedTime=r['normalizedTime'])for r in portrait],720,1280)
views=json.loads((ev/'FINAL_GAMEPLAY_MOTION_VIEWS.json').read_text())['frames']
ordered=[]
for label in ['Run7','Run12_5','Run18','Jump','Slide','Double']:
 for view in ['front','side','rear']:
  for r in sorted([r for r in views if r['label']==label and r['view']==view],key=lambda r:r['phase']):ordered.append(dict(image=Path(r['image']).relative_to(Path('docs/AnimationRefresh')).as_posix(),time=r['time'],group=label+'_'+view,sourceFrame=r['frame'],state=r['state'],normalizedTime=r['normalizedTime']))
for label in ['Run7','Run12_5','Run18','Jump','Slide','Double']:
 encode('Santa_Final_'+label+'_Views_RGB',[r for r in ordered if r['group'].startswith(label+'_')],512,768)
roster=json.loads((out/'VIDEO_MANIFEST.json').read_text());rows=[dict(image=Path(r['source']).relative_to(Path('docs/AnimationRefresh')).as_posix())for r in roster['segments']]
roster['decodedPixelChecks']=verify(out/roster['video'],rows,1440,900);roster['allFramesRgbVerified']=True;(out/'VIDEO_MANIFEST.json').write_text(json.dumps(roster,indent=2))
public=[out/'AllRoster_LiveMotion_RGB.mp4',out/'Santa_Final_Portrait_RGB.mp4',*[out/('Santa_Final_'+n+'_Views_RGB.mp4')for n in ['Run7','Run12_5','Run18','Jump','Slide','Double']]]
assert all(p.is_file()and p.stat().st_size<100_000_000 for p in public)
