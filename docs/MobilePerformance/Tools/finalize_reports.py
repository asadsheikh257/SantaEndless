from pathlib import Path
import json,datetime,hashlib
ROOT=Path(__file__).resolve().parents[3];DOC=ROOT/'docs/MobilePerformance';E=DOC/'Evidence'
def read(name):
 p=E/name
 return json.loads(p.read_text(encoding='utf-8-sig'))if p.exists()else None
def main():
 tests=[]
 for p in sorted(E.glob('Regression_*.json')):
  d=json.loads(p.read_text());checks=d.get('checks',[]);tests.append(dict(file=p.name,checks=len(checks),allRecordedChecksPassed=bool(checks)and all(x['passed']for x in checks)))
 previews=read('PREVIEW_REGRESSION.json')or[];motions=[r for r in previews if 'normalizedRange'in r];motion_pass=sum(r.get('passed')is True for r in motions)
 production=[]
 for scene in ['GamePlayCurvedVariant2','GamePlayCurvedVariant3']:
  d=read('Regression_'+scene+'_Production.json')or{};win=next((c for c in d.get('checks',[])if c['name']=='native win flow'),None);navigation=next((c for c in d.get('checks',[])if 'New Level'in c['name']or 'Main Menu'in c['name']),None);production.append(dict(scene=scene,nativeWin=win['passed']if win else False,details=win.get('detail')if win else None,navigation=navigation['passed']if navigation else False))
 final_gc=read('retained60_Ordinary_720_NativeAnalysis.json')['metrics']['GC Allocated In Frame']['median'];preserved=read('PRESERVATION_FILES.json');native=read('NATIVE_PRESERVATION_AND_CLIPS.json');save=read('SAVE_RESTORATION_AFTER_RELOAD.json');environment=read('FINAL_ENVIRONMENT.json');diagnostics=read('DIAGNOSTIC_RESTORATION.json');console=read('FINAL_CONSOLE_ERRORS.json')
 summary=dict(date='2026-12-12',timezone='Asia/Karachi',startingSha='dfb1b8765e03f6db60fa0bb20df47d0eac6aca78',testFiles=tests,previewMotionCases=len(motions),previewMotionCasesPassed=motion_pass,expectedPreviewMotionCases=52,previewAdditionalRows=len(previews)-len(motions),productionRoutes=production,currentConsumedClipCount=native.get('consumedUniqueClips')if native else None,clipCoverage='Reuse reviewed SantaCorrections full 38-clip coverage; current controller/clip bytes and consumed inventory rechecked. No gameplay animation or rig/skinning implementation edits. Full dedicated UI motion ranges repeated for visibility gating.',preservationEvidenceAvailable=bool(preserved),saveRestoration=save,finalEnvironment=environment,diagnosticRestoration=diagnostics,consoleErrors=console,deviceStatus='NOT_RUN_BY_REQUEST',buildStatus='NO_ANDROID_BUILD_BY_REQUEST')
 (E/'VALIDATION_SUMMARY.json').write_text(json.dumps(summary,indent=2)+'\n')
 rows=[]
 for r in tests:rows.append(f'| [{r["file"]}](Evidence/{r["file"]}) | {r["checks"]} | {"All recorded checks pass"if r["allRecordedChecksPassed"]else"FAIL / incomplete"} |')
 variants=[]
 for p in production:
  d=p['details']or{};variants.append(f'| {p["scene"]} | {d.get("goal","pending")} | {d.get("finalDistance","pending")} | {d.get("deaths","pending")} | {"PASS"if p["nativeWin"]and p["navigation"]else"PENDING / FAIL"} |')
 report=f'''# Santa Endless Runner — implementation and validation

Starting revision: `dfb1b8765e03f6db60fa0bb20df47d0eac6aca78`, existing `main` of https://github.com/asadsheikh257/SantaEndless. Changes were tested only in the connected Unity 6000.6.12f1 Editor. No Android build or phone profiling.

## Retained changes

| Changed path | Cause and resulting behavior |
|---|---|
| `Assets/3D Runner Engine/Scripts/Gameplay/D3Item.cs` | `MovingItem` boxed integer zero on every active coroutine yield. Yielding null retains next-frame movement/pause timing and removes the measured 1,960 bytes/frame in the reference scene. |
| `Assets/3D Runner Engine/Scripts/Gameplay/D3GUIManager.cs` | Repeated formatting of unchanged numbers allocated strings each frame. Cache displayed values/target/prefix and invalidate on loading/restart; preserve score counters, exact strings, thresholds, native timers and UI layout. |
| `Assets/3D Runner Engine/Scripts/Ads/D3ADSManager.cs` | Every game frame searched for an absent title controller and allocated an empty array. Use the already-owned scene singleton references; preserve SDK initialization, callbacks, flags, rewards and transitions. |
| `Assets/Runner/Scripts/SantaPreviewCamera.cs` | The dedicated 512×512 preview camera rendered when all consuming RawImages were inactive. Cache consumers once; render when a panel uses the target, retain existing fit logic and restore original camera enable state when the component is disabled. No gameplay camera, actor scale, rig, animation, target resolution or shader change. |
| `ProjectSettings/QualitySettings.asset` | Approved shadow distance 150 → 60 only, verified through the native disk logical comparison and a one-line Git diff. Five stable route A/A controls match exactly; moving readability and functional checks follow. |
| `Assets/3D Runner Engine/Audio/bgm - Bounce_It.wav.meta` | Approved streaming trial retained after native memory/output/loop/restart checks. Logical import change is Decompress On Load → Streaming; current-Unity metadata serialization upgrades are expected. Source WAV, codec/quality/sample rate and identity are preserved. |

The twenty approved material flags were tested and **reverted to original binary bytes**. Broad and low-poly subsets lowered draws but did not show a reliable overall timing win. Experimental 166/178-draw figures are not reported as delivered results. The owner-approved shadow-distance 150 → 60 trial is retained after five-route checks; resolution, cascades, lights and original material flags stay unchanged. [Approval decisions](APPROVAL_REQUIRED.md).

## Measured results

- Identical frozen camera A/B: 6 fewer draws, 5 fewer SetPass, 37,874 fewer submitted triangles and 22,922 fewer submitted vertices; **zero differing pixels**. The target stays allocated for preview reuse.
- Reference ordinary-run median total GC allocation: **3,970 → {final_gc:,.0f} bytes/frame**. This includes Editor overhead; the game is not claimed allocation-free. Native script-marker attribution and p95/max/capture conditions are in [PROFILING_REPORT.md](PROFILING_REPORT.md) and [BEFORE_AFTER.csv](BEFORE_AFTER.csv).
- Native loaded BGM bytes: **33,201,857 → 205,133**, saving 32,996,724 bytes (31.47 MiB). Native signal/progression and looping/restarts pass; original Editor master mute is restored. No phone latency/IO/thermal claim.
- Baseline and final retained-configuration runs each completed 300 active seconds with native paid revives, plus five corrected menu/game/running-restart memory cycles at shadow 60. The earlier `after_final` endurance still had experimental material flags and is only an intermediate memory observation. Object/material/mesh/target counts settled. This is bounded evidence, not a universal no-leak claim or Android app RAM figure.

## Actual Editor regressions

| Evidence | Recorded assertions | Result |
|---|---:|---|
{chr(10).join(rows)}

Gameplay checks cover normal movement, both lane directions, jump, double jump, slide/recovery, Ready at zero, prompt synchronization, pause/resume progress, native failure, paid-revive cost/progress and two complete restarts in endless and each required variant. Boards 0–9 each use real selection/activation, exactly one selected mount, controls and exit. Board 0 additionally uses a native obstacle collision; the other nine exits call the unchanged native exit handler. Shield/magnet/bike/jetpack use original pickups and unchanged expiry, with actual ground return. These scopes are explicit rather than claiming every board had a separate collision test.

| Separate production route | Unchanged native goal | Distance at native Win | Paid revives | Win and navigation |
|---|---:|---:|---:|---|
{chr(10).join(variants)}

Native goals, speed progression, generated obstacles/pickups, collisions and timers remained enabled. No assignment to distance, goal, position or invulnerability. The ordinary native one-star Win path is tested; the separate automatic four-times-goal/three-star threshold is not run. Variant 2 uses earned NEW LEVEL into actual variant 3. Variant 3 uses the real Main Menu exit. Its first driver attempt requested the wrong `sumExit` callback after Win; inspection found the unchanged `exit` handler and the follow-up completes navigation without rerunning/inventing the goal.

Current fresh consumed inventory: **{native.get('consumedUniqueClips')if native else'pending'}**. Reviewed full-range 38-clip coverage is reused because gameplay animation/rig/skinning implementation and source bytes are unchanged. Fresh dedicated-preview validation: **{motion_pass}/{len(motions)} complete motion cases recorded, expected 52**, at 720×1280 and 1080×2400 across three title routes and five game scenes, with heading/control/top reservation bounds, native preview rendering, shop selections and entry/exit. These 52 range checks and production completions used original shadow 150; the lighting-only 60 trial has separate moving/functional follow-ups, not invented repeated clip/production coverage. Additional preview fixture rows are distinct from production wins. See [preview range journal](Evidence/PREVIEW_REGRESSION.json) and [validation summary](Evidence/VALIDATION_SUMMARY.json).

## Preservation, restoration and limits

Fresh recovery point: `%TEMP%\\SantaMobilePerformance_20261212\\PrivateRecovery`; verified 1,892-file ZIP SHA-256 `89800fddb0da874b1cbda5699922cb34a07710d0e509cdf5b948ab979a78d1c1`. Original 28 typed/native and raw registry values remain private. Unintended native serialization conversions were restored byte-for-byte using current-hash guards and the fresh initial manifest. Final byte comparison covers approved FBX/five PNGs, Avatar/root/controller, clips/cadence, movement/collision/chunks/curved shaders, save/migration, packages, settings except approved shadow distance, and original untracked recovery files. Generated SDK files removed by Play exit are restored from this fresh backup.

Final restoration evidence is generated only after stopping Play: original Menu, input/background policy, Game-view size/index/Stats/vSync/layout, quality/cap/time scale/random state, Profiler modules/history/target and temporary ticking. The original user layout modification and untracked recovery scene/meta remain excluded from staging. [Preservation](Evidence/PRESERVATION_FILES.json), [native source/clip inventory](Evidence/NATIVE_PRESERVATION_AND_CLIPS.json), [raw save verification](Evidence/SAVE_RESTORATION_AFTER_RELOAD.json), [final environment](Evidence/FINAL_ENVIRONMENT.json), [diagnostic restoration](Evidence/DIAGNOSTIC_RESTORATION.json).

Console history is never cleared. [Final saved-cursor error check](Evidence/FINAL_CONSOLE_ERRORS.json) distinguishes new runtime errors, helper attempts and existing warnings. Rejected header-only/partial-attribution recordings, an early Best Score driver stop, premature post-restart Start input and the wrong navigation callback are retained/classified and not counted as successful final checks. No unrelated legacy issue was silently fixed. The existing above-maximum revive branch assigning `speedAddEveryDistance` remains an unchanged source-level concern; it was not reproduced by these native paid revives.

Rendering still has substantial repeated geometry and shadow work; read the measured attribution and concrete approval option rather than assuming a 60 FPS phone result from Editor numbers. No build/device, shader/pipeline/package migration, texture/detail reduction, physics/gameplay change or environment/UI-layout redesign was performed.
'''
 (DOC/'IMPLEMENTATION_REPORT.md').write_text(report,encoding='utf-8')
 index='''# Evidence index and reproduction

- [Profiling report](PROFILING_REPORT.md): environment, measured causes, GPU/CPU/GC/memory separation and rejected experiments.
- [Before/after CSV](BEFORE_AFTER.csv): exact named captures, actual analyzed counts, median/p95/max and collection context. `configurationStatus` distinguishes baseline, retained configuration and rejected/diagnostic instancing.
- [Rendering contributor CSV](RENDER_CONTRIBUTORS.csv), [native attribution](Evidence/RENDER_ATTRIBUTION.json), [full before Frame Debugger](Evidence/FrameDebug_ordinary_objects_before.json): actual selected event data, source asset/material/shader, component IDs and paths. Some native skinned/UI/sky references are unavailable; their counts are not guessed.
- `before_*_Context.json` / `before_*_NativeAnalysis.json`: accepted warmed baseline matrices. Initial Stats-on menu and header-only prototype recordings are not this baseline.
- `retained60_*_Context.json` / `retained60_*_NativeAnalysis.json`: final code/music, original material flags and approved distance 60. `delivered_*` is intermediate shadow-150 configuration. Stats-on final attempts are rejected and separated.
- `after_*_NativeAnalysis.json`: broad-instancing experiment, **not delivery**. `final_paired_*` and `subset_paired_*`: alternating material diagnostics under matching temporary uncapped conditions. [Final decision](Evidence/FINAL_INSTANCING_DECISION.json).
- [Frozen native A/Bs](Evidence/FROZEN_RENDER_AB_COMPARISON.json): identical game time, render counts and pixel differences; no steady timing is inferred.
- [Before endurance](Evidence/before_Five_Minute_Endless.json), [final retained endurance](Evidence/retained60_final_Five_Minute_Endless.json), `Memory_*.json`: actual loaded sizes, pool/type counts and resource/audio observations outside timed captures. Original restart-cycle snapshots stayed Ready because input was early; corrected running-cycle evidence is identified separately.
- [Audio import experiment](Evidence/AUDIO_STREAMING_EXPERIMENT.json), [native output/progression](Evidence/AUDIO_PLAYBACK_VERIFICATION.json): approved setting change, original mute restored, actual signal and time progression; loop progression is visible in endurance samples.
- [Validation summary](Evidence/VALIDATION_SUMMARY.json), `Regression_*.json`, [complete UI preview ranges](Evidence/PREVIEW_REGRESSION.json): actual checks, native Win/navigation and full preview envelopes. Earlier failed helper/driver attempts are separate from passing reruns.
- [Current source/clip inventory](Evidence/NATIVE_PRESERVATION_AND_CLIPS.json), [byte preservation](Evidence/PRESERVATION_FILES.json): approved sources and unchanged reviewed animation coverage. Refer to `../SantaCorrections/ANIMATION_COVERAGE.json` for the reviewed 38-clip full-range evidence.

Diagnostic C# is under `Tools`, outside release Assets. Invoke through the existing Unity CLI as in each `.command.json`; use `compose_tools.py` for single-file generated runners. `ProfileHarness` supplies cached marked input, `ScenarioProfiles` warms/records real native frames, `NativeAnalysis` reads real Profiler data. Frame Debugger must be disabled during timing. Memory inventories/image capture must stay outside measurement windows. Deep Profiling remains off. No core speed, health, goal or position override is used in performance captures or production completion. The separate three-second maximum-speed readability fixture explicitly changes only in-memory current speed to the existing maximum and restores it.

Selected binary Profiler evidence is compressed with source/decompressed SHA-256 metadata; decompress under Temp and load through `diagnostics profiler_session --capture <path> --confirm true`. Full repetitive working captures remain under local Temp rather than being added as another gigabyte to Git. Never load them over an unsaved user recording without consent. This task began with empty Profiler history.
'''
 (DOC/'EVIDENCE_INDEX.md').write_text(index,encoding='utf-8')
 print(json.dumps({'testFiles':len(tests),'recordedAssertions':sum(t['checks']for t in tests),'previewMotions':len(motions),'previewPassed':motion_pass,'production':production,'restorationAvailable':bool(save and environment and diagnostics)}))
if __name__=='__main__':main()
