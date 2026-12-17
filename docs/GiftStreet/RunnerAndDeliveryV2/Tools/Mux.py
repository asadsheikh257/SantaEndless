"""Mux untouched native video/mixer samples and verify decoding/timing/colour tags."""
import csv,json,subprocess,hashlib,sys,array,math,re
from pathlib import Path
doc=Path('docs/GiftStreet/RunnerAndDeliveryV2/Videos')
encoder=Path('Temp/FullUpdate/Encoder.txt').read_text(encoding='utf-8-sig').strip()
for name in sys.argv[1:]:
 meta=json.loads((doc/(name+'.json')).read_text());rows=list(csv.DictReader((doc/(name+'.csv')).open()))
 assert len(rows)==meta['frames'] and meta['dropped']==0
 assert len({r['unityFrame']for r in rows})==len(rows)
 assert all(int(b['unityFrame'])==int(a['unityFrame'])+1 for a,b in zip(rows,rows[1:]))
 temp=Path('Temp/FullUpdate')/name;pcm=temp.with_suffix('.f32');path=doc/(name+'.mp4')
 assert pcm.stat().st_size==8*meta['samples']
 subprocess.run([encoder,'-v','error','-y','-i',str(temp.with_suffix('.mp4')),'-f','f32le','-ar',str(meta['rate']),'-ac','2','-i',str(pcm),'-c:v','copy','-c:a','aac','-b:a','160k','-movflags','+faststart',str(path)],check=True)
 result=subprocess.run([encoder,'-v','error','-i',str(path),'-map','0:v:0','-f','framemd5','-'],capture_output=True,check=True,text=True)
 frames=[l for l in result.stdout.splitlines()if l and not l.startswith('#')]
 assert len(frames)==meta['frames']
 assert not subprocess.run([encoder,'-v','error','-i',str(path),'-f','null','-'],capture_output=True,check=True).stderr
 rawhashes={r['rawSha256']for r in rows if r.get('rawSha256')}
 native=doc/(name+'-NativeFrame30.png');colour=None
 if native.exists():
  frame=doc/(name+'-DecodedFrame30.png')
  subprocess.run([encoder,'-v','error','-y','-i',str(path),'-vf',r'select=eq(n\,30)','-fps_mode','passthrough','-frames:v','1',str(frame)],check=True)
  from PIL import Image,ImageChops,ImageStat
  original=Image.open(native).convert('RGB');decoded=Image.open(frame).convert('RGB');diff=ImageStat.Stat(ImageChops.difference(original,decoded));colour=dict(mean_absolute_rgb=diff.mean,rms_rgb=diff.rms,scope='Exact native source frame 30 versus decoded frame 30; lossy YUV420/H264 differences retained, no recolouring of Unity assets.')
 peak=0;energy=0;count=0
 with pcm.open('rb')as f:
  while chunk:=f.read(96000):
   a=array.array('f',chunk);peak=max(peak,max(a),-min(a));energy+=sum(x*x for x in a);count+=len(a)
 stats=dict(bytes=path.stat().st_size,sha256=hashlib.sha256(path.read_bytes()).hexdigest(),decoded_frames=len(frames),decoded_unique_frames=len({l.rsplit(',',1)[-1].strip()for l in frames}),native_unique_hashes=len(rawhashes)if rawhashes else None,fps=meta['fps'],seconds=meta['seconds'],audio_seconds=meta['samples']/meta['rate'],audio_peak=peak,audio_rms=math.sqrt(energy/count),colour=colour,decode_through_end='passed')
 (doc/(name+'-encoded.json')).write_text(json.dumps(stats,indent=2)+'\n');print(name,json.dumps(stats))
