"""Correct the four visually confirmed reversed original-attempt recordings."""
from pathlib import Path
import json, subprocess, hashlib, numpy as np
from PIL import Image
doc=Path(__file__).resolve().parents[1]
ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
def run(args):
    p=subprocess.run([str(ff),'-hide_banner','-loglevel','error']+args,capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW)
    assert p.returncode==0,p.stderr
    return p.stdout
rows=[]
for video in sorted((doc/'Evidence/Attempts').glob('*.mp4')):
    meta=video.with_suffix('.json');data=json.loads(meta.read_text())
    if data.get('presentationCorrection'):
        rows.append(data['presentationCorrection']);continue
    w,h,n=data['width'],data['height'],data['frameCount'];assert n==len(data['frames'])
    def ends(p):
        raw=run(['-i',str(p),'-vf',f"select='eq(n,0)+eq(n,{n-1})'",'-fps_mode','passthrough','-pix_fmt','rgb24','-f','rawvideo','pipe:1'])
        frames=np.frombuffer(raw,np.uint8).reshape(-1,h,w,3);assert len(frames)==2
        return frames
    before=ends(video);sha=hashlib.sha256(video.read_bytes()).hexdigest();temporary=video.with_name(video.stem+'_presentation.mp4')
    run(['-y','-i',str(video),'-vf','vflip','-fps_mode','passthrough','-an','-c:v','libx264','-preset','fast','-crf','18','-threads','2','-pix_fmt','yuv420p','-color_range','tv','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-movflags','+faststart',str(temporary)])
    after=ends(temporary);difference=float(np.abs(before[:,::-1].astype(np.int16)-after.astype(np.int16)).mean());assert difference<1
    row={'video':video.relative_to(doc).as_posix(),'originalVideoSha256':sha,'videoSha256':hashlib.sha256(temporary.read_bytes()).hexdigest(),
        'verticalFlipApplied':True,'frames':n,'decodedMeanRgbDifferenceAfterRowFlip':difference,
        'method':'All four original archive movies visually confirmed reversed. Encoding-only row-orientation correction; same source frames/order/timestamps and BT.709 limited range. Three archives have no paired original native PNG; content preservation compared to original decoded endpoints.'}
    for label,frame in zip(['first','last'],after):
        png=video.with_name(video.stem+'_native_'+label+'.png')
        if png.exists():
            native=np.asarray(Image.open(png).convert('RGB'));delta=float(np.abs(native.astype(np.int16)-frame.astype(np.int16)).mean());assert delta<6
            row[label+'NativeMeanRgbDifference']=delta
    temporary.replace(video);data['presentationCorrection']=row;meta.write_text(json.dumps(data,indent=2)+'\n');rows.append(row);print(json.dumps({'corrected':video.name,'frames':n}),flush=True)
(doc/'Evidence/ARCHIVE_PRESENTATION_CORRECTION.json').write_text(json.dumps(rows,indent=2)+'\n')
