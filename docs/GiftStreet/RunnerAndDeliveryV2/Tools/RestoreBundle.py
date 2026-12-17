"""Create and verify a new private overlay; never replace the protected baseline."""
from pathlib import Path
import hashlib,json,zipfile,csv,re
root=Path.cwd().resolve();private=Path('D:/Projects/SantaEndless_Backups/FullUpdate_29e7fb9_20261217').resolve();doc=root/'docs/GiftStreet/RunnerAndDeliveryV2'
assert root==Path('D:/Projects/SheruKiAseiTesi').resolve()
archive=private/'AfterVerified_Final.zip';assert not archive.exists(),'Preserve previous restore bundles'
def digest(p):
 h=hashlib.sha256()
 with p.open('rb')as f:
  for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
 return h.hexdigest()
files=set()
for folder in ['Assets/Runner','Assets/SantaGiftStreet','Assets/SantaUI','Assets/3D Runner Engine/Scripts','ProjectSettings','Packages','UserSettings','docs/GiftStreet/RunnerAndDeliveryV2/Tools','docs/GiftStreet/RunnerAndDeliveryV2/QA']:
 p=root/folder
 if p.exists():files.update(x for x in p.rglob('*')if x.is_file())
for line in (root/'Temp/FullUpdate/FinalDependencies.txt').read_text().splitlines():
 p=root/line
 if p.is_file():files.add(p)
for p in list(files):
 m=Path(str(p)+'.meta')
 if m.is_file():files.add(m)
 for parent in p.relative_to(root).parents:
  if parent==Path('.'):continue
  m=root/(parent.as_posix()+'.meta')
  if m.is_file():files.add(m)
assert not any(p.relative_to(root).as_posix().startswith('Assets/RequiredAssets/Environment City/')for p in files)
manifest=[dict(path=p.relative_to(root).as_posix(),bytes=p.stat().st_size,sha256=digest(p))for p in sorted(files)]
guid=[]
for p in sorted(files):
 if p.suffix!='.meta':continue
 match=re.search(r'^guid: ([0-9a-f]{32})$',p.read_text(encoding='utf-8-sig'),re.M)
 if match:guid.append(dict(path=p.relative_to(root).as_posix()[:-5],guid=match[1],meta_sha256=digest(p)))
ids={}
for r in guid:ids.setdefault(r['guid'],[]).append(r['path'])
duplicates={k:v for k,v in ids.items()if len(v)>1};assert not duplicates,duplicates
guide=dict(reference='29e7fb905c7240403c01d53a653825887d725a1d plus authorized current overlay and preserved owner-local enhancements',restore='Restore exact native assets/metas into a protected checkout at the delivered revision; exit Play, import, run FUAuthorNative.Run and native validation. Original city is not required by these dependencies.',private=True,source_pack_publication=False)
with zipfile.ZipFile(archive,'x',zipfile.ZIP_DEFLATED,compresslevel=3)as z:
 for r in manifest:z.write(root/r['path'],r['path'])
 z.writestr('MANIFEST.json',json.dumps(manifest,indent=2)+'\n');z.writestr('GUID_MAP.json',json.dumps(guid,indent=2)+'\n');z.writestr('RESTORE.json',json.dumps(guide,indent=2)+'\n')
 for name in ['prefs.json','RestoredOwnerPrefs.json','EditorIntake.json','EditScenes.json','BeforeManifest.json']:
  z.write(private/name,'PrivateOriginalRecovery/'+name)
with zipfile.ZipFile(archive)as z:
 assert z.testzip()is None
 for r in manifest:assert hashlib.sha256(z.read(r['path'])).hexdigest()==r['sha256'],r['path']
 for name in ['prefs.json','RestoredOwnerPrefs.json','EditorIntake.json','EditScenes.json','BeforeManifest.json']:
  assert hashlib.sha256(z.read('PrivateOriginalRecovery/'+name)).hexdigest()==digest(private/name)
(private/(archive.stem+'_Manifest.json')).write_text(json.dumps(manifest,indent=2)+'\n')
(private/(archive.stem+'_GUIDMap.json')).write_text(json.dumps(guid,indent=2)+'\n')
with(doc/'GUID_RESTORATION_MAP.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=guid[0]);w.writeheader();w.writerows(guid)
receipt=dict(archive='External private '+archive.name,archive_sha256=digest(archive),archive_bytes=archive.stat().st_size,files=len(manifest),guids=len(guid),duplicate_guids=duplicates,all_members_reread_and_verified=True,original_recovery_members_verified=True,previous_backup_preserved=True,city_not_required=True)
(doc/'RESTORE_BUNDLE.json').write_text(json.dumps(receipt,indent=2)+'\n');print(json.dumps(receipt,indent=2))
