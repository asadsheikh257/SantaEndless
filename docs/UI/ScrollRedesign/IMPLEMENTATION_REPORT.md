# Final Santa Endless Runner four-panel UI

The native UI uses the approved Option B distance-focused gameplay reference in the supplied support package. All nine manifest entries and the separately supplied implementation Markdown matched their recorded SHA-256 values. The extracted package and local rollback copies are outside Assets.

The reviewed starting revision was `1be0df0bf47fa897798e9eddfb82a6438bab7ab5`. The implementation is on the dedicated `codex/santa-ui-scroll-redesign` branch, based on that checkout with the owner's existing local work preserved.

## Implementation

| Panel | Native change |
| --- | --- |
| Home | Retained the existing selected 3D roster preview, logo, wallets, Play, Characters, Shop, Upgrades and Settings. Balanced the existing two side tiles, added the existing parcel visual and ten-segment gift progress, bound the current level, corrected two old nested-instance star overrides, and moved the existing Best pill close above Play. The single Gift Street entry and Endless entry are retained. |
| Levels | Replaced the runtime 25-page/20-button builder with a saved ScrollRect, RectMask2D viewport, single authored tile template, native scrollbar, fixed header/current-level controls and visible-range footer. The virtual grid uses three columns, 167 rows and 22,026 reference units of content height. It retained the end position across an inset/viewport resize. At nominal portrait the pool contains 30 tiles, with 27 active in the measured scrolling window. |
| Gift Street | Retained the existing panel and callbacks. Added the fixed Back/wallet header, selected and locked tabs, actual ten house icons, shared parcel, structured wish and funding values, body scroll for short views, and fixed actions. The displayed priced quote now has a genuine confirmation/cancellation state inside the same foreground panel, with exact savings, bank debit and remaining balance. Paid gifts and the existing Skip action retain their rules. |
| Gameplay HUD | Saved compact blue/teal RUN and BANK cards, central gold-edged level/distance/target card and local progress, actual Pause and separate LIFE/HEALTH values. The existing six timed-effect views and board control retain their saved bottom positions and actions. Decorative graphics have raycasts disabled. The existing top logo is hidden for GameplayHUD and returns on the existing pause/result screens. |

All layouts are authored in native uGUI. Only recycled level tile instances and live value binding are dynamic. Both existing TMP font assets and their shared materials are used. The only new art asset is a transparent native Editor preview of the existing **NorthStarParcel** mesh, using its existing material. The generic parcel excludes the first wish's cookie/card in the isolated preview and is shared by the Home and Gift Progress panels. Its original source model remains untouched. The original icon-atlas GUID remains `07f05a9cc210b5c4b9e1577926468b46`. The new parcel sprite GUID is `85eb0119e2dc88749a23bdd62c72f96e`. See [asset register](ASSETS_REUSED.csv) and [parcel visual provenance](ParcelVisual.json).

### State ownership

Distance is the existing floored engine distance. RUN is the engine's live run coin count, BANK is the persisted coin wallet, LIFE is the existing spendable-life wallet, HEALTH is the engine's health, and the board count is the current run's inventory. The first revive check exposed the existing kit's cached `lifeSave` lag after a paid revive. The final HUD reads the same persisted life authority as the previous HUD. The live retest displayed LIFE 9 and HEALTH 1 when the cache still held 10. Existing life deductions, revive rules and score settlement remain in their original methods.

The selected `DistanceLevel` and retry route retain their original identity. The active target advances after the actual absolute milestone is reached using the existing sequential `SantaDistanceLevels.TryComplete` save mechanism. The HUD updates immediately to the next absolute target and computes progress from displayed meters divided by the real target, clamped to the valid range. A replay can advance across already-passed targets and unlock sequentially when it reaches unfinished progress. Level 500 remains the final milestone, after which the Home's existing Endless path remains available.

GiftBook, GiftWallet, gift catalog prices, runner physics, collision, animations, chaser, cameras, winter render assets, input controllers, original UI art and audio, economy logic, services and packages retain their existing ownership. No new ad or application initialization was added. The saved production scenes and the two existing loader prefabs retain their registered identities and durations.

## Changed production paths

- Saved [HomePanel](../../../Assets/SantaUI/Prefabs/Panels/HomePanel.prefab), [LevelSelectionPanel](../../../Assets/SantaUI/Prefabs/Panels/LevelSelectionPanel.prefab) and [GameplayHUD](../../../Assets/SantaUI/Prefabs/Panels/GameplayHUD.prefab) prefabs.
- Saved [MainScene](../../../Assets/SantaUI/Scenes/MainScene.unity) and [GameScene](../../../Assets/SantaUI/Scenes/GameScene.unity), including their existing panel and controller bindings.
- [SantaMainUI.cs](../../../Assets/SantaUI/Runtime/SantaMainUI.cs), [SantaDistanceLevelMenu.cs](../../../Assets/SantaUI/Runtime/SantaDistanceLevelMenu.cs), [SantaDistanceLevels.cs](../../../Assets/SantaUI/Runtime/SantaDistanceLevels.cs) and [SantaGameUI.cs](../../../Assets/SantaUI/Runtime/SantaGameUI.cs).
- [GiftHome.cs](../../../Assets/SantaGiftStreet/Runtime/GiftHome.cs) and [GiftAuthoring.cs](../../../Assets/SantaGiftStreet/Editor/GiftAuthoring.cs), including validation of the single Home entry and explicit quoted confirmation.
- [Native parcel icon](../../../Assets/SantaUI/Art/Sprites/icons/icon_gift_parcel.png), its new metadata and the existing [icon atlas](../../../Assets/SantaUI/Generated/Atlases/Santa_icons.spriteatlasv2).

The before and after native hierarchy inventories, GUID/asset hashes and scoped worktree checks are available in [BeforeHierarchy.json](BeforeHierarchy.json), [AfterHierarchy.json](AfterHierarchy.json) and [AssetIntegrity.json](AssetIntegrity.json). The existing saved LoadingScene was not changed. The native authoring and verification helpers are under [Tools](Tools/), outside the shipped game scripts. Unity 6000.6.12f1 was used throughout.

## Editor verification

The final [test matrix](TEST_MATRIX.csv) contains 264 passing checks, one limited profiler control and one unverified physical-device category, with no failing final functional or layout checks. It includes the actual trace frame, observed data and evidence path for each check.

- All four panels rendered at 720×1280, 360×640, 768×1024 and 1080×2400. The 360×640 sample additionally checked each panel with synthetic side/top/bottom safe-area insets. Long values use 999,999 coins and 25,350-meter campaign targets. Gift Street was additionally inspected at the actual tablet scroll endpoints, with Teddy Bear as the longest tested wish and the native confirmation at nominal/tablet sizes. Twenty-two main layout checks passed, including text-ink geometry, fixed control sizes, safe-area reservation, active scene/panel, scroll focus and HUD overlap/raycast assertions.
- The first review found two retained nested-instance star overrides and emphasized the need for softer card corners. These were corrected and recaptured. The first-use cyan text quads in the Editor resolved into the actual glyphs when the render stabilized. Final captures wait for the expected panel, shader compilation and completed render.
- The continuous level list was swept across every logical level using the real menu bindings. Targets 300, 450, 500, 25,300 and 25,350 were verified. Native InputSystem touchscreen events were delivered over unlocked and locked cells without clicks during a drag. A real synthetic mouse-wheel event, actual scrollbar drags to the end and back, Go to current, locked tap rejection, current selection and passed replay all passed. The reopened list retained one pool and one callback per action.
- The gift tests executed actual touchscreen callbacks for free/paid confirmation, cancel/Later/Back, locked state, ready gifts and both real local neighborhood stages. The football quote was 200 coins with savings 45, due 155, insufficient by 107 with bank 48. With bank 200 the exact bank debit was 155 after explicit confirmation. Repeated confirmation was idempotent. Individual free, ready, affordable and Lantern Lane deliveries were played to completion. The existing manual dispatch and Skip action were used for the remaining funded houses to verify all 20 homes and completed progression. The actual ledger split 101-coin receipts with the expected integer carry across Infinity, NoEnemy and all three legacy routes, rejected duplicate receipts, and credited 100% to the bank after completion. The saved gift state was checked against the actual persisted value.
- In the uncut native gameplay recording, actual touch gestures began on/under the decorative HUD and changed lanes, jumped and slid. Real pooled coin and magnet triggers, normal board-button use, pause/resume with frozen timing, board impact, failure settlement, retry and subsequent running were checked. Two more actual retry cycles retained one scene, one HUD owner and one EventSystem. A separate actual revive retest verified the different life and health values, conserved distance and settled bank.
- A real collision-enabled run from zero with seed 12345 passed the 300 and 450 meter milestones in the original world and player. The observed run finished the check at 451.262 meters, health 1, 74 run coins and bank 48, using one board, with normal collision and death behavior enabled. Its screens show the level-1 target just before 300 m, the level-2 target immediately after, and the level-3 target after 450 m. The earlier distance-only isolation trace also established both save transitions, but its straight-line fixture intersected existing geometry. The three occluded images are retained as explicitly labeled intermediate fixture evidence in [Review1/CollisionIsolatedMilestone](Review1/CollisionIsolatedMilestone/). The final natural capture is the visual acceptance evidence.
- Level 500 was tested by seeding the isolated run to 25,340 meters and advancing through 25,350 using actual game scoring. The completed card clamps its bar to full, displays LEVEL 500 PASSED and the actual 25,351 m distance, and keeps running. The subsequent completed-campaign Home Play opened real Endless with ALL 500 LEVELS PASSED. No level 501 was created.
- The actual Infinity route and all four other internal routes were entered in Play Mode. NoEnemy and Levels1, Levels2 and Levels3 each advanced distance, preserved their previous finite/nonfinite goal state and pause/resume behavior.
- [Saved native validation](NativeSavedValidation.json) reopened both saved scenes, executed the existing GiftAuthoring validator, checked missing scripts, panel ownership, six effect views, the 90-unit reserve, exactly three enabled production scenes and exactly two loader assets. The existing icon atlas can bind to the new parcel sprite.
- [Final Play Mode console](FinalPlayConsole.json) and [final Edit Mode console](FinalEditConsole.json) both recorded zero errors and no compilation failure. The Editor warning at final check was the existing AI account connectivity warning. The icon atlas pack also emitted existing compressed-source texture warnings; the original source import settings were retained.

### Native visual evidence

| Panel | Matched 720 × 1280 comparison | Final native captures |
| --- | --- | --- |
| Home | [Before and after](BeforeAfter/Home.jpg) | [720](After/Home_720x1280.png), [360](After/Home_360x640.png), [tablet](After/Home_768x1024.png), [tall](After/Home_1080x2400.png) |
| Levels | [Before and after](BeforeAfter/Levels.jpg) | [720](After/Levels_720x1280.png), [360](After/Levels_360x640.png), [tablet](After/Levels_768x1024.png), [tall](After/Levels_1080x2400.png), [inset 500](After/Levels_360x640-InsetFixture.png) |
| Gift Street | [Before and after](BeforeAfter/Gifts.jpg) | [720](After/Gifts_720x1280.png), [360](After/Gifts_360x640.png), [tablet](After/Gifts_768x1024.png), [tall](After/Gifts_1080x2400.png), [confirmation](After/GiftConfirmation_720x1280-Affordable.png), [complete](After/Gifts_720x1280-Complete.png) |
| HUD Option B | [Before and after](BeforeAfter/HUD.jpg) | [720](After/HUD_720x1280.png), [360](After/HUD_360x640.png), [tablet](After/HUD_768x1024.png), [tall](After/HUD_1080x2400.png), [revive](After/HUD-Revived.png) |

**Actual progression** [start](After/HUD-Start.png), [before 300](After/HUD-NaturalBefore300.png), [after 300](After/HUD-NaturalAfter300.png), [after 450](After/HUD-NaturalAfter450.png), [final boundary](After/HUD-500-Complete.png), [completed-campaign Endless](After/HUD-AllLevelsEndless.png).

The accompanying capture JSON files record the actual panel, native frame, dimensions, safe area, selected state values and image hash. The video files were captured continuously from the actual 720×1280 backbuffer with the fixed 30 FPS Editor capture clock, independently decoded, frame-count checked and visually reviewed through decoded frames. They have no audio track.

- [Continuous gameplay including pause, magnet, board, failure and retry](Videos/HUD_OptionB_Continuous.mp4) — 545 native/decoded frames, 18.17 seconds, no missing frames. [Frame metadata](VideoReview/HUD_OptionB_Continuous.json), [decoded review sheet](VideoReview/HUD_OptionB_Continuous-sheet.jpg).
- [Continuous level scroll across the complete range](Videos/Levels_ContinuousScroll.mp4) — 162 native/decoded frames, 5.40 seconds, no missing frames. [Frame metadata](VideoReview/Levels_ContinuousScroll.json), [decoded review sheet](VideoReview/Levels_ContinuousScroll-sheet.jpg).

## Editor resource measurements

The before/after real-time samples used the actual connected Editor, 720×1280, VSync 1 and the 60 FPS cap. Each timing window sampled 180 frames, without recording the fixed-clock videos at the same time. The HUD comparisons used actual ordinary movement at 7 units per second with collision isolation only for profiling. Genuine collision, pickups and natural scoring were tested separately as above.

| Editor sample | Mean frame ms | GC bytes/frame | Canvas.BuildBatch µs/frame |
| --- | ---: | ---: | ---: |
| Original levels idle | 16.67 | 59,761 | 0.00 |
| Updated levels idle | 16.67 | 60,946 | 0.00 |
| Original page changes | 16.74 | 55,730 | 3.77 |
| Updated continuous scroll | 16.66 | 50,710 | 14.14 |
| Original HUD | 16.67 | 32,390 | 1.24 |
| Updated HUD | 16.66 | 34,401 | 1.02 |

The continuous-scroll sample changes the visible range continuously, while the old paging sample changed pages in steps. They represent different interactions. Frame times were similar with the Editor frame cap active. The HUD's aggregate Editor GC counter was modestly higher, while its measured Canvas.BuildBatch cost was lower. The updated native Layout marker was approximately 4.5–4.8 µs/frame. WillRenderCanvases was approximately 0.263 ms idle levels, 1.229 ms scrolling and 0.059 ms in the HUD sample. The updated total UnityStats draw counts were 15 idle levels, 17.3 scrolling and 146.7 in the moving gameplay world. They include the rendered scene. The original draw counter emitted zero despite rendered frames, and the UI-only batch counter was unavailable from the sampled recorders. Therefore an exact original/updated UI-only batch comparison cannot be established.

The HUD updates changed numeric values through a reusable character buffer at the existing refresh cadence. The first marked native allocation control measured 10,240 bytes over 256 stable calls and 45,296 bytes over 256 changed calls. The harness performed a component lookup in the marked loop, so those totals do not isolate production refresh allocations. The corrected cached-receiver/call-stack follow-up timed out during profiling and the Editor subsequently restarted. Direct production-only allocation totals remain unverified. The successful frame-level profiles, bounded 30-tile pool, native marker data and original first-control receipt are retained in [Profiles](Profiles/) and [Review1/HudRefreshFirstControl.json](Review1/HudRefreshFirstControl.json). No frame-time improvement or device-performance claim is made from these samples.

## Owner restoration and limits

The original typed PlayerPrefs backup was verified before entering the isolated profile. Following the Editor restart and again after the short final native milestone/legacy route run, the original 40 raw game preference keys matched their original names, types and values with identical SHA-256. The Editor is stopped, with the original game-view selection/settings restored and auto tick off. See [first restoration](OwnerRestorationAfterRestart.json), [final restoration](OwnerRestoration.json), [before hash](OwnerBefore.json), [after hash](OwnerAfter.json), and [final Editor state](FinalEditorState.json).

The unexpected restart left the saved original LoadingScene unchanged but its formerly dirty live scene is no longer open in the original unsaved state. Unity created the separate local recovery asset `Assets/_Recovery/0 (7).unity`, which remains on disk with its hash recorded in AssetIntegrity.json. It and the owner's private packs, local renderer/settings changes and profile backups are excluded from publication.

The device-specific cutout and physical touchscreen tests remain unverified. Editor touchscreen tests injected actual InputSystem events, with a synthetic inset fixture in addition to the four native portrait sizes. No Android build or device run was performed. The corrected production-only allocation control and exact UI-only batch comparison remain limited as described above.

Unity references used during this implementation included the installed uGUI Canvas, CanvasScaler, RectTransform, ScrollRect, EventSystem and GraphicRaycaster guides, the installed Pipeline script-run/editor-lifecycle documentation and the supplied Unity UI Agent rules and adaptability reference.

