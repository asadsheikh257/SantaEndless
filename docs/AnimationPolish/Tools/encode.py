import pathlib,json,subprocess,sys,hashlib
P=pathlib.Path
folder=P('docs/AnimationPolish/Evidence/Videos')
ff=sys.argv[1]
for name in sys.argv[2:]:
 src=P('Temp')/(name+'.rgb')
 data=json.loads((folder/(name+'.json')).read_text())
 w,h=data['width'],data['height']
 assert src.stat().st_size==w*h*3*data['count']
 frames=[r['frame'] for r in data['rows']]
 raw=hashlib.sha256()
 with src.open('rb') as f:
  for r in data['rows']:
   b=f.read(w*h*3);raw.update(b);r['sha256']=hashlib.sha256(b).hexdigest()
 dest=folder/(name+'.mp4')
 subprocess.run([ff,'-v','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s',f'{w}x{h}','-framerate','30','-i',str(src),'-vf','vflip,scale=out_color_matrix=bt709,format=yuv420p','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-c:v','libx264','-preset','veryfast','-crf',('21' if name=='Mixed' else '17'),'-movflags','+faststart',str(dest)],check=True)
 res=subprocess.run([ff,'-v','error','-i',str(dest),'-f','framemd5','-'],capture_output=True,check=True)
 decoded=sum(1 for line in res.stdout.splitlines() if not line.startswith(b'#'))
 assert decoded==len(frames)
 data.update(rawSha256=raw.hexdigest(),mp4Sha256=hashlib.sha256(dest.read_bytes()).hexdigest(),decoded=decoded,seconds=decoded/30,missing=sum(b-a-1 for a,b in zip(frames,frames[1:])),unique=len(set(r['sha256'] for r in data['rows'])))
 (folder/(name+'.json')).write_text(json.dumps(data,indent=1))
 print(name,decoded,data['missing'],data['unique'],dest.stat().st_size)
