"""Derive delivery tables from actual saved Editor measurements."""
from pathlib import Path
import json,statistics,hashlib
p=Path('docs/GiftStreet/V1')
def rows(n):return [json.loads(t)for t in (p/n).read_text().splitlines()if t.strip()]
m=rows('Matched.jsonl');c=rows('Cycles.jsonl')
def mib(n):return f'{n/1048576:.2f}'
def table_row(x,key='label'):
 return f"| {x.get(key)} | {x['ms']:.3f} | {x['p95']:.3f} | {x['draws']:.2f} | {x['triangles']:,.0f} | {x.get('gc',x.get('gcBytes')):,.0f} | {mib(x['used'])} | {mib(x['reserved'])} |"
text="""# Editor memory and rendering

Measurements used Unity 6000.6.12f1, Radeon RX 570, Direct3D 11, Gamma, the owner's Fantastic URP override, 720×1280, vSync 1 and a 60 FPS target after the first gameplay entry. These are Editor-wide Profiler and UnityStats figures. No device result is inferred.

The within-process comparison uses the same sample method, seed 12345, route, character, viewport and quality. It changes only the runtime permit and GiftHome component state, with an empty delivery queue. No native assets or original gameplay code are swapped.

| Window | Mean ms | p95 ms | Draws | Triangles | GC bytes/frame | Allocated MiB | Reserved MiB |
| --- | --- | --- | --- | --- | --- | --- | --- |
"""
text+='\n'.join(table_row(x,'id')for x in m)
text+="""

Home remained at 11 draws and 19,303 triangles. The runner differed by less than one draw and about thirty submitted triangles across the sampled windows, which ended a fraction of a metre apart. Both windows retained one active camera, one listener, one scene and zero street instances. Both comparisons used the same loaded assembly count. There is no measured evidence here of a material runner cost from the inactive feature.

The lower allocated Home memory on the second window is consistent with cache cleanup. It is not presented as a feature optimization. The run's texture and RenderTexture totals are identical between disabled and enabled windows. Both windows remain close to the configured 16.67 ms cap. This does not establish uncapped CPU/GPU headroom.

The five round trips sampled 60 frames per street/return window after 32 settling frames. Home and gameplay use 90 samples. No video encoder, pixel readback or screenshots ran during these resource samples.

| Window | Mean ms | p95 ms | Draws | Triangles | GC bytes/frame | Allocated MiB | Reserved MiB |
| --- | --- | --- | --- | --- | --- | --- | --- |
"""
text+='\n'.join(table_row(x)for x in c)
returns=[x for x in c if x['label'].startswith('Return')]
text+=f"""

Across Return1 through Return5, allocated memory ranged from {mib(min(x['used']for x in returns))} to {mib(max(x['used']for x in returns))} MiB. Every return had zero monitored street materials, textures, sound clips, active shots and stage instances, with one camera/listener remaining. Texture and RenderTexture totals were stable on all five returns. The first cleanup also released prior authoring/capture cache data.

Street5 added {mib(next(x for x in c if x['label']=='Street5')['used']-returns[-1]['used'])} MiB over Return5. Its texture increase was {mib(next(x for x in c if x['label']=='Street5')['textures']-returns[-1]['textures'])} MiB and its RenderTexture increase was {mib(next(x for x in c if x['label']=='Street5')['renderTextures']-returns[-1]['renderTextures'])} MiB. The active street used four skinned renderers for Santa and the current resident. The other seven residents and inactive shots stayed disabled. There is one output camera and one listener. Fifty-one virtual camera objects are bound in the prefab, with only the current shot active.

The first Before/After JSON files are preserved as intake evidence. Authoring, reimports, script assemblies, RenderTexture creation and Editor caches changed between those windows. Their allocated-memory difference cannot be attributed to Gift Street. Reserved memory is the Editor allocator's retained capacity and is not a live-resource leak by itself.

GC measurements include the Editor, original UI/gameplay, the Pipeline command host and the sampling harness. They are not allocation call-stack attribution for GiftHome. The expensive frame capture loop is used only for evidence and lives outside Assets. It is absent from runtime game code. The early and final GC totals differ across Editor sessions, so no cross-session runtime allocation improvement is claimed.

The street uses one city crop and shared facade/holiday materials. Original instancing, shadow distance, audio import settings, texture GUIDs and pipeline settings remain unchanged. Automatic cleanup releases the stage and its references after Skip, Run, completion and loading failure. No speculative quality reduction was applied.
"""
(p/'MEMORY.md').write_text(text,encoding='utf-8')
check=rows('Checks.jsonl');latest={r['label']:r for r in check};fit=rows('Fit.jsonl')
summary=dict(pure_assertions=553,feature_check_labels=len(latest),latest_feature_failures=[r for r in latest.values()if not r['ok']],initial_failed_expectations=[r for r in check if not r['ok']],
 fit_captures=len(fit),fit_passed=all(r['ok']for r in fit),round_trips=5,street_resources_released=all(x['materials']==x['streetTextures']==x['sounds']==x['stages']==x['shots']==0 for x in returns),
 camera_and_listener_restored=all(x['cameras']==x['listeners']==x['scenes']==1 for x in returns),
 saves_restored=json.loads((p/'SAVE_RESTORE.json').read_text())['raw_bytes_and_registry_types_match'],
 limits=['Existing Home and runner URP/Built-in magenta rendering','Keyboard and vertical-swipe harness checks inconclusive','Audio waveform inspected, subjective audition unavailable','One untracked recovery file reserialized, original binary hash not recovered','Finite route tests used native result callbacks with controlled scores, full level play-throughs unverified'])
(p/'TEST_RESULTS.json').write_text(json.dumps(summary,indent=2)+'\n')
print({k:v for k,v in summary.items()if k!='initial_failed_expectations'})
