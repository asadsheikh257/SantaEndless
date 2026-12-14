"""Schema, cross-reference, native-evidence and delivery-boundary checks."""
from pathlib import Path
import csv,json,re,hashlib,subprocess
from PIL import Image
R=Path(__file__).resolve().parents[3];D=R/'docs/FeatureAudit';E=D/'Evidence'
required=['README.md','FEATURE_REGISTER.csv','FEATURE_DETAILS.md','CURRENT_UI_PANELS.csv','UI_ACTION_MAP.csv','UI_FEATURE_REQUIREMENTS.md','SCENE_AND_STATE_FLOW.md','ECONOMY_AND_SAVES.md','VALIDATION_RESULTS.md','GAPS_AND_DECISIONS.md','AUDIT_COVERAGE.md']
for name in required:assert(D/name).is_file(),name
def rows(name):return list(csv.DictReader((D/name).open(encoding='utf-8',newline='')))
features=rows('FEATURE_REGISTER.csv');panels=rows('CURRENT_UI_PANELS.csv');actions=rows('UI_ACTION_MAP.csv')
schema='featureId,category,name,playerPurpose,implementationStatus,reachabilityStatus,verificationStatus,entryPoint,prerequisites,configurationSource,ownerClassAndFields,sourceEvidence,rulesAndLimits,economyEffects,persistenceEvidence,currentPanelIds,currentActionIds,newUiRequirement,validationIds,limitations'.split(',')
assert list(features[0])==schema
assert list(panels[0])=='panelId,name,scenePaths,prefabOrRuntimeCreator,hierarchyPath,role,defaultVisibility,entryActions,exitBackActions,modalOrStackRules,gameplayPauseBehavior,featureIds,sharedInstances,implementationStatus,evidence'.split(',')
assert list(actions[0])=='actionId,panelId,sceneOrPrefab,hierarchyOrRuntimeCreator,controlType,visibleLabelOrIcon,semanticMeaning,eventOrInput,targetClassAndMethod,registrationSource,persistentOrRuntimeBinding,conditions,effects,nextPanelOrState,featureIds,validationIds,status,evidence'.split(',')
fids={x['featureId']for x in features};pids={x['panelId']for x in panels};aids={x['actionId']for x in actions}
assert len(fids)==len(features)==70;assert len(pids)==len(panels);assert len(aids)==len(actions)
assert fids=={f'FEAT-{n:03}'for n in range(1,71)}
for x in features:
 assert x['implementationStatus']in ['IMPLEMENTED','PARTIAL','STUB','NOT_FOUND']
 assert x['verificationStatus']in ['EDITOR_VERIFIED','SOURCE_ONLY','FAILED','BLOCKED','NOT_RUN']
 assert all(v for k,v in x.items()if k!='validationIds'),x['featureId']
 for field,prefix,valid in [('currentPanelIds','PANEL-',pids),('currentActionIds','ACT-',aids)]:
  assert all(v in valid for v in x[field].split(';')if v.startswith(prefix)),(x['featureId'],field)
for x in panels+actions:
 assert all(v in fids for v in x['featureIds'].split(';')if v)
for x in actions:
 assert not x['panelId']or x['panelId']in pids
for p in D.glob('*.md'):
 text=p.read_text(encoding='utf-8')
 for target in re.findall(r'\]\(([^)]+)\)',text):
  if target.startswith(('http:','https:','#')):continue
  assert(p.parent/target.split('#')[0]).exists(),(p.name,target)
sources=json.loads((E/'SOURCE_INVENTORY.json').read_text(encoding='utf-8'))
for x in sources:assert hashlib.sha256((R/x['path']).read_bytes()).hexdigest()==x['sha256'],x['path']
images=[]
for p in sorted((E/'Screenshots').glob('*.png')):
 with Image.open(p)as im:assert im.size==(720,1280);im.verify()
 images.append(dict(path=p.relative_to(D).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
assert json.loads((E/'FILE_INTEGRITY.json').read_text(encoding='utf-8'))['byteIdentical']
assert json.loads((E/'EDITOR_RESTORATION_VERIFICATION.json').read_text(encoding='utf-8'))['safeSceneCopyByteIdentical']
assert json.loads((E/'SAVE_RESTORATION_FINAL_READBACK.json').read_text(encoding='utf-8'))['identical']
console=json.loads((E/'Console_Final.json').read_text(encoding='utf-8-sig'));assert not console['entries']and console['groundTruth']['consoleErrors']==0 and not console['groundTruth']['compilationFailed']
result=dict(requiredReports=len(required),features=len(features),panels=len(panels),actions=len(actions),firstPartySourcesChecked=len(sources),nativePortraitImages=len(images),schemaAndCrossReferences=True,gameInputIntegrity=True,privateSaveAndSceneRestoration=True,newConsoleErrors=0,scope='Checks report/evidence integrity, not unrun gameplay/device/service acceptance')
(E/'REPORT_CHECKS.json').write_text(json.dumps(result,indent=2),encoding='utf-8');(E/'IMAGE_MANIFEST.json').write_text(json.dumps(images,indent=2),encoding='utf-8');print(json.dumps(result))
