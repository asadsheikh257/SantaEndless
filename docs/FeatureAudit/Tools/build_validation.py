"""Summarize genuine runtime records, retaining failed attempts and fixture limits."""
from pathlib import Path
import json,csv,collections
R=Path(__file__).resolve().parents[1];E=R/'Evidence'
def read(name):return json.loads((E/name).read_text(encoding='utf-8-sig'))
attempt=read('RUNTIME_VALIDATION_Attempt1.json');follow=read('RUNTIME_FOLLOWUP_RESULTS.json');final=read('FINAL_RUNTIME_RECORDS.json')
effective={x['id']:dict(x,evidence='RUNTIME_VALIDATION_Attempt1.json')for x in attempt['results']}
effective.update({x['id']:dict(x,evidence='RUNTIME_FOLLOWUP_RESULTS.json')for x in follow['results']})
effective.update({x['id']:dict(x,evidence='FINAL_RUNTIME_RECORDS.json')for x in final})
effective['TEST-022']=dict(id='TEST-022',name='Extra alternate-character/board-selection input',status='BLOCKED',method='Optional extra native shop selection attempt; tab not stabilized by the audit helper',observation='Two audit attempts timed out; no successful alternate-character or cosmetic-board selection claimed. Source/data/listeners inspected.',evidence='Final_Runtime_Checks.txt;Final_Runtime_Checks_Retry.txt',features='FEAT-020;FEAT-021;FEAT-022')
feature_tests={}
for row in csv.DictReader((R/'FEATURE_REGISTER.csv').open(encoding='utf-8')):
 for test in row['validationIds'].split(';'):
  if test:feature_tests.setdefault(test,[]).append(row['featureId'])
action_tests={}
for row in csv.DictReader((R/'UI_ACTION_MAP.csv').open(encoding='utf-8')):
 for test in row['validationIds'].split(';'):
  if test:action_tests.setdefault(test,[]).append(row['actionId'])
expected={
 'TEST-001':'Build0 Menu loads its serialized Infinity title via native button; frames advance.',
 'TEST-002':'Settings native open/accept, fixture slider values update audio and persist configured keys; close.',
 'TEST-003':'Native Sprint buy debits current price; current code upgrade/price changes; insufficient/MAX controls disabled.',
 'TEST-004':'Free Life grants1 at0 cost; paid board-use row grants1 for2000; owned selected Santa displays IN USE.',
 'TEST-005':'Life0 title start opens current no-ad fallback Shop; no scene run starts.',
 'TEST-006':'Ready distance remains0 across3 advancing game seconds; allowed start hides prompt and distance begins.',
 'TEST-007':'A/D change lane, W produces positive airborne y, S sets roll; no transform/health/speed mutations.',
 'TEST-008':'Native pause leaves distance unchanged for2 game seconds; resume continues from same progress.',
 'TEST-009':'Native rocket-looking button spends exactly1 board use and activates selected board.',
 'TEST-010':'Physical collision ends run, record/loss routing works, native revive returns living run with retained distance; record actual persisted/cache credit changes.',
 'TEST-011':'Two native restart cycles create fresh players and Infinity Ready distance0 before next start.',
 'TEST-012':'TitleNoEnemy -> game; short running/pause/resume with advancing frames, no chaser configured.',
 'TEST-013':'TitleScene -> runtime level1 button -> V1; short run/pause/resume at configured production settings.',
 'TEST-014':'TitleScene -> fixture-unlocked level2 button -> V2; short run/pause/resume; no goal forcing.',
 'TEST-015':'TitleScene -> fixture-unlocked level3 button -> V3; short run/pause/resume; no goal forcing.',
 'TEST-016':'Real pooled-item ItemGet fixture activates coin/magnet/double-jump/multiplier/shield; shortened1-second timers expire.',
 'TEST-017':'Explicit WinGame state fixture records handler banking and native state; NOT a gameplay completion/rating test.',
 'TEST-018':'Isolated FirstTime0 title initializes Life to configured3 and sentinel1, with upgrade defaults preseeded.',
 'TEST-019':'Observe actual magnet timer during native pause while distance remains fixed; desired future timer semantics undecided.',
 'TEST-020':'Runtime migration copies missing Karl0 ownership, clamps invalid index, preserves existing Santa0.',
 'TEST-021':'Record actual over-cap Revival branch with explicit count23; cap18 is configured normal bound.',
 'TEST-022':'Extra native alternate-character/board selection was attempted; complete selection not accepted.',
 'TEST-023':'Wait for real result-panel animations after fixture collision; capture record and settled loss.',
 'TEST-024':'Native GameOver Exit returns configured TitleInfintyRunner.'}
lines=['# Validation results','',
 'Audited source SHA `3531b02a41a0e5683da4e5fb0bbeb0da2aa20def`; Windows Unity6000.6.12f1, Pipeline1.0.1, portrait720x1280. Editor only. No build, phone, service transaction, live ad, external sign-in or intentional analytics event test.','',
 '## Test-profile and evidence limits','',
 'Before Play, the audit privately captured all29 existing raw Windows Editor preferences and their typed native cache, the dirty scene through SaveAsCopy, UserSettings, diagnostic/input/Game View/quality/audio/random/profiler state, all181 native material states and a SHA-verified1,968-file project-input ZIP. Existing owner changes were the baseline; no stash/reset was used.','',
 'The initial shell sandbox sees a separate empty registry. That was identified before testing; capture/restore/verification were rerun under the actual owner account and all29 native values were captured. No empty snapshot was used for restoration. Private values/IDs/registry dumps are excluded from Git.','',
 'An isolated profile used public fixture values Coin10000, Life5, HoveBoard3, Santa0 owned, selected0, BestScore0. Later fixtures use labelled values such as Coin20000. Upgrade defaults and per-prefab FirstLaunchData were preseeded to bypass existing Editor SaveAssets/Refresh branches. This is not a clean upgrade-first-launch acceptance test. First-time title Life was tested separately.','',
 'Normal Menu startup ran. Before each title/game Start, a docs-only sceneLoaded guard disabled ADSManager Start and title Services/IAP Start; local shop Init was invoked with IAP off in memory. This prevented deliberate live service operations without modifying production code. Therefore title/shop evidence covers service-isolated local functionality, not the unmodified online startup or store fulfillment path.','',
 'Native mouse/keyboard events passed through InputSystem/uGUI. Direct handler/pool/preference/counter/unlock fixtures are individually labelled. Frame/game-time snapshots confirm advancing gameplay rather than a static Play indicator. Source-only rules are not claimed as runtime passes. CSV validationIds are feature-level representative links, not proof every duplicate scene/control was clicked.','',
 '## Effective representative checks','',
 'PASS below means the stated observation was obtained; it can expose a defect (life cache/cap) rather than approve the behavior. Feature verification separately marks those defects FAILED. TEST-017 is limited to fixture handler/banking observation; full progression and settled Win visuals remain unverified.','']
for test,row in sorted(effective.items()):
 features=feature_tests.get(test,row.get('features','').split(';'));actions=action_tests.get(test,[])
 obs=row.get('observation',row.get('error',''));method=row.get('method',row.get('fixture',row.get('input','Native controls; see raw record')))
 if test=='TEST-022':status='BLOCKED'
 else:status=row['status']
 lines += [f"### {test} — {row.get('name',expected[test])}",'',f"**Status:** {status}. **Features:** {';'.join(features)}. **Representative action IDs:** {';'.join(actions)or 'Passive/config/fixture; no separate control binding'}.",'',f"**Scene/preconditions/input:** {method}. All tests use the isolated profile and service guard described above; exact scene and frame/time are in raw snapshots.",'',f"**Expected:** {expected[test]}",'',f"**Observed:** `{json.dumps(obs,ensure_ascii=False,separators=(',',':'))}`",'',f"**Evidence:** {'; '.join('['+p+'](Evidence/'+p+')'for p in row['evidence'].split(';'))}. **Restoration:** shared end-of-session typed/raw, native scene/material and file-byte verification below.",'']
lines += ['## Initial failures, corrections to audit helpers and unresolved limits','',
 '- Initial TEST-002/003/004 failed because the helper searched a component GameObject rather than the TitleGUI hierarchy. Only docs helper locators were corrected; all three reruns passed. No production fix was made.',
 '- Initial natural TEST-010 timed out after65 seconds: the player had reached distance486, collected coins and entered IsSpecial, remaining alive. Initial TEST-011 then could not stabilize the pause/restart control during that context. A separate labelled physical obstacle fixture verified failure/revive; two fresh ordinary-run restart cycles passed. No natural-failure pass was invented.',
 '- TEST-017 recorded goal478, fixture distance479, row0 rating0 and nextUnlocked=true. The persistent level manager retained prior CurrentLevel/locks; direct scene loading did not establish a fresh level1 progression fixture. Accept only banking10000->10007 and repeated handler not adding again from the same cached Totalcoin, plus native panel activation. Do not claim a rating/unlock or production-goal pass. Its screenshot08 captures pre-settle HUD, not visual acceptance of a Win panel.',
 '- TEST-022 extra roster/cosmetic-selection attempts timed out on audit control/tab stabilization. They are BLOCKED coverage, not reproduced game failures. Data/ownership/listener source is mapped; other legacy character models and cosmetic board selection are not runtime-verified here.',
 '- Follow-up detailed results initially collided with the CLI wrapper filename. They were recovered from the still-loaded assembly Results/Guards through RecoverFollowupResults.cs before domain reload, with no test rerun or invented record. Raw wrapper, compiled input hashes and recovery output are retained.',
 '- First material restoration comparison flagged17 FX materials because JSON round-trip encoded Infinity values as strings. After normalizing both representations, all181 serialized material/instancing/dirty states matched; no material was edited to satisfy comparison.',
 '- Full production goals, fresh rating/unlock acceptance, maximum-speed natural runs, all animation ranges, every collision/equipment combination, 1080x2400 layout, phone multitouch/background behavior and live services are NOT_RUN/SOURCE_ONLY. This is a feature audit, not a claim to repeat earlier implementation acceptance.','',
 '## Preservation and Console result','',
 '- Play stopped. Original Infinity scene remains dirty at its original path. Final native private scene copy is **byte-identical** to its starting copy.',
 '- All29 original typed cached values matched;91 temporary keys removed. Actual-user raw registry restore/readback matched all29 values/types/bytes. No owner progress is published.',
 '- All181 material serialized states/dirty flags and121 enabled instancing states matched. The current pipeline, shadow distance60, source textures/meshes/rig/clips and local instancing work were preserved.',
 '- Complete fresh SHA256 comparison: all1,968 Assets/Packages/ProjectSettings inputs unchanged; no missing/added file; original UserSettings exact bytes preserved. Owner dirty-status entries retained. No game-source/import/SDK setting changed.',
 '- Unity generated three SDK paths absent at baseline; they were removed through Editor APIs. Private scene-copy verification re-encoded TimeManager without changing native values; original bytes restored through guarded Unity FileUtil after hash/value checks. No serialization-mode change.',
 '- Console was never cleared. Start session56a414cfddeb4046863c30322ce31981/cursor470; final cursor480. **Zero new error entries**, compilationFailed=false, native Console error count0. One new captured warning (seq471) is the Unity AI Editor Account API timeout, not a first-party gameplay/account feature; it did not block the audit. Final native warning count1; warning buffer339->340. Historical error count9 is unchanged and is not9 new failures. Audit command/helper exceptions are retained separately.',
 '- No profiler capture or phone-performance result was generated in this task. Editor gameplay evidence is not a device performance claim.','',
 'Evidence: [backup verification](Evidence/BACKUP_VERIFICATION.json), [typed/input/view restoration](Evidence/EDITOR_STATE_RESTORATION.json), [extra-cache cleanup](Evidence/EXTRA_STATE_RESTORATION.json), [native scene/material verification](Evidence/EDITOR_RESTORATION_VERIFICATION.json), [raw saves](Evidence/SAVE_RESTORATION_FINAL_READBACK.json), [time serialization recovery](Evidence/TIME_MANAGER_SERIALIZATION_RECOVERY.json), [all file bytes](Evidence/FILE_INTEGRITY.json), [Console](Evidence/Console_Final.json), [warning classification](Evidence/Console_New_Warnings.json).','',
 '## Native image evidence','',
 'Images are unchanged Unity Game View PNGs at720x1280, captured with matched native capture helper. No AI-generated mockup, screenshot backdrop substitution or color/filter treatment was used. Fixture values shown are not owner balances. Immediate frames (notably07 and08) are retained for provenance but do not establish settled-panel acceptance.','',
 '| Evidence | What it establishes |','| --- | --- |',
 '| [Menu](Evidence/Screenshots/01_Menu.png) | Actual current startup route selector |',
 '| [Hero](Evidence/Screenshots/02_Hero.png) / [Shop](Evidence/Screenshots/03_Shop.png) | Existing style, Santa preview, upgrade/catalog state in isolated profile |',
 '| [Ready](Evidence/Screenshots/04_Ready.png) / [Pause](Evidence/Screenshots/05_Pause.png) / [Board](Evidence/Screenshots/06_Board.png) | Current gameplay/UI contexts; paired with frame/value records |',
 '| [Best Score](Evidence/Screenshots/09_BestScore.png) / [settled GameOver](Evidence/Screenshots/10_Failure_Settled.png) | Actual record and result panels after animation wait; shows stale cached GameOver best0 after record4 |',
 '| Route_GameSceneNoEnemy / Route_GamePlayCurvedVariant1/2/3 PNGs | Each corresponding short real Editor route, not completed production goals |','']
(R/'VALIDATION_RESULTS.md').write_text('\n'.join(lines),encoding='utf-8')
print(json.dumps({'effectiveChecks':len(effective),'rawDiagnosticStatuses':dict(collections.Counter(r['status']for r in effective.values()))}))
