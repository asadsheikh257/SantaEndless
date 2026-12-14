# Implement the approved Santa UI and three-scene flow

Work in the existing `asadsheikh257/SantaEndless` Unity project. This is an authorized implementation task. The owner has approved the Santa UI/atlas pass. Complete the work, resolve routine integration issues, test in the Editor, then commit, push and return the full 40-character commit hash. Do not stop at an audit or proposal.

## 1. Read the package and current project

Read this prompt, README.md, Documentation/SCENE_MAP.md, Documentation/SCOPE_AND_STATES.md, Documentation/NATIVE_IMPORT.md, Data/ui_contract.json, Data/panel_recipes.json, and the complete bundled UI rules plus adaptability reference. Verify Manifest.json before importing. Follow actual project AGENTS.md instructions. Inspect the real branch, dirty state, Unity version, current scenes/prefabs/scripts and existing UI atlas tools. Preserve unrelated user changes.

The inspected baseline is `53bcd716fdaecc0b7974a7067c4e135e466d88b7`, Unity `6000.6.12f1`, uGUI `2.6.0`. This does not authorize resetting a newer checkout. Compare the live feature catalog and existing fixes before editing. The pinned shop metadata and existing art references are in Data. The three Santa screenshots are approved visual references. Legacy compositions, when supplied, guide layout only: replace identity and obey the current feature/state mapping rather than old sample values or unsupported controls.

## 2. Preserve the game

Keep the current Santa model, rig, clips, materials, gameplay, movement, collision, economy, saved data keys, character/board IDs and unlocks, winter environment, all configured routes, and previous performance fixes. New Santa illustration/cutout art is UI presentation; it is not a replacement FBX, new character or permission to remodel the playable Santa.

Use only existing kit functionality. Exclude Daily Rewards/calendar, vibration, new app-quit flow, coin packs/Coins tab, Home coin plus, new currencies, missions, login and new ad/reward providers. Existing ads/rewarded offers remain hidden or unavailable while disabled. Use verified store readiness/localized prices for existing cash catalog entries; never display raw catalog price `200` as a confirmed cash price or grant a fake purchase. The owner will implement startup/plugins himself later. Add no startup/plugin initializer, no SDK bootstrap, no ad initialization, and no new plugin integration to either loader.

Known gameplay findings are listed in SCOPE_AND_STATES.md. Recheck whether they are already fixed. Do not invent values in the new UI, silently rebalance, unlock content or change Life/upgrade policies to mask an issue. Fix necessary UI binding/router defects within this task; record any separate unresolved gameplay defect with an exact reproduction and smallest follow-up.

## 3. Import and author the real UI assets

Keep the extracted package outside Assets. Do not drag PackedAtlases, FontAtlasProofs, Previews or ApprovedReferences into runtime assets. Those are interchange/proof assets, not saved Unity atlases/panels.

Inspect for matching project sprites first, including byte hashes and existing GUID consumers. Reuse matching references instead of copying or regenerating them. Copy only the two supplied authoring scripts into Assets/SantaUI/Runtime and Assets/SantaUI/Editor, let Unity create metadata, compile, and invoke `SantaEndless.UI.Editor.SantaUIAtlasAuthoring.Import(absolutePackageRoot)` through the connected Editor/CLI bridge. Adapt the helper to the installed API if compilation reveals a difference, preserving its source/hash/reference and V2 guarantees. Do not stop at a helper error or claim import passed without running it.

Deliver five native built-in SpriteAtlas V2 assets: core, icons, brand, roster, boards. Use V2 Save/Import/importer configuration, includeInBuild true, rotation/tight packing/mipmaps/ReadWrite off, Bilinear, correct padding, and checked Android compression. No pipeline migration, Addressables installation or runtime atlas loader is needed. Inspect older atlas packables/folders and remove redundant UI packing ownership while preserving other users. One logical sprite must not ship through multiple active atlases.

The catalog has 72 unique keys: 51 package sprite files and 21 existing-project references (8 character portraits, 10 board portraits, 2 star icons and double-jump). Preserve external source GUID/sub-sprite IDs. Never export additional runtime copies of them from the proof pages. Large snowy background and Santa cutout remain separate shared sprites. Use Sliced Images for scalable borders/panels/buttons/bars, exact L/B/R/T borders, FullRect and Sprite (2D and UI). Use Simple/preserveAspect for art/icons. Reuse the same sprite with tint, layout and shared materials for pressed/disabled/selected states.

Generate the two actual TMP font assets from the licensed source TTFs, not the offline proof PNGs. Save their atlas/material subassets. Use the supplied font catalog, required glyphs and shared cream/gold material styles. Names, headings, prices, counters, results, buttons and status labels stay editable live TMP text; only static logos contain baked lettering. Do not create separate raster text labels or near-duplicate sprites for each panel.

The generated SantaUIAssets catalog is an authoring lookup table. Serialize only the required direct sprite/font references into the saved widgets; do not persist the whole catalog across scenes or keep menu roster/board/background resources and hidden preview rigs alive during gameplay. Inspect actual loaded memory to confirm the scene split releases unused assets. The three-board pack illustration is a generic source option; use the single-board icon for the actual one-use offer so artwork does not imply an unsupported bundle.

Run and retain the helper's actual native import/binding checks. Inspect Pack Preview and alpha fringes at usable scale. Preserve native asset references on reruns. Add relevant source art, fonts/licenses, native metadata, generated atlas/font assets and scene/prefab changes to Git so the checkout reproduces the result.

## 4. Create three saved production scenes

Create and wire LoadingScene, MainScene and GameScene. Production Build Settings contains these three in that order. Keep legacy source configurations recoverable while removing their role in production routing. Do not destroy a level variant while consolidating scenes.

- LoadingScene: InitialLoadingPanel and its transition behavior only. Separate Inspector-adjustable minimum duration. No plugin/startup work.
- MainScene: approved Home; shared Settings; Character Selection; Shop; Boards; Upgrades; existing Modes/Levels; inventory top-up/feedback contexts; an instance/reference of TransitionLoadingPanel.
- GameScene: actual gameplay world/required owners, selected route/player/board, HUD/Ready, Pause, Fail, Complete, shared Settings and paused Hero/Upgrades; an instance/reference of the same TransitionLoadingPanel.

Exactly two loading prefab assets: InitialLoadingPanel and TransitionLoadingPanel. They share art, and each has its own Inspector duration. Main and Game use the same secondary prefab asset. Do not make a third loader for Retry/Home/Next.

At stable state, exactly one production scene and one foreground content panel are active. Shared Settings/Upgrades restore their caller; closing from Pause must not resume a run. HUD/Ready belongs to the active gameplay view and must not reappear under a modal because D3GUIManager.Update or a legacy callback keeps enabling it. Author saved editable Canvas hierarchies/prefabs before Play; a runtime UI builder, full-screen screenshot or browser preview is not the requested implementation.

During a transition, temporarily load the destination additively under the visible loader, gate hidden gameplay/scoring/input, initialize destination data, and wait for **both real readiness and elapsed configured minimum duration in unscaled time**. Then transfer UI/camera/input/audio ownership, unload the source scene and reveal only the proper entry panel. SetActiveScene does not disable the source. Avoid the allowSceneActivation/readiness deadlock. Prevent repeated taps from starting parallel loads. Handle load failure without silently exposing an empty scene or advancing gameplay.

Cold entry is Loading → Main/Home, with no automatic game start. Choosing a mode/level does not start a run. Only the explicit play action enters the intended game route; Infinity alone retains its manual Ready behavior. Retry/Next/Home use the secondary loader. Return Home must reset the appropriate run state and restore timeScale consistently.

GameScene must preserve Infinity, NoEnemy and Levels1/2/3, including each actual environment/object set, targets, obstacles, locks, enemy choice and configuration. Inspect their current scene differences and preserve them in saved route roots/configurations/prefabs. Do not replace Levels2/3 with copies of Infinity.

## 5. Implement the mapped panels and states

Use all entries in Data/panel_recipes.json and PANEL_ASSET_BINDINGS.csv. Keep the approved teal/gold controls, cream fonts, Santa identity and snow background. Reserve 90 reference units after applying safe area once on the 720×1280 reference Canvas. Only noninteractive compact branding may occupy that slot; the background fills it. All buttons, wallets, settings and HUD controls must be below it. No banner SDK/behavior is requested now.

Home has no Rewards tile and no coin plus. Its Life plus opens the existing top-up context. Keep Levels, mode selection, best, Play, Characters, Shop and Upgrades. Display real selected-character presentation through existing preview ownership; keep only the visible preview active.

Characters exposes Santa, Sofia, Maria, Brad, Ross, Mark, Karen and Peter, with original portraits/models/IDs. Four cards may be visible in the reference portrait layout, but all eight must be reachable. Differentiate browsed, selected, free/unclaimed, owned, locked, unaffordable and store-unavailable states. Browsing does not purchase or select a locked entry. Boards exposes all ten actual entries; appearance ownership is distinct from consumable uses.

Shop reads the existing catalog: 1 board use/2,000 coins, 3 Life/2,000, and the native free-Life row through its actual eligibility. No unsupported bundles or fabricated storefront prices. Upgrades shows all five real per-character values, cap and next cost; Multiply means strength, not seconds. A five-type feature is not a five-level upgrade system. Settings has only Music/SFX and uses their existing persistence owner.

HUD keeps run coins distinct from bank coins, saved Life distinct from run health, actual board uses, six effect indicators/timers and finite-mode targets/stars. Pause retains Resume/Restart/Home/Settings/Hero-Upgrades. Fail shows real results/fresh best and valid revive availability/cost with one authoritative transaction. Complete is finite-only; Next is disabled/hidden when no next level exists. Existing record/reward/transaction feedback uses one shared visual treatment. Do not enable disabled video offers.

Use anchors/layout, content sizing and scroll regions where needed. Keep primary actions and Back accessible on short/tablet layouts; do not shrink everything uniformly into unreadable text. Decorative art must not intercept raycasts. Use pooled/reused roster views, no per-frame string lookup/allocation loops, no hidden preview animators, no unnecessary per-widget material clones, minimal masks and no added dynamic light/shadow work for UI.

## 6. Test in the actual Editor, then deliver

Editor only; do not build an APK or claim phone performance. Take a restore point for actual test saves/preferences, make tests meaningful, and restore user progress afterward.

Required checks:

1. Clean compilation; correct saved native assets with no missing scripts/references; all five nonempty native atlases bind their intended sprites; both fonts cover required glyphs. No duplicate runtime source/proof set, no duplicated UI sprite ownership across active atlases, correct nine-slice corners/alpha.
2. Actual saved panels at 720×1280, 768×1024 and 1080×2400, including a representative safe-area case. Capture Home, Characters, Shop, Settings, Upgrades, HUD and one result/modal; inspect long names/prices/unavailable/MAX states, scroll reachability, overlap, clipped text and the top reservation. Fix measured failures and recheck affected cases.
3. Cold start stays on Home for at least five seconds without scoring/run movement. Verify all eight character and ten board entries/IDs remain reachable and selection/ownership states persist. Test coin purchase/free/insufficient-funds paths without permanent unintended save changes. Unavailable store/reward services must not grant anything or charge twice.
4. Test each route: Infinity Ready, NoEnemy, Level1, Level2, Level3; actual distinct world configuration; move/jump/slide, board use, available effects, Pause/Settings/Upgrades return, Resume, Retry, Fail and finite Complete/Next/final-level bounds. New UI must not regress the Santa rig/animation or world behavior.
5. Exercise Initial duration 0 and a visible nonzero duration; secondary duration 0 and a visible nonzero duration; actual slow-load/readiness path and transitions from paused timeScale 0. Log elapsed unscaled time, readiness, loaded production scenes, active panel and input owner at handoff. Verify source unload, no duplicate camera/listener/EventSystem, no hidden scoring/timers, no parallel transition after repeated input, and failure fallback.
6. Capture short before/after UI-inclusive Editor Profiler/Frame Debugger evidence from comparable states: batches/SetPass, UI atlas/material breaks, UI rebuild/GC allocations, texture memory and hidden preview activity. Attribute UI versus existing world costs. Do not promise one draw call per atlas or claim an Editor statistic proves midrange Android performance. Retain actual numbers and limitations.

Save concise evidence and reports under docs/SantaUI: IMPLEMENTATION_REPORT.md, EDITOR_TEST_RESULTS.csv, NATIVE_ATLAS_IMPORT.json, ASSET_REUSE.csv (key/path/GUID/atlas/border), SCENE_PANEL_REGISTER.csv, PROFILING.md, evidence index and representative actual captures/logs. Separate passes, failures, skipped tests and remaining limits; never substitute this package's offline proofs for Editor evidence.

Review the final diff. Preserve unrelated work and the user's saves. Commit the task and its reports, push to the appropriate existing remote branch without force, verify the remote tip equals your full commit hash, and return repository/branch, full 40-character hash, commit URL, report links, tested states and any concrete remaining issue. If authentication or a tool blocks push, report the exact observed blocker and the local hash; do not pretend a push occurred.

No game files were changed by the asset-package production workspace. Your actual native implementation, tests and commit/push are required to complete this handoff task.
