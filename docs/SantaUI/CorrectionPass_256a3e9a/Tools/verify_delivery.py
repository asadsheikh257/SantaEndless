from pathlib import Path
import json,hashlib,zipfile,re,collections,subprocess
root=Path(__file__).resolve().parents[4];doc=root/'docs/SantaUI/CorrectionPass_256a3e9a';ev=doc/'Evidence';backup=Path('D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z')
def sha(path):return hashlib.sha256(path.read_bytes()).hexdigest()
archiveRows=json.loads((ev/'Profiler/RAW_CAPTURE_ARCHIVES.json').read_text());assert len(archiveRows)==15
for row in archiveRows:
 p=ev/'Profiler'/row['archive'];assert sha(p)==row['archiveSha256']
 with zipfile.ZipFile(p)as z:assert z.testzip()is None and hashlib.sha256(z.read(row['file'])).hexdigest()==row['sha256']
settings=[]
for path in (backup/'UserSettings').rglob('*'):
 if path.is_file():
  target=root/'UserSettings'/path.relative_to(backup/'UserSettings');settings.append(dict(path=target.relative_to(root).as_posix(),same=target.is_file()and sha(path)==sha(target)))
assert all(r['same']for r in settings)
protected=json.loads((ev/'PRESERVATION_SOURCE_HASHES.json').read_text());assert protected['status']=='PASS'
original={r['path']:r for r in json.loads((backup/'Project_Inputs_Before.json').read_text())}
art=[dict(path=p,sha256=sha(root/p),same=sha(root/p)==r['sha256'])for p,r in original.items()if p.startswith('Assets/SantaUI/Art/')and p.lower().endswith('.png')]
assert len(art)==53 and all(r['same']for r in art)
sourcePaths=[r['path']for r in protected['changed']]+protected['newFiles']
sourceManifest=[dict(path=p,workingCopySha256=sha(root/p))for p in sorted(sourcePaths)]
(ev/'FINAL_IMPLEMENTATION_SOURCE_HASHES.json').write_text(json.dumps(sourceManifest,indent=2),encoding='utf-8')
required=['IMPLEMENTATION_REPORT.md','EDITOR_TEST_RESULTS.csv','EVIDENCE_INDEX.md','ROLLBACK_EVIDENCE.json','PROFILING.md','PROFILING_BEFORE_AFTER.csv','MEMORY_RETENTION.md','PRESERVATION_AND_RESTORATION.md']
assert all((doc/p).is_file()for p in required)
# Verify local report/media references. The publication receipt is the only file
# deliberately added after the first real remote verification.
bad=[]
for path in doc.glob('*.md'):
 for target in re.findall(r'\]\(([^)]+)\)',path.read_text(encoding='utf-8')):
  if target.startswith(('http:','https:','#')):continue
  target=target.split('#')[0]
  if not (path.parent/target).exists():bad.append(dict(document=path.name,target=target))
assert not bad,bad
report=dict(status='PASS',nativeCaptureArchives=len(archiveRows),rawArchiveBytes=sum(r['bytes']for r in archiveRows),verifiedUIArt=art,userSettings=settings,sourceManifest='FINAL_IMPLEMENTATION_SOURCE_HASHES.json',requiredReports=required,brokenReportLinks=bad,scope='Read-only final local delivery integrity; Git push verification follows and is recorded separately. Source hashes are exact working-copy bytes; Git text normalization is separate.')
(ev/'FINAL_DELIVERY_CHECKS.json').write_text(json.dumps(report,indent=2),encoding='utf-8');print(json.dumps(dict(status=report['status'],verifiedNativeArchives=len(archiveRows),unchangedUIArt=len(art),unchangedUserSettings=len(settings),brokenLinks=len(bad))))
