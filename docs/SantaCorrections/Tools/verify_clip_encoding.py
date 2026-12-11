from pathlib import Path
import json,subprocess,numpy as np
from PIL import Image
root=Path.cwd();doc=root/'docs/SantaCorrections';ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'));row=json.loads((doc/'Evidence/Clips_Capture_0_-1.json').read_text())[0];p=subprocess.run([str(ff),'-hide_banner','-loglevel','error','-i',str(doc/row['video']),'-pix_fmt','rgb24','-f','rawvideo','pipe:1'],capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW);assert p.returncode==0;frames=np.frombuffer(p.stdout,dtype=np.uint8).reshape((-1,640,1152,3));assert len(frames)==row['frameCount'];checks=[]
for k in row['keyFrames']:
 a=np.asarray(Image.open(doc/'Evidence'/k['evidence']).convert('RGB'),dtype=np.int16);b=frames[k['frame']].astype(np.int16);checks.append(dict(frame=k['frame'],mean=float(np.abs(a-b).mean()),flippedMean=float(np.abs(a[::-1]-b).mean())))
assert max(c['mean']for c in checks)<3,checks
(doc/'Evidence/CLIP_ENCODING_PILOT.json').write_text(json.dumps(dict(frames=len(frames),comparisons=checks),indent=2));print(json.dumps(checks))
