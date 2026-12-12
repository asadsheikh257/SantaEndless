"""Assemble final reports from actual native evidence; no synthesized test results."""
from pathlib import Path
import json

DOC = Path(__file__).resolve().parents[1]
E = DOC / 'Evidence'
BASE = 'dfb1b8765e03f6db60fa0bb20df47d0eac6aca78'

def read(name):
    p = E / name
    return json.loads(p.read_text(encoding='utf-8-sig')) if p.exists() else None

def native(label):
    return read(label + '_NativeAnalysis.json')

def value(label, key, stat='median'):
    d = native(label)
    return d['metrics'].get(key, {}).get(stat) if d else None

def fmt(n):
    return 'unavailable' if n is None else f'{n:,.3f}'.rstrip('0').rstrip('.')

def main():
    ordinary = 'retained60_Ordinary_720'
    scenarios = ['Menu', 'Hero', 'Ordinary', 'Chaser', 'Crowded', 'Shield', 'Magnet'] + [f'Board{i}' for i in range(10)] + ['Bike', 'Jetpack', 'Variant2', 'Variant3', 'Startup']
    table = []
    for scene in scenarios:
        for width in ([720, 1080] if scene == 'Ordinary' else [720]):
            b, a = f'before_{scene}_{width}', f'retained60_{scene}_{width}'
            if not native(a):
                table.append(f'| {scene} {width} | NOT CAPTURED | — | — | — | — |')
                continue
            pairs = [f'{fmt(value(b,k))} → {fmt(value(a,k))}' for k in ['Draw Calls Count', 'Triangles Count', 'TotalMs/Main Thread/PlayerLoop', 'GC Allocated In Frame']]
            table.append(f'| {scene} {width} | {native(b)["analyzed"] if native(b) else "missing"}/{native(a)["analyzed"]} | ' + ' | '.join(pairs) + ' |')
    cpu = []
    for method in ['D3Item.MovingItem() [Coroutine: MoveNext]', 'D3GUIManager.Update()', 'D3ADSManager.Update()']:
        samples = []
        for label in ['before_Ordinary_720', ordinary]:
            d = native(label)
            k = next((k for k in d['metrics'] if k.startswith('SelfMs/Main Thread/') and method in k), None)
            gc = sum(v for k,v in d['directGcBytes'].items() if method in k) / d['analyzed']
            samples.append((d['metrics'][k]['median'] if k else None, gc))
        cpu.append(f'| `{method}` | {fmt(samples[0][0])} → {fmt(samples[1][0])} | {fmt(samples[0][1])} → {fmt(samples[1][1])} |')
    shadow = read('SHADOW_STABLE_PIXEL_COMPARISON.json') or []
    shadow_rows = [f'| {r["scene"]} | {r["before"]["drawCalls"]} → {r["after"]["drawCalls"]} | {r["before"]["triangles"]:,} → {r["after"]["triangles"]:,} | {r["controlDifferentPixels"]} / {r["trialDifferentPixels"]} |' for r in shadow]
    trend = []
    for phase in ['before', 'retained60_final']:
        for point in ['warmed', 'endurance_60', 'endurance_120', 'endurance_180', 'endurance_240', 'endurance_300', 'endurance_final']:
            d = read(f'Memory_{phase}_{point}.json')
            if not d: continue
            c, m = d['typeCounts'], d['memory']
            trend.append(f'| {phase}/{point} | {d["loadedObjects"]:,} | {c.get("UnityEngine.Material",0)}/{c.get("UnityEngine.Mesh",0)}/{c.get("UnityEngine.RenderTexture",0)} | {m["monoUsed"]/1048576:.1f} | {m["allocated"]/1048576:.1f}/{m["reserved"]/1048576:.1f} |')
    assets = read('Memory_before_warmed.json')['topAssets'][:12]
    asset_rows = [f'| `{r["name"]}` | {r["type"].split(".")[-1]} | {r["bytes"]/1048576:.2f} | `{r["path"] or "native transient / Editor resource"}` |' for r in assets]
    attribution = read('RENDER_ATTRIBUTION.json')
    rank = [f'| `{r["meshName"]}` / `{Path(r["material"]).name}` | {r["lightMode"]} | {r["participatingHierarchyInstances"] or "unknown"} | {r["measuredDraws"]} | {r["submittedTriangles"]:,} |' for r in attribution['ranked'][:10]]
    profiling = f'''# Santa Endless Runner — Editor profiling

2026-12-12, Asia/Karachi. Reviewed/start revision `{BASE}`, existing `main`, [repository](https://github.com/asadsheikh257/SantaEndless). No reset or history rewrite.

Retained: four measured script fixes, approved BGM streaming and approved shadow distance 60. All twenty instancing flags were reverted to their exact original material bytes after inconsistent timing results. No Android build or device measurement.

## Capture conditions

Unity 6000.6.12f1; installed CLI/Pipeline 1.0.1; Built-in/Gamma; Fantastic tier 0; Android active target; Direct3D11 Editor on Radeon RX 570. Pixel lights 4, HardOnly/VeryHigh shadows, cascades 4, MSAA 4, LOD bias 2 unchanged. Shadow distance alone changes 150 → 60. Main camera FOV 60/far 90 and curved rendering unchanged. The dedicated 512×512 4×MSAA preview target remains allocated.

720×1280 reference; 1080×2400 is a separate portrait/aspect scenario, not an isolated fill-rate comparison. Game scenes retain native `D3SetFPS` target 60; quality vSync 1 and Game-view vSync false. Capture contexts and native condition readbacks record settings. Deep Profiling and profileEditor are off. Stats overlay is off on both accepted sides; a Play-layout-restored Stats-on attempt is rejected, not included as final evidence. Menu/frame-pacing differences are not treated as throughput gains.

Actual native Profiler raw CPU hierarchy/timeline samples, Rendering, Memory, GC, Physics, Animation and Audio, plus supported D3D11 GPU samples and genuine Frame Debugger events. Native frame count and game time advance. Seed 12345 before load where supported; warmed native scenes, ordinary speed 7 and matching early route windows. Effects use original pickup copies or the real selected-board control and native durations. Cached input has its own `MobilePerformance.InputDriver` marker. No heavy inventory, image encoding or Frame Debugger runs inside steady timing windows. No speed, score, health, goal or position override is used in performance captures or production completions.

Three baseline ordinary runs and alternating bounded material A/Bs check variance. Short matrix windows provide roughly 145–146 analyzed frames each; exact counts and windows are in the CSV. Startup is a separate first-120-frame scene-entry capture, not cold Editor/process startup. Empty/header-only and partial first-frame captures are excluded. Counter export uses actual category-specific numeric reads; an early zero-vertices extraction was corrected by re-reading original raw files.

Inclusive marker times overlap and are not summed as independent CPU cost. `PlayerLoop` is separated from EditorLoop, cap/vSync waits and render-thread waits. Desktop Editor/GPU values vary substantially between captures; neither these timings nor Editor process/reserved memory establish phone FPS, app RAM, power or thermal behavior.

## Exact rendering causes

The selected native baseline frame has **{attribution['drawEvents']:,} draw events / {attribution['submittedTriangles']:,} triangles / {attribution['submittedVertices']:,} vertices**: 795 shadow draws (389,333 triangles), 597 main ForwardBase draws (295,335), 42 additional-light draws (32,835), plus preview/UI/sky. Sixteen attributed source meshes contain only 20,670 unique triangles. Repeated instances and passes create the submission multiplier. Forty-one skinned/UI/sky events (101,885 triangles) lack native object references; their shader/pass/counts remain explicit rather than inventing object attribution.

| Source / material | Pass | Native components | Draws | Submitted triangles |
|---|---|---:|---:|---:|
{chr(10).join(rank)}

[Full ranked contributor CSV](RENDER_CONTRIBUTORS.csv), [native event attribution](Evidence/RENDER_ATTRIBUTION.json), [actual selected Frame Debugger](Evidence/FrameDebug_ordinary_objects_before.json). These include scene, hierarchy/native component IDs, source asset/material/shader, source/submesh counts, event indices, cause and proposal. Generated track objects lack PrefabUtility links; their real source mesh/material paths are resolved. Recycled siblings can share a hierarchy path, so instance counts use native component IDs. Behind/distant objects still cast shadows; this alone does not authorize removing them. Four configured cascades do not imply four draws for every mesh; a bounded single-cascade diagnostic made no difference in this frame.

Real batch-break reasons included 1,272 instancing-disabled events, 47 material changes, 42 multiple-forward-light events and 26 differing lights. Broad instancing gave 1,459 → 178 draws with identical triangles and zero pixel difference, but repeated CPU/GPU measurements failed to establish a reliable overall benefit; all twenty original binaries were restored. Experimental 166/178-draw figures are not delivery results. [Decision](Evidence/FINAL_INSTANCING_DECISION.json).

The hidden preview camera accounted for exactly **6 draws, 5 SetPass, 37,874 triangles and 22,922 vertices** in a frozen isolation with **zero changed pixels**. Its new visibility gate retains the target, actor, fit and existing culling behavior. Loaded Animator totals include inactive/no-controller components; active controlled Animators and visible skins are separately listed in memory samples. Santa remains 11,461 vertices / three submeshes / 77 bones. No gameplay animation or skinning implementation change.

Shield/magnet transparency is checked with native event-tail captures and bounded renderer isolation, separately from timing. Low triangle count and pixel coverage alone do not establish low overdraw/GPU cost. No effect visibility, density, sorting or lighting change is retained.

## Approved shadow tradeoff

Only shadow distance changes. Identical paused world, camera and pose are verified with zero-pixel A/A controls; Animator/camera-follow freezing is diagnostic-only and restored in finally. These are render-count/pixel comparisons, not steady timing results.

| Route | Draws 150 → 60 | Triangles 150 → 60 | Different pixels A/A / A/B |
|---|---:|---:|---:|
{chr(10).join(shadow_rows)}

[Native five-route trial](Evidence/SHADOW_STABLE_TRIAL_ROUTES.json), [pixel comparison](Evidence/SHADOW_STABLE_PIXEL_COMPARISON.json), [moving checks](Evidence/QUALITY60_MOTION_CHECKS.json). Near Santa/road/hazards remain readable; distant shadow fade/precision changes are the approved visible tradeoff. SetPass increases in some cases; it is not hidden. Moving normal and existing-maximum-speed readability is a separate three-second stress fixture that restores current speed, not a production progression test. Native timing captures keep original gameplay speed.

## CPU and allocation

| Actual main-thread marker | Median self ms before → final | Direct allocated B / analyzed frame before → final |
|---|---:|---:|
{chr(10).join(cpu)}

`D3Item.MovingItem` boxed an integer every resumed frame; `yield return null` keeps next-frame behavior without that boxing. `D3GUIManager.Update` repeatedly formatted unchanged displayed values; cache invalidation covers load/restart and never resets authoritative scoring. `D3ADSManager.Update` searched the scene every frame for an absent title controller; existing scene-owned singletons remove those arrays/searches. SDK callbacks/rewards are untouched.

Native hierarchy exports retain self/inclusive time, calls, direct GC, main/render top markers and worst-frame spikes, including instantiation/chunk activity, coroutines, UI, physics and animation. Startup and scenario p95/max remain visible; remaining transient allocations and Editor/Profiler overhead are not claimed eliminated.

## Before / final scenarios

Medians below; full n/min/median/p95/max/mean, SetPass/vertices, GPU, CPU main/render, physics/memory and exact frame/time/distance/speed windows are in [BEFORE_AFTER.csv](BEFORE_AFTER.csv). Route/spawn/timing variance remains; the frozen A/Bs isolate causal render changes.

| Scenario / width | Frames before/after | Draws | Submitted triangles | PlayerLoop ms | Total GC B/frame |
|---|---:|---:|---:|---:|---:|
{chr(10).join(table)}

`retained60_*` is final; `delivered_*` is intermediate code/music with shadow 150; `after_*` and paired material captures are rejected/diagnostic instancing. No FPS-cap change, fewer spawned obstacles or lower resolution is counted as an optimization.

## Memory and audio

Approved BGM Streaming reduces native loaded `bgm - Bounce_It.wav` size **33,201,857 → 205,133 bytes**, saving 32,996,724 bytes (31.47 MiB). Source WAV/identity, Vorbis/quality/sample rate/mono settings are unchanged. Actual output RMS/progression, start/restart and native 172.92-second loop checks pass; original Editor master mute restored. Phone decode/IO/latency remains unverified.

| Largest loaded object before | Type | Native MiB | Asset / ownership |
|---|---|---:|---|
{chr(10).join(asset_rows)}

Editor gizmo/ads-editor imagery, Game-view/UI targets and game-owned objects are distinguished in full native loaded-asset/type inventories; these are not all Android app assets. Importer Read/Write, render targets, transient material instances, audio, active Animators and skins are recorded. No texture/detail reduction, new material cloning or forced GC/unloading is retained.

| Phase / point | All loaded Editor objects | Material/mesh/RT counts | Managed used MiB | Native used/reserved MiB |
|---|---:|---:|---:|---:|
{chr(10).join(trend)}

Baseline and final retained runs each accrue at least 300 living, unpaused active seconds; native result/revive gaps are separate. Final five menu/game/restart cycles wait for actual new player/loading/fade and positive running distance. Earlier cycle attempts sampled Ready after an early Start and are not running-cycle proof. Earlier `after_final` endurance still had experimental material flags and is only an intermediate memory observation. No monotonic growth claim is inferred from one reserved-memory figure; object/pool/type histories and bounded duration are explicit.

Native Process access returned zero and is treated as unsupported. External actual Editor PID 7572 snapshots include complete Editor/Profiler overhead. Diagnostic inventories/JSON and dynamically loaded helper assemblies themselves allocate; these are outside steady samples and not phone app RAM.

## Preservation and limits

All six intended production paths are listed in the implementation report. Approved FBX/five PNGs, root/Avatar/controller/38 clips/cadence, physics, cameras, scenes/chunks/obstacles, curved shaders, lighting except approved shadow distance, saves/economy/SDK/analytics and packages are preserved. Native save serialization side effects were restored from the fresh verified backup with current-hash guards; final byte verification is linked in the implementation report. No newer/unrelated work is staged.

No Android build, phone FPS/RAM/thermal/IO claim, pipeline migration, package update or model/rig/detail change. A 60 FPS mobile target remains unverified. Remaining render geometry/shadow work and transient spikes are measured evidence for a later decision, not an automatic authorization to reduce content or quality.
'''
    (DOC/'PROFILING_REPORT.md').write_text(profiling, encoding='utf-8')
    print('Wrote profiling report from', len(table), 'scenario comparisons')

if __name__ == '__main__':
    main()
