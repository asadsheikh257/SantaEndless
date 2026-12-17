from pathlib import Path
import json,hashlib,subprocess,sys,csv,statistics,os
v=Path(__file__).resolve().parents[1]/'Videos'
ff=sys.argv[1]
def run(*args):return subprocess.run([ff,'-v','error','-nostdin',*map(str,args)],capture_output=True,check=True).stdout
for name in sys.argv[2:]:
 src=Path(os.environ['CHASECOPY'])/'Temp'/(name+'.rgb')
 dest=v/(name+'.mp4')
 data=json.loads((v/(name+'.json')).read_text())
 rows=list(csv.DictReader((v/(name+'.csv')).open()))
 n=len(rows);fps=data['fps'];assert n==data['count'] and src.stat().st_size==n*720*1280*3
 hashes=[]
 with src.open('rb') as f:
  for i in range(n):hashes.append(hashlib.sha256(f.read(720*1280*3)).hexdigest())
 (v/(name+'.sha256')).write_text('\n'.join(hashes)+'\n')
 rate=fps or n/sum(float(r['dt'])for r in rows)
 args=['-y','-f','rawvideo','-pix_fmt','rgb24','-s','720x1280','-framerate',rate,'-i',src]
 filt='vflip,scale=out_color_matrix=bt709,format=yuv420p'
 if not fps:
  import struct
  clock=src.with_suffix('.txt')
  stamp=0;lines=[]
  for r in rows:
   lines.append(f"{stamp:.6f} [enter] null noop;");stamp+=float(r['dt'])
  # Encode variable timestamp frames via the concat demuxer.
  folder=src.with_suffix('.timed');folder.mkdir(exist_ok=True)
  run(*args,'-vf',filt,'-c:v','png','-threads','3','-pix_fmt','rgb24',folder/'%06d.png')
  lst=folder/'input.txt'
  lst.write_text('ffconcat version 1.0\n'+''.join(f"file '{j+1:06}.png'\noption framerate 1000\nduration {r['dt']}\n"for j,r in enumerate(rows)))
  args=['-y','-f','concat','-safe','0','-i',lst];filt='scale=out_color_matrix=bt709,format=yuv420p'
 run(*args,'-vf',filt,'-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-c:v','libx264','-threads','4','-preset','veryfast','-crf','20','-maxrate','10500k','-bufsize','14000k','-fps_mode','passthrough','-movflags','+faststart',dest)
 result=run('-i',dest,'-fps_mode','passthrough','-f','framemd5','-').decode().splitlines()
 frames=[x for x in result if not x.startswith('#')]
 assert len(frames)==n and any('720x1280' in x for x in result)
 assert dest.stat().st_size<100*1024**2
 data.update(first=rows[0]['frame'],last=rows[-1]['frame'],gaps=sum(int(b['frame'])-int(a['frame'])-1 for a,b in zip(rows,rows[1:])),duplicates=n-len(set(hashes)),decoded=len(frames),width=720,height=1280,seconds=n/fps if fps else stamp,sha256=hashlib.sha256(dest.read_bytes()).hexdigest(),size=dest.stat().st_size)
 (v/(name+'.json')).write_text(json.dumps(data,indent=2));print(data,flush=True)
 if data['gaps']==0 and len(frames)==n and src.parent.name=='Temp' and src.name==name+'.rgb':src.unlink()
