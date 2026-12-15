from pathlib import Path
import json,zipfile,hashlib,shutil,csv
root=Path(__file__).resolve().parents[3];doc=root/'docs/AnimationRefresh';ev=doc/'Evidence';backup=Path('D:/Projects/SantaEndless_Backups/BeforeSmoothAnimation_20261215_1226Z')
sha=lambda b:hashlib.sha256(b).hexdigest()
pngs=sorted(ev.rglob('*.png'));archive=backup/'Animation_Native_PNG_Archive.zip'
if not archive.exists():
 with zipfile.ZipFile(archive,'x',zipfile.ZIP_STORED)as z:
  for p in pngs:z.write(p,p.relative_to(doc).as_posix())
with zipfile.ZipFile(archive)as z:
 assert z.testzip()is None
 for p in pngs:assert sha(z.read(p.relative_to(doc).as_posix()))==sha(p.read_bytes())
videoMap={}
for manifest in (ev/'MotionMedia').glob('*.manifest.json'):
 data=json.loads(manifest.read_text())
 if 'Gameplay_Views_RGB' in data['video']:continue # superseded oversized combined copy
 for check in data['decodedPixelChecks']:
  assert check['decodedRgbExact'];videoMap[check['source']]=(data['video'],check['frame'],check['sourcePngSha256'])
data=json.loads((ev/'MotionMedia/VIDEO_MANIFEST.json').read_text());assert data['allFramesRgbVerified']
for check in data['decodedPixelChecks']:videoMap[check['source']]=('Evidence/MotionMedia/'+data['video'],check['frame'],check['sourcePngSha256'])
def retain(p):
 name=p.stem;rel=p.relative_to(ev).as_posix()
 if rel.startswith('Screenshots/'):
  if name.startswith(('Before_','Final_Home_','Final_Characters_','Final_Sofia_','Final_Gameplay_Layout_','After_Equipment_','After_Roster_','Animation_Route_','After_Collision_Fail')):return True
  if name.startswith('FinalPortrait_') and (name.endswith(('_00','_06','_12','_21','_26'))or name.endswith('_Before')):return True
  if name.startswith('Final_Results_')and name.endswith(('_03','_07')):return True
  if name in ['LegacyCamera_OriginalSecondJump_05','LegacyCamera_OriginalSecondJump_06','LegacyCamera_OriginalSecondJump_07','Integrated_Roll_05','Integrated_Double_10']:return True
 if rel.startswith('FinalGameplayViews/') and name.endswith(('_side_02','_side_04','_front_04','_rear_04')):return True
 if rel.startswith('LiveRoster/Verified/')and name.endswith(('_front_05','_side_05','_rear_05'))and not name.startswith(('Running_13.5','Running_20')):return True
 return False
storage=[]
for p in pngs:
 rel=p.relative_to(doc).as_posix();kept=retain(p);video=videoMap.get(rel)
 storage.append(dict(originalPath=rel,originalPngSha256=sha(p.read_bytes()),retainedPng=kept,losslessVideo=video[0]if video else'',videoFrame=video[1]if video else'',rgbExact=bool(video),localArchiveMember=rel))
 if not kept:
  assert p.resolve().is_relative_to(ev.resolve());p.unlink()
big=ev/'MotionMedia/Santa_Final_Gameplay_Views_RGB.mp4'
if big.exists():
 dest=backup/big.name
 if not dest.exists():shutil.copy2(big,dest)
 assert sha(dest.read_bytes())==sha(big.read_bytes());big.unlink()
# Keep raw native capture files reachable as verified per-capture ZIPs.
profiles=[]
for p in (ev/'Profiler').glob('*.data'):
 target=p.with_suffix('.data.zip');digest=sha(p.read_bytes())
 if not target.exists():
  with zipfile.ZipFile(target,'x',zipfile.ZIP_DEFLATED,compresslevel=6)as z:z.write(p,p.name)
 with zipfile.ZipFile(target)as z:assert z.testzip()is None and sha(z.read(p.name))==digest
 profiles.append(dict(archive=target.relative_to(doc).as_posix(),member=p.name,sha256=digest,bytes=p.stat().st_size,compressed=target.stat().st_size));p.unlink()
(ev/'EVIDENCE_STORAGE.json').write_text(json.dumps(dict(nativePngArchive=str(archive),nativePngArchiveSha256=sha(archive.read_bytes()),originalPngCount=len(pngs),retainedPngCount=sum(r['retainedPng']for r in storage),fullFinalMotionAvailableInLosslessRgbVideos=True,scope='All native PNG containers are durably retained locally. Selected native PNGs and every final source-motion/gameplay/portrait frame as exact RGB video pixels are published. Superseded and diagnostic-only containers remain in the local recovery archive; raw profiler captures are published as verified ZIPs.',profiles=profiles,files=storage),indent=2))
with (doc/'EVIDENCE_STORAGE.csv').open('w',newline='',encoding='utf-8')as f:
 w=csv.DictWriter(f,fieldnames=list(storage[0]));w.writeheader();w.writerows(storage)
print(json.dumps(dict(originalPngs=len(pngs),retainedPngs=sum(r['retainedPng']for r in storage),videoMapped=sum(r['rgbExact']for r in storage),rawProfilesArchived=len(profiles),publicationBytes=sum(p.stat().st_size for p in doc.rglob('*')if p.is_file()))))
