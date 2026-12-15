# Santa Endless Runner — UI corrections and allocation/memory investigation

Repository: https://github.com/asadsheikh257/SantaEndless

Reviewed baseline: **256a3e9a61a5a202b35bc9a768897a57c4a38917**.

This is an authorized implementation task. Fix the four issues below, investigate the higher memory/allocation counters, apply safe optimizations supported by measurements, test in the actual connected Unity Editor with fresh evidence, then commit, push and return the full 40-character commit hash. Do not stop at a plan or a read-only audit.

## 1. Establish scope and a recoverable baseline

Read the current project AGENTS.md, the bundled independent review, complete UI rules/adaptability reference, and `docs/SantaUI/IMPLEMENTATION_REPORT.md`, `PROFILING.md`, `EDITOR_TEST_RESULTS.csv`, `EVIDENCE_INDEX.md`, `SCENE_PANEL_REGISTER.csv`, `CONTROL_REGISTER.csv` and `ASSET_REUSE.csv`. Read the actual runtime/authoring code and saved native assets. Inspect the executing checkout, current branch, dirty/unsaved Editor state and available Unity plugin/CLI tools. Compare any changes after the reviewed baseline; do not reset or overwrite newer work.

The inspected project used Unity 6000.6.12f1, uGUI 2.6.0, Built-in/Gamma. Preserve the actual project's configuration. Create a recoverable checkpoint of affected files plus the owner's unsaved scene, typed progress/preferences and mutable preview/controller caches before fixtures. Preserve unrelated changes and open/dirty Editor state. Do not close/reload the owner's unsaved scene, reset Git, clean the checkout, or clear their progress to simplify testing.

Preserve Santa's existing model, textures, mesh detail, rig/avatar, imported clips, gameplay animator behavior, movement, collisions, input semantics, world routes, winter environment, lighting/shadow quality, economy, catalog IDs/prices, save keys and earned progress. Keep the approved Santa art, shared sprites/GUIDs, fonts, five native atlases, three scenes and exactly two loading prefabs. This task does not authorize new art, replacement characters/skins, model decimation, render-pipeline migration, texture-detail cuts or gameplay rebalancing.

Existing kit features only. Do not add Daily Rewards, vibration, coin packs/Home coin-plus, a new quit flow, Addressables, new SDKs, ads or rewarded-service activation. The owner handles startup/plugin initialization later; add none. Preserve the 90-reference-unit top reservation after safe area once, with full-bleed background and optional noninteractive branding. Preserve independently adjustable initial/secondary loading minimums and duration AND actual-readiness completion.

Save a fresh baseline of the affected visuals and profiling before changing them. Historical counters are context, not a replacement for a current baseline. Use the existing scene/atlas implementation; do not rebuild the whole UI package.

## 2. Fix partial-load rollback and verify real recovery

Inspect `SantaFlow.Transition`, `SantaGameUI.Suspend/Restore/OnDestroy`, route preparation and native static owners. The review found Restore omits `D3EnemyController.instance`, `D3Item.instance` and `D3Building.instance`; their scripts assign these in Start. A partial destination can replace them before failing, and re-enabling the source does not rerun Start. The previous missing-resource test fails before world instantiation and does not cover this.

Reproduce that later failure with a temporary Editor-controlled fixture, retain its observed result, and implement recovery that preserves exact source ownership. Before overlap can mutate it, capture all applicable source references, including:

- D3GUIManager.instance, D3GameController.instace, D3GameAttribute.gameAttribute, D3PatternSystem.instance;
- D3Controller.instace, D3CameraFollow.instace, D3SoundManager.instance;
- D3EnemyController.instance, D3Item.instance, D3Building.instance, and any other live owner the actual transition can replace.

After disposing a failed destination, restore the exact still-valid source owners and their prior enabled/tag/input/camera/audio/pause/run state. Do not restore an arbitrary pooled item/building using FindAnyObjectByType or the first child. Target cleanup must clear only references it owns; it must never clear a restored source reference. Do not retain destroyed worlds through static fields or leave Busy, pending requests, loaders or input ownership stuck.

Keep navigation transactional: failure must preserve the source route/level and caller state, including Next requests that currently change CurrentLevel before loading. Record the pre-action level as well as the state immediately before loading. Do not charge twice, settle a result twice or roll back already-earned progress. Do not publish destination ownership until a valid handoff.

Use Editor-only or transient failure injection, restored afterward. Test failure before resource creation and after destination owners register but before Ready. From the restored run, exercise Resume/movement, a real pickup/collision, applicable chaser behavior, revive/reset and a later successful Retry/Home transition. Also test the previously unrun initial loading failure → visible Retry → successful Main/Home path. Deliberate fault logs must be identified separately from unexpected errors.

No production debug buttons, persistent fault flags, extra loader prefabs or startup services should remain. Keep normal successful additive overlap, destination-local readiness, old-scene unloading and duplicate-request protection working.

## 3. Fix Settings sliders and shared sliced fills

Inspect the native Settings prefab and the authoring path in `docs/SantaUI/Tools/AuthorUI.cs`, particularly Slider/Settings and bar construction. The submitted image shows gold Music/SFX fill blocks much taller than the thin teal track.

Give the visible track and fill a matching bounded height; keep the knob centered and preserve a useful mobile touch area. Account for the anchors driven by Unity's Slider: place its driven fill inside the correctly sized fill area, rather than letting it stretch through the full outer control. Reuse the current track/fill/thumb sprites and border metadata. Do not paint a replacement or flatten the Settings screen into a texture.

Finish the agreed sliced-fill implementation for loading, upgrades and timed-effect bars. Existing code uses Filled/fillAmount for these. Use a shared lightweight sliced-fill view/rect that changes visible width while retaining intended caps/borders; use correct source borders and clamp the displayed fraction. Keep zero/full/very-small values clean, with no division by zero or protruding minimum cap. Update serialized references and the corresponding view setters, not the underlying progress, costs, bonuses or effect timers. Avoid adding a mask/material per bar when a simple rect solution suffices.

Fix and save native prefabs/scenes through Editor APIs. Update any reusable authoring helper that would recreate the faulty layout, so rerunning it does not revert the correction. Preserve GUIDs. Check both Main Settings and Game Settings at 0%, intermediate and 100%, using real pointer drag/tap and keyboard navigation where supported, not only assigning Slider.value in a fixture. Verify native sound persistence and return to the caller; closing Game Settings must keep the run paused.

## 4. Fix capture timing and layout pass/fail logic

The old screenshots labelled HUD, Pause, GameSettings and GameUpgrades share a single Git blob at each width: 720, 768 and 1080. The geometry logs differ, so those screenshots are not proof of the named rendered states. `GameLayouts.Run()` changes panels and captures repeatedly without a completed render between them. `FullChecks.Layout()` also records PASS based only on top-reservation violations; it does not fail on its recorded overflow array.

Correct the harness first. Each capture must wait for the requested active panel and settled layout/TMP update, then a real completed render for that state. ForceUpdateCanvases alone is not sufficient. Use a supported native render/capture path that works with the Editor's paused/unpaused state; avoid an end-of-frame wait that cannot run in the chosen state. Do not record a capture as successful until its output exists and matches the requested frame/state.

For each capture, save expected/actual panel, source scene/route, Unity frame ID, size, safe area, reserved area, clock state, image path and SHA-256. Compare the affected images to detect stale reuse, and visually inspect them. Distinct hashes alone do not prove the correct panel, and identical pictures are acceptable only for genuinely identical tested content with that fact explained. Reject stale HUD pixels relabelled as Pause or Settings. Do not generate, crop, recolor or substitute mockups as Editor evidence.

Make the actual layout assertion include expected active panel, one foreground panel, TMP overflow/undesired truncation, primary action and Back reachability, relevant overlap/off-screen bounds, top reservation and the slider/fill geometry. Account for legitimate scrolling/clipping rather than requiring every scroll item onscreen. Inspect first/last relevant rows and fixed footers. Do not mark a failing or skipped assertion PASS.

Recapture HUD, Pause, in-game Settings and Upgrades at 720×1280, 768×1024 and 1080×2400. Check the corrected shared controls in Main too and one small safe-area fixture. Include meaningful MAX/unavailable/long-label states where the correction can affect fit. Preserve the old evidence as historical and clearly identify fresh replacement evidence; do not recycle its previous PASS counts.

## 5. Improve the existing Home/Characters preview

The native Home/Characters images show pale, low-contrast Santa in a leaning/running pose, visually floating against the snowy road. The original model inputs are unchanged; do not treat this as permission to replace or re-rig Santa.

Diagnose the preview's RawImage tint/alpha, render texture color handling, camera/layers/framing, shader/lighting inputs and actual animator state before changing it. Correct preview presentation only. Prefer an appropriate existing supported idle/menu pose; verify the actual state/clip instead of hardcoding an assumed animation name. If necessary, a preview-only controller instance or held valid existing pose may be used without altering shared gameplay clips/controller behavior. Keep the feet/ground reference and framing convincing.

Preserve the real selected character and existing selection functionality. Do not replace the live roster preview with a Santa illustration to conceal the issue. Check Santa and at least one other existing character. Retain one visible preview and disable/destroy hidden preview activity. Any preview-only lighting/layer changes must not illuminate the world during overlap or add costly global lights/shadows. Do not add a per-frame camera/texture/material allocation loop.

Provide fresh before/after native Home/Characters images and verify that the saved prefab reproduces the result after re-entry. Confirm the gameplay Santa appearance/animations remain unchanged in a short run.

## 6. Investigate memory and allocations; optimize measured causes

Historical submitted Editor values:

| State | Draws before → after | SetPass before → after | GC B/frame before → after | Texture counter MiB before → after |
| --- | --- | --- | --- | --- |
| Home | 17 → 9 | 4 → 8 | 8,745 → 61,325 | 295.87 → 349.09 |
| Infinity Ready | 101 → 92 | 77 → 78 | 43,325 → 51,665 | 426.85 → 449.16 |

These are whole-Editor-inclusive counters, not proven UI allocation totals, a leak diagnosis or phone memory. Ready still reported 517,264 triangles; UI batching did not materially change world geometry. Do not claim improved mobile performance from fewer draw calls alone.

Collect current before/after measurements with consistent viewport, route/character, frame pacing, vSync/targetFrameRate, clock scale, comparable run distance/content/effects, warm-up, capture duration and harness activity. Record those conditions. Include Home, Ready, a short actual running window and affected paused UI. Use normal 1× game time for profiling. Do not reduce distance, disable collisions/effects or alter geometry to manufacture gains.

Use the actual CPU Profiler/allocation call stacks to identify runtime script/TMP/UI/input allocation sources and costs. Separate runtime activity from Editor, plugin and test-harness allocations. Use supported native profiler recording/UI/export tools if one API lacks the capability. Collect minimal measurements during the sample and write reports afterward; avoid allocating diagnostic snapshots every frame. Capture expensive allocation call stacks separately from representative frame-time measurements, or disclose instrumentation overhead. If a metric or call stack genuinely cannot be obtained, mark that limit explicitly rather than inventing a zero or attribution.

Record frame-time median/p95, GC bytes/frame and spikes/collections, draw/SetPass/triangles, relevant UI rebuild cost, and transition spikes. Use matched baseline/post-change windows and a repeat where a result is ambiguous. Keep raw profiler captures or supported exports, settings and a concise attribution table with the actual method/call stack, measured contribution, fix and recheck.

For memory, inspect scene dependencies, static references/events, loaded authoring catalogs, menu/roster/board references, pooled previews, render textures, material instances and font/atlas textures. Compare consistent checkpoints over three Main → Game → Home cycles. Record live object counts and retaining reference paths where available, not just a global texture total. Check that preview-owned render textures/material instances are released correctly and that Game does not retain a monolithic menu catalog. Distinguish live runtime references from Unity Editor/importer/inspector caches; do not label every cached atlas a leak or claim complete GPU release without evidence. Do not restart the owner's unsaved Editor to make totals look clean.

Apply safe, measured fixes such as removing redundant per-frame string/list/lookup work, updating labels only when authoritative values change, avoiding unnecessary layout rebuilds, correctly disposing owned previews/render textures or releasing stale references. Caches need correct transaction/state invalidation so counters do not become stale. Do not change balances, transaction ordering or gameplay timers. Do not add forced GC.Collect, repeated unload sweeps or a lower quality setting as a substitute for fixing an identified cause. If existing UnloadUnusedAssets causes a transition spike, measure it and make any change with a demonstrated safe lifecycle.

Investigate the allocation/SetPass increase and report explained versus unresolved portions. An honest Editor-cache limitation is acceptable; a generic unsupported claim of optimization is not. If the dominant remaining cost is unchanged world rendering or a third-party system, quantify it and propose a separate scoped follow-up; do not silently decimate Santa/world or change shared lighting/shadows in this task. No APK/device run or phone-performance claim is authorized.

## 7. Focused Editor acceptance and evidence

Use the bundled ACCEPTANCE_MATRIX.csv. Compile first, reproduce targeted failures, fix them, and recheck affected paths. Author and save native UI before Play. Required coverage includes:

- Normal and failed handoffs, including post-owner-registration failure and cold-loader Retry; zero and a nonzero initial/secondary minimum; repeated request protection and a paused-time transition.
- Exact source owners and caller/route/level state after rollback, then real movement/pickup/collision/chaser where applicable, revive and another successful navigation. One stable production scene/foreground panel and correct camera/listener/EventSystem ownership.
- Both Settings callers, real slider interaction at endpoints/intermediate values, persistence and paused return; sliced loading/upgrade/effect visuals at empty/partial/full states without changing their data.
- Fresh rendered gameplay panel evidence at all three sizes plus safe-area checks; menu previews for Santa and another existing character; a brief route-entry/controls smoke for Infinity, NoEnemy and Levels1–3. Confirm distinct Levels2/3 configurations and no unrequested autorun from cold Home or mode/level selection. Do not repeat long finite completion runs merely to inflate the test count.
- One genuinely fresh isolated progress-profile launch through Loading → Home → explicit Play, without pre-seeding every upgrade key to bypass initialization. Restore the owner's data afterward. If an existing unrelated issue appears, report it separately; do not hide it with fixture values or silently rebalance it. A necessary initialization/integration fix must preserve existing configured defaults and save schema and be documented.
- Five nonempty native atlases, 72 logical bindings, two existing loader prefab assets, valid shared font/sprite references, correct borders, no new duplicate matching sprites/materials, no missing scripts and no unexpected compiler/runtime errors in the final normal test window.

Do not fix the old revive over-cap speed, Life policy, double upgrade increments/caps, strict star boundaries/rating overwrite or pause-effect clocks as an unannounced balance/gameplay pass. Record unchanged existing findings separately. Never reset counters to mask them. All test-only failures, clock/fixture changes and settings must be labelled and restored. Recheck only necessary affected cases after a fix; no Android build or unrelated full-game suite.

Write fresh committed output under `docs/SantaUI/CorrectionPass_256a3e9a/`:

- `IMPLEMENTATION_REPORT.md`: each of the four findings, actual cause/fix, preserved inputs and remaining limits.
- `EDITOR_TEST_RESULTS.csv`, `EVIDENCE_INDEX.md`, native screenshots and matching capture metadata; separate PASS/FAIL/NOT_RUN/EXCLUDED.
- `ROLLBACK_EVIDENCE.json`: owner identities/scenes, pre-action and recovered route/level/caller state, failure phase and post-recovery checks.
- `PROFILING.md`, `PROFILING_BEFORE_AFTER.csv`, raw profiler/call-stack exports and `MEMORY_RETENTION.md` with object/reference evidence and cycle checkpoints.
- `PRESERVATION_AND_RESTORATION.md`: protected input hashes, intended native changes, actual progress/cache/Editor-state restoration and remaining diagnostics.

Update the root SantaUI summary/index to point to this pass. Keep historical failures/evidence distinguishable. Reports must describe the final code revision tested; if code changes after profiling, rerun affected checks or disclose the exact limitation. Fresh screenshots and recorded values must come from the executing Editor, not this handoff or the prior report.

## 8. Commit, push and return the exact result

Review the final diff. Stage only authorized code, native prefab/scene updates and required Unity .meta files, authoring/test tooling and fresh reports/evidence. Follow existing Git LFS policy. Restore owner progress, test flags, temporary defaults, caches, display/clock settings and unrelated unsaved work. Do not manufacture an empty commit or stage the owner's unrelated package/material changes.

Commit and push to the existing authorized branch/remote arrangement without force or history rewriting. Obtain the full SHA from Git after commit. Verify that the remote branch contains it; normally its tip must match. If another authorized push advances the branch, report both tips and verify ancestry without force-pushing. If push/authentication fails, retain the local commit, return its full hash and the actual blocker, and clearly state that push failed.

Final response must include repository URL, branch, **full 40-character commit hash**, commit URL, verified push/reachability status, concise results for all four fixes and profiling, direct report/evidence links at that hash, actual tests run and concrete remaining limits. Do not end with only a local path, short hash or a promise to test later.
