"""Read-only final project/save-file manifest comparison (private snapshot required)."""
from pathlib import Path
import json,hashlib,subprocess,datetime
ROOT=Path(__file__).resolve().parents[3]
BACKUP=ROOT/'Temp/FeatureAuditPrivate_20261214'
OUT=ROOT/'docs/FeatureAudit/Evidence'
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
before=json.loads((BACKUP/'Project_Inputs_Before.json').read_text())
expected={r['path']:r for r in before};changed=[];missing=[]
for path,row in expected.items():
    p=ROOT/path
    if not p.is_file():missing.append(path)
    elif digest(p)!=row['sha256']:changed.append(path)
added=[p.relative_to(ROOT).as_posix()for name in ['Assets','Packages','ProjectSettings']for p in (ROOT/name).rglob('*')if p.is_file()and p.relative_to(ROOT).as_posix()not in expected]
settings=[]
for p in (BACKUP/'UserSettings').rglob('*'):
    if p.is_file():
        current=ROOT/'UserSettings'/p.relative_to(BACKUP/'UserSettings')
        if not current.is_file()or digest(current)!=digest(p):settings.append(current.relative_to(ROOT).as_posix())
start=json.loads((BACKUP/'Git_Before.json').read_text())
current=subprocess.check_output(['git','status','--porcelain=v1','--untracked-files=all'],cwd=ROOT,text=True)
def owner_line(line):return not line[3:].strip('"').startswith('docs/FeatureAudit/')
startlines=set(line for line in start['status'].splitlines()if owner_line(line));endlines=set(line for line in current.splitlines()if owner_line(line))
lost=sorted(startlines-endlines)
unexpected=sorted(line for line in endlines-startlines if not line[3:].strip('"').startswith('docs/FeatureAudit/'))
result=dict(utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),auditedStartingSha=start['base'],branch=start['branch'],gameFilesChecked=len(before),changed=changed,missing=missing,added=added,originalUserSettingsByteDifferences=settings,originalGitStatusEntries=len(startlines),lostOriginalStatusEntries=lost,unexpectedNewStatusEntries=unexpected,byteIdentical=not(changed or missing or added or settings or lost or unexpected),method='SHA256 over every original Assets/Packages/ProjectSettings file, addition/removal check; exact UserSettings bytes and original dirty-status preservation. Fresh snapshot, not HEAD content, is authority for owner local edits.')
(OUT/'FILE_INTEGRITY.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(result))
if not result['byteIdentical']:raise SystemExit(1)
