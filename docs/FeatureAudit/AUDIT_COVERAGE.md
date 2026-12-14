# Audit coverage

Starting/reviewed source SHA: `3531b02a41a0e5683da4e5fb0bbeb0da2aa20def`, existing `main`, Unity `6000.6.12f1`, Pipeline CLI/package `1.0.1`, Windows Editor, portrait720x1280, existing Built-in/Gamma rendering. Current local instancing edits, three previously deleted generated SDK files, UserSettings, owner recovery scene and unsaved Infinity scene were preserved. The precise fresh-byte/state proof is FILE_INTEGRITY.json plus EDITOR_RESTORATION_VERIFICATION.json, not a reset to HEAD.

## Source groups and end-to-end consumers

All **111 C# files under Assets** were inventoried/processed; no C# file outside the enumerated first-party roots was omitted. **55 runtime files, 56 Editor files**. [SOURCE_INVENTORY.json](Evidence/SOURCE_INVENTORY.json) includes SHA256/line counts/method entry points; [FEATURE_DETAILS.md](FEATURE_DETAILS.md) follows their behavior into controls, data, outcomes and persistence. The package's55 candidate paths were a starting list, not the audit boundary.

| Group | Files | Functional coverage |
| --- | ---: | --- |
| Gameplay |31| Controller input/movement/effects/death/revive; animation cadence and UI animation dispatch; distance/speed/result/HUD owners; camera/chaser; item damage/coin/absorption; floors/buildings/chunk recycling, scheduled insertions and alternate routes; sound; loading/fades; near-best toast; reference/gizmo/rotation/coordinate helpers and empty shells separated. |
| Title |6| Start gate, panels/back transitions, first-run Life, free example grants, reward-display window, legacy pointer/any-input handlers and their actual consumers. |
| Shop |5| Catalog product/quantity/price/ownership types; runtime template generation; virtual buy/select; upgraded preview/stat data; StoreController lifecycle/grants/restore/failure and unused legacy configuration fields. |
| Level Manager |5| Three serialized rows, JSON wrapper, runtime level-button generation/listeners, lock/rating/update/next/bounds semantics. |
| Input |1| Resource loading, BeforeSceneLoad, sceneLoaded UI module replacement, configured key overrides, polling/gestures/UI actions; not just serialized Button callbacks. |
| Santa runtime |3| Save compatibility, preview envelope/culling behavior and layout boundaries. |
| Runner Editor |54| Inspectors/content tools/character creator/pattern lanes/UI visual editor/settings compare/diagnostics/repair/validation/welcome utilities; menu/action/save/reset sites indexed, not executed as player functionality. |
| Other Editor |2| Explicit Windows copy-missing legacy import and existing snow-theme Apply/Restore utility. Read-only review; no theme/import execution. |

There are199 source registration/input/event sites and196 PlayerPrefs access sites, including Editor tooling; exact locations are retained in CALLBACK_REGISTRATION_SITES.json and PREFERENCE_ACCESS_SITES.json. Their presence is not runtime proof: observed UnityEvent runtime delegates and source-only service/legacy registration are separately identified in UI_ACTION_MAP.csv.

## Scenes and native assets

- **15 scenes** opened through native preview-scene APIs and closed without saving. **Nine enabled build scenes** are actual Menu + three titles + five games. Four `_Recovery` scenes and imported SantaClaus/New Scene were classified as unbuilt recovery/demo content. Owner's dirty live Infinity scene was privately copied and left unsaved; its final copy matched byte-for-byte.
- **145 prefab paths** indexed. **93** with first-party components or controls fully scanned (including inactive children); **52** without either were indexed as nonfunctional art/effects. They were not promoted to backend features. FBX subasset/art/texture bytes were protected by the complete input manifest, not assumed gameplay components.
- Native scanner read serialized first-party component properties/references, missing scripts, Button/Slider/Scrollbar/ScrollRect/EventTrigger/pointer handlers and persistent UnityEvents, including custom component events. No missing scripts were observed in scanned scenes; raw per-prefab counts remain in native exports.
- Pool reachability is traced from each game's D3PatternSystem references into D3Item prefabs, floors, buildings and special/rocket variants. PICKUP_CATALOG.csv records exact configured type/duration/value/damage/movement and direct pool consumers. Native asset presence alone remains a separate status.
- Eight ScriptableObject-like asset paths were returned by native AssetDatabase search: InputActions, TMP font/sprite/style/settings assets, default volume profile and URP global settings. No independent mission/daily/currency/character progression ScriptableObject backend was found; game/shop/level definitions live in component serialization.
- Resources paths and full asset/build lists are retained in ASSET_INDEX.json. The actual first-party Resources.Load caller is D3InputSystem (`Input/InfiniteRunnerControls`); prefabs are also loaded by serialized refs/Instantiate. BillingMode and module/package presence are not successful purchase evidence.

[CONFIGURATION_CATALOG.csv](CONFIGURATION_CATALOG.csv), [SHOP_CATALOG.csv](SHOP_CATALOG.csv), [ROSTER_AND_UPGRADES.csv](ROSTER_AND_UPGRADES.csv), [PICKUP_CATALOG.csv](PICKUP_CATALOG.csv) and [SCENE_REGISTER.csv](SCENE_REGISTER.csv) give exact native path/owner/property evidence. The raw JSON is authoritative for ordered UnityEvents and reference arguments. Numeric fields in those exports are serialized game defaults/configuration or isolated fixture values, not the owner's PlayerPrefs.

## UI and callbacks

CURRENT_UI_PANELS.csv contains724 exact **panel/container/blueprint** rows, not724 independently reachable screens. UI_ACTION_MAP.csv contains564 control/event/input records, including inactive and unbuilt templates and runtime variants. Classification and exact asset paths prevent imported/disabled containers being counted as working screens. Read UI_FEATURE_REQUIREMENTS.md with FEATURE_REGISTER.csv; concept images were never used as backend proof.

Persistent events include multiple ordered callbacks on one control (tab SetActive groups, shop scrollbar reset, audio accept+close). Runtime inspection found actual D3ListItemShop.BuyOrSelectItem delegates, D3LevelObject generated lambdas and ScrollRect scrollbar delegates. Runtime shop controls carry Item name/ID/type identity in later snapshots; older exports explicitly retain duplicate-clone-name ambiguity. The audit does not silently merge different catalog rows.

Five first-party AddListener call sites, input/scene hooks and IAP events were traced from source. Ads listener activation depends on manager/readiness/config and was not synthesized. Dead/display-only/template/no-callback controls are labelled; lack of a listener on an inactive template is not automatically called a game bug. No first-party UI Toolkit player screen, dropdown, toggle or EventTrigger entries were discovered beyond the native inventory. Editor IMGUI controls are indexed separately in EDITOR_TOOL_ENTRY_POINTS.json, not mapped as player menus.

## Runtime coverage and exclusions

Connected Editor startup from Menu, real mouse UI/key inputs, title settings accept, Hero Sprint purchase, insufficient/MAX state fixtures, free-life/board-use purchases, no-life gate, Ready wait/start, movement, pause/resume, board activation, fixture collision/death/record/revive, restart twice and result exit were exercised. All five game routes were entered through title/level controls and ran with advancing frames/time. V2/V3 lock fixtures were clearly labelled. Magnet/jump/multiplier/shield effect entry/expiry and migration were isolated method/pool fixtures. Source/serialized ownership covers remaining mechanics; not every branch was played.

Full level goals, complete clips/rig acceptance, individual legacy-character/board selection, exact vertical touch swipes, device lifecycle, every obstacle/catch/equipment combination and all service callbacks were not run. A natural failure wait entered special context and timed out; a separate physical-collision fixture verified failure/revive. Extra roster-selection attempts failed audit control stabilization and do not establish a backend failure or a pass. Win fixture did not reset the persistent manager's CurrentLevel/initial locks, so its row0 rating/next-unlocked values are not progression acceptance evidence.

No live ads, real/fake-store purchase flow, external sign-in, deliberate analytics event, phone test, build or package installation. Ads Start and title Services/IAP startup were suppressed before Start by the **docs-only in-memory service guard**, with private Init used for local virtual-shop generation. This qualifies title-flow evidence; normal service startup is source-only. Unity package internals beyond relevant installed-version Pipeline documentation and integration API ownership were not audited for SDK correctness/security. No vulnerability audit or device compliance/performance claim is made.

## Search exclusions and negative findings

FEATURE_SEARCH.json records first-party searches for daily/streak/timers, missions/achievements/leaderboards, premium currency, language/accessibility/haptics, account/cloud, share/URL actions and analytics/network calls. Read together with all build scenes, native controls, Resources/config, callbacks and save accesses, these support the NOT_FOUND classifications. False-positive substrings such as shared/gizmo/editor text were inspected for ownership rather than counted as features. Packages/modules/art do not establish a player-facing backend. Historical docs and earlier UI references were context, not evidence of current implementation or fresh test passes.

## Preservation and deliverable boundary

Only docs/FeatureAudit reports, source-reading/Editor diagnostic tools and actual evidence are authorized delivery changes. Helpers were compiled in-memory outside Assets; no gameplay instrumentation or test GameObject was saved. Play stopped; scene path/dirty status and private copy matched, original typed/raw preferences restored, all181 material states/121 instancing flags matched, and all1,968 original Assets/Packages/ProjectSettings inputs plus UserSettings matched exact fresh bytes. Three SDK-generated paths absent before were removed through Editor APIs. A private-scene-copy serialization-only TimeManager rewrite was recovered through a guarded Unity FileUtil full-file replacement after proving original native values. No global serialization or pipeline setting was changed. See restoration evidence and validation details.
