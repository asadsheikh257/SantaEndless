from pathlib import Path
import json,subprocess,hashlib,numpy as np
ROOT=Path.cwd();DOC=ROOT/'docs/SantaCorrections';ff=next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'));report=DOC/'Evidence/LIVE_VIDEO_TIMING_VALIDATION.json';results=json.loads(report.read_text()) if report.exists() else []
for meta in (DOC/'Evidence/LivePose').glob('*.json'):
 row=json.loads(meta.read_text());
 if row.get('presentationRetimedToGameTime'):continue
 frames=row['samples'];times=[x['relative']-frames[0]['relative']for x in frames];video=meta.with_suffix('.mp4');temp=video.with_name(video.stem+'_retimed.mp4');expr='+'.join(f'{t:.6f}*eq(N,{i})'for i,t in enumerate(times));filter=f"setpts='({expr})/TB'"
 before=hashlib.sha256(video.read_bytes()).hexdigest();cmd=[str(ff),'-hide_banner','-loglevel','error','-y','-i',str(video),'-vf',filter,'-fps_mode','passthrough','-enc_time_base','1:1000','-c:v','libx264','-bf','0','-preset','fast','-crf','18','-pix_fmt','yuv420p','-color_range','tv','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-bsf:v','setts=duration=1','-use_editlist','0','-movflags','+faststart',str(temp)]
 r=subprocess.run(cmd,capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW);assert r.returncode==0,r.stderr
 def decode(path):
  r=subprocess.run([str(ff),'-hide_banner','-loglevel','error','-i',str(path),'-fps_mode','passthrough','-pix_fmt','rgb24','-f','rawvideo','pipe:1'],capture_output=True,creationflags=subprocess.CREATE_NO_WINDOW);assert r.returncode==0,r.stderr
  return np.frombuffer(r.stdout,dtype=np.uint8).reshape((-1,640,1152,3))
 a=decode(video);b=decode(temp);assert a.shape==b.shape and len(a)==len(times),(video,a.shape,b.shape,len(times));difference=float(np.abs(a.astype(np.int16)-b.astype(np.int16)).mean());assert difference<1.0,(video,difference)
 temp.replace(video);row['presentationRetimedToGameTime']=True;row['presentationTiming']='Variable frame timestamps follow recorded source game time; no game-time manipulation. Second H.264 encoding retains BT.709 limited range.';row['originalNominalVideoSha256']=before;row['retimingDecodedMeanRgbDifference']=difference;row['videoSha256']=hashlib.sha256(video.read_bytes()).hexdigest();meta.write_text(json.dumps(row,indent=2)+'\n');results.append(dict(video=video.relative_to(DOC).as_posix(),frames=len(times),gameTimeSpan=times[-1],decodedMeanRgbDifference=difference))
(DOC/'Evidence/LIVE_VIDEO_TIMING_VALIDATION.json').write_text(json.dumps(results,indent=2)+'\n');print(json.dumps(dict(retimed=len(results))))
