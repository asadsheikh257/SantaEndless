"""Join the unedited Unity video and captured mixer. Validate native timing."""
import csv,json,hashlib,subprocess,sys,array,math
from pathlib import Path
doc=Path('docs/GiftStreet/RenderingAndHands')
encoder=Path('Temp/GiftEncoder.txt').read_text(encoding='utf-8-sig').strip()
for name in sys.argv[1:]:
 meta=json.loads((doc/(name+'.json')).read_text())
 rows=list(csv.DictReader((doc/(name+'.csv')).open()))
 assert len(rows)==meta['frames'] and meta['dropped']==0 and meta['channels']=='Stereo'
 assert all(int(r['unityFrame'])==int(rows[0]['unityFrame'])+i for i,r in enumerate(rows))
 path=doc/(name+'.mp4')
 pcm=Path('Temp')/(name+'.f32')
 assert pcm.stat().st_size==8*meta['samples']
 args=[encoder,'-v','error','-y','-i','Temp/'+name+'.mp4','-f','f32le','-ar',str(meta['rate']),'-ac','2','-i',str(pcm),'-c:v','copy','-c:a','aac','-b:a','160k','-movflags','+faststart',str(path)]
 subprocess.run(args,check=True)
 with pcm.open('rb') as f:
  peak=0;sum_sq=0
  while chunk:=f.read(96000):
   a=array.array('f',chunk);peak=max(peak,max(a),-min(a));sum_sq+=sum(x*x for x in a)
 print(name,meta['frames'],'duration',meta['frames']/meta['fps'],'sample duration',meta['samples']/meta['rate'],'peak',peak,'RMS',math.sqrt(sum_sq/(meta['samples']*2)),path.stat().st_size)
 stats=dict(peak=peak,rms=math.sqrt(sum_sq/(meta['samples']*2)),bytes=path.stat().st_size,sha256=hashlib.sha256(path.read_bytes()).hexdigest())
 (doc/(name+'-encoded.json')).write_text(json.dumps(stats,indent=2)+'\n')
