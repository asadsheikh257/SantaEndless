"""Correct only reversed recording presentation; retain source frame/time journals."""
from pathlib import Path
import concurrent.futures, hashlib, json, subprocess
import numpy as np
from PIL import Image
doc=Path(__file__).resolve().parents[1]
ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
def run(args):
    p=subprocess.run([str(ff),'-hide_banner','-loglevel','error']+args,capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW)
    assert p.returncode==0,p.stderr
    return p.stdout
def correct(video):
    meta=video.with_suffix('.json');data=json.loads(meta.read_text());w,h=data['width'],data['height']
    first=np.frombuffer(run(['-i',str(video),'-frames:v','1','-pix_fmt','rgb24','-f','rawvideo','pipe:1']),np.uint8).reshape(h,w,3)
    native=np.asarray(Image.open(video.with_name(video.stem+'_native_first.png')).convert('RGB'))
    delta=float(np.abs(native.astype(np.int16)-first.astype(np.int16)).mean());flipped=float(np.abs(native[::-1].astype(np.int16)-first.astype(np.int16)).mean())
    changed=flipped<delta
    before=hashlib.sha256(video.read_bytes()).hexdigest()
    if changed:
        temporary=video.with_name(video.stem+'_presentation.mp4')
        run(['-y','-i',str(video),'-vf','vflip','-fps_mode','passthrough','-an','-c:v','libx264','-preset','fast','-crf','18','-threads','2','-pix_fmt','yuv420p','-color_range','tv','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-movflags','+faststart',str(temporary)])
        corrected=np.frombuffer(run(['-i',str(temporary),'-frames:v','1','-pix_fmt','rgb24','-f','rawvideo','pipe:1']),np.uint8).reshape(h,w,3)
        after=float(np.abs(native.astype(np.int16)-corrected.astype(np.int16)).mean());assert after<6,(video,after)
        temporary.replace(video)
        data['presentationCorrection']={'verticalFlipApplied':True,'originalVideoSha256':before,
            'videoSha256':hashlib.sha256(video.read_bytes()).hexdigest(),'firstFrameMeanRgbDifferenceFromNative':after,
            'method':'Encoding-only row-orientation correction. Same recorded frames/order/timestamps, explicit BT.709 limited-range H.264; native PNGs and game rendering/assets untouched.'}
        meta.write_text(json.dumps(data,indent=2)+'\n')
    return {'video':video.relative_to(doc).as_posix(),'corrected':changed,'originalMeanRgbDifference':delta,'originalFlippedDifference':flipped}
videos=sorted((doc/'Evidence/Gameplay').glob('*.mp4'))
with concurrent.futures.ThreadPoolExecutor(max_workers=2)as pool:
    rows=[]
    for result in pool.map(correct,videos):
        rows.append(result);print(json.dumps({'done':len(rows),'total':len(videos),'video':result['video'],'corrected':result['corrected']}),flush=True)
(doc/'Evidence/PORTRAIT_PRESENTATION_CORRECTION.json').write_text(json.dumps(rows,indent=2)+'\n')
print(json.dumps({'movies':len(rows),'corrected':sum(r['corrected']for r in rows)}))
