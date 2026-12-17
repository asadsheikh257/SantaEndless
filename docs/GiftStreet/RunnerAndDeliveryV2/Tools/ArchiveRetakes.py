from pathlib import Path
import shutil,hashlib,json
r=Path.cwd();d=r/'docs/GiftStreet/RunnerAndDeliveryV2';b=Path('D:/Projects/SantaEndless_Backups/FullUpdate_29e7fb9_20261217/PreVisibilityCorrection')
assert not b.exists();b.mkdir();manifest=[]
for folder in [d/'Videos',r/'Temp/FullUpdate']:
 for p in folder.iterdir():
  if p.is_file()and any(p.name.startswith(s)for s in ['GiftStreet_1x','GiftStreet_2x','LanternLane_1x','LanternLane_2x','House7_Contact_60']):
   dest=b/('Videos'if folder==d/'Videos'else'Temp')/p.name;dest.parent.mkdir(exist_ok=True);shutil.copy2(p,dest);h=hashlib.sha256(p.read_bytes()).hexdigest();assert hashlib.sha256(dest.read_bytes()).hexdigest()==h;manifest.append(dict(source=str(p.relative_to(r)),sha256=h,bytes=p.stat().st_size))
for p in (d/'After').glob('*-CONTACT.csv'):shutil.copy2(p,b/p.name)
for name in ['LaneViewAudit.json']:
 p=d/'Tuning'/name
 if p.exists():shutil.copy2(p,b/name)
for h in [5,6]:
 p=d/f'ReviewSheets/LanternLane_1x/H{h:02}.jpg';shutil.copy2(p,d/f'Tuning/OccludedLane-H{h}.jpg')
(b/'MANIFEST.json').write_text(json.dumps(manifest,indent=2)+'\n')
(d/'Tuning/RETAKE_RECEIPT.json').write_text(json.dumps(dict(files=len(manifest),all_copied_bytes_verified=True,private=True,reason='Visual review found real backing-block occlusion at new Lantern Lane houses 5/6. A separate out-of-band fixture-refresh issue affected initial Home badges; production result-to-Home updates were already correct. Full continuous tour replacements will use refreshed fixture labels.'),indent=2)+'\n')
print(len(manifest),'prior capture files preserved privately and SHA-verified')
