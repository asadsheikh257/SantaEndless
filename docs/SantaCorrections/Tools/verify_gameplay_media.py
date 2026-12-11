"""Verify native portrait movie endpoints, orientation and capture colour response."""
from pathlib import Path
import json, subprocess, hashlib
import numpy as np
from PIL import Image
doc=Path(__file__).resolve().parents[1]
ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
rows=[]
for video in sorted((doc/'Evidence/Gameplay').glob('*.mp4')):
    meta=video.with_suffix('.json');d=json.loads(meta.read_text());w,h,n=d['width'],d['height'],d['frameCount']
    assert n>1 and len(d['frames'])==n
    expr=f"select='eq(n,0)+eq(n,{n-1})'"
    p=subprocess.run([str(ff),'-hide_banner','-loglevel','error','-i',str(video),'-vf',expr,
        '-fps_mode','passthrough','-pix_fmt','rgb24','-f','rawvideo','pipe:1'],capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW)
    assert p.returncode==0,p.stderr
    frames=np.frombuffer(p.stdout,dtype=np.uint8).reshape((-1,h,w,3));assert len(frames)==2,(video,len(frames))
    comparisons=[]
    for encoded,label in zip(frames,['first','last']):
        png=video.with_name(video.stem+'_native_'+label+'.png')
        native=np.asarray(Image.open(png).convert('RGB'));assert native.shape==encoded.shape
        delta=float(np.abs(native.astype(np.int16)-encoded.astype(np.int16)).mean())
        flipped=float(np.abs(native[::-1].astype(np.int16)-encoded.astype(np.int16)).mean())
        assert delta<6 and delta<flipped,(video,label,delta,flipped)
        comparisons.append({'endpoint':label,'native':png.relative_to(doc).as_posix(),'meanRgbDifference':delta,'verticalFlipDifference':flipped})
    rows.append({'video':video.relative_to(doc).as_posix(),'sha256':hashlib.sha256(video.read_bytes()).hexdigest(),
        'resolution':[w,h],'frames':n,'fps':d['fps'],'sourceFrameRange':[d['frames'][0]['sourceFrame'],d['frames'][-1]['sourceFrame']],
        'gameTimeRange':[d['frames'][0]['gameTime'],d['frames'][-1]['gameTime']],'comparisons':comparisons,'passed':True})
(doc/'Evidence/PORTRAIT_VIDEO_VALIDATION.json').write_text(json.dumps(rows,indent=2)+'\n')
print(json.dumps({'movies':len(rows),'allPassed':True,'maxMeanRgbDifference':max(c['meanRgbDifference']for r in rows for c in r['comparisons'])}))
