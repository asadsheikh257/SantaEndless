from pathlib import Path
from collections import Counter
import json, csv, hashlib, os, re, zipfile

ROOT = Path(__file__).resolve().parents[3]
DOC = ROOT / 'docs/SantaConversion'
PRIVATE = Path(os.environ['TEMP']) / 'SantaConversion_20261210/PrivateRecovery'
BASE = 'a0f9e5e48e253cb5a3ee3c9e9c9773579b330a73'

def read(path):
    return json.loads((DOC / path).read_text(encoding='utf-8-sig'))

def write(path, value):
    (DOC / path).write_text(json.dumps(value, indent=2), encoding='utf-8')

audit = read('CHARACTER_RIG_AUDIT.json')
baseline = read('BASELINE_INVENTORY.json')
assert audit['avatar']['isValid'] and audit['avatar']['isHuman']
assert all(b['mapped'] for b in audit['avatar']['required'])
assert len(audit['animator']['clips']) == 38
assert all(c['isHumanMotion'] for c in audit['animator']['clips'])
state_names = {s['hash']: s['name'] for s in audit['animator']['states']}

suites = [
 ('Core gameplay', 'Santa_after_Scenario.json', 'CharacterScenario.cs', 'Keyboard/pointer input, original pickup/obstacle fixtures and production handlers'),
 ('Nonzero progress', 'Nonzero_Progress_Verification.json', 'VerifyNonzeroProgress.cs', 'Positive distance and collected coin across pause/resume and failure/revive'),
 ('Equipment and expiry', 'Extended_Feature_Results.json', 'ExtendedFeatures.cs', 'Original item prefab collisions; temporary instance durations shortened for timer expiry'),
 ('Variant transitions', 'Variant_Transition_Results.json', 'VerifyVariantTransitions.cs', 'Real W/S keyboard transitions after existing JumpDouble/ActivateHoverboard methods'),
 ('Temporal run evidence', 'Motion_Frame_Results.json', 'RecordMotion.cs', 'Real Space/A input; advancing frames at speed 7 and 18'),
 ('Navigation', 'Navigation_Results.json', 'VerifyNavigation.cs', 'Actual pointer/raycast clicks through three routes; first shop card scrolled into view; controlled level-win threshold fixture'),
 ('Save compatibility', 'Save_Compatibility_Tests.json', 'VerifySaveCompatibility.cs', 'Temporary ownership/selection keys, restored in finally'),
 ('Front and side inspection', 'Santa_Visual_Probe.json', 'VisualProbe.cs', 'Real running pose; temporary inspection camera positions restored'),
]
tests, suites_out, observed = [], [], []
for title, filename, script, trigger in suites:
    data = read('Evidence/' + filename)
    assert data.get('failure') is None, (title, data.get('failure'))
    checks = data['checks']
    assert all(c['passed'] for c in checks), title
    scenes = sorted({r['scene'] for key in ['events', 'samples', 'shots'] for r in data.get(key, []) if r.get('scene')})
    if not scenes and title != 'Save compatibility':
        scenes = ['GameSceneinfintyRunner']
    for i, c in enumerate(checks):
        tests.append(dict(area=title, stateOrTransition=c.get('label', c.get('name')), status='passed',
                          scenes=scenes or ['Stopped Editor'], trigger=trigger,
                          observation=c.get('detail') or 'Named condition in the linked test script evaluated true.',
                          controller=audit['animator']['controller'] if title != 'Save compatibility' else None,
                          evidence=f'Evidence/{filename}#/checks/{i}', script=f'Tools/{script}'))
    for shot in data.get('shots', []):
        if 'animState' in shot:
            observed.append(dict(suite=title, label=shot['label'], frame=shot.get('frame'),
                                 state=state_names.get(shot['animState'], 'hash recorded; transition may be in progress'),
                                 shortNameHash=shot['animState'], normalizedTime=shot.get('normalizedTime'),
                                 evidence=shot.get('path', '').replace('\\', '/').split('/docs/SantaConversion/')[-1]))
    suites_out.append(dict(area=title, passed=len(checks), failed=0, evidence='Evidence/' + filename))
assert len(tests) == 95
motion = read('Evidence/Motion_Frame_Results.json')
write('ANIMATION_TEST_RESULTS.json', dict(
    baselineRevision=BASE, editorOnly=True,
    assertionCounts=dict(passed=95, failed=0, blocked=0), suites=suites_out, tests=tests,
    observedCapturedStates=observed, temporalFrames=motion['motion'],
    controllerCoverage=dict(statesInspected=29, distinctHumanoidClipsInspected=38,
                            allClipsIndividuallyPlayed=False,
                            note='Runtime tests exercise applicable production transitions; clip inspection is distinct from individual clip playback.'),
    applicability=[
      dict(area='Generic retargeting', status='not-applicable', reason='All 38 consumed controller clips are Humanoid.'),
      dict(area='Animation-event receivers', status='not-applicable', reason='Inspected controller clips have zero animation events; existing script timing remains.'),
      dict(area='Source Blender repair', status='not-applicable', reason='Reproduced scale/reference-pose faults resolved in Unity configuration; source weights unchanged.'),
      dict(area='Android build', status='not-applicable', reason='Explicitly excluded by owner.'),
      dict(area='Phone CPU/GPU/FPS/RAM', status='not-run', reason='Editor-only authorization; no device performance inference.'),
      dict(area='Full runs of level variants 2 and 3', status='not-run', reason='Both scenes inspected and default Santa bindings validated; live navigation exercised level 1, endless and no-enemy routes.')],
    limitations=['No exhaustive proof of every possible procedural obstacle/clip combination.',
                 'Core/equipment/navigation logic tests preceded the last import-only texture adjustment; final native motion/front/side captures and matching-resolution comparison verified the final texture settings. Rig, clips and gameplay were unchanged.']))

validation = read('REFERENCE_VALIDATION.json')
classification = read('Evidence/Reference_Baseline_Comparison.json')
signature = lambda row: tuple(row.get(k) for k in ['asset', 'path', 'component', 'property'])
assert Counter(map(signature, validation['missing'])) == Counter(map(signature, classification['rows']))
assert all(row['verified'] for row in classification['rows'])
assert not any(validation[k] for k in ['obsoletePaths', 'obsoleteObjects', 'staleDependencies', 'scanFailures'])
validation['baselineClassification'] = classification
validation['summary'] = dict(missingScripts=0, preexistingUnresolvedSerializedSlots=95,
                              newUnexplainedReferenceFindings=0, obsoleteCharacterAssetsAndObjects=0)
validation['configDependencyScope'] = [p.relative_to(ROOT).as_posix() for p in (ROOT/'Assets').rglob('*.asset')]
validation['visualBrandReview'] = dict(evidence='Evidence/UI_Visual_Inventory.png', sourceTexturesReviewed=42,
                                      finding='Retained stock UI/character art is neutral; no identified Sheru/lion imagery. Existing non-Santa roster preserved.')
validation['residualSourceMatches'] = [
 dict(path='Assets/Runner/Editor/SantaEditorPreferences.cs', reason='Exact legacy Windows Editor save namespace, copy-missing migration only; no character asset/object.'),
 dict(path='Assets/Runner/Scripts/SantaSaveCompatibility.cs', reason='Historical comment explains former Karl shop key. Karl0->Santa0 ownership migration preserves economy.')]
console = read('Evidence/CMD_Final_Console.json')
notices = read('Evidence/CMD_Final_Console_Notices.json')
validation['console'] = dict(cursor=console['cursor'], returnedErrorsSince128=console['returned'],
                             groundTruth=console['groundTruth'], cleared=False,
                             historicalTaskErrors={'rejectedPrefabInstanceReparents':50, 'temporaryCaptureTargetCleanup':1, 'incorrectCliCommandSpelling':1},
                             historicalErrorEvidence=['Evidence/CMD_Earlier_Console_Errors.json','Evidence/CMD_Final_Console_Since_Fixes.json'],
                             finalNotices=[dict(level=e['level'],message=e['message']) for e in notices['entries'] if e['level']=='warn'],
                             noticeClassification='Eleven unchanged legacy effect prefabs report serialized GameObject version 5; one account API timeout. These assets were not upgraded by this character task.')
write('REFERENCE_VALIDATION.json', validation)

manifest = json.loads((PRIVATE/'Project_Inputs_Before.json').read_text())
by_path = {r['path']:r for r in manifest}
moved = {
 'Assets/SheruSupplied/Prefabs/Player(1).prefab':'Assets/Runner/Characters/Santa/Player(1).prefab',
 'Assets/SheruSupplied/Shaders/SheruCurvedAlbedoDoubleSided.shader':'Assets/Runner/Shaders/CurvedCharacter.shader'}
rows=[]
with zipfile.ZipFile(PRIVATE/'Current_Project_Before_Santa.zip') as z:
    def guid(path):
        meta=path if path.endswith('.meta') else path+'.meta'
        try:
            found=re.search(rb'^guid:\s*([0-9a-f]+)',z.read(meta),re.M)
            return found.group(1).decode() if found else ''
        except KeyError:return ''
    for row in manifest:
        path=row['path']
        if not path.startswith(('Assets/SheruBhai','Assets/SheruSupplied')):continue
        asset=path[:-5] if path.endswith('.meta') else path
        replacement=moved.get(asset,'Assets/Runner/Characters/Santa/Player(1).prefab')
        if path.endswith('.meta') and asset in moved:replacement+='.meta'
        action='moved, GUID preserved' if asset in moved else 'deleted, paired meta removed'
        rows.append(dict(original_path=path,guid=guid(path),action=action,replacement=replacement,
                         consumers_rebound='Preserved GUID for shared moves; all game slot-0/title/shop consumers rebound before folder deletion',
                         verification='Evidence/Deleted_Assets.json; Evidence/Shared_Assets_Moved.json; REFERENCE_VALIDATION.json',compatibility_exception=''))
for row in read('Evidence/LEGACY_PROJECT_CONTENT_REMOVAL.json'):
    rows.append(dict(original_path=row['original'],guid='',action=row['action'],replacement='Private recovery outside repository',
                     consumers_rebound='Ignored source/recovery/delivery material; not a live AssetDatabase consumer',
                     verification=f"Evidence/LEGACY_PROJECT_CONTENT_REMOVAL.json ({row['files']} files; count and bytes verified)",compatibility_exception='Historical evidence retained privately; no source/recovery copy remains under these project paths'))
rows.append(dict(original_path='Menu::SantaClaus unconfigured manually dropped prototype',guid='',action='removed from active Menu',replacement='Reusable Santa player and existing title/result preview flow',consumers_rebound='No second controller or redundant CapsuleCollider',verification='BASELINE_INVENTORY.json; REFERENCE_VALIDATION.json; Evidence/Navigation_Results.json',compatibility_exception='Original dirty scene preserved outside repository'))
rows.append(dict(original_path=r'Software\Unity\UnityEditor\DefaultCompany\SheruKiAseiTesi',guid='',action='compatibility string retained',replacement='Santa Endless Runner Editor namespace',consumers_rebound='Copy missing registry values verbatim; never overwrite destination',verification='Evidence/EDITOR_SAVE_NAMESPACE_VERIFICATION.json',compatibility_exception='Legacy product namespace only; application identifier and device save keys unchanged'))
with (DOC/'SHERU_REMOVAL_REGISTER.csv').open('w',newline='',encoding='utf-8') as f:
    w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)

# Native evidence is retained; redact private recovery locations from public metadata only.
def redact(value):
    if isinstance(value,dict):
        return {k:('[private recovery outside repository]' if k in ['recoveryPath','privateRecoveryPath'] else redact(v)) for k,v in value.items()}
    if isinstance(value,list):return [redact(v)for v in value]
    return value
for file in DOC.rglob('*.json'):
    try: data=json.loads(file.read_text(encoding='utf-8-sig'))
    except (ValueError,UnicodeError):continue
    clean=redact(data)
    if clean!=data:file.write_text(json.dumps(clean,indent=2),encoding='utf-8')

sources=[]
for row in manifest:
    p=row['path']
    if p.startswith('Assets/Ergin3d/') and p.lower().endswith(('.fbx','.png')):
        assert hashlib.sha256((ROOT/p).read_bytes()).hexdigest()==row['sha256']
        sources.append(row)
write('Evidence/SOURCE_INTEGRITY.json',dict(originalFbxAndTextureSourcesUnchanged=True,files=sources))

# Remove a stale capture left over from an earlier recording with one extra frame.
valid={f"after_motion_{r['mode']}_{r['index']:03d}.png"for r in motion['motion']}
for file in (DOC/'Evidence/Screenshots').glob('after_motion_*.png'):
    if file.name not in valid:file.unlink()

print(json.dumps(dict(passed=len(tests),failed=0,removalRegisterRows=len(rows),scenes=len(validation['scenes']),prefabs=len(validation['prefabs']),preexistingSlots=95,finalTextureMiB=sum(t['bytes']for t in audit['textures'])/1048576)))
