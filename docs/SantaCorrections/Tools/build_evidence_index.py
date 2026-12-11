from pathlib import Path
import json
doc=Path(__file__).resolve().parents[1]
def read(n):return json.loads((doc/n).read_text(encoding='utf-8-sig'))
lines=['# Evidence index','',
 'Final correction-task evidence on the starting revision `1bc229b75d9b67ae2f78b36d486dcaf61f27ec7d`, dated 2026-12-10–11. Unity 6000.6.12f1, Unity/Pipeline CLI 1.0.1, Built-in/Gamma. Times in raw journals are UTC; scene/frame/game-time fields identify the actual samples. Delivery SHA is in the final chat, not embedded into its own commit.','',
 'Native PNGs are ungraded captures. Portrait movies contain actual Editor Game-view frames, with 6 fps presentation pacing and marked duplicates; source frame/game-time journals distinguish those from simulated frames. Encoding row orientation was corrected against native captures. Direct source movies use complete manual PlayableGraph timelines; they are not gameplay completion evidence. Live triptychs use the actual player and game time. Review sheets are labeled resized derivatives. No device performance claim is made.','',
 '## Final reports','',
 '- [Implementation report](IMPLEMENTATION_REPORT.md)','- [Run cadence](RUN_CADENCE_RESULTS.json)','- [All-clip coverage JSON](ANIMATION_COVERAGE.json) / [CSV](ANIMATION_COVERAGE.csv)','- [Separate level variants](LEVEL_VARIANT_RESULTS.json)','- [Migration/reset/restoration](SAVE_MIGRATION_TEST_RESULTS.json)','- [Source and references](REFERENCE_AND_SOURCE_VALIDATION.json)','- [Tool/reproduction notes](Tools/README.md)','',
 '## Matched native before/after previews','',
 'Fresh captures from this task, same Game-view dimensions, Built-in/Gamma, existing 512×512 preview RT and no grading. HUD balances/animation phases can differ because the test progresses through the native flow; these are framing comparisons, not pixel-diff claims. All existing UI controls/backgrounds remain in place.','',
 '| View | Native before | Native after | Final motion |','| --- | --- | --- | --- |']
for w in [720,1080]:
 for panel,stem in [('Hero','TitleInfintyRunner'),('Best Score','GameSceneinfintyRunner')]:
  short='hero'if panel=='Hero'else'best_score';label=f'{stem}_{w}_{short}_final'
  lines.append(f'| {panel} / {w}×{1280 if w==720 else 2400} | [before](Evidence/Screenshots/before_{w}_{short}.png) | [after](Evidence/Screenshots/{label}_0.png) | [full range](Evidence/Gameplay/{label}.mp4) |')
lines+=['','## Complete live preview matrix','',
 'The [latest final cases](Evidence/R2_FINAL_CASES.json) select 52 complete passing cases from the append-only raw observations. Every row includes whole-character viewport bounds, existing control-band rectangles, state identity, normalized range and advancing frame/time samples. Shop uses existing character cards rather than an additional live preview: six pointer selections are in that file. Endless/no-enemy Win is inapplicable.','',
 '| Scene / panel / resolution | Native first / end | Complete portrait motion | Source frames | UTC |','| --- | --- | --- | --- | --- |']
for r in sorted(read('Evidence/R2_FINAL_CASES.json')['cases'],key=lambda r:r['label']):
 label=r['label'];first=r['images'][0]['path'];last=r['images'][-1]['path'];size='×'.join(map(str,r['resolution']))
 lines.append(f"| {r['scene']} / {r['state']} / {size} | [first]({first}) / [end]({last}) | [movie](Evidence/Gameplay/{label}.mp4) / [time log](Evidence/Gameplay/{label}.json) | {r['frameStart']}–{r['frameEnd']} | {r['utc']} |")
lines+=['','## Normal running and preserved timings','',
 '| Speed | Multiplier | Actual motion | Passive trace |','| --- | --- | --- | --- |']
for r in read('RUN_CADENCE_RESULTS.json')['cases']:
 label=r['pose']['label'];lines.append(f"| {r['speed']} | {r['multiplier']} | [front/side/rear](Evidence/LivePose/{label}.mp4) / [review](Evidence/LiveReview/{label}.jpg) | [frame trace](Evidence/Transitions/{label}.json) |")
lines+=['',
 '- [Fourteen focused checks](Evidence/R1_Focused_Tests.json), [jump/roll timing at start/cap](Evidence/R1_Non_Run_Timings.json), [other roster regression](Evidence/R1_Other_Roster.json).',
 '- [Original transition diagnostic](Evidence/R1_Transition_Diagnostic.json), [native complete controller comparison](Evidence/CONTROLLER_SEMANTICS_COMPARISON.json).',
 '- [All 25 source-time presentation checks](Evidence/LIVE_TIMESTAMP_VALIDATION.json) and [frame/colour preservation after retiming](Evidence/LIVE_VIDEO_TIMING_VALIDATION.json).','',
 '## All 38 consumed clips — direct full-range visual inspection','',
 'Every linked movie contains front/right/rear views simultaneously. A loop plays twice; a non-loop plays once in full. The [fresh inventory](ANIMATION_INVENTORY_FINAL.json) contains GUID/local file ID, state/blend contexts, parameters and transitions. The [coverage report](ANIMATION_COVERAGE.json) joins each clip to its positive-weight actual gameplay traces, full-range review and native keys. Direct inspection uses temporary lights/clones; full game transitions are separately linked below.','',
 '| Clip | Timeline played | Source movie | Temporal review |','| --- | --- | --- | --- |']
for r in read('ANIMATION_COVERAGE.json')['clips']:
 lines.append(f"| C{r['index']:02} {r['name']} | {r['fullRange']['secondsPlayed']:.3f} s / {r['fullRange']['frames']} frames | [full]({r['video']}) | [review]({r['reviewSheet']}) |")
lines+=['','## All ten boards and other actual equipment transitions','',
 'The [final board review](Evidence/BOARD_VISUAL_REVIEW.json) links 50 complete source-motion movies. Each board also has real activation/input/disable coverage. Source inspection disables temporary clone particles for unobstructed fit; native gameplay retains existing FX. Live close-up triptychs may crop outer equipment edges, so use the full-envelope source views and actual portrait views together.','',
 '| Board | All five full motion ranges | Actual controls / return | Passive trace |','| --- | --- | --- | --- |']
for i in range(10):
 lines.append(f'| {i} | [review sheet](Evidence/BoardReview/board_{i:02}.jpg), [full-range journal](Evidence/Boards_Capture_0_{i}.json) | [portrait](Evidence/Gameplay/board_{i:02}.mp4), [three views](Evidence/LivePose/board_{i:02}_full_controls.mp4) | [trace](Evidence/Transitions/board_{i:02}.json) |')
lines+=['',
 '- [Selection, exactly-one activation, consumable and return checks](Evidence/R3_Equipment_Transitions.json); [board with magnet](Evidence/Gameplay/board_00_magnet.mp4).',
 '- [Ground magnet](Evidence/Gameplay/ground_magnet.mp4), [double jump](Evidence/Gameplay/double_jump.mp4).',
 '- [Bike normal](Evidence/Gameplay/bike_normal.mp4) / [magnet](Evidence/Gameplay/bike_magnet.mp4); [jetpack normal](Evidence/Gameplay/jetpack_normal.mp4) / [magnet](Evidence/Gameplay/jetpack_magnet.mp4); [native timers/returns](Evidence/R3_Gear_Modes.json).',
 '- [Strict actual catch evidence](Evidence/R3_Stumble_Catch.json), [portrait](Evidence/Gameplay/controlled_stumble_catch.mp4), [state trace](Evidence/Transitions/controlled_stumble_catch.json). A pre-existing `IsArrest` flag alone was explicitly rejected as proof.',
 '- [Recorded visual observations](Evidence/LIVE_EQUIPMENT_VISUAL_REVIEW.json).','',
 '## Required actual variant-2 and variant-3 goals','',
 'Each ordinary production goal run has two contiguous segments separated by one ordinary paid revive. Original scene-native goals, generation, collision, speed/timer rules and short revive protection are preserved. Native collision after the goal produces the normal one-star Win/reward. Four-times-goal automatic three-star runs were not executed.','',
 '| Variant | Native goal / final distance | First segment | Paid revive | Completion segment |','| --- | --- | --- | --- | --- |']
for r in read('LEVEL_VARIANT_RESULTS.json')['variants']:
 v=r['variant'];scene=f'GamePlayCurvedVariant{v}'
 lines.append(f"| {v} | {r['goal']} / {r['distanceAtWin']} | [movie]({r['firstSegmentVideo']}) / [journal]({r['firstSegment']}) | [native check](Evidence/{scene}_Production_Paid_Revive.json) / [movie](Evidence/Gameplay/{scene}_production_paid_revive.mp4) | [movie]({r['completionVideo']}) / [journal]({r['completionReport']}) / [Win PNG]({r['completionImage']}) |")
for v in [2,3]:
 scene=f'GamePlayCurvedVariant{v}'
 lines+=['',f'- Variant {v}: [separate genuine failure/revive/restart](Evidence/{scene}_Failure_Revive_Restart.json), [47-pass family accounting/state regression, this route](Evidence/{scene}_Transactions_And_Regression.json), [regression portrait](Evidence/Gameplay/{scene}_regression.mp4), [passive trace](Evidence/Transitions/{scene}_regression.json).']
lines+=['',
 '- Navigation: [earned NEW LEVEL enters actual variant 3](Evidence/CMD_Enter_Level_Three.json), [variant-3 real MAIN MENU](Evidence/GamePlayCurvedVariant3_Navigation.json).',
 '- Other routes: [variant-1 ordinary goal](Evidence/GamePlayCurvedVariant1_Production_Run.json), [endless](Evidence/GameSceneinfintyRunner_Transactions_And_Regression.json), [no-enemy](Evidence/GameSceneNoEnemy_Transactions_And_Regression.json).',
 '- [Native AutoRun configuration](Evidence/Level_Autorun_Configuration.json): level Ready is inapplicable; genuine endless Ready zero and synchronized start are observed.',
 '', '## Migration, source preservation and restoration','',
 '- [Thirteen isolated migration/reset checks and real progress restoration](SAVE_MIGRATION_TEST_RESULTS.json).',
 '- [All input/source SHA comparison](Evidence/PRESERVATION_FILES.json), [native Avatar/skin/capsule/scenes](Evidence/NATIVE_FINAL_PRESERVATION.json).',
 '- [Complete native reference scan](Evidence/REFERENCE_VALIDATION_NATIVE.json), [95-slot identity comparison](Evidence/REFERENCE_SLOT_COMPARISON.json).',
 '- [Native cache and generated SDK restoration](Evidence/FINAL_EDITOR_STATE.json), [raw save restoration](Evidence/SAVE_RESTORATION.json), [read-only comparison after actual reload](Evidence/SAVE_RESTORATION_AFTER_RELOAD.json).',
 '- [Original scene/input/view state](Evidence/FINAL_ENVIRONMENT.json), [pre-existing layout bytes restored](Evidence/LAYOUT_RESTORATION.json), [temporary tick off](Evidence/CMD_Restore_Temporary_Auto_Tick_Off.json).',
 '- [Final compile](Evidence/CMD_Final_Compile_Verified.json), [final Editor status](Evidence/CMD_Final_Editor_Status.json), [no new errors after corrected inspector](Evidence/CMD_Final_Errors_After_Controller_Comparison.json).',
 '- [Uncleared Console history](Evidence/CMD_Final_Complete_Console_History.json): 100 explained prototype board-inspector removal errors retained; [corrected all-50 run](Evidence/CMD_All_Ten_Boards_Corrected_Cleanup.json) adds none. Known legacy FX/importer and account warnings remain.',
 '', '## Rejected attempts and presentation integrity','',
 'Files under `Evidence/Attempts/` retain natural driver failures, invalid endpoint-normalized-time measurements, startup-fade interference, a cached-life assertion, the rejected loss-banking assumption and the rejected catch-flag-only check. These do not count as final passes. Some old raw attempt PNG labels were reused by later runs; use each paired archived movie and frame journal for that attempt, not a reused screenshot label. The index above points to final completion evidence. The explicitly named frozen capture pilot under `Evidence/Invalid_Frozen_Capture/` is excluded from motion coverage.',
 '',
 '- [Portrait endpoint/orientation/colour validation](Evidence/PORTRAIT_VIDEO_VALIDATION.json), [82 recording presentation corrections](Evidence/PORTRAIT_PRESENTATION_CORRECTION.json), [four archived attempt corrections](Evidence/ARCHIVE_PRESENTATION_CORRECTION.json).',
 '- [Direct clip encoding pilot against native PNGs](Evidence/CLIP_ENCODING_PILOT.json).',
 '- [Live source-time validation](Evidence/LIVE_TIMESTAMP_VALIDATION.json): all 25 diagnostic movies preserve source frames and game-time progression; no phone FPS or device profiling inference.',
 '',
 'Each `CMD_*.command.json` records actual arguments/exit/time/output; `.txt` is retained when the CLI response was not valid JSON. A failed command is not claimed to have run a successful Editor check. Private backups and raw user saves stay outside Git.']
(doc/'EVIDENCE_INDEX.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
print(json.dumps({'indexLines':len(lines)}))
