from pathlib import Path
import zipfile,json,hashlib,shutil
root=Path(__file__).resolve().parents[4]
doc=root/'docs/SantaUI/CorrectionPass_256a3e9a'
for p in ['Evidence','Inputs','Tools']:(doc/p).mkdir(parents=True,exist_ok=True)
source=Path('C:/Users/Free Soul/Downloads/Santa_UI_Corrections_And_Profiling_Package.zip')
destination=Path('D:/Projects/Santa_UI_Corrections_And_Profiling_Package')
with zipfile.ZipFile(source)as z:
    for info in z.infolist():
        target=Path('D:/Projects')/info.filename
        if not target.resolve().is_relative_to(destination.resolve()):raise RuntimeError('Unsafe ZIP entry '+info.filename)
        if info.is_dir():target.mkdir(parents=True,exist_ok=True);continue
        data=z.read(info.filename);target.parent.mkdir(parents=True,exist_ok=True)
        if target.exists() and target.read_bytes()!=data:raise RuntimeError('Different extracted file '+str(target))
        target.write_bytes(data)
for p in destination.rglob('*'):
    if p.is_file():
        target=doc/'Inputs'/p.relative_to(destination);target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,target)
prompt=Path('C:/Users/Free Soul/Downloads/CODEX_Santa_UI_Corrections_And_Profiling_Full.md')
assert prompt.read_bytes()==(destination/prompt.name).read_bytes()
result=dict(zipSha256=hashlib.sha256(source.read_bytes()).hexdigest(),extracted=str(destination),files=[dict(path=p.relative_to(destination).as_posix(),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest())for p in destination.rglob('*')if p.is_file()])
(doc/'Evidence/PACKAGE_INPUTS.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps(dict(extracted=str(destination),files=len(result['files']),zipSha256=result['zipSha256'])))
