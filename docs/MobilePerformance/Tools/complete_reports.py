"""Finalize provenance, completed approval decisions and compact evidence links."""
from pathlib import Path
import json
import numpy as np
from PIL import Image
ROOT=Path(__file__).resolve().parents[3];DOC=ROOT/'docs/MobilePerformance';E=DOC/'Evidence'
def read(n):return json.loads((E/n).read_text(encoding='utf-8-sig'))
def write(n,d):(E/n).write_text(json.dumps(d,indent=2),encoding='utf-8')
def artifact(path):
 p=DOC/path
 return p if p.exists()else ROOT/'Temp/MobilePerformance/FullEvidence'/Path(path).relative_to('Evidence')
motion=read('QUALITY60_MOTION_CHECKS.json');preserve=read('PRESERVATION_FILES.json');endurance=read('retained60_final_Five_Minute_Endless.json');cycles=read('retained60_final_Repeated_Cycles.json')
assert len(motion)==5 and all(r['passed']for r in motion)
assert preserve['approvedSourceBytesPreserved']and preserve['originalMaterialBinariesRestored']and not preserve['unexpectedChanges']
assert endurance['completed']and endurance['measuredActiveSeconds']>=300 and cycles['completed']and cycles['count']==5
assert read('RESTORATION_RELOAD_VERIFIED.json')['passed']and read('SAVE_RESTORATION_AFTER_RELOAD.json')['identical']and read('FINAL_ENVIRONMENT.json')['passed']
assert read('Final_Console_After_Corrections.json')['returned']==0
pixel=[]
for row in read('STABLE_EFFECT_ISOLATION.json'):
 a=np.asarray(Image.open(artifact(row['control'])).convert('RGBA'));b=np.asarray(Image.open(artifact(row['on'])).convert('RGBA'));c=np.asarray(Image.open(artifact(row['off'])).convert('RGBA'))
 pixel.append(dict(scenario=row['scenario'],countsStable=row['stable'],cameraUnchanged=row['cameraUnchanged'],controlDifferentPixels=int(np.any(a!=b,axis=2).sum()),omissionDifferentPixels=int(np.any(b!=c,axis=2).sum()),on=row['onCounts'],off=row['offCounts'],note='Pixel coverage and submitted geometry do not measure fragment overdraw or GPU cost.'))
write('STABLE_EFFECT_PIXEL_COMPARISON.json',pixel)
write('SHADOW_DISTANCE_FINAL_DECISION.json',dict(ownerDecision='Approve the 60-unit shadow-distance trial',retained=True,reason='Five control-checked native route pairs; moving normal/existing-maximum readability inspected across all five routes; final matched profiles, gameplay and sustained-memory checks pass.',runtimeAfterActualReload=read('Final_Delivered_Settings_Readback.json'),preservation=preserve['approvedShadowDistanceOnly'],visualTradeoff='Distant shadow fade and precision change; original resolution/cascades/lights/materials/pipeline retained.',rollback='Restore Fantastic shadowDistance 150 through native Editor quality settings.'))
(DOC/'APPROVAL_REQUIRED.md').write_text('''# Approval status

**No approval is pending.** The owner approved all three bounded trials in this chat.

| Trial | Decision after verification | Evidence |
|---|---|---|
| Enable instancing on 20 existing curved materials | Reverted to exact original bytes. Fewer draws did not establish a repeatable overall CPU/GPU benefit. | [Final decision](Evidence/FINAL_INSTANCING_DECISION.json) |
| BGM Decompress On Load → Streaming | Retained. Native loaded clip 33,201,857 → 205,133 bytes; actual signal, progression, start/restart and native loop checks pass. Codec, quality, sample rate and WAV unchanged. Phone behavior unverified. | [Experiment](Evidence/AUDIO_STREAMING_EXPERIMENT.json), [playback](Evidence/AUDIO_PLAYBACK_VERIFICATION.json) |
| Fantastic shadow distance 150 → 60 | Retained. Five matched route trials, normal/maximum readability, final gameplay/profiles and memory checks pass. Distant shadows fade sooner and precision changes; SetPass increases in some cases. Resolution, cascades, lights, materials and pipeline stay original. Rollback: native quality setting 150. | [Decision](Evidence/SHADOW_DISTANCE_FINAL_DECISION.json), [native pairs](Evidence/SHADOW_STABLE_PIXEL_COMPARISON.json) |

No texture, mesh/detail, density, effect, physics, package or pipeline tradeoff is included. No Android build/device work was requested or performed.
''',encoding='utf-8')
profile=(DOC/'PROFILING_REPORT.md').read_text(encoding='utf-8')
after=read('RENDER_ATTRIBUTION_retained60.json')
profile+='''
## Final event reconciliation and full-thread data

The separate final native frame has **%s draws / %s submitted triangles**, including **481 shadow draws / 230,520 shadow triangles**. Its exact [final contributor CSV](RENDER_CONTRIBUTORS_retained60.csv) and [event attribution](Evidence/RENDER_ATTRIBUTION_retained60.json) account for 32 events / 52,895 triangles with unavailable object references. This frame and the baseline attribution are separate native frames with route/pose variance; their difference is not substituted for the identical-world frozen A/B.

[All-thread self-time CSV](CPU_THREADS.csv) and native [before](Evidence/before_Ordinary_720_AllThreads.json) / [final](Evidence/retained60_Ordinary_720_AllThreads.json) cover **123 / 108 available threads**, including actual worker samples and sample start/duration/depth intervals in each worst PlayerLoop frame. Idle/semaphore time dominates many background threads and is explicitly classified. Parallel worker durations are not summed as frame duration. Large EditorLoop/RenderLoop self buckets include uninstrumented/pacing time; they are not claimed as active game CPU savings. Native render-thread shadow-job mean self time is approximately 0.917 → 0.602 ms, while Profiler parsing/counter/query work remains diagnostic overhead. Animation/physics jobs are retained in the raw data; no rig, skinning or physics optimization is inferred from component counts.

Three final ordinary samples have PlayerLoop medians **5.055 / 5.238 / 5.219 ms** and total GC medians **496 / 500 / 500 B/frame**, versus the reference baseline **5.858 ms / 3,970 B/frame**. Baseline repeat summaries also show substantial Editor frame-pacing variance; these are relative Editor observations, not a desktop-to-phone FPS forecast.

Control-checked effect renderer omission removes **2 / 2 / 3 / 4 draws** and **1,536 / 376 / 4,330 / 4,192 submitted triangles** for shield/magnet/bike/jetpack in their respective frozen contexts. [Stable isolation](Evidence/STABLE_EFFECT_ISOLATION.json), [pixel controls](Evidence/STABLE_EFFECT_PIXEL_COMPARISON.json), and actual native effect-event tails are retained. Initial unfrozen on/off totals changed with settling and are not used as causal costs. These totals do not measure fragment overdraw or establish a cheap GPU effect; no production effect change is retained.

Final endurance completed **%.5f active / %.3f wall seconds**, with **%s native paid revives**. Corrected five running-restart snapshots each contain positive distance and identical loaded-object/material/mesh/target counts (63,335 / 162 / 68 / 17). This bounded observation does not prove every leak absent. [Endurance](Evidence/retained60_final_Five_Minute_Endless.json), [cycles](Evidence/retained60_final_Repeated_Cycles.json).
'''%(f"{after['drawEvents']:,}",f"{after['submittedTriangles']:,}",endurance['measuredActiveSeconds'],endurance['realSeconds'],endurance['deaths'])
(DOC/'PROFILING_REPORT.md').write_text(profile,encoding='utf-8')
implementation=(DOC/'IMPLEMENTATION_REPORT.md').read_text(encoding='utf-8')
implementation=implementation.replace('Five stable route A/A controls match exactly; moving readability and functional checks follow.','Five stable route A/A controls match exactly; moving readability and functional checks pass.')
implementation=implementation.replace('Console history is never cleared.','Console history was never manually cleared. **Eight diagnostic-only errors are retained:** one incorrect command spelling, five rejected native persistent-object serializer attempts and two empty-component Editor fixture Reset callbacks. The configured-scene replacement passes; the two setup exceptions remain visible. No gameplay/project compilation errors were found; the final query after cursor 412 returned zero additional errors. [Exact classification](Evidence/FINAL_CONSOLE_CLASSIFICATION.json), [final query](Evidence/Final_Console_After_Corrections.json).')
implementation+='''
## Final configuration and evidence

- [Final functional batch at shadow 60](Evidence/FINAL60_FUNCTIONAL_BATCH.json): three real gameplay routes and five moving readability fixtures pass. Equipment/board controls and 52 complete preview ranges were verified after the script changes at original shadow 150; all ten board/power contexts were reprofiled at 60. Full variant completions remain separately labeled at 150. No unrun full-route/clip test is claimed at 60.
- [Actual reload proof](Evidence/RESTORATION_RELOAD_VERIFIED.json), [native preferences/SDK](Evidence/FINAL_NATIVE_PREFERENCES_AND_SDK.json), [persisted final settings](Evidence/Final_Delivered_Settings_Readback.json), [compile status](Evidence/FINAL_COMPILE.json). Only the six intended production paths differ from the fresh backup; all packages and other project settings are byte-preserved. Temporary ticking is disabled and its original SessionState values remain false / -1.
- [Selected capture archives](Evidence/CAPTURE_ARCHIVES.json): five genuine native Profiler files with verified decompression/source SHA-256. [Compaction manifest](Evidence/COMPACT_EVIDENCE_MANIFEST.json): 48 full-resolution native PNGs retained; repetitive/rejected working artifacts remain under local Temp with hashes. No source asset is removed.
- Driver/tool failures remain disclosed: early Best Score handling, early Start after restart, wrong post-Win navigation callback, one helper local-variable compile error, native serializer rejections and Stats-on/settling attempts. Corrected passing runs are separate. The first combined final memory command completed endurance but failed its cycle phase; the later settled-Ready five-cycle command passes. No product code was changed to hide those driver failures.

No authorized work remains blocked. Phone FPS/RAM/thermal, Android audio streaming latency/IO and native device render-driver behavior remain unverified by scope.
'''
(DOC/'IMPLEMENTATION_REPORT.md').write_text(implementation,encoding='utf-8')
summary=read('VALIDATION_SUMMARY.json');summary.update(finalShadowDecision=read('SHADOW_DISTANCE_FINAL_DECISION.json'),finalFunctionalBatch=read('FINAL60_FUNCTIONAL_BATCH.json'),finalEndurance=dict(completed=endurance['completed'],activeSeconds=endurance['measuredActiveSeconds'],wallSeconds=endurance['realSeconds'],nativeRevives=endurance['deaths']),finalMemoryCycles=dict(completed=cycles['completed'],count=cycles['count']),consoleClassification=read('FINAL_CONSOLE_CLASSIFICATION.json'),finalConsoleAfterCorrections=read('Final_Console_After_Corrections.json'),actualReload=read('RESTORATION_RELOAD_VERIFIED.json'))
write('VALIDATION_SUMMARY.json',summary)
index=(DOC/'EVIDENCE_INDEX.md').read_text(encoding='utf-8')
index+='''
The compaction manifest is authoritative for omitted screenshots/experimental matrix exports. Original `shot` paths in raw context journals can refer to an omitted local working PNG; hashes/local locations are recorded there. Superseded Stats-on images were overwritten by the accepted repeat and are not delivered evidence. The rejected Stats-on summary and actual Stats=true readback remain. Accepted final native captures, selected visual pairs, current source/clip inventory, all 52 preview range records and passing functional journals are retained.

Native raw capture archives: see [CAPTURE_ARCHIVES.json](Evidence/CAPTURE_ARCHIVES.json). Decompress with Python gzip or an archive utility, verify the source hash, then load into this Unity Editor through the supported native Profiler API/CLI. Never replace an unsaved recording without consent. Full local working captures remain under Temp; they are not required to verify the selected before/after raw evidence.

Full-thread analysis: [CSV](CPU_THREADS.csv), [before](Evidence/before_Ordinary_720_AllThreads.json), [after](Evidence/retained60_Ordinary_720_AllThreads.json). Separate final render-event ranking: [CSV](RENDER_CONTRIBUTORS_retained60.csv). Stable effect controls: [journal](Evidence/STABLE_EFFECT_ISOLATION.json). Diagnostic source may have later metadata-only extensions; the exact executed main-matrix source is additionally preserved under `Tools/RecordedSources`, matching its recorded Windows file SHA-256.
'''
(DOC/'EVIDENCE_INDEX.md').write_text(index,encoding='utf-8')
print(json.dumps(dict(finalized=True,previewCases=summary['previewMotionCasesPassed'],recordedAssertions=sum(r['checks']for r in summary['testFiles']),consoleDiagnosticErrors=summary['consoleClassification']['newErrorEntriesSinceOriginal'],effectControlPixels=[r['controlDifferentPixels']for r in pixel])))
