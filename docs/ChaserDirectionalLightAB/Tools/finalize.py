from pathlib import Path
import os,json,csv,hashlib,gzip,shutil,datetime
import numpy as np
from PIL import Image
ROOT=Path(__file__).resolve().parents[3];DOC=ROOT/'docs/ChaserDirectionalLightAB';E=DOC/'Evidence';PRIVATE=Path(os.environ['TEMP'])/'SantaChaserLightAB_20261212_1617/PrivateRecovery'
def read(n):return json.loads((E/n).read_text(encoding='utf-8-sig'))
def write(n,d):(E/n).write_text(json.dumps(d,indent=2),encoding='utf-8')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
d=read('FROZEN_COMPARISON.json');a=np.asarray(Image.open(DOC/d['control']).convert('RGBA'));b=np.asarray(Image.open(DOC/d['on']).convert('RGBA'));c=np.asarray(Image.open(DOC/d['off']).convert('RGBA'))
pixels=dict(controlDifferentPixels=int(np.any(a!=b,axis=2).sum()),onOffDifferentPixels=int(np.any(b!=c,axis=2).sum()),totalPixels=a.shape[0]*a.shape[1],cameraUnchanged=d['cameraUnchanged'],countsStable=d['countsStable']);assert pixels['controlDifferentPixels']==0 and d['cameraUnchanged']and d['countsStable'];write('PIXEL_COMPARISON.json',pixels)
rows=[];captured=[]
for i in range(4):
 name=f'Run{i}_Light'+('On'if i%2==0 else'Off');ctx=read(name+'_Context.json');stats=read(name+'_Stats.json');assert ctx['valid'];captured.append((ctx,stats))
 for metric,v in stats['metrics'].items():rows.append(dict(label=name,light='on'if ctx['lightOn']else'off',**v,metric=metric,width=ctx['width'],height=ctx['height'],frames=stats['analyzedFrames'],timeStart=ctx['gameTimeStart'],timeEnd=ctx['gameTimeEnd'],distanceStart=ctx['before']['game']['distance'],distanceEnd=ctx['after']['game']['distance'],chaserVisibleBefore=ctx['chaseBefore']['visibleRendererCount'],chaserVisibleAfter=ctx['chaseAfter']['visibleRendererCount'],cap=ctx['targetFrameRate'],vSync=ctx['vSyncCount']))
with(DOC/'STATS.csv').open('w',newline='',encoding='utf-8')as f:w=csv.DictWriter(f,fieldnames=rows[0].keys());w.writeheader();w.writerows(rows)
baseline={r['path']:r for r in json.loads((PRIVATE/'Project_Inputs_Before.json').read_text(encoding='utf-8-sig'))};allowed=read('PRESERVATION.json')['changedSourceFiles'];allowed=[p for p in allowed if p.endswith('.mat')];changes=[];missing=[]
for name,r in baseline.items():
 p=ROOT/name
 if not p.exists():missing.append(name)
 elif sha(p)!=r['sha256']:changes.append(name)
assert sorted(changes)==sorted(allowed)and not missing
source=dict(sourceFilesChecked=len(baseline),userAdditionalCloudInstancingEdits=changes,allOtherSourceFilesBytePreserved=True,sceneCopyBytesIdentical=(PRIVATE/'Scene_0.unity').read_bytes()==(PRIVATE/'Scene_After.unity').read_bytes(),initialInstancingEnabled=read('STARTING_STATE.json')['instancingEnabled'],finalInstancingEnabled=read('Final_Material_Count_And_Console_Baseline.json')['instancingEnabled'],timeManagerSerializationRestored=True,nativeComparisonEvidence='Inspect_Post_Test_Differences.jsonl',scope='Six additional owner cloud material flags false→true were saved before the matched repeat and retained. No game code or source asset change made by this task is retained.')
assert source['sceneCopyBytesIdentical'];write('PRESERVATION_FINAL.json',source)
archives=[];(E/'Captures').mkdir(exist_ok=True)
for label in ['Run2_LightOn','Run3_LightOff']:
 src=ROOT/'Temp/ChaserDirectionalLightAB'/(label+'.data');out=E/'Captures'/(label+'.data.gz')
 with src.open('rb')as inp,out.open('wb')as raw:
  with gzip.GzipFile(filename='',mode='wb',fileobj=raw,compresslevel=6,mtime=0)as zipped:shutil.copyfileobj(inp,zipped)
 with gzip.open(out,'rb')as inp:check=hashlib.sha256(inp.read()).hexdigest()
 assert check==sha(src);archives.append(dict(path=out.relative_to(DOC).as_posix(),sourceSha256=check,gzipSha256=sha(out),sourceBytes=src.stat().st_size,compressedBytes=out.stat().st_size,verified=True))
write('CAPTURES.json',archives)
on=d['onCounts'];off=d['offCounts'];live=[]
for ctx,s in captured:
 m=s['metrics'];live.append(f'| {s["label"]} | {s["analyzedFrames"]} | {m["Draw Calls Count"]["median"]:,.0f} | {m["SetPass Calls Count"]["median"]:,.0f} | {m["Triangles Count"]["median"]:,.0f} | {m["EditorFrameMs"]["median"]:.3f}/{m["EditorFrameMs"]["p95"]:.3f} | {1000/m["EditorFrameMs"]["median"]:.1f} | {m.get("GPUAlignedMs",{}).get("median",0):.3f} |')
text=f'''# Chaser enabled: directional light on versus off

2026-12-12, Asia/Karachi. Reviewed HEAD `6153b15c476fb27d96cb9b77f8f46e42f2a611f6`, existing `main` at https://github.com/asadsheikh257/SantaEndless, plus the owner's current material edits and unsaved scene. **No production asset/code change is delivered. The light is restored on.**

The fixed-frame comparison removes **{on['drawCalls']-off['drawCalls']} draws, {on['setPassCalls']-off['setPassCalls']} SetPass, {on['triangles']-off['triangles']:,} submitted triangles and {on['vertices']-off['vertices']:,} vertices** when the directional light is disabled. This includes removing its shadow/lighting passes; geometry, material flags, ambient setup and curved rendering remain unchanged.

| Same frozen 720×1280 gameplay frame | Directional on | Directional off |
|---|---:|---:|
| Draw calls | {on['drawCalls']} | {off['drawCalls']} |
| SetPass | {on['setPassCalls']} | {off['setPassCalls']} |
| Submitted triangles | {on['triangles']:,} | {off['triangles']:,} |
| Submitted vertices | {on['vertices']:,} | {off['vertices']:,} |

The active chaser is visible in both images. Same native world, player/chaser pose and camera matrix; the light-enabled A/A control has **0 different pixels**, and on/off changes {pixels['onOffDifferentPixels']:,}/{pixels['totalPixels']:,} pixels. No resize, color correction or image postprocessing. Actor/camera/particle freezes are diagnostic only and restored. [On](Evidence/Screenshots/LightOn.png), [off](Evidence/Screenshots/LightOff.png), [native state/counts](Evidence/FROZEN_COMPARISON.json), [pixel control](Evidence/PIXEL_COMPARISON.json).

## Actual running captures

| Capture | Analyzed frames | Median draws | Median SetPass | Median triangles | Editor frame median/p95 ms | Derived Editor FPS | GPU median ms |
|---|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(live)}

These are ON/OFF/ON/OFF native Profiler windows with advancing game frames and time, original running speed 7, living player and visible chaser throughout each accepted sample. Deep Profiling off; CPU/GPU/Rendering/Memory modules; Stats overlay off equally. Both sides use temporary **cap -1 / vSync 0** to expose relative Editor throughput, then restore the original settings. GPU counter aligned +4 frames; partial first frame excluded. Main/render/GC/memory/vertices and min/median/p95/max/mean remain in [STATS.csv](STATS.csv) and native JSON. [Verified raw captures](Evidence/CAPTURES.json).

**Live Editor measurements are variable.** Sequential samples occupy slightly different route sections, Editor views/profiling add work, and light-off GPU medians span 3.068–6.076 ms. Do not interpret the 44.0–45.0 versus 49.1–51.9 derived FPS ranges as a guaranteed gain or phone FPS. The frozen pair supplies the controlled render-count comparison; it has no meaningful running FPS. These new values use the owner's instancing edits and are not comparable to the previous non-instanced baseline.

The directional light is `3DRunnerGameScene/Directional Light`: realtime, intensity 0.85, Hard shadows. Built-in/Gamma, Fantastic, shadow distance 60, Unity 6000.6.12f1, Direct3D11 Editor / Radeon RX 570. Current user scene is tested directly; it is not reset to the committed scene. Initial snapshot contained **98 instancing-enabled materials**. Six further owner cloud flags were saved at 16:30:27, before the accepted 16:31:34–16:31:40 repeat; final inventory is **104/164**. No material flag is changed by this test.

The existing chaser normally hides after its short presentation. For the requested chaser-on comparison, its presentation timer is temporarily extended equally on both sides; pursuit, movement and collisions continue. Normal running camera distance is used. Original runtime values are restored in finally. No source timer, camera, physics, gameplay speed or asset is edited.

## Validation and preservation

- Four accepted windows, 55 native analyzed frames each, normal equipment state and active/visible chaser. An earlier longer pass reached a native jetpack pickup in its last window; that sample is excluded and the pass is retained under `Evidence/Attempt1` as exploratory evidence.
- Original unsaved scene remains dirty at the same path. Private native before/after scene copies are **byte-identical**. All source bytes except the six additional owner cloud instancing edits match the fresh 1,889-file snapshot. A serialization-only TimeManager rewrite had identical native logical settings and was restored with a current-hash guard. [Final preservation](Evidence/PRESERVATION_FINAL.json).
- Original **29 save values** restored with raw types/bytes verified; original input, resolution, overlay, cap/vSync, time/random, Profiler and user settings/layout files restored. No private saves are committed. Original light is on at 0.85/Hard; Play stopped. [State restoration](Evidence/RESTORATION.json), [raw saves](Evidence/SAVE_RESTORATION_AFTER_RELOAD.json), [light/scene check](Evidence/Final_Scene_Verification.json).
- Console cursor 432 → 436: **zero new errors**, history never cleared. A Play-reload transport retry, the excluded equipment sample and a corrected restoration-helper reflection lookup are recorded; no gameplay/compilation error is counted as passed. [Console](Evidence/Final_Console.json).

Disabling this light visibly changes road/character illumination and removes directional shadows. It is a diagnostic comparison only; no permanent lighting recommendation or change is applied. No Android build/device testing; phone performance remains unverified. No unresolved blocker.

Diagnostic source is under `Tools`, outside release Assets. Native recordings use the existing connected Unity CLI/plugin. Fresh private restore point: `%TEMP%/SantaChaserLightAB_20261212_1617/PrivateRecovery`, ZIP SHA-256 `1613a4e6c8c0ad9f3b3d12a1e2ccbbdb2908a3702b1a0b52bc2f478d8a298df3`.
'''
(DOC/'REPORT.md').write_text(text,encoding='utf-8')
print(json.dumps(dict(frozenOn=on,frozenOff=off,liveSamples=len(captured),pixelControl=pixels['controlDifferentPixels'],sourcePreservation=source['allOtherSourceFilesBytePreserved'])))
