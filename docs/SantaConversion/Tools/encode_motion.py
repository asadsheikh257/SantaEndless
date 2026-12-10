from pathlib import Path
import json,subprocess,hashlib,sys
import numpy as np
from PIL import Image
ROOT=Path(__file__).resolve().parents[3]
DOC=ROOT/'docs/SantaConversion'
data=json.loads((DOC/'Evidence/Motion_Frame_Results.json').read_text(encoding='utf-8-sig'))
assert data['failure'] is None and all(c['passed']for c in data['checks'])
ff=Path(sys.argv[1]);results=[]
for mode in ['normal','maximum']:
    frames=[f for f in data['motion']if f['mode']==mode]
    paths=[DOC/f"Evidence/Screenshots/after_motion_{mode}_{f['index']:03d}.png"for f in frames]
    assert all(b['frame']>a['frame']and b['time']>a['time']for a,b in zip(frames,frames[1:]))
    manifest=DOC/f'Evidence/{mode}.ffconcat'
    lines=['ffconcat version 1.0']
    for i,p in enumerate(paths):
        lines.extend([f"file '{p.as_posix()}'",'option framerate 1000000'])
        if i+1<len(paths):lines.append(f"duration {frames[i+1]['time']-frames[i]['time']:.6f}")
    manifest.write_text('\n'.join(lines)+'\n',encoding='utf-8')
    video=DOC/f'Evidence/Santa_Portrait_{mode}.mp4'
    args=[str(ff),'-hide_banner','-loglevel','error','-y','-f','concat','-safe','0','-i',str(manifest),'-an','-vf','scale=in_range=pc:out_range=tv:out_color_matrix=bt709,format=yuv420p','-c:v','libx264','-preset','medium','-crf','14','-bf','0','-threads','4','-fps_mode','passthrough','-enc_time_base','1:1000000','-color_range','tv','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-movflags','+faststart+write_colr',str(video)]
    proc=subprocess.run(args,capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW)
    if proc.returncode:raise RuntimeError(proc.stderr.decode(errors='replace'))
    decoded=subprocess.run([str(ff),'-hide_banner','-loglevel','error','-i',str(video),'-an','-fps_mode','passthrough','-pix_fmt','rgb24','-f','rawvideo','pipe:1'],capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW)
    assert decoded.returncode==0 and not decoded.stderr
    pixels=np.frombuffer(decoded.stdout,dtype=np.uint8).reshape((-1,1280,720,3))
    assert len(pixels)==len(paths)
    comparisons=[]
    for i in [0,len(paths)//2,len(paths)-1]:
        original=np.array(Image.open(paths[i]).convert('RGB'),dtype=np.int16)
        error=np.abs(original-pixels[i].astype(np.int16))
        comparisons.append(dict(frame=i,mean_absolute_rgb_error=float(error.mean()),p95_rgb_error=float(np.percentile(error,95))))
    assert max(v['mean_absolute_rgb_error']for v in comparisons)<3
    results.append(dict(mode=mode,video=video.relative_to(DOC).as_posix(),frames=len(paths),firstUnityFrame=frames[0]['frame'],lastUnityFrame=frames[-1]['frame'],elapsedGameSeconds=frames[-1]['time']-frames[0]['time'],color='BT.709 limited range; explicit full-RGB to limited-YUV conversion; no grading',decodedFrames=len(pixels),comparisons=comparisons,sha256=hashlib.sha256(video.read_bytes()).hexdigest()))
    manifest.unlink()
(DOC/'Evidence/VIDEO_VERIFICATION.json').write_text(json.dumps(results,indent=2),encoding='utf-8')
print(json.dumps(results))
