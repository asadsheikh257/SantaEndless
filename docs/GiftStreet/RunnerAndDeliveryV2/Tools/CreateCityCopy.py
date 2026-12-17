"""Fresh private validation project. Never delete or move the owner's imported city."""
from pathlib import Path
import shutil,hashlib,json,sys
root=Path.cwd().resolve();dest=Path(sys.argv[1]).resolve()
allowed=Path('D:/Projects/SantaEndless_Backups/FullUpdate_29e7fb9_20261217').resolve()
assert dest.parent==allowed and dest.name=='CityIndependentProject'
assert not dest.exists(), 'Use a fresh destination, never overwrite a checkout'
assert (root/'Assets/RequiredAssets/Environment City').is_dir()
dest.mkdir();copied=[];omitted=[]
omit={'Assets/RequiredAssets/Environment City.meta','Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab','Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab.meta','Assets/SantaGiftStreet/Resources/GiftStreet/LanternLane.prefab','Assets/SantaGiftStreet/Resources/GiftStreet/LanternLane.prefab.meta'}
for folder in ['Assets','ProjectSettings','Packages']:
 for source in (root/folder).rglob('*'):
  if not source.is_file():continue
  relative=source.relative_to(root).as_posix()
  if relative in omit or relative.startswith('Assets/RequiredAssets/Environment City/'):
   omitted.append(relative);continue
  target=dest/relative;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(source,target);copied.append(relative)
for folder in ['docs/GiftStreet/RunnerAndDeliveryV2/Tools','docs/GiftStreet/RunnerAndDeliveryV2/QA']:
 shutil.copytree(root/folder,dest/folder)
(dest/'Temp/FullUpdate').mkdir(parents=True)
assert not (dest/'Library').exists()
assert not (dest/'Assets/RequiredAssets/Environment City').exists()
assert not (dest/'Assets/RequiredAssets/Environment City.meta').exists()
report=dict(source_revision='29e7fb905c7240403c01d53a653825887d725a1d plus current authorized source changes',private_copy=True,original_city_retained=(root/'Assets/RequiredAssets/Environment City').is_dir(),library_absent_before_import=True,city_and_meta_absent_before_import=True,production_stages_omitted_for_rebuild=True,copied_files=len(copied),omitted=omitted)
(dest/'COPY_MANIFEST.json').write_text(json.dumps(report,indent=2)+'\n')
Path('docs/GiftStreet/RunnerAndDeliveryV2/CITY_COPY_PREIMPORT.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps({k:v for k,v in report.items()if k!='omitted'},indent=2))
