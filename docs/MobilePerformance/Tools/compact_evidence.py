"""Retain selected native evidence; move repetitive task artifacts only to local Temp."""
from pathlib import Path
import gzip, hashlib, json, shutil
ROOT = Path(__file__).resolve().parents[3]
DOC = ROOT/'docs/MobilePerformance'
E = DOC/'Evidence'
LOCAL = (ROOT/'Temp/MobilePerformance/FullEvidence').resolve()
assert LOCAL.is_relative_to((ROOT/'Temp').resolve())
LOCAL.mkdir(parents=True, exist_ok=True)
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
keep = {
 'instancing_ab_before.png','instancing_ab_after.png','preview_camera_ab_before.png','preview_camera_ab_after.png',
 'GameSceneinfintyRunner_720_pause_final_end.png','GameSceneinfintyRunner_1080_ready.png',
 'GamePlayCurvedVariant2_1080_best_score_final_end.png','TitleInfintyRunner_720_hero_final_end.png',
 'TitleNoEnemy_1080_shop_selection.png','TitleScene_1080_shop_selection.png',
 'GamePlayCurvedVariant2_native_win.png','GamePlayCurvedVariant3_native_win.png',
 'quality60_motion_GameSceneinfintyRunner_normal.png'
}
for phase in ['before','retained60']:
 for scene,width in [('Ordinary',720),('Ordinary',1080),('Hero',720),('Crowded',720)]:
  keep.add(f'{phase}_{scene}_{width}.png')
for s in ['GameSceneinfintyRunner','GameSceneNoEnemy','GamePlayCurvedVariant1','GamePlayCurvedVariant2','GamePlayCurvedVariant3']:
 for distance in [150,60]: keep.add(f'shadow_stable_{s}_{distance}.png')
 keep.add(f'quality60_motion_{s}_maximum.png')
for s in ['Shield','Magnet','Bike','Jetpack']:
 for state in ['on','off']: keep.add(f'stable_effect_{s}_{state}.png')
for s in ['Board0','Board9','Bike','Jetpack']:keep.add(f'retained60_{s}_720.png')
rows=[]
def omit(p, reason):
 rel=p.relative_to(E);dest=LOCAL/rel
 assert p.resolve().is_relative_to(E.resolve()) and dest.resolve().is_relative_to(LOCAL)
 row=dict(path='Evidence/'+rel.as_posix(),sha256=sha(p),bytes=p.stat().st_size,status='omitted from Git; preserved locally',localPath=str(dest),reason=reason)
 dest.parent.mkdir(parents=True,exist_ok=True)
 if dest.exists():
  assert sha(dest)==row['sha256'];p.unlink()
 else:shutil.move(str(p),str(dest))
 rows.append(row)
for p in sorted((E/'Screenshots').glob('*.png')):
 if p.name not in keep:omit(p,'Repetitive scenario, duplicate A/A image or superseded diagnostic; selected native pairs and actual UI/gameplay evidence retained.')
for pattern in ['after_*_NativeAnalysis.json','after_*_Context.json']:
 for p in sorted(E.glob(pattern)):
  if 'Ordinary_720' not in p.name:omit(p,'Rejected broad-instancing matrix; representative ordinary, paired timing/GPU exports and final decision retained.')
for p in sorted((E/'Rejected/StatsOnFinal60').glob('*.json')):
 if p.name!='REJECTED.json':omit(p,'Stats-on attempt excluded from matched final metrics; actual Stats=true readback and rejection summary retained. Images were superseded by the accepted repeat.')
for name in ['FrameDebug_ordinary_full_before.json']:
 p=E/name
 if p.exists():omit(p,'Superseded preliminary attribution; full corrected native object-attributed before and final events retained.')
manifest=dict(keptNativePngs=len(list((E/'Screenshots').glob('*.png'))),omitted=rows,policy='No source assets removed. Only this task evidence is moved within the verified workspace Temp directory. Omitted hashes preserve an inventory; actual accepted metrics and selected full-resolution native images remain in Git.')
(E/'COMPACT_EVIDENCE_MANIFEST.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
captures=[];target=E/'Captures';target.mkdir(exist_ok=True)
for name in ['before_Ordinary_720','retained60_Ordinary_720','before_Startup_720','retained60_Startup_720','retained60_Crowded_720']:
 source=ROOT/'Temp/MobilePerformance'/(name+'.data');dest=target/(name+'.data.gz')
 with source.open('rb') as inp, dest.open('wb') as raw:
  with gzip.GzipFile(filename='',mode='wb',fileobj=raw,compresslevel=6,mtime=0)as out:shutil.copyfileobj(inp,out)
 with gzip.open(dest,'rb')as inp:
  h=hashlib.sha256()
  while chunk:=inp.read(1024*1024):h.update(chunk)
 assert h.hexdigest()==sha(source)
 captures.append(dict(label=name,path=dest.relative_to(DOC).as_posix(),compressedBytes=dest.stat().st_size,compressedSha256=sha(dest),originalBytes=source.stat().st_size,originalSha256=h.hexdigest(),verifiedDecompression=True))
(E/'CAPTURE_ARCHIVES.json').write_text(json.dumps(captures,indent=2),encoding='utf-8')
print(json.dumps(dict(nativePngs=manifest['keptNativePngs'],omittedArtifacts=len(rows),compressedCaptures=len(captures),evidenceMiB=sum(p.stat().st_size for p in E.rglob('*')if p.is_file())/1048576)))
