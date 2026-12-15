from pathlib import Path
import zipfile,json,hashlib,shutil
root=Path(__file__).resolve().parents[3];doc=root/'docs/AnimationRefresh';source=Path('C:/Users/Free Soul/Downloads/SantaEndless_Smooth_Character_Animation_Codex_Package.zip');destination=Path('D:/Projects/SantaEndless_Smooth_Animation_Task')
with zipfile.ZipFile(source)as z:
 for info in z.infolist():
  target=(Path('D:/Projects')/info.filename).resolve();assert target.is_relative_to(destination.resolve())
  if info.is_dir():target.mkdir(parents=True,exist_ok=True);continue
  data=z.read(info.filename);target.parent.mkdir(parents=True,exist_ok=True)
  if target.exists():assert target.read_bytes()==data
  else:target.write_bytes(data)
for p in destination.rglob('*'):
 if p.is_file():target=doc/'Inputs'/p.relative_to(destination);target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,target)
manifest=json.loads((destination/'PACKAGE_MANIFEST.json').read_text())
for r in manifest['files']:
 data=(destination/r['path']).read_bytes();assert len(data)==r['bytes']and hashlib.sha256(data).hexdigest()==r['sha256']
assert (destination/'CODEX_SantaEndless_Smooth_Character_Animation_Full_Prompt.md').read_bytes()==Path('C:/Users/Free Soul/Downloads/CODEX_SantaEndless_Smooth_Character_Animation_Full_Prompt.md').read_bytes()
old=root/'docs/SantaUI/CorrectionPass_256a3e9a/Tools';backup='D:/Projects/SantaEndless_Backups/BeforeSmoothAnimation_20261215_1226Z'
for name in ['checkpoint.py','CaptureBaseline.cs','RestoreDiagnostics.cs','RestoreExtraState.cs','VerifyRestoredCaches.cs']:
 text=(old/name).read_text(encoding='utf-8-sig').replace('D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z',backup).replace('docs/SantaUI/CorrectionPass_256a3e9a/','docs/AnimationRefresh/').replace('SantaCorrection ','SantaAnimation ')
 if name=='checkpoint.py':text=text.replace('parents[4]','parents[3]')
 (doc/'Tools'/name).write_text(text,encoding='utf-8')
(doc/'Evidence/PACKAGE_INTAKE.json').write_text(json.dumps(dict(zipSha256=hashlib.sha256(source.read_bytes()).hexdigest(),manifestEntries=len(manifest['files']),manifestPass=True,extracted=str(destination),referenceCommit=manifest['input_commit'],backup=backup),indent=2),encoding='utf-8')
print(json.dumps(dict(manifestPass=True,files=len(manifest['files']),extracted=str(destination),backup=backup)))
