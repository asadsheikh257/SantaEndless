import json,pathlib,hashlib,re,os
root=pathlib.Path.cwd(); doc=root/'docs/SantaConversion'; p=pathlib.Path(os.environ['TEMP'])/'SantaConversion_20261210/PrivateRecovery'; original={v['path']:v for v in json.loads((p/'Project_Inputs_Before.json').read_text())}
changed=[];same=0;removed=[]
for path,row in original.items():
 f=root/path
 if not f.exists():removed.append(path)
 elif hashlib.sha256(f.read_bytes()).hexdigest()!=row['sha256']:changed.append(path)
 else:same+=1
out={'sameFiles':same,'changedFiles':changed,'removedFiles':removed,'sourceFbxAndPngBytesUnchanged':all((root/k).is_file() and hashlib.sha256((root/k).read_bytes()).hexdigest()==v['sha256']for k,v in original.items()if k.startswith('Assets/Ergin3d/')and k.lower().endswith(('.fbx','.png')))}
(doc/'Evidence/PROTECTED_INPUT_COMPARISON.json').write_text(json.dumps(out,indent=2))
print(json.dumps(dict(same=same,changed=changed,removedCount=len(removed),sourceFbxAndPngBytesUnchanged=out['sourceFbxAndPngBytesUnchanged']),indent=2))
flags=[]
for f in doc.rglob('*'):
 if f.suffix.lower()in ['.json','.md','.csv','.txt','.ps1','.cs','.py']:
  text=f.read_text(encoding='utf-8-sig',errors='replace')
  matches=[name for name,patt in [('bearer',r'Bearer\s+[A-Za-z0-9_-]{15}'),('jwt',r'eyJ[A-Za-z0-9_-]{20,}\.[A-Za-z0-9_-]{20,}\.'),('token_value',r'(?i)(?:access_token|refresh_token|password)\s*[=:]\s*\S{8}') ]if re.search(patt,text)]
  if matches:flags.append({'file':f.relative_to(root).as_posix(),'patterns':matches})
print(json.dumps({'credentialPatternFlags':flags,'docsDirectories':[f.name for f in (root/'docs').iterdir()if f.is_dir()]}))
