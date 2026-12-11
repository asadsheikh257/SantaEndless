"""Aggregate observed checks and the recorded visual reviews, never starter CSV claims."""
from pathlib import Path
import csv, datetime, json, collections

DOC = Path(__file__).resolve().parents[1]
def read(name):
    return json.loads((DOC/name).read_text(encoding='utf-8-sig'))
def write(name, value):
    (DOC/name).write_text(json.dumps(value, indent=2, ensure_ascii=False)+'\n', encoding='utf-8')
now = datetime.datetime.now(datetime.timezone.utc).isoformat()
start = '1bc229b75d9b67ae2f78b36d486dcaf61f27ec7d'

inventory = read('ANIMATION_INVENTORY_FINAL.json')
original = read('ANIMATION_INVENTORY.json')
captures = read('Evidence/Clips_Capture_0_-1.json')
reviews = {r['index']: r for r in read('Evidence/CLIP_VISUAL_REVIEW.json')}
assert len(captures) == len(reviews) == len(inventory['clips']) == 38
assert all(r['status'] == 'PASS' for r in reviews.values())
assert {(r['guid'], r['localFileId']) for r in original['clips']} == {(r['guid'], r['localFileId']) for r in inventory['clips']}
review_index = read('Evidence/CLIP_REVIEW_INDEX.json')
for r in review_index:
    r.update(status=reviews[r['index']]['status'], observation=reviews[r['index']]['observation'])
write('Evidence/CLIP_REVIEW_INDEX.json', review_index)

board_notes = [
    'Red/blue deck stays aligned to the supporting boot through banking, the forward trick and the seated slide. Hat, coat and hands stay coherent through recovery.',
    'Stone-textured broad deck supports the boot consistently; its nose rotates with the intended trick. No persistent shin or coat intersection observed.',
    'Thin red-trim deck stays beneath the supporting foot through both turns and the full flip; roll keeps the native raised-board pose and returns correctly.',
    'Blue/white open nose is the existing board design. The supporting boot remains on the rear platform; the open nose is not a detached or floating mount.',
    'Yellow mechanical deck and raised front remain clear of the body; boots keep their existing deck relationship through turn, jump and roll.',
    'Pink animal board follows the supporting boot through the full trick and seated roll; no new attachment jump, reversed limb or body penetration observed.',
    'Orange star/bar board remains centered beneath the supporting foot; its open outline is intentional and follows the existing motion through banking and roll.',
    'Gold wing board stays aligned at the supporting boot. Full-envelope source views retain both outer tips through turn, jump and roll.',
    'Purple bus board retains the boot/deck relationship through banked turns and the flip; broad front stays clear of the torso in the seated motion.',
    'Broad red deck remains aligned in all five supported motions, with coherent boot and knee orientation and stable recovery.'
]
board_index = read('Evidence/BOARD_REVIEW_INDEX.json')
for b in board_index:
    assert len(b['motions']) == 5
    b.update(status='PASS', observation=board_notes[b['board']],
             method='Visually inspected final corrected-rerun front/side/rear temporal sheet. Complete 24fps full-range movies and native keyframes retained. Combined with separate live input-driven transitions.',
             reviewedUtc=now)
write('Evidence/BOARD_REVIEW_INDEX.json', board_index)
write('Evidence/BOARD_VISUAL_REVIEW.json', {'boards':board_index, 'completed':10, 'fullRangeMotions':50,
    'finalCaptureCommand':'Evidence/CMD_All_Ten_Boards_Corrected_Cleanup.json',
    'liveCases':'Evidence/R3_Equipment_Transitions.json',
    'observation':'The jump is an intentional forward trick and the roll is a seated/raised-board motion. Neither was classified as a fault merely because a still is inverted. No reproducible integration fault found; mounts and source assets were not changed.'})

live_notes = {
    'ground_magnet':'Right-hand item stays aligned through run, turns, jump and roll, with coherent glove/cuff orientation; native activation and expiry return to ordinary running.',
    'double_jump':'Actual second-jump state and full somersault/recovery observed; hat, coat, shoulders and knees stay coherent.',
    'bike_normal':'Seat, body lean, boot and handle relationship stay coherent during native riding and turns; native floating exit and normal ground return observed.',
    'bike_magnet':'Bike pose retains the raised right-hand magnet fit while the free hand/body keep the intended riding motion; native expiry/return observed.',
    'jetpack_normal':'Backpack stays on the back through flight, both directions and jump/slide inputs. Native entry and route return complete without a detached mount.',
    'jetpack_magnet':'Raised magnet hand and backpack remain coherent across flight actions and ground return; gloves and shoulders do not reverse.'
}
write('Evidence/LIVE_EQUIPMENT_VISUAL_REVIEW.json', {'status':'PASS', 'boards':[
    {'board':i,'status':'PASS','sheet':f'Evidence/LiveReview/board_{i:02}_full_controls.jpg','observation':board_notes[i]}for i in range(10)],
    'additional':[{'case':k,'status':'PASS','observation':v,'trace':f'Evidence/Transitions/{k}.json',
                   'sheet':f'Evidence/LiveReview/{k}_controls.jpg'}for k,v in live_notes.items()],
    'boardMagnet':{'status':'PASS','sheet':'Evidence/LiveReview/board_00_magnet_full_controls.jpg',
                   'observation':'Supporting boot/deck relationship and right-hand magnet remain coherent through native board actions and disable/return.'},
    'limits':'Supplementary live close-up cameras can crop the outer magnet, wing tips or existing FX. Full-envelope direct clip/board captures provide uncropped front/side/rear geometry; actual portrait movies retain the original gameplay camera. Native FX can briefly obscure entry poses. No pixel-perfect foot-lock claim.',
    'reviewedUtc':now})

# Map only genuinely observed weighted clips on Santa. Other-roster testing is separate.
observed = collections.defaultdict(list)
for path in sorted((DOC/'Evidence/Transitions').glob('*.json')):
    if path.stem == 'other_roster_basic':
        continue
    data = json.loads(path.read_text())
    clips = collections.defaultdict(list)
    for frame in data['frames']:
        for clip in frame.get('clips', []):
            if clip['weight'] > .01:
                clips[clip['name']].append(frame)
    for name, frames in clips.items():
        observed[name].append({'trace':path.relative_to(DOC).as_posix(),'firstFrame':frames[0]['frame'],
            'lastFrame':frames[-1]['frame'],'firstGameTime':frames[0]['time'],'lastGameTime':frames[-1]['time'],
            'weightedFrames':len(frames),'states':sorted({f['state']for f in frames})})
coverage = []
for cap in captures:
    clip = next(c for c in inventory['clips'] if (c['guid'],c['localFileId']) == (cap['guid'],cap['localFileId']))
    assert observed[clip['name']], clip['name']
    state_names = sorted({s.split('/')[1] for s in clip['contexts']})
    incoming = [{'state':s['name'],'transitions':s['transitions']}for s in inventory['states'] if s['name']in state_names]
    r = {'index':cap['index'],'name':clip['name'],'guid':clip['guid'],'localFileId':clip['localFileId'],
         'source':clip['path'],'contexts':clip['contexts'],'controllerStateConfiguration':incoming,
         'fullRange':{'length':cap['length'],'isLooping':cap['isLooping'],'secondsPlayed':cap['duration'],
                      'cycles':2 if cap['isLooping'] else 1,'frames':cap['frameCount'],'fps':cap['fps'],
                      'method':cap['method'],'views':cap['views']},
         'directVisual':reviews[cap['index']],'reviewSheet':review_index[cap['index']]['sheet'],
         'video':cap['video'],'nativeKeys':cap['keyFrames'],
         'actualGameplay':{'status':'PASS','observedWeightedClip':True,'evidence':observed[clip['name']],
                            'method':'Passive observer of advancing real Play Mode root Animator after normal controls and native pickups. Source-motion inspection is separate.'},
         'parametersAndEntry':'See exact blend-parameter/threshold context above, ANIMATION_INVENTORY_FINAL.json Any-State/state conditions, and the named input/pickup drivers in Tools/RuntimeHarness.cs.',
         'status':'PASS','incompleteReason':None}
    if clip['name'] in ['MaxIdle-TypeA','MaxFree-Run','MaxFeel-Lose','MaxFeel-Win']:
        r['previewContextEvidence']='Evidence/R2_FINAL_CASES.json'
    if cap['index'] == 17:
        r['reachabilityNote']='MaxJetpack-Jump is also consumed by Floating (bike exit); the actual native mode determines whether the backpack is active. Direct source capture equipment chosen by clip name is not the sole context proof.'
    coverage.append(r)
write('ANIMATION_COVERAGE.json', {'startingHead':start,'controller':inventory['controller'],
      'inventory':'ANIMATION_INVENTORY_FINAL.json','states':len(inventory['states']),'consumedClips':38,
      'completedVisual':38,'actualContextsObserved':38,'incomplete':0,'inventoryDifferenceFromReviewedBaseline':[],
      'controllerSemantics':'Evidence/CONTROLLER_SEMANTICS_COMPARISON.json',
      'boardCoverage':'Evidence/BOARD_VISUAL_REVIEW.json','liveEquipment':'Evidence/LIVE_EQUIPMENT_VISUAL_REVIEW.json',
      'rules':'Starter CSV PENDING rows were never counted as evidence. Direct complete motion playback and actual Play Mode transitions are reported separately.',
      'clips':coverage})
with (DOC/'ANIMATION_COVERAGE.csv').open('w',newline='',encoding='utf-8')as f:
    writer=csv.writer(f);writer.writerow(['Index','Name','GUID','LocalFileID','Source','Contexts','SecondsPlayed','Frames','DirectVisual','ActualContext','Video','ReviewSheet'])
    for r in coverage:writer.writerow([r['index'],r['name'],r['guid'],r['localFileId'],r['source'],'; '.join(r['contexts']),r['fullRange']['secondsPlayed'],r['fullRange']['frames'],r['directVisual']['status'],r['actualGameplay']['status'],r['video'],r['reviewSheet']])

ui_raw = read('Evidence/R2_Final_Preview_Validation.json')
ui = {r['label']:r for r in ui_raw if 'label'in r}
assert len(ui)==52 and all(r['passed'] and r['correctState'] and r['normalizedRange']>=1 for r in ui.values())
shops = {(r['scene'],r['resolution'][0]):r for r in ui_raw if r.get('panel')=='Shop selection'}
assert len(shops)==6 and all(r['passed']for r in shops.values())
write('Evidence/R2_FINAL_CASES.json', {'liveAnimatedCases':52,'passed':52,'shopSelections':6,
    'cases':list(ui.values()),'shopCases':list(shops.values()),
    'notApplicable':'Endless/no-enemy have no native Win flow; shared Win checked in all three level scenes.',
    'method':'Latest completed result for each case; superseded startup-fade and normalized-time measurement attempts are retained separately and are not passing results.',
    'manualNativeReview':'TitleInfinity Hero and game Infinity Best Score inspected at both resolutions. Whole hat/hands/boots are inside the existing band, clear of headings/controls and top reservation; native before screenshots reproduce both original overlaps.',
    'before':'Evidence/R2_Fresh_Before.json'})

cadence = read('RUN_CADENCE_RESULTS.json')
assert len(cadence['cases'])==3 and all(r['passed']for r in cadence['cases'])
for r in cadence['cases']:
    label=r['pose']['label'];r['pose']=read(f'Evidence/LivePose/{label}.json')
cadence.update(startingHead=start,footContactReview=read('Evidence/R1_Foot_Contact_Review.json'),
    focusedTests='Evidence/R1_Focused_Tests.json',nonRunningTimings=read('Evidence/R1_Non_Run_Timings.json'),
    otherRoster='Evidence/R1_Other_Roster.json',reviveResume='Evidence/GamePlayCurvedVariant2_Transactions_And_Regression.json',
    equipmentExit='Evidence/R3_Gear_Modes.json',uiTimings='Evidence/R2_FINAL_CASES.json',
    measurement='Existing Any-State self transitions reset state normalized time. Per-frame positive phase slopes and source-clip instance completion crossings were measured; end-minus-start normalized time was rejected. Original transitions preserved.',
    visualChoice='Bounded 1.0 to 1.8 preserves readable boot/knee/body motion at the native cap while making normal cadence meaningfully faster. Existing stylized in-place stride/glide is retained; no foot locking or root-motion change is claimed.',
    videoTimestamps='Evidence/LIVE_TIMESTAMP_VALIDATION.json')
write('RUN_CADENCE_RESULTS.json',cadence)

variants=[]
for v in [2,3]:
    scene=f'GamePlayCurvedVariant{v}';d=read(f'Evidence/{scene}_Production_Run.json')
    completed=next(c['detail']for c in d['checks']if c['label']=='Completed production reward/win flow')
    assert d['outcome']=='PASS'
    regression=read(f'Evidence/{scene}_Transactions_And_Regression.json')
    assert all(e['passed']for e in regression['events'])
    event=next(e for e in d['actions']if e.get('eventName')=='completion')
    variants.append({'variant':v,'scene':d['scene'],'status':'PASS','goal':completed['goal'],
        'distanceAtWin':completed['actualDistance'],'runCoins':event['snapshot']['game']['coin'],
        'nativeGoalRange':[600,1200]if v==2 else[1000,1800],
        'entry':'Real NEW LEVEL control from earned preceding level; separate regression also uses the exposed title level button.',
        'completion':'Original one-star production goal crossed under normal controls, then native collision invokes the unchanged Win/reward path. One ordinary paid revive was used in this completed run. No artificial protection, threshold change or direct score/world-position assignment.',
        'productionRules':d['productionRules'],'nativeRevive':read(f'Evidence/{scene}_Production_Paid_Revive.json'),
        'firstSegment':f'Evidence/Attempts/V{v}_Main_Run_Segment_01.json',
        'firstSegmentVideo':f'Evidence/Attempts/V{v}_Main_01_{scene}_production.mp4',
        'completionReport':f'Evidence/{scene}_Production_Run.json','completionVideo':f'Evidence/Gameplay/{scene}_production.mp4',
        'completionImage':event['path'],'goalImage':f'Evidence/Screenshots/{scene}_native_goal.png',
        'separateFailureReviveRestart':f'Evidence/{scene}_Failure_Revive_Restart.json',
        'accountingAndTwoRestarts':f'Evidence/{scene}_Transactions_And_Regression.json',
        'regressionChecks':len(regression['events']),'allRegressionChecksPassed':True,
        'navigation':'Real NEW LEVEL reaches actual variant 3'if v==2 else'Real MAIN MENU reaches TitleScene; final level exposes no further NEW LEVEL.',
        'navigationEvidence':'Evidence/CMD_Enter_Level_Three.json'if v==2 else'Evidence/GamePlayCurvedVariant3_Navigation.json',
        'ready':'NOT_APPLICABLE: native AutoRun=true. Native startup preserved; genuine Ready zero tested in endless route.',
        'automaticThreeStarThreshold':completed['automaticGoal'],'automaticThreeStarRun':'NOT_RUN; separate native four-times-goal automatic threshold, not the assigned one-star goal.'})
write('LEVEL_VARIANT_RESULTS.json',{'startingHead':start,'variants':variants,
    'variant1Regression':'Evidence/GamePlayCurvedVariant1_Production_Run.json',
    'endlessRegression':'Evidence/GameSceneinfintyRunner_Transactions_And_Regression.json',
    'noEnemyRegression':'Evidence/GameSceneNoEnemy_Transactions_And_Regression.json',
    'autorunConfiguration':'Evidence/Level_Autorun_Configuration.json',
    'accountingPolicy':'Unchanged native NoWinGame leaves run coins unbanked and spends one stored life. Paid revive spends one further life and retains run coins/distance with native protection. Restart preserves stored values. WinGame banks run coins. Cached lifeSave may lag the authoritative stored value after revive; tests read the actual store.',
    'fixtureDisclosure':'Full goal runs use only keyboard/pointer controls and read colliders to choose inputs. Focused pickup/catch/cadence fixtures are separate; original progress has been restored. Earlier natural failures and rejected measurement assumptions remain in Evidence/Attempts.',
    'editorOnly':True,'androidOrDeviceTests':False})

migration=read('SAVE_MIGRATION_TEST_RESULTS.json')
assert all(r['passed']for r in migration['checks'])
assert read('Evidence/SAVE_RESTORATION.json')['identical'] and read('Evidence/SAVE_RESTORATION_AFTER_RELOAD.json')['identical']
migration.update(originalProgressRestoration={
    'passed':True,'rawValues':28,'nativeCacheMismatches':read('Evidence/FINAL_EDITOR_STATE.json')['nativePreferenceMismatches'],
    'afterRealFinalReload':read('Evidence/SAVE_RESTORATION_AFTER_RELOAD.json'),
    'environment':'Evidence/FINAL_ENVIRONMENT.json','layout':'Evidence/LAYOUT_RESTORATION.json',
    'privateData':'Original raw/typed snapshots remain outside the repository; no real project hive was deleted and PlayerPrefs.DeleteAll was not used.'},
    command='Tools/Santa Endless Runner/Import Legacy Editor Preferences (Copy Missing)',
    whenToUse='Only to intentionally adopt missing legacy Windows Editor preferences. Exit Play Mode, invoke explicitly, then restart the Editor before playing so Unity native preference caches re-read imported raw values. Do not invoke after a deliberate fresh reset unless old progress is wanted.',
    runtimeOwnershipMigration='SantaSaveCompatibility.cs remains byte-for-byte unchanged.')
write('SAVE_MIGRATION_TEST_RESULTS.json',migration)

preserve=read('Evidence/PRESERVATION_FILES.json');native=read('Evidence/NATIVE_FINAL_PRESERVATION.json');refs=read('Evidence/REFERENCE_SLOT_COMPARISON.json')
assert preserve['approvedSourceBytesPreserved'] and not preserve['missing'] and preserve['packagesAndProjectSettingsUnchanged']
assert all(s['camerasUnchanged']for s in native['scenes']) and refs['identicalLogicalSlots']
assert read('Evidence/CONTROLLER_SEMANTICS_COMPARISON.json')['passed']
errors=read('Evidence/CMD_Final_Complete_Console_History.json');err=[e for e in errors['entries']if e['level']=='error']
assert len(err)==100 and all('ClipInspection/'in e['stackTrace']for e in err)
write('REFERENCE_AND_SOURCE_VALIDATION.json',{'startingHead':start,'utc':now,'status':'PASS_WITH_DOCUMENTED_BASELINE_FINDINGS',
    'sourceFiles':preserve['sourceFiles'],'approvedSourceBytesPreserved':True,
    'protectedFiles':preserve['protectedFiles'],'packagesAndProjectSettingsUnchanged':True,
    'unrelatedRecoveryPreserved':preserve['initialUntrackedRecoveryPreserved'],
    'nativeRootAvatarSkinCollider':native,'controllerSemantics':'Evidence/CONTROLLER_SEMANTICS_COMPARISON.json',
    'referenceComparison':refs,'nativeReferenceScan':'Evidence/REFERENCE_VALIDATION_NATIVE.json',
    'sheruScan':{'obsoletePaths':read('Evidence/REFERENCE_VALIDATION_NATIVE.json')['obsoletePaths'],
                 'obsoleteObjects':read('Evidence/REFERENCE_VALIDATION_NATIVE.json')['obsoleteObjects'],
                 'staleDependencies':read('Evidence/REFERENCE_VALIDATION_NATIVE.json')['staleDependencies']},
    'compile':read('Evidence/CMD_Final_Compile_Verified.json'),
    'console':{'productionErrorsObserved':0,'unexplainedNewErrors':0,'historicalHelperErrorsRetained':100,
       'classification':dict(collections.Counter(e['message']for e in err)),
       'cause':'Original board-only preview inspector removed required components in the wrong order. Production scene/game code did not emit these errors.',
       'correction':'Remove dependent D3Controller, then remaining MonoBehaviours, then colliders on the temporary clone. All 50 captures rerun; no new errors after cursor 274.',
       'correctedRun':'Evidence/CMD_All_Ten_Boards_Corrected_Cleanup.json',
       'finalRead':'Evidence/CMD_Final_Errors_After_Controller_Comparison.json',
       'history':'Evidence/CMD_Final_Complete_Console_History.json',
       'warningCategories':['Existing legacy FX prefab version warnings','Existing HoverBoard.FBX obsolete external-material importer setting','Unity AI account-service timeout'],
       'consoleCleared':False},
    'finalEnvironment':'Evidence/FINAL_ENVIRONMENT.json','finalEditorStatus':'Evidence/CMD_Final_Editor_Status.json',
    'autoTickRestored':'Evidence/CMD_Restore_Temporary_Auto_Tick_Off.json',
    'rawSavesAfterReload':'Evidence/SAVE_RESTORATION_AFTER_RELOAD.json',
    'changedExistingAssets':preserve['changed'],'addedAssetsAndMetas':preserve['added'],
    'limits':['Editor validation only; no phone FPS/RAM/thermal claim or Android build.','95 identical legacy serialized-reference slots retained.','Native four-times-goal automatic three-star run not executed; assigned production goals completed.']})
print(json.dumps({'clips':len(coverage),'visualComplete':38,'previewCases':len(ui),'variants':[r['status']for r in variants],
                  'migrationChecks':len(migration['checks']),'productionFiles':len(preserve['changed'])+len(preserve['added'])}))
