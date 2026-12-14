# Santa UI implementation — 2026-12-14

Implemented native uGUI/TMP presentation and production routing in the existing main checkout, starting at `53bcd716fdaecc0b7974a7067c4e135e466d88b7`. The delivery commit is given in the final response; these reports and evidence are committed with the implementation.

## Delivered

- Five built-in SpriteAtlas V2 assets, 72 logical bindings, 21 existing-project GUID/local-ID references, two licensed static TMP fonts and shared styles. No proof-page/screenshot runtime set. Source package stays at `D:/Projects/Santa_UI_Atlas_Package`, outside Assets.
- Saved LoadingScene → MainScene ↔ GameScene; exactly two loader prefab assets, independently adjustable unscaled minimums. Native five-route prefabs preserve Infinity, NoEnemy and all three distinct level sources. Build Settings lists only the three production scenes; source scenes remain recoverable.
- Seventeen mapped panel contexts, reusable native controls, direct art/font references, shared Settings/Upgrades/feedback, live values, 90 reference units after safe area once, all eight characters and ten boards, actual virtual offers and unavailable paid entries including 50 Life. No coin store/Home coin plus, Daily Rewards, vibration, new quit flow, enabled ads or SDK startup.
- Destination-local readiness checks, hidden-input/scoring gates, controlled scene overlap, source unload, single-request guard, paused-time handoff, missing-resource fallback and source-run restoration. Old menu-owner static references are cleared and unused-asset reclamation runs after loader destruction.

## Causes and corrections

Live testing reproduced premature road recycling because a menu preview retained the Player tag during overlap. Preview actors are untagged and outgoing gameplay scripts/tags are suspended safely. A generic prefab-reference cleanup initially duplicated a GUI owner; cleanup now targets public presentation fields and native authoring requires one GUI authority per route. Retry initially accepted outgoing static instances; readiness now requires the destination's own attribute/controller/pools/player/camera target and GUI.

Tablet clipping was measured and corrected with bounded per-control TMP sizing, a fixed readable roster/footer area and scrolling. Shared callbacks preserve Pause when equipment expiry returns through native revive/fade logic. The cash-consumable path now always requires real store readiness even if an unrelated stale ownership key exists; the negative fixture verified no charge/grant. Catalog IDs, native transaction owners and save keys remain intact.

## Changed paths

`Assets/SantaUI/` contains authoring helper/catalog, art/fonts/licenses, native atlases/fonts, reusable controls/panels, routes and scenes. `ProjectSettings/EditorBuildSettings.asset` selects the three production scenes; `EditorSettings.asset` enables V2 packing. Optional presentation hooks were added to D3GUIManager, D3TitleCharacter, D3ShopCharacter, D3HeroController, D3GameController, D3GameAttribute and D3Controller. Legacy scenes retain null/off defaults. The controller change gates only Ready input behind the new UI state; movement speeds, collision and clips were not edited.

Tools, input provenance, reports and genuine captures are under `docs/SantaUI`. The owner's material edits, recovery scene, Snow package, UserSettings changes and separate Pipeline package update are excluded from the task commit.

## Verification and limits

See [test results](EDITOR_TEST_RESULTS.csv), [scene/panel register](SCENE_PANEL_REGISTER.csv), [runtime callback register](CONTROL_REGISTER.csv), [native import](NATIVE_ATLAS_IMPORT.json), [asset reuse](ASSET_REUSE.csv), [profiling](PROFILING.md) and [evidence](EVIDENCE_INDEX.md). Raw failed attempts are retained. Basic controls, equipment, physical pickups, Pause/Settings/Upgrades, failure/revive and repeated Retry passed in all five routes. Finite evidence distinguishes automatic 4Q completion from native victory after reaching Q and failing; accelerated Editor clocks are explicitly labelled and excluded from performance evidence.

Final saved panels passed 31 layout cases at 720×1280, 768×1024 and 1080×2400, including a representative injected safe-area fixture: no top-reservation violations or TMP overflow. Initial minimums 0/8 seconds and secondary minimums 0/6 seconds passed real-readiness, repeated-input, paused-clock and source-unload checks. Delivered minimums are 1.5/0.75 seconds. The missing-route secondary fallback restored the source run. A separate forced cold-loader failure was not run.

Final native validation confirms 72 bindings, one active atlas owner per logical sprite, five nonempty atlases, exactly two loader prefabs and 99 required glyphs per static font. The provided helper was actually invoked and rerun successfully. Native packed-page readbacks were inspected; extended transparent extrusion in packed pages is padding, not replacement art. Reused compressed source textures retain their original import settings and produce native packing warnings; these settings were preserved. The font source hashes match the supplied licensed fonts. Read-only sfnt inspection confirms static weight classes 400 and 800; Unity retains the body atlas's embedded “Nunito - ExtraLight Atlas” name from the supplied weight-800 file's stale name table.

The final Console snapshot has zero errors and no compilation failure. Current warning counts are recorded in the test CSV and raw Console snapshot; the retained history includes source-compression packing warnings. This describes the final state; earlier integration/tool failures were corrected and retained, not represented as successful initial runs.

Real purchases, live ads, SDK initialization, APKs and phone performance were not tested or enabled. The Editor's persistent atlas/portrait caches prevent claiming complete roster/board GPU texture unloading; runtime dependency and hidden-preview checks are separately reported.

## Preservation and follow-up

Fresh durable backup: `D:/Projects/SantaEndless_Backups/BeforeSantaUI_20261214_104928Z`, verified 1968-file archive SHA256 `427cf2b3b5db9cf6f4b7fb853921f2f93b0083c2f3d4bbf752002fc815e21f76`. Original 29 typed/raw progress values are restored and byte/type-identical on final readback; owned fixture keys and Game-view sizes were removed after both test sessions. Ten original controller caches and the original null Play Mode start-scene preference were restored. The original unsaved Infinity scene remains open/dirty: 33,677 authored properties match the fresh private scene copy after explicitly excluding transient reference IDs and Canvas-derived positions. All 181 original material settings match; all 696 protected original art/rig/audio/scene/prefab/shader inputs remain byte-identical. No disk scene save/reload was used to overwrite the owner's unsaved scene. Open LoadingScene to preview the new UI.

Separate existing gameplay findings remain unchanged: revive's over-cap speed assignment, native failure/revive Life policy, upgrade increments/price doubling, strict star-boundary behavior, rating overwrite and effect clocks continuing under the kit's pause flag. No counters were reset to mask these findings. Controller upgrade defaults were seeded only in the isolated fixture to avoid the kit's Editor-only first-load SaveAssets/Refresh branch; that branch is not claimed tested here.

## Actual finite route completion

The final successful runs below used unchanged production goals, speeds, collision and obstacles. Native keyboard controls and paid revives were used; the isolated fixture refilled Life before the Level 2 continuation. Editor clock acceleration was 4× for duration only. Earlier attempts ending below Q remain failures in the raw evidence.

| Route | Q | Final distance | Completion | Next | Evidence |
|---|---:|---:|---|---|---|
| Level 1 | 548 | 651.820 | Native result after Q and failure | True | [FINAL_FINITE_ATTEMPTS_BEFORE_CONTINUATION.json](Evidence/FINAL_FINITE_ATTEMPTS_BEFORE_CONTINUATION.json) |
| Level 2 | 681 | 1390.390 | Native result after Q and failure | True | [FINAL_FINITE_CONTINUATION.json](Evidence/FINAL_FINITE_CONTINUATION.json) |
| Level 3 | 1169 | 4677.944 | Automatic beyond 4Q | False | [FINAL_FINITE_CONTINUATION.json](Evidence/FINAL_FINITE_CONTINUATION.json) |

Additional earlier automatic Level 1 completion reached 1,281.988 at Q=320. Level 2/3 Complete, actual Next 1→2→3, final-level Next absence, failure, revive and Retry are separate recorded checks.

## Historical failed attempts

The first road/GUI-owner/Retry/layout integration attempts failed as described above, then passed after correction. One baseline Frame Debugger tool called Step recursively and produced two errors; Step was moved to EditorApplication.delayCall. The first comparable event lists lacked per-event details; selecting each event and asynchronously polling GetFrameEventData fixed this, and all four comparable captures were repeated with full details. Original incomplete captures remain marked separately. Early pickup fixtures overlapped bike/air contexts, and the first finite harness checked before the native death delay. They were corrected and rerun. Final-presentation Level 2 attempts exhausted the small profiling Life fixture below Q; the documented continuation supplied isolated Life and used the real revive action, without changing distance or goals. The final restoration diagnostic needed installed-API/object-null adaptations and reference-ID normalization; its successful authored-property comparison is separate from the retained raw differences. A sandboxed registry read saw an empty isolated hive; final raw-value restoration/readback used the same owner user context as the backup and matched all 29 values. None of these failures is evidence of a successful initial attempt.
