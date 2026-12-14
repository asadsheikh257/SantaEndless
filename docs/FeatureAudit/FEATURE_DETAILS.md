# Feature details

Audited starting SHA: `3531b02a41a0e5683da4e5fb0bbeb0da2aa20def`. These traces describe current code and configured assets, including known defects. They are not UI implementation approval. Source links pin that revision; native/config evidence includes preserved local material edits. Configured defaults are public game data; private progress is omitted.

Implementation, reachability and verification are independent columns. EDITOR_VERIFIED means the specifically listed representative checks ran, not that every branch/device/service passed. PASS in a diagnostic can establish an existing defect. See VALIDATION_RESULTS.md for fixtures, initial failed attempts, and exact limits.

All control identities and persistent call order/arguments remain in UI_ACTION_MAP.csv and its linked native JSON. Runtime listener delegates are inspected, not inferred solely from AddListener source. For backend service paths suppressed before Start, listener source/config is labelled and not passed as a service test.

## FEAT-001 — Existing startup and mode menu

**Purpose/status:** Choose a currently shipped route. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Build index 0 Menu: three native buttons. Scene must be enabled in build list.

**Authoritative ownership:** DemoGotoScene.GotoScene; EditorBuildSettings.scenes. [DemoGotoScene.cs:7](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/DemoGotoScene.cs#L7). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Menu loads TitleInfintyRunner, TitleScene or TitleNoEnemy; nine enabled build scenes, no separate new Loading/Main/Game architecture

**Persistence and economy:** No save write by route picker. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-002;PANEL-003;PANEL-006;PANEL-007;PANEL-011;PANEL-012;PANEL-015;PANEL-016;PANEL-075;PANEL-076;PANEL-180;PANEL-181;PANEL-395;PANEL-396;PANEL-449;PANEL-450;PANEL-508;PANEL-509`; actions `ACT-0001;ACT-0002;ACT-0003;ACT-0004;ACT-0005;ACT-0006;ACT-0007;ACT-0008;ACT-0009;ACT-0010;ACT-0011;ACT-0012;ACT-0048;ACT-0128;ACT-0270;ACT-0318;ACT-0319;ACT-0320`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Mode buttons must use existing route names and preserve back navigation; disclose that current front door is a demo selector

**Verification/limits:** TEST-001. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-002 — Ready/start and prompt

**Purpose/status:** Start a fresh manual run. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Infinity title PLAY -> loaded player -> Space or pointer press. loadingComplete; StopPlayer; EnableControl; configured continue input.

**Authoritative ownership:** D3Controller.StopPlayer/InitRunFirstTime; D3GUIManager.AutoRun/BeginRunning. [D3Controller.cs:697](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L697). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Infinity AutoRun=false; other four routes AutoRun=true. WaitStart invokes UpdateAction after 0.2 s. BeginRunning enables AutoRun and hides prompt in the same transition

**Persistence and economy:** Run-only; fresh distance=0; no saved-life charge at start. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-002;PANEL-003;PANEL-006;PANEL-007;PANEL-011;PANEL-012;PANEL-015;PANEL-016;PANEL-019;PANEL-020;PANEL-033;PANEL-052;PANEL-071;PANEL-072;PANEL-075;PANEL-076;PANEL-084;PANEL-105;PANEL-115;PANEL-124;PANEL-125;PANEL-138;PANEL-157;PANEL-176;PANEL-177;PANEL-180;PANEL-181;PANEL-189;PANEL-210;PANEL-220;PANEL-229;PANEL-230;PANEL-243;PANEL-262;PANEL-281;PANEL-282;PANEL-284;PANEL-285;PANEL-298;PANEL-317;PANEL-336;PANEL-337;PANEL-339;PANEL-340;PANEL-353;PANEL-372;PANEL-391;PANEL-392;PANEL-395;PANEL-396;PANEL-404;PANEL-425;PANEL-435;PANEL-444;PANEL-449;PANEL-450;PANEL-453;PANEL-454;PANEL-467;PANEL-486;PANEL-505;PANEL-506;PANEL-508;PANEL-509;PANEL-517;PANEL-538;PANEL-548;PANEL-557;PANEL-558;PANEL-571;PANEL-590;PANEL-609;PANEL-610;PANEL-617;PANEL-618;PANEL-630;PANEL-647;PANEL-663;PANEL-664`; actions `ACT-0013;ACT-0044;ACT-0093;ACT-0124;ACT-0173;ACT-0204;ACT-0235;ACT-0266;ACT-0321;ACT-0352;ACT-0400;ACT-0435;ACT-0559`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Ready prompt must match actual AutoRun/StopPlayer state and configured keyboard/tap input; loading and paused are distinct

**Verification/limits:** TEST-006;TEST-011. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-003 — Three-lane movement

**Purpose/status:** Avoid hazards and collect items. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** A/D or pointer swipe; controller UpdateAction. EnableControl; KeyInput/TouchInput; not paused; life>0; side-collision delay.

**Authoritative ownership:** D3Controller.positionStand/CheckLane/KeyInput. [D3Controller.cs:969](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L969). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Lane centres approximately -1.8,0,+1.8; side collisions shake camera and reject blocked lane; directInput consumed by lane state

**Persistence and economy:** No persistence; no currency cost. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `ACT-0557;ACT-0561`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Expose current gesture/key help only for configured bindings; disable gameplay input during transitions and modals

**Verification/limits:** TEST-007. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-004 — Jump and fast ground

**Purpose/status:** Cross low hazards/gaps. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** W/up gesture; down in air. Grounded for first jump; !isSprint; EnableControl.

**Authoritative ownership:** D3Controller.Jump/QuickGround; D3AnimationManager.Jump. [D3Controller.cs:889](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L889). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Configured player gravity=20 and jumpValue=8; downward input subtracts jumpValue*3 in air; double jump is a separate pickup

**Persistence and economy:** No persistence/cost. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `ACT-0558;ACT-0561`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Communicate grounded/airborne and pickup-enabled second jump; preserve controller timing

**Verification/limits:** TEST-007. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-005 — Slide/roll

**Purpose/status:** Pass roll obstacles. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** S/down gesture. Controller input allowed; state-specific normal/board/special animations.

**Authoritative ownership:** D3Controller.CheckLane; D3AnimationManager.Roll/IsSliding. [D3AnimationManager.cs:147](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3AnimationManager.cs#L147). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** isRoll bypasses Obstacle_Roll damage; animation manager clears roll after its 1 s timer; normal/board/special clip routes remain distinct

**Persistence and economy:** Run-only; no purchase required. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `ACT-0558;ACT-0561`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show swipe/down instruction; avoid UI input that also steers the player

**Verification/limits:** TEST-007. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-006 — Collision and run health

**Purpose/status:** Fail or spend protective equipment. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Item-tag collider trigger; active pooled item. ColActivate; !deleyDetect; itemActive; !ageless.

**Authoritative ownership:** D3Item.ItemGet/HitObstacle; D3Controller.OnTriggerEnter. [D3Item.cs:267](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Item.cs#L267). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Normal/moving obstacles subtract configured decreaseLife unless sprint, board or immortality; board absorbs a hit and is removed; roll obstacle checks isRoll. Run life starts at 1, distinct from saved Life

**Persistence and economy:** Run life not persisted; result/revive saved-life effects in FEAT-018. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Separate run-health/failure state from saved revive inventory; identify protection states clearly

**Verification/limits:** TEST-010;TEST-023. Physical pooled-obstacle fixture verified; not every obstacle mesh/collision category exercised naturally.

## FEAT-007 — Chaser pursuit/stumble/catch

**Purpose/status:** Provide pursuit and arrest consequences. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Spawn on start when UseEnemyFollower; obstacle hit resets chase count. Enabled in Infinity/V1/V2; disabled NoEnemy/V3.

**Authoritative ownership:** D3EnemyController.distance/hitPlayer/Count; D3Controller.InitArrest. [D3EnemyController.cs:190](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3EnemyController.cs#L190). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** 20 s chase count; configured distances per prefab; presentations last 2 s, then mesh hides without removing pursuit. Arrest pauses input, animates catch and subtracts decreaseLife

**Persistence and economy:** Run-only; result accounting separate. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Represent caught/failure distinctly; no separate chaser upgrade or purchase backend

**Verification/limits:** TEST-006;TEST-010. Chaser present in actual Infinity run/capture; complete stumble/catch sequence not independently driven in this audit.

## FEAT-008 — Pause/resume/restart/return

**Purpose/status:** Control the current run. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** HUD pause, Pause buttons, GameOver exit. Living controller for pause; scene title configured; native menu buttons gate visibility.

**Authoritative ownership:** D3GUIManager.pause/resume/restart/exit/sumExit. [D3GUIManager.cs:1224](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GUIManager.cs#L1224). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Pause toggles attribute.pause and animations, not Time.timeScale. Resume retains distance. Restart reloads current scene and resets run counters; exit loads SceneTitleToload. No confirmation stack

**Persistence and economy:** No banked-coin change on pause/restart; run coins can be abandoned. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-023;PANEL-032;PANEL-034;PANEL-035;PANEL-036;PANEL-037;PANEL-128;PANEL-137;PANEL-139;PANEL-140;PANEL-141;PANEL-142;PANEL-233;PANEL-242;PANEL-244;PANEL-245;PANEL-246;PANEL-247;PANEL-288;PANEL-297;PANEL-299;PANEL-300;PANEL-301;PANEL-302;PANEL-343;PANEL-352;PANEL-354;PANEL-355;PANEL-356;PANEL-357;PANEL-457;PANEL-466;PANEL-468;PANEL-469;PANEL-470;PANEL-471;PANEL-561;PANEL-570;PANEL-572;PANEL-573;PANEL-574;PANEL-575;PANEL-620;PANEL-629;PANEL-631;PANEL-632;PANEL-633`; actions `ACT-0014;ACT-0017;ACT-0019;ACT-0021;ACT-0094;ACT-0097;ACT-0099;ACT-0101;ACT-0174;ACT-0177;ACT-0179;ACT-0181;ACT-0205;ACT-0208;ACT-0210;ACT-0212;ACT-0236;ACT-0239;ACT-0241;ACT-0243;ACT-0322;ACT-0325;ACT-0327;ACT-0329;ACT-0401;ACT-0404;ACT-0406;ACT-0408;ACT-0436;ACT-0439;ACT-0441;ACT-0443;ACT-0560`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Keep exact resume/restart/title actions and explicit modal/back ownership; never imply all timers freeze

**Verification/limits:** TEST-008;TEST-011;TEST-024. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-009 — Revive and temporary invulnerability

**Purpose/status:** Continue distance after failure. PARTIAL / PLAYER_REACHABLE / FAILED.

**Entry and gates:** SAVE ME button -> misleadingly named UsingCoin method. lifeSave>=1 in cached attributes; result panel; native fixture context.

**Authoritative ownership:** D3GUIManager.ClickOnSaveMeButtonUsingCoin/Revival; D3GameAttribute.Revival; D3Controller.Revive. [D3GameAttribute.cs:148](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameAttribute.cs#L148). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Consumes saved Life, not Coin; retains distance/run coin and speed progression, resets pools/player/effect timers, grants configured immortality (Santa 2 s). Over-cap branch assigns speedAddEveryDistance instead of speedMax

**Persistence and economy:** Life int decremented again at revive; cached lifeSave not reloaded; no coin debit. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-041;PANEL-042;PANEL-043;PANEL-044;PANEL-045;PANEL-146;PANEL-147;PANEL-148;PANEL-149;PANEL-150;PANEL-251;PANEL-252;PANEL-253;PANEL-254;PANEL-255;PANEL-306;PANEL-307;PANEL-308;PANEL-309;PANEL-310;PANEL-361;PANEL-362;PANEL-363;PANEL-364;PANEL-365;PANEL-475;PANEL-476;PANEL-477;PANEL-478;PANEL-479;PANEL-579;PANEL-580;PANEL-581;PANEL-582;PANEL-583;PANEL-637;PANEL-638;PANEL-639;PANEL-640;PANEL-641`; actions `ACT-0022;ACT-0023;ACT-0102;ACT-0103;ACT-0182;ACT-0183;ACT-0213;ACT-0214;ACT-0244;ACT-0245;ACT-0330;ACT-0331;ACT-0409;ACT-0410;ACT-0444;ACT-0445`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Label currency and count accurately; distinguish available/unavailable/reviving/protected; decision required on existing double-debit and cap defects

**Verification/limits:** TEST-010;TEST-021. Reproduced physical failure/revive: saved Life 5->4->3 while HUD cache remained 4. Counter=23 fixture reproduced speed=300 vs cap=18; not a natural max-speed run.

## FEAT-010 — Distance and speed progression

**Purpose/status:** Measure run progress. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Advancing Running PlayerLoop. loadingComplete; !pause; isPlaying; life>0; AutoRun; player.z>0.

**Authoritative ownership:** D3GameController.UpdatePerDistance/countAddSpeed/distanceCheck. [D3GameController.cs:164](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameController.cs#L164). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** distance += speed*deltaTime. Production starter=7; +0.5 each 300 distance; cap=18. distanceCheck resets to 0 at a threshold (overshoot discarded). Cadence independent of root Animator speed

**Persistence and economy:** Distance/count increments are run-only; best persisted separately. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show integer distance and active target; no Ready/Paused accrual; preserve intended progress across resume/revive

**Verification/limits:** TEST-006;TEST-008;TEST-011. Ready/pause/start exercised; natural run to speed cap not run. Revival cap defect belongs FEAT-009.

## FEAT-011 — Infinity runner

**Purpose/status:** Run without a finite win target. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Menu Infinity -> TitleInfintyRunner PLAY. Saved Life>0 at title; selected index 0..7.

**Authoritative ownership:** GameSceneinfintyRunner D3GameAttribute/D3GUIManager/D3GameController. [D3GameAttribute.cs:78](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameAttribute.cs#L78). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** AutoRun=false; no random/specific win goal; UseStartSystem=false; chaser enabled; SceneTitleToload=TitleInfintyRunner

**Persistence and economy:** Common inventory/best; no independent mode wallet. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Offer manual Ready/start and endless results; do not invent finite level rewards

**Verification/limits:** TEST-001;TEST-006;TEST-010. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-012 — No-enemy runner

**Purpose/status:** Run automatically without pursuit. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Menu NoEnemy -> TitleNoEnemy PLAY. Title Life gate; configured route.

**Authoritative ownership:** GameSceneNoEnemy configured attributes/controller. [D3GameController.cs:22](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameController.cs#L22). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** AutoRun=true, no goal, no chaser; otherwise shared mechanics; menu text reflects auto runner

**Persistence and economy:** Common save economy; no separate mode unlock key. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Keep mode distinction and automatic start; shared HUD/actions

**Verification/limits:** TEST-012. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-013 — Three configured level variants

**Purpose/status:** Select/unlock finite routes. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Menu levels -> TitleScene PLAY -> runtime level buttons. EnabledLevelSystem=true; LevelLocked false; LevelID is 1-based; list index ID-1.

**Authoritative ownership:** D3LevelSystemManager.LevelSystenData/CurrentLevel; D3LevelObject.LevelID. [D3LevelObject.cs:32](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Level%20Manager/D3LevelObject.cs#L32). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Three rows only. Initial locks false/true/true. Q random integer [300,600),[600,1200),[1000,1800); AutoRun=true; star targets Q,2Q,4Q; automatic ending only after integer distance>4Q. Chaser V1/V2 on, V3 off

**Persistence and economy:** DemoRunner string JSON Items; IDLevel/LevelLocked/LevelRating/LevelScene; next unlocked on positive rating. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-612;PANEL-613;PANEL-614;PANEL-615`; actions `ACT-0044;ACT-0124;ACT-0266;ACT-0315;ACT-0352;ACT-0432;ACT-0433;ACT-0434;ACT-0510`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show level ID/lock/rating/scene-backed availability; distinguish first target from full route completion

**Verification/limits:** TEST-013;TEST-014;TEST-015;TEST-017. Short real runs and navigation verified; V2/V3 unlocks temporarily fixture-assisted. Full production goals not rerun, never claimed completed.

## FEAT-014 — Stars, completion and next level

**Purpose/status:** Persist ratings and unlock next route. PARTIAL / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Death/stop after goal or automatic >4Q; Win NEW LEVEL. UseRandomScore or UseSpecificScore; positive rating; next button hidden on last row.

**Authoritative ownership:** D3GUIManager.RestartStart/WinGame/NewLevel; D3LevelSystemManager.UpdateData/LoadNewLevel. [D3GUIManager.cs:1404](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GUIManager.cs#L1404). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Win eligibility >=Q, but stars/rating use strict >Q, >2Q, >4Q and rating bands exclude exact boundaries; ratings overwrite rather than max; LoadNewLevel indexes CurrentLevel+1 without its own final bound guard

**Persistence and economy:** Bank Totalcoin+run coin only on WinGame; DemoRunner updated for positive rating; no configured extra star payout. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-047;PANEL-048;PANEL-049;PANEL-050;PANEL-152;PANEL-153;PANEL-154;PANEL-155;PANEL-257;PANEL-258;PANEL-259;PANEL-260;PANEL-312;PANEL-313;PANEL-314;PANEL-315;PANEL-367;PANEL-368;PANEL-369;PANEL-370;PANEL-481;PANEL-482;PANEL-483;PANEL-484;PANEL-585;PANEL-586;PANEL-587;PANEL-588;PANEL-612;PANEL-613;PANEL-614;PANEL-615;PANEL-643;PANEL-644;PANEL-645`; actions `ACT-0024;ACT-0025;ACT-0104;ACT-0105;ACT-0184;ACT-0185;ACT-0215;ACT-0216;ACT-0246;ACT-0247;ACT-0315;ACT-0332;ACT-0333;ACT-0411;ACT-0412;ACT-0432;ACT-0433;ACT-0434;ACT-0446;ACT-0447;ACT-0510`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show earned rating/next availability/end of content and distinguish goal threshold vs automatic stop; boundary and rating decisions required

**Verification/limits:** TEST-017. Results handler exercised with explicit score fixture; no full completion claim. Exact-boundary/rating downgrade/last-handler bounds are source concerns, not deliberately crashed.

## FEAT-015 — Magnet

**Purpose/status:** Attract nearby coins. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Active ItemMagnet collider; optional configured ad reward. Detection gate; active pickup; service gate for rewards.

**Authoritative ownership:** D3Item.ItemGet; D3Controller.Magnet/timeMagnet; D3Magnet.OnTriggerEnter. [D3Controller.cs:1369](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L1369). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Refreshes timer to pickup duration + character CurrentAddMagnetTime; stops old named coroutine; enables magnet collider/prop and IsMagnet animator layer; coins lerp toward target then HitCoin

**Persistence and economy:** Pickup consumed in run; no inventory key; upgrade key Player(n)MagnetTime. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Display remaining magnet time and upgraded duration; indicate refresh behavior and pause-timer issue

**Verification/limits:** TEST-016;TEST-019. ItemGet/expiry fixtures verified; physical attraction reach not independently measured; timer continued in pause.

## FEAT-016 — Double-jump pickup

**Purpose/status:** Enable an airborne second jump. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** ItemJump collider or optional ad reward. Normal jump; not sprint; active timer.

**Authoritative ownership:** D3Controller.JumpDouble/timeJump/jumpSecond. [D3Controller.cs:1432](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L1432). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Pickup sets isDoubleJump and duration; second jump adds jumpValue*1.6; timer refresh, then disables; no jump-duration purchase among five upgrades

**Persistence and economy:** Run-only effect; no JumpTime upgrade key. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show temporary double-jump ability and timer; no permanent double-jump upgrade button

**Verification/limits:** TEST-016. Activation/expiry fixture checked; actual second jump input/motion not separately verified.

## FEAT-017 — Coin multiplier

**Purpose/status:** Increase pickup currency yield. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** ItemMultiply collider or optional ad reward. Active pickup; !deleyDetect.

**Authoritative ownership:** D3Controller.Multiply/timeMultiply; D3Item.HitCoin; attributes.multiplyValue. [D3Item.cs:134](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Item.cs#L134). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Timer is raw duration; character CurrentAddMultiplyTime adds to itemEffectValue (multiplier strength), despite upgrade label Time. Coin scoreAdd is multiplied, distance is not. Refresh replaces timer

**Persistence and economy:** Run coin accumulation; upgrade Player(n)MultiplyTime float. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Display actual coin multiplier and timer separately; resolve misleading time label before new UI wording

**Verification/limits:** TEST-016. Pool ItemGet activation/expiry checked; upgraded multiplier numeric yield is source-only.

## FEAT-018 — Saved lives versus run health

**Purpose/status:** Fund run availability and revives. PARTIAL / PLAYER_REACHABLE / FAILED.

**Entry and gates:** Title Life gate, shop/reward topups, result and SAVE ME. First title grants lifeInitial=3 once; start requires cached title Life>0; run life starts at 1.

**Authoritative ownership:** D3GameData.Life; D3TitleCharacter.FirstTime/Life; attributes.life/lifeSave. [D3GUIManager.cs:1596](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GUIManager.cs#L1596). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** No regeneration clock/energy capacity found. NoWinGame decrements Life when >0, then Save Me decrements again. Heart is saved lives/revive inventory, not a hit-point meter. Direct game-scene loading bypasses title gate

**Persistence and economy:** Life int default0; FirstTime int0->1 with title initial3; grants/purchases add without cap; cached lifeSave may disagree after revive. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-041;PANEL-042;PANEL-043;PANEL-044;PANEL-045;PANEL-114;PANEL-116;PANEL-146;PANEL-147;PANEL-148;PANEL-149;PANEL-150;PANEL-219;PANEL-221;PANEL-251;PANEL-252;PANEL-253;PANEL-254;PANEL-255;PANEL-306;PANEL-307;PANEL-308;PANEL-309;PANEL-310;PANEL-361;PANEL-362;PANEL-363;PANEL-364;PANEL-365;PANEL-434;PANEL-436;PANEL-475;PANEL-476;PANEL-477;PANEL-478;PANEL-479;PANEL-547;PANEL-549;PANEL-579;PANEL-580;PANEL-581;PANEL-582;PANEL-583;PANEL-637;PANEL-638;PANEL-639;PANEL-640;PANEL-641`; actions `ACT-0022;ACT-0023;ACT-0044;ACT-0084;ACT-0091;ACT-0092;ACT-0102;ACT-0103;ACT-0124;ACT-0164;ACT-0171;ACT-0172;ACT-0182;ACT-0183;ACT-0213;ACT-0214;ACT-0244;ACT-0245;ACT-0266;ACT-0306;ACT-0313;ACT-0314;ACT-0330;ACT-0331;ACT-0352;ACT-0391;ACT-0398;ACT-0399;ACT-0409;ACT-0410;ACT-0444;ACT-0445`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Heart label/count and top-up/revive affordance must reflect saved inventory and current stale-cache limitation; do not promise daily/energy regeneration

**Verification/limits:** TEST-005;TEST-010;TEST-018. Actual fixture result sequence demonstrated double debit and stale HUD; owner values restored privately.

## FEAT-019 — Free life and top-up route

**Purpose/status:** Recover ability to play without ads. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Life/board plus -> OpenNoLifeWindow; no-ad fallback Shop; Items tab. Title EnableRewardedADOnScene=false, shop initialized.

**Authoritative ownership:** D3ListItemShop.BuyOrSelectItem; D3TitleCharacter.OpenNoLifeWindow. [D3ListItemShop.cs:346](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Shop/D3ListItemShop.cs#L346). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Life Free is virtual price0 quantity1, repeatable with no timer/cap. No-life PLAY opens shop. Heart and rocket-counter plus share OpenNoLifeWindow; coin display has no plus action in scanned title

**Persistence and economy:** Life increments; Coin unchanged for free row; no daily key. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-078;PANEL-083;PANEL-085;PANEL-088;PANEL-089;PANEL-101;PANEL-102;PANEL-103;PANEL-114;PANEL-116;PANEL-117;PANEL-183;PANEL-188;PANEL-190;PANEL-193;PANEL-194;PANEL-206;PANEL-207;PANEL-208;PANEL-219;PANEL-221;PANEL-222;PANEL-398;PANEL-403;PANEL-405;PANEL-408;PANEL-409;PANEL-421;PANEL-422;PANEL-423;PANEL-434;PANEL-436;PANEL-437;PANEL-445;PANEL-511;PANEL-516;PANEL-518;PANEL-521;PANEL-522;PANEL-534;PANEL-535;PANEL-536;PANEL-547;PANEL-549;PANEL-550;PANEL-682;PANEL-683;PANEL-689;PANEL-690;PANEL-710;PANEL-711;PANEL-718;PANEL-719`; actions `ACT-0046;ACT-0053;ACT-0056;ACT-0057;ACT-0058;ACT-0064;ACT-0069;ACT-0070;ACT-0084;ACT-0088;ACT-0091;ACT-0092;ACT-0126;ACT-0133;ACT-0136;ACT-0137;ACT-0138;ACT-0144;ACT-0149;ACT-0150;ACT-0164;ACT-0168;ACT-0171;ACT-0172;ACT-0268;ACT-0275;ACT-0278;ACT-0279;ACT-0280;ACT-0286;ACT-0291;ACT-0292;ACT-0306;ACT-0310;ACT-0313;ACT-0314;ACT-0354;ACT-0360;ACT-0363;ACT-0364;ACT-0365;ACT-0371;ACT-0376;ACT-0377;ACT-0391;ACT-0395;ACT-0398;ACT-0399;ACT-0483;ACT-0491;ACT-0509;ACT-0518;ACT-0556`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Offer accurate free claim and coin-priced top-ups; distinguish Life inventory from board-use inventory

**Verification/limits:** TEST-004;TEST-005. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-020 — Santa and retained eight-slot roster

**Purpose/status:** Use/preview selected playable character. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Shop Hero tab and Hero preview; selected index saved. IDs0..7 retained; controller loads prefab by index, not ownership check.

**Authoritative ownership:** D3ShopCharacter.ListItemShop/selectPlayer/InstantiatePlayerCam; game.playerPref. [D3ShopCharacter.cs:160](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Shop/D3ShopCharacter.cs#L160). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** ID0 Santa; ID1 Sofia; ID2 Maria; ID3 Brad; ID4 Ross; ID5 Mark; IDs6 Karen and7 Peter real-money rows. Gameplay lists exactly eight; legacy Karl and New Character prefabs are not additional active slots

**Persistence and economy:** SelectPlayer int default0; ownership Name+ID int default0; Karl0->Santa0 migration; neutral Player(1) upgrade namespace retained. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-002;PANEL-003;PANEL-004;PANEL-006;PANEL-007;PANEL-008;PANEL-011;PANEL-012;PANEL-013;PANEL-015;PANEL-016;PANEL-017;PANEL-039;PANEL-051;PANEL-053;PANEL-054;PANEL-055;PANEL-075;PANEL-076;PANEL-077;PANEL-078;PANEL-083;PANEL-085;PANEL-088;PANEL-089;PANEL-095;PANEL-096;PANEL-097;PANEL-101;PANEL-102;PANEL-103;PANEL-104;PANEL-106;PANEL-107;PANEL-108;PANEL-117;PANEL-144;PANEL-156;PANEL-158;PANEL-159;PANEL-160;PANEL-180;PANEL-181;PANEL-182;PANEL-183;PANEL-188;PANEL-190;PANEL-193;PANEL-194;PANEL-200;PANEL-201;PANEL-202;PANEL-206;PANEL-207;PANEL-208;PANEL-209;PANEL-211;PANEL-212;PANEL-213;PANEL-222;PANEL-249;PANEL-261;PANEL-263;PANEL-264;PANEL-265;PANEL-304;PANEL-316;PANEL-318;PANEL-319;PANEL-320;PANEL-359;PANEL-371;PANEL-373;PANEL-374;PANEL-375;PANEL-395;PANEL-396;PANEL-397;PANEL-398;PANEL-403;PANEL-405;PANEL-408;PANEL-409;PANEL-415;PANEL-416;PANEL-417;PANEL-421;PANEL-422;PANEL-423;PANEL-424;PANEL-426;PANEL-427;PANEL-428;PANEL-437;PANEL-445;PANEL-449;PANEL-450;PANEL-451;PANEL-473;PANEL-485;PANEL-487;PANEL-488;PANEL-489;PANEL-508;PANEL-509;PANEL-510;PANEL-511;PANEL-516;PANEL-518;PANEL-521;PANEL-522;PANEL-528;PANEL-529;PANEL-530;PANEL-534;PANEL-535;PANEL-536;PANEL-537;PANEL-539;PANEL-540;PANEL-541;PANEL-550;PANEL-577;PANEL-589;PANEL-591;PANEL-592;PANEL-593;PANEL-635;PANEL-646;PANEL-648;PANEL-649;PANEL-650;PANEL-668;PANEL-669;PANEL-682;PANEL-683;PANEL-689;PANEL-690;PANEL-696;PANEL-697;PANEL-710;PANEL-711;PANEL-718;PANEL-719`; actions `ACT-0018;ACT-0026;ACT-0037;ACT-0038;ACT-0045;ACT-0046;ACT-0053;ACT-0056;ACT-0057;ACT-0058;ACT-0064;ACT-0065;ACT-0066;ACT-0069;ACT-0070;ACT-0071;ACT-0082;ACT-0083;ACT-0088;ACT-0098;ACT-0106;ACT-0117;ACT-0118;ACT-0125;ACT-0126;ACT-0133;ACT-0136;ACT-0137;ACT-0138;ACT-0144;ACT-0145;ACT-0146;ACT-0149;ACT-0150;ACT-0151;ACT-0162;ACT-0163;ACT-0168;ACT-0178;ACT-0186;ACT-0197;ACT-0198;ACT-0209;ACT-0217;ACT-0228;ACT-0229;ACT-0240;ACT-0248;ACT-0259;ACT-0260;ACT-0267;ACT-0268;ACT-0275;ACT-0278;ACT-0279;ACT-0280;ACT-0286;ACT-0287;ACT-0288;ACT-0291;ACT-0292;ACT-0293;ACT-0304;ACT-0305;ACT-0310;ACT-0326;ACT-0334;ACT-0345;ACT-0346;ACT-0353;ACT-0354;ACT-0360;ACT-0363;ACT-0364;ACT-0365;ACT-0371;ACT-0372;ACT-0373;ACT-0376;ACT-0377;ACT-0378;ACT-0389;ACT-0390;ACT-0395;ACT-0405;ACT-0413;ACT-0424;ACT-0425;ACT-0440;ACT-0448;ACT-0459;ACT-0460;ACT-0471;ACT-0483;ACT-0484;ACT-0491;ACT-0497;ACT-0509;ACT-0518;ACT-0519;ACT-0525;ACT-0531;ACT-0537;ACT-0543;ACT-0549;ACT-0555;ACT-0556`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Roster UI must bind current list/ownership/equipped index; owner must decide whether retaining seven legacy selectable characters fits future Santa UI

**Verification/limits:** TEST-003;TEST-004. Santa preview/owned state verified; separate extra roster-selection attempt did not complete, so other models not claimed runtime-tested.

## FEAT-021 — Character buy/select

**Purpose/status:** Unlock/equip configured characters. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Runtime item Button.onClick AddListener. VirtualMoney; enough title.coin; Item.Unlocked cached from Name+ID.

**Authoritative ownership:** D3ListItemShop.Item/BuyOrSelectItem. [D3ListItemShop.cs:400](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Shop/D3ListItemShop.cs#L400). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Locked virtual row buys at price and then selects in same handler; owned unselected SELECT; selected IN USE disables; zero-price rows still require ownership claim. Santa0 and Sofia1=0; Maria2/Brad3=5000; Ross4/Mark5=10000

**Persistence and economy:** Coin debited int price; ownership Name+ID=1; SelectPlayer index; no explicit PlayerPrefs.Save in virtual path. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-078;PANEL-083;PANEL-085;PANEL-088;PANEL-089;PANEL-095;PANEL-096;PANEL-097;PANEL-101;PANEL-102;PANEL-103;PANEL-117;PANEL-183;PANEL-188;PANEL-190;PANEL-193;PANEL-194;PANEL-200;PANEL-201;PANEL-202;PANEL-206;PANEL-207;PANEL-208;PANEL-222;PANEL-398;PANEL-403;PANEL-405;PANEL-408;PANEL-409;PANEL-415;PANEL-416;PANEL-417;PANEL-421;PANEL-422;PANEL-423;PANEL-437;PANEL-445;PANEL-511;PANEL-516;PANEL-518;PANEL-521;PANEL-522;PANEL-528;PANEL-529;PANEL-530;PANEL-534;PANEL-535;PANEL-536;PANEL-550;PANEL-668;PANEL-669;PANEL-682;PANEL-683;PANEL-689;PANEL-690;PANEL-696;PANEL-697;PANEL-710;PANEL-711;PANEL-718;PANEL-719`; actions `ACT-0046;ACT-0053;ACT-0056;ACT-0057;ACT-0058;ACT-0064;ACT-0065;ACT-0066;ACT-0069;ACT-0070;ACT-0088;ACT-0126;ACT-0133;ACT-0136;ACT-0137;ACT-0138;ACT-0144;ACT-0145;ACT-0146;ACT-0149;ACT-0150;ACT-0168;ACT-0268;ACT-0275;ACT-0278;ACT-0279;ACT-0280;ACT-0286;ACT-0287;ACT-0288;ACT-0291;ACT-0292;ACT-0310;ACT-0354;ACT-0360;ACT-0363;ACT-0364;ACT-0365;ACT-0371;ACT-0372;ACT-0373;ACT-0376;ACT-0377;ACT-0395;ACT-0471;ACT-0483;ACT-0491;ACT-0497;ACT-0509;ACT-0518;ACT-0519;ACT-0525;ACT-0531;ACT-0537;ACT-0543;ACT-0549;ACT-0555;ACT-0556`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** States locked/affordable/insufficient/owned/equipped; display configured virtual price; no automatic paid entitlement simulation

**Verification/limits:** Source/config search only; no runtime test claimed. Source and runtime listener inspected; no successful alternate-character buy/select input test claimed.

## FEAT-022 — Board cosmetics and consumable purchases

**Purpose/status:** Choose board appearance and replenish uses. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Shop board/items tabs. Sufficient coins for virtual purchase; named cosmetic ownership; IAP gate for real-money rows.

**Authoritative ownership:** D3ItemShop; D3ListItemShop.BuyOrSelectItem; selectHoverBoardr. [D3ListItemShop.cs:281](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Shop/D3ListItemShop.cs#L281). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Ten cosmetics: six virtual and four real-money; same ActivateHoverboard protection behavior, no per-board speed stats in controller. Consumable Hoverboard Key qty1 costs2000; Life qty3 costs2000. Complete per-title catalog CSV includes 23/24-row differences

**Persistence and economy:** HoveBoard count separate from cosmetic ownership Name+ID and selectHoverBoardr int0. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-078;PANEL-083;PANEL-085;PANEL-088;PANEL-089;PANEL-098;PANEL-099;PANEL-100;PANEL-101;PANEL-102;PANEL-103;PANEL-117;PANEL-183;PANEL-188;PANEL-190;PANEL-193;PANEL-194;PANEL-203;PANEL-204;PANEL-205;PANEL-206;PANEL-207;PANEL-208;PANEL-222;PANEL-398;PANEL-403;PANEL-405;PANEL-408;PANEL-409;PANEL-418;PANEL-419;PANEL-420;PANEL-421;PANEL-422;PANEL-423;PANEL-437;PANEL-445;PANEL-511;PANEL-516;PANEL-518;PANEL-521;PANEL-522;PANEL-531;PANEL-532;PANEL-533;PANEL-534;PANEL-535;PANEL-536;PANEL-550;PANEL-675;PANEL-676;PANEL-682;PANEL-683;PANEL-689;PANEL-690;PANEL-703;PANEL-704;PANEL-710;PANEL-711;PANEL-718;PANEL-719`; actions `ACT-0046;ACT-0053;ACT-0056;ACT-0057;ACT-0058;ACT-0064;ACT-0067;ACT-0068;ACT-0069;ACT-0070;ACT-0088;ACT-0126;ACT-0133;ACT-0136;ACT-0137;ACT-0138;ACT-0144;ACT-0147;ACT-0148;ACT-0149;ACT-0150;ACT-0168;ACT-0268;ACT-0275;ACT-0278;ACT-0279;ACT-0280;ACT-0286;ACT-0289;ACT-0290;ACT-0291;ACT-0292;ACT-0310;ACT-0354;ACT-0360;ACT-0363;ACT-0364;ACT-0365;ACT-0371;ACT-0374;ACT-0375;ACT-0376;ACT-0377;ACT-0395;ACT-0477;ACT-0483;ACT-0491;ACT-0503;ACT-0509;ACT-0518;ACT-0556`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Separate cosmetic buy/equip from board-use stock; show exact per-title row data and service availability

**Verification/limits:** TEST-004. Board-use consumable purchase verified; cosmetic selection/paid variants source-only; extra selection input attempt did not complete.

## FEAT-023 — Consume and activate hoverboard

**Purpose/status:** Absorb an obstacle hit. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Rocket-looking HUD button. HoveBoard>=1; UI disables when board/sprint/special/empty.

**Authoritative ownership:** D3GUIManager.ActivateHoverBoard; D3Controller.ActivateHoverboard/DisebleHoverboard. [D3GUIManager.cs:1114](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GUIManager.cs#L1114). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Subtracts one use then activates selected HoverBoardList object and board animation state. No expiry timer: cleared by obstacle, death or other equipment transitions; no separate activation cooldown

**Persistence and economy:** HoveBoard int decremented and cache reloaded; selectHoverBoardr chooses cosmetic. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `ACT-0015;ACT-0095;ACT-0175;ACT-0206;ACT-0237;ACT-0323;ACT-0402;ACT-0437`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Call this a board activation/use, not a rocket purchase; distinguish equipped cosmetic, active board and remaining uses

**Verification/limits:** TEST-009. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-024 — Sprint upgrade

**Purpose/status:** Spend coins on sprint/bike duration. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Title Hero or paused-game Hero upgrade row. Selected character; enough coins; button max gate; callbacks themselves do not recheck cap.

**Authoritative ownership:** D3HeroController.BuySprintTime; D3GUIManager.BuySprintTime; D3Controller.AddSprintTimeVoid. [D3Controller.cs:235](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L235). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Santa starts at0, cap10, initial price200. All five paths execute +=2 before comparison then another +=2 below cap (typical gain4), clamping only in else; currentPrice *= configured multiplier2. Other characters have configured caps/prices in ROSTER_AND_UPGRADES.csv

**Persistence and economy:** Coin debited current price; <prefabName>SprintTime float and CurrentPriceSprintTime int; no explicit Save in virtual paths. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-004;PANEL-008;PANEL-013;PANEL-017;PANEL-039;PANEL-051;PANEL-053;PANEL-054;PANEL-055;PANEL-056;PANEL-077;PANEL-090;PANEL-104;PANEL-106;PANEL-107;PANEL-108;PANEL-109;PANEL-144;PANEL-156;PANEL-158;PANEL-159;PANEL-160;PANEL-161;PANEL-182;PANEL-195;PANEL-209;PANEL-211;PANEL-212;PANEL-213;PANEL-214;PANEL-249;PANEL-261;PANEL-263;PANEL-264;PANEL-265;PANEL-266;PANEL-304;PANEL-316;PANEL-318;PANEL-319;PANEL-320;PANEL-321;PANEL-359;PANEL-371;PANEL-373;PANEL-374;PANEL-375;PANEL-376;PANEL-397;PANEL-410;PANEL-424;PANEL-426;PANEL-427;PANEL-428;PANEL-429;PANEL-451;PANEL-473;PANEL-485;PANEL-487;PANEL-488;PANEL-489;PANEL-490;PANEL-510;PANEL-523;PANEL-537;PANEL-539;PANEL-540;PANEL-541;PANEL-542;PANEL-577;PANEL-589;PANEL-591;PANEL-592;PANEL-593;PANEL-594;PANEL-635;PANEL-646;PANEL-648;PANEL-649;PANEL-650;PANEL-651;PANEL-670;PANEL-677;PANEL-684;PANEL-691;PANEL-698;PANEL-705;PANEL-712;PANEL-720`; actions `ACT-0018;ACT-0026;ACT-0027;ACT-0028;ACT-0037;ACT-0038;ACT-0045;ACT-0059;ACT-0071;ACT-0072;ACT-0073;ACT-0082;ACT-0083;ACT-0098;ACT-0106;ACT-0107;ACT-0108;ACT-0117;ACT-0118;ACT-0125;ACT-0139;ACT-0151;ACT-0152;ACT-0153;ACT-0162;ACT-0163;ACT-0178;ACT-0186;ACT-0187;ACT-0188;ACT-0197;ACT-0198;ACT-0209;ACT-0217;ACT-0218;ACT-0219;ACT-0228;ACT-0229;ACT-0240;ACT-0248;ACT-0249;ACT-0250;ACT-0259;ACT-0260;ACT-0267;ACT-0281;ACT-0293;ACT-0294;ACT-0295;ACT-0304;ACT-0305;ACT-0326;ACT-0334;ACT-0335;ACT-0336;ACT-0345;ACT-0346;ACT-0353;ACT-0366;ACT-0378;ACT-0379;ACT-0380;ACT-0389;ACT-0390;ACT-0405;ACT-0413;ACT-0414;ACT-0415;ACT-0424;ACT-0425;ACT-0440;ACT-0448;ACT-0449;ACT-0450;ACT-0459;ACT-0460;ACT-0466;ACT-0472;ACT-0478;ACT-0484;ACT-0486;ACT-0492;ACT-0498;ACT-0504;ACT-0513;ACT-0520;ACT-0526;ACT-0532;ACT-0538;ACT-0544;ACT-0550`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show current/cap, next configured cost, affordable/insufficient/MAX; sprint/bike duration must match effect, not assumed label

**Verification/limits:** TEST-003. Sprint 0->4 and price200->400 verified via native buy; remaining four share inspected code structure and were not separately purchased. No fixes applied.

## FEAT-025 — Special upgrade

**Purpose/status:** Spend coins on special/jetpack duration. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Title Hero or paused-game Hero upgrade row. Selected character; enough coins; button max gate; callbacks themselves do not recheck cap.

**Authoritative ownership:** D3HeroController.BuySpecialTime; D3GUIManager.BuySpecialTime; D3Controller.AddSpecialTimeVoid. [D3Controller.cs:252](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L252). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Santa starts at0, cap10, initial price350. All five paths execute +=2 before comparison then another +=2 below cap (typical gain4), clamping only in else; currentPrice *= configured multiplier2. Other characters have configured caps/prices in ROSTER_AND_UPGRADES.csv

**Persistence and economy:** Coin debited current price; <prefabName>SpecialTime float and CurrentPriceSpecialTime int; no explicit Save in virtual paths. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-004;PANEL-008;PANEL-013;PANEL-017;PANEL-039;PANEL-051;PANEL-053;PANEL-054;PANEL-055;PANEL-057;PANEL-077;PANEL-091;PANEL-104;PANEL-106;PANEL-107;PANEL-108;PANEL-110;PANEL-144;PANEL-156;PANEL-158;PANEL-159;PANEL-160;PANEL-162;PANEL-182;PANEL-196;PANEL-209;PANEL-211;PANEL-212;PANEL-213;PANEL-215;PANEL-249;PANEL-261;PANEL-263;PANEL-264;PANEL-265;PANEL-267;PANEL-304;PANEL-316;PANEL-318;PANEL-319;PANEL-320;PANEL-322;PANEL-359;PANEL-371;PANEL-373;PANEL-374;PANEL-375;PANEL-377;PANEL-397;PANEL-411;PANEL-424;PANEL-426;PANEL-427;PANEL-428;PANEL-430;PANEL-451;PANEL-473;PANEL-485;PANEL-487;PANEL-488;PANEL-489;PANEL-491;PANEL-510;PANEL-524;PANEL-537;PANEL-539;PANEL-540;PANEL-541;PANEL-543;PANEL-577;PANEL-589;PANEL-591;PANEL-592;PANEL-593;PANEL-595;PANEL-635;PANEL-646;PANEL-648;PANEL-649;PANEL-650;PANEL-652;PANEL-671;PANEL-678;PANEL-685;PANEL-692;PANEL-699;PANEL-706;PANEL-713;PANEL-721`; actions `ACT-0018;ACT-0026;ACT-0029;ACT-0030;ACT-0037;ACT-0038;ACT-0045;ACT-0060;ACT-0071;ACT-0074;ACT-0075;ACT-0082;ACT-0083;ACT-0098;ACT-0106;ACT-0109;ACT-0110;ACT-0117;ACT-0118;ACT-0125;ACT-0140;ACT-0151;ACT-0154;ACT-0155;ACT-0162;ACT-0163;ACT-0178;ACT-0186;ACT-0189;ACT-0190;ACT-0197;ACT-0198;ACT-0209;ACT-0217;ACT-0220;ACT-0221;ACT-0228;ACT-0229;ACT-0240;ACT-0248;ACT-0251;ACT-0252;ACT-0259;ACT-0260;ACT-0267;ACT-0282;ACT-0293;ACT-0296;ACT-0297;ACT-0304;ACT-0305;ACT-0326;ACT-0334;ACT-0337;ACT-0338;ACT-0345;ACT-0346;ACT-0353;ACT-0367;ACT-0378;ACT-0381;ACT-0382;ACT-0389;ACT-0390;ACT-0405;ACT-0413;ACT-0416;ACT-0417;ACT-0424;ACT-0425;ACT-0440;ACT-0448;ACT-0451;ACT-0452;ACT-0459;ACT-0460;ACT-0467;ACT-0473;ACT-0479;ACT-0484;ACT-0487;ACT-0493;ACT-0499;ACT-0505;ACT-0514;ACT-0521;ACT-0527;ACT-0533;ACT-0539;ACT-0545;ACT-0551`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show current/cap, next configured cost, affordable/insufficient/MAX; special/jetpack duration must match effect, not assumed label

**Verification/limits:** Source/config search only; no runtime test claimed. Sprint 0->4 and price200->400 verified via native buy; remaining four share inspected code structure and were not separately purchased. No fixes applied.

## FEAT-026 — Multiply upgrade

**Purpose/status:** Spend coins on multiplier value, despite Time label. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Title Hero or paused-game Hero upgrade row. Selected character; enough coins; button max gate; callbacks themselves do not recheck cap.

**Authoritative ownership:** D3HeroController.BuyMultiplyTime; D3GUIManager.BuyMultiplyTime; D3Controller.AddMultiplyTimeVoid. [D3Controller.cs:267](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L267). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Santa starts at0, cap10, initial price350. All five paths execute +=2 before comparison then another +=2 below cap (typical gain4), clamping only in else; currentPrice *= configured multiplier2. Other characters have configured caps/prices in ROSTER_AND_UPGRADES.csv

**Persistence and economy:** Coin debited current price; <prefabName>MultiplyTime float and CurrentPriceMultiplyTime int; no explicit Save in virtual paths. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-004;PANEL-008;PANEL-013;PANEL-017;PANEL-039;PANEL-051;PANEL-053;PANEL-054;PANEL-055;PANEL-058;PANEL-077;PANEL-092;PANEL-104;PANEL-106;PANEL-107;PANEL-108;PANEL-111;PANEL-144;PANEL-156;PANEL-158;PANEL-159;PANEL-160;PANEL-163;PANEL-182;PANEL-197;PANEL-209;PANEL-211;PANEL-212;PANEL-213;PANEL-216;PANEL-249;PANEL-261;PANEL-263;PANEL-264;PANEL-265;PANEL-268;PANEL-304;PANEL-316;PANEL-318;PANEL-319;PANEL-320;PANEL-323;PANEL-359;PANEL-371;PANEL-373;PANEL-374;PANEL-375;PANEL-378;PANEL-397;PANEL-412;PANEL-424;PANEL-426;PANEL-427;PANEL-428;PANEL-431;PANEL-451;PANEL-473;PANEL-485;PANEL-487;PANEL-488;PANEL-489;PANEL-492;PANEL-510;PANEL-525;PANEL-537;PANEL-539;PANEL-540;PANEL-541;PANEL-544;PANEL-577;PANEL-589;PANEL-591;PANEL-592;PANEL-593;PANEL-596;PANEL-635;PANEL-646;PANEL-648;PANEL-649;PANEL-650;PANEL-653;PANEL-672;PANEL-679;PANEL-686;PANEL-693;PANEL-700;PANEL-707;PANEL-714;PANEL-722`; actions `ACT-0018;ACT-0026;ACT-0031;ACT-0032;ACT-0037;ACT-0038;ACT-0045;ACT-0061;ACT-0071;ACT-0076;ACT-0077;ACT-0082;ACT-0083;ACT-0098;ACT-0106;ACT-0111;ACT-0112;ACT-0117;ACT-0118;ACT-0125;ACT-0141;ACT-0151;ACT-0156;ACT-0157;ACT-0162;ACT-0163;ACT-0178;ACT-0186;ACT-0191;ACT-0192;ACT-0197;ACT-0198;ACT-0209;ACT-0217;ACT-0222;ACT-0223;ACT-0228;ACT-0229;ACT-0240;ACT-0248;ACT-0253;ACT-0254;ACT-0259;ACT-0260;ACT-0267;ACT-0283;ACT-0293;ACT-0298;ACT-0299;ACT-0304;ACT-0305;ACT-0326;ACT-0334;ACT-0339;ACT-0340;ACT-0345;ACT-0346;ACT-0353;ACT-0368;ACT-0378;ACT-0383;ACT-0384;ACT-0389;ACT-0390;ACT-0405;ACT-0413;ACT-0418;ACT-0419;ACT-0424;ACT-0425;ACT-0440;ACT-0448;ACT-0453;ACT-0454;ACT-0459;ACT-0460;ACT-0468;ACT-0474;ACT-0480;ACT-0484;ACT-0488;ACT-0494;ACT-0500;ACT-0506;ACT-0515;ACT-0522;ACT-0528;ACT-0534;ACT-0540;ACT-0546;ACT-0552`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show current/cap, next configured cost, affordable/insufficient/MAX; multiplier value, despite Time label must match effect, not assumed label

**Verification/limits:** Source/config search only; no runtime test claimed. Sprint 0->4 and price200->400 verified via native buy; remaining four share inspected code structure and were not separately purchased. No fixes applied.

## FEAT-027 — Magnet upgrade

**Purpose/status:** Spend coins on magnet duration. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Title Hero or paused-game Hero upgrade row. Selected character; enough coins; button max gate; callbacks themselves do not recheck cap.

**Authoritative ownership:** D3HeroController.BuyMagnetTime; D3GUIManager.BuyMagnetTime; D3Controller.AddMagnetTimeVoid. [D3Controller.cs:282](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L282). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Santa starts at0, cap10, initial price450. All five paths execute +=2 before comparison then another +=2 below cap (typical gain4), clamping only in else; currentPrice *= configured multiplier2. Other characters have configured caps/prices in ROSTER_AND_UPGRADES.csv

**Persistence and economy:** Coin debited current price; <prefabName>MagnetTime float and CurrentPriceMagnetTime int; no explicit Save in virtual paths. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-004;PANEL-008;PANEL-013;PANEL-017;PANEL-039;PANEL-051;PANEL-053;PANEL-054;PANEL-055;PANEL-059;PANEL-077;PANEL-093;PANEL-104;PANEL-106;PANEL-107;PANEL-108;PANEL-112;PANEL-144;PANEL-156;PANEL-158;PANEL-159;PANEL-160;PANEL-164;PANEL-182;PANEL-198;PANEL-209;PANEL-211;PANEL-212;PANEL-213;PANEL-217;PANEL-249;PANEL-261;PANEL-263;PANEL-264;PANEL-265;PANEL-269;PANEL-304;PANEL-316;PANEL-318;PANEL-319;PANEL-320;PANEL-324;PANEL-359;PANEL-371;PANEL-373;PANEL-374;PANEL-375;PANEL-379;PANEL-397;PANEL-413;PANEL-424;PANEL-426;PANEL-427;PANEL-428;PANEL-432;PANEL-451;PANEL-473;PANEL-485;PANEL-487;PANEL-488;PANEL-489;PANEL-493;PANEL-510;PANEL-526;PANEL-537;PANEL-539;PANEL-540;PANEL-541;PANEL-545;PANEL-577;PANEL-589;PANEL-591;PANEL-592;PANEL-593;PANEL-597;PANEL-635;PANEL-646;PANEL-648;PANEL-649;PANEL-650;PANEL-654;PANEL-673;PANEL-680;PANEL-687;PANEL-694;PANEL-701;PANEL-708;PANEL-715;PANEL-723`; actions `ACT-0018;ACT-0026;ACT-0033;ACT-0034;ACT-0037;ACT-0038;ACT-0045;ACT-0062;ACT-0071;ACT-0078;ACT-0079;ACT-0082;ACT-0083;ACT-0098;ACT-0106;ACT-0113;ACT-0114;ACT-0117;ACT-0118;ACT-0125;ACT-0142;ACT-0151;ACT-0158;ACT-0159;ACT-0162;ACT-0163;ACT-0178;ACT-0186;ACT-0193;ACT-0194;ACT-0197;ACT-0198;ACT-0209;ACT-0217;ACT-0224;ACT-0225;ACT-0228;ACT-0229;ACT-0240;ACT-0248;ACT-0255;ACT-0256;ACT-0259;ACT-0260;ACT-0267;ACT-0284;ACT-0293;ACT-0300;ACT-0301;ACT-0304;ACT-0305;ACT-0326;ACT-0334;ACT-0341;ACT-0342;ACT-0345;ACT-0346;ACT-0353;ACT-0369;ACT-0378;ACT-0385;ACT-0386;ACT-0389;ACT-0390;ACT-0405;ACT-0413;ACT-0420;ACT-0421;ACT-0424;ACT-0425;ACT-0440;ACT-0448;ACT-0455;ACT-0456;ACT-0459;ACT-0460;ACT-0469;ACT-0475;ACT-0481;ACT-0484;ACT-0489;ACT-0495;ACT-0501;ACT-0507;ACT-0516;ACT-0523;ACT-0529;ACT-0535;ACT-0541;ACT-0547;ACT-0553`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show current/cap, next configured cost, affordable/insufficient/MAX; magnet duration must match effect, not assumed label

**Verification/limits:** Source/config search only; no runtime test claimed. Sprint 0->4 and price200->400 verified via native buy; remaining four share inspected code structure and were not separately purchased. No fixes applied.

## FEAT-028 — Shield upgrade

**Purpose/status:** Spend coins on shield duration. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Title Hero or paused-game Hero upgrade row. Selected character; enough coins; button max gate; callbacks themselves do not recheck cap.

**Authoritative ownership:** D3HeroController.BuyShieldTime; D3GUIManager.BuyShieldTime; D3Controller.AddShieldTimeVoid. [D3Controller.cs:298](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L298). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Santa starts at0, cap10, initial price500. All five paths execute +=2 before comparison then another +=2 below cap (typical gain4), clamping only in else; currentPrice *= configured multiplier2. Other characters have configured caps/prices in ROSTER_AND_UPGRADES.csv

**Persistence and economy:** Coin debited current price; <prefabName>ShieldTime float and CurrentPriceShieldTime int; no explicit Save in virtual paths. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-004;PANEL-008;PANEL-013;PANEL-017;PANEL-039;PANEL-051;PANEL-053;PANEL-054;PANEL-055;PANEL-060;PANEL-077;PANEL-094;PANEL-104;PANEL-106;PANEL-107;PANEL-108;PANEL-113;PANEL-144;PANEL-156;PANEL-158;PANEL-159;PANEL-160;PANEL-165;PANEL-182;PANEL-199;PANEL-209;PANEL-211;PANEL-212;PANEL-213;PANEL-218;PANEL-249;PANEL-261;PANEL-263;PANEL-264;PANEL-265;PANEL-270;PANEL-304;PANEL-316;PANEL-318;PANEL-319;PANEL-320;PANEL-325;PANEL-359;PANEL-371;PANEL-373;PANEL-374;PANEL-375;PANEL-380;PANEL-397;PANEL-414;PANEL-424;PANEL-426;PANEL-427;PANEL-428;PANEL-433;PANEL-451;PANEL-473;PANEL-485;PANEL-487;PANEL-488;PANEL-489;PANEL-494;PANEL-510;PANEL-527;PANEL-537;PANEL-539;PANEL-540;PANEL-541;PANEL-546;PANEL-577;PANEL-589;PANEL-591;PANEL-592;PANEL-593;PANEL-598;PANEL-635;PANEL-646;PANEL-648;PANEL-649;PANEL-650;PANEL-655;PANEL-674;PANEL-681;PANEL-688;PANEL-695;PANEL-702;PANEL-709;PANEL-716;PANEL-724`; actions `ACT-0018;ACT-0026;ACT-0035;ACT-0036;ACT-0037;ACT-0038;ACT-0045;ACT-0063;ACT-0071;ACT-0080;ACT-0081;ACT-0082;ACT-0083;ACT-0098;ACT-0106;ACT-0115;ACT-0116;ACT-0117;ACT-0118;ACT-0125;ACT-0143;ACT-0151;ACT-0160;ACT-0161;ACT-0162;ACT-0163;ACT-0178;ACT-0186;ACT-0195;ACT-0196;ACT-0197;ACT-0198;ACT-0209;ACT-0217;ACT-0226;ACT-0227;ACT-0228;ACT-0229;ACT-0240;ACT-0248;ACT-0257;ACT-0258;ACT-0259;ACT-0260;ACT-0267;ACT-0285;ACT-0293;ACT-0302;ACT-0303;ACT-0304;ACT-0305;ACT-0326;ACT-0334;ACT-0343;ACT-0344;ACT-0345;ACT-0346;ACT-0353;ACT-0370;ACT-0378;ACT-0387;ACT-0388;ACT-0389;ACT-0390;ACT-0405;ACT-0413;ACT-0422;ACT-0423;ACT-0424;ACT-0425;ACT-0440;ACT-0448;ACT-0457;ACT-0458;ACT-0459;ACT-0460;ACT-0470;ACT-0476;ACT-0482;ACT-0484;ACT-0490;ACT-0496;ACT-0502;ACT-0508;ACT-0517;ACT-0524;ACT-0530;ACT-0536;ACT-0542;ACT-0548;ACT-0554`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show current/cap, next configured cost, affordable/insufficient/MAX; shield duration must match effect, not assumed label

**Verification/limits:** Source/config search only; no runtime test claimed. Sprint 0->4 and price200->400 verified via native buy; remaining four share inspected code structure and were not separately purchased. No fixes applied.

## FEAT-029 — Best score and distinct result panels

**Purpose/status:** See personal record and final outcome. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Run ends -> BestScore if record -> close -> Win or GameOver. Integer distance vs ScoreToWin; record must exceed saved BestScore.

**Authoritative ownership:** D3GUIManager.Gameover/WindowBestScore/CloseWindowBestScore/WinGame/NoWinGame. [D3GUIManager.cs:1351](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GUIManager.cs#L1351). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Record stored before best panel. Endless ScoreToWin=0 can show record before GameOver. Finite Win if >=Q, otherwise GameOver. Preview actor is stripped of movement/controller and uses UI animation states

**Persistence and economy:** BestScore int default0; Win banks run coin; GameOver does not bank run coin. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-024;PANEL-025;PANEL-026;PANEL-027;PANEL-038;PANEL-041;PANEL-042;PANEL-043;PANEL-044;PANEL-045;PANEL-046;PANEL-047;PANEL-048;PANEL-049;PANEL-050;PANEL-064;PANEL-065;PANEL-066;PANEL-067;PANEL-129;PANEL-130;PANEL-131;PANEL-132;PANEL-143;PANEL-146;PANEL-147;PANEL-148;PANEL-149;PANEL-150;PANEL-151;PANEL-152;PANEL-153;PANEL-154;PANEL-155;PANEL-169;PANEL-170;PANEL-171;PANEL-172;PANEL-234;PANEL-235;PANEL-236;PANEL-237;PANEL-248;PANEL-251;PANEL-252;PANEL-253;PANEL-254;PANEL-255;PANEL-256;PANEL-257;PANEL-258;PANEL-259;PANEL-260;PANEL-274;PANEL-275;PANEL-276;PANEL-277;PANEL-289;PANEL-290;PANEL-291;PANEL-292;PANEL-303;PANEL-306;PANEL-307;PANEL-308;PANEL-309;PANEL-310;PANEL-311;PANEL-312;PANEL-313;PANEL-314;PANEL-315;PANEL-329;PANEL-330;PANEL-331;PANEL-332;PANEL-344;PANEL-345;PANEL-346;PANEL-347;PANEL-358;PANEL-361;PANEL-362;PANEL-363;PANEL-364;PANEL-365;PANEL-366;PANEL-367;PANEL-368;PANEL-369;PANEL-370;PANEL-384;PANEL-385;PANEL-386;PANEL-387;PANEL-458;PANEL-459;PANEL-460;PANEL-461;PANEL-472;PANEL-475;PANEL-476;PANEL-477;PANEL-478;PANEL-479;PANEL-480;PANEL-481;PANEL-482;PANEL-483;PANEL-484;PANEL-498;PANEL-499;PANEL-500;PANEL-501;PANEL-562;PANEL-563;PANEL-564;PANEL-565;PANEL-576;PANEL-579;PANEL-580;PANEL-581;PANEL-582;PANEL-583;PANEL-584;PANEL-585;PANEL-586;PANEL-587;PANEL-588;PANEL-602;PANEL-603;PANEL-604;PANEL-605;PANEL-621;PANEL-622;PANEL-623;PANEL-624;PANEL-634;PANEL-637;PANEL-638;PANEL-639;PANEL-640;PANEL-641;PANEL-642;PANEL-643;PANEL-644;PANEL-645;PANEL-659;PANEL-660;PANEL-661;PANEL-662`; actions `ACT-0022;ACT-0024;ACT-0025;ACT-0043;ACT-0102;ACT-0104;ACT-0105;ACT-0123;ACT-0182;ACT-0184;ACT-0185;ACT-0203;ACT-0213;ACT-0215;ACT-0216;ACT-0234;ACT-0244;ACT-0246;ACT-0247;ACT-0265;ACT-0330;ACT-0332;ACT-0333;ACT-0351;ACT-0409;ACT-0411;ACT-0412;ACT-0430;ACT-0444;ACT-0446;ACT-0447;ACT-0465`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Preserve record interstitial and subsequent outcome as separate states/actions; show current-run coins, distance, best and relevant next/revive actions

**Verification/limits:** TEST-017;TEST-023. Best/GameOver from fixture collision; GameOver cached best remained0 after record4. Win handler/banking from explicit state fixture, not natural completion or settled Win visual acceptance.

## FEAT-030 — Music/SFX volume

**Purpose/status:** Adjust and save sound levels. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Title Settings or Pause Settings; volume sliders; ACCEPT or close. Sound manager/audio sources and slider references.

**Authoritative ownership:** D3SoundManager.musicVolume/SFXVolume; GUI slider callbacks. [D3SoundManager.cs:81](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3SoundManager.cs#L81). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Two float sliders; update runtime AudioSource volumes immediately. ACCEPT writes prefs. Close without save does not restore prior live volumes; next load reads last saved. No mute/vibration/quality/language backend found

**Persistence and economy:** FirstLaunch int0 -> volumes1 and FirstLaunch1; musicVolume/SFXVolume floats; explicit Save not called in OnAudioDataUpdated. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-002;PANEL-003;PANEL-006;PANEL-007;PANEL-011;PANEL-012;PANEL-015;PANEL-016;PANEL-040;PANEL-061;PANEL-062;PANEL-063;PANEL-075;PANEL-076;PANEL-079;PANEL-080;PANEL-081;PANEL-082;PANEL-145;PANEL-166;PANEL-167;PANEL-168;PANEL-180;PANEL-181;PANEL-184;PANEL-185;PANEL-186;PANEL-187;PANEL-250;PANEL-271;PANEL-272;PANEL-273;PANEL-305;PANEL-326;PANEL-327;PANEL-328;PANEL-360;PANEL-381;PANEL-382;PANEL-383;PANEL-395;PANEL-396;PANEL-399;PANEL-400;PANEL-401;PANEL-402;PANEL-449;PANEL-450;PANEL-474;PANEL-495;PANEL-496;PANEL-497;PANEL-508;PANEL-509;PANEL-512;PANEL-513;PANEL-514;PANEL-515;PANEL-578;PANEL-599;PANEL-600;PANEL-601;PANEL-636;PANEL-656;PANEL-657;PANEL-658`; actions `ACT-0020;ACT-0039;ACT-0040;ACT-0041;ACT-0042;ACT-0047;ACT-0049;ACT-0050;ACT-0051;ACT-0052;ACT-0100;ACT-0119;ACT-0120;ACT-0121;ACT-0122;ACT-0127;ACT-0129;ACT-0130;ACT-0131;ACT-0132;ACT-0180;ACT-0199;ACT-0200;ACT-0201;ACT-0202;ACT-0211;ACT-0230;ACT-0231;ACT-0232;ACT-0233;ACT-0242;ACT-0261;ACT-0262;ACT-0263;ACT-0264;ACT-0269;ACT-0271;ACT-0272;ACT-0273;ACT-0274;ACT-0328;ACT-0347;ACT-0348;ACT-0349;ACT-0350;ACT-0355;ACT-0356;ACT-0357;ACT-0358;ACT-0359;ACT-0407;ACT-0426;ACT-0427;ACT-0428;ACT-0429;ACT-0442;ACT-0461;ACT-0462;ACT-0463;ACT-0464`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show separate music/SFX values and clear accept/cancel semantics; existing close behavior needs a decision

**Verification/limits:** TEST-002. Title slider/accept verified with known fixture values; cancellation semantics source-inspected, audible quality not assessed.

## FEAT-031 — Local progress ownership and first-run defaults

**Purpose/status:** Retain economy, upgrades and levels. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Authoritative PlayerPrefs reads/writes listed in SAVE_KEY_REGISTER.csv. Product/company namespace; typed key existence; prefab names and catalog IDs.

**Authoritative ownership:** D3GameData; D3Controller.LoadData/SaveData; D3LevelSystemManager. [D3GameData.cs:5](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L5). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** No central transaction/save service. PlayerPrefs.Set* writes cache; most virtual/reward/level paths rely on later Unity flush; IAP/migration explicitly Save. Character first-load Editor branch calls SaveAssets/Refresh; audit seeded upgrade defaults to avoid it

**Persistence and economy:** Int wallet/inventory/ownership; float upgrades/settings; string DemoRunner JSON. No checksum/encryption/cloud save/data-version schema in first-party code. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Bind to authoritative state owners and refresh after transactions; distinguish runtime run data from persisted balances; no player reset UI exists

**Verification/limits:** TEST-018. First title life initialization tested; raw/type restoration checked. Character upgrade first-launch asset-saving branch source-only by design.

## FEAT-032 — Legacy ownership and explicit Windows import

**Purpose/status:** Retain previous saves across character/product rename. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Runtime BeforeSceneLoad; explicit Editor menu import only. Missing Santa0 plus present Karl0; invalid selection outside0..7; Windows Editor import target company/product guard.

**Authoritative ownership:** SantaSaveCompatibility.MigrateLegacyPreferences; SantaEditorPreferences.CopyMissingValues. [SantaSaveCompatibility.cs:11](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/Runner/Scripts/SantaSaveCompatibility.cs#L11). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Runtime copies Karl0 to missing Santa0, preserves existing destination, clamps only invalid selection, saves only on change. Windows legacy registry copying is explicit menu action, raw type/bytes copied only for missing destinations; no automatic reset-undo hook

**Persistence and economy:** Ownership key migration; neutral Player(1) upgrade keys unchanged; Editor namespace legacy SheruKiAseiTesi -> Santa Endless Runner. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** No player-facing migration/reset screen implied; preserve existing data and isolate future reset behavior from explicit legacy import

**Verification/limits:** TEST-020. Runtime key migration tested on isolated cache; Windows raw import source-reviewed, not invoked on owner legacy namespace.

## FEAT-033 — Shield/immortality

**Purpose/status:** Temporarily ignore obstacle damage. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** ItemShield collider; revive ActivateImmortality; optional ad reward. Active pickup; detection gate; protection state.

**Authoritative ownership:** D3Controller.ItemImmortality/_ImmortalityTime/IsImmortality; D3Item.ItemShield. [D3Controller.cs:1399](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L1399). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Shield timer = pickup.duration + CurrentAddShieldTime; replaces existing timer, effect active until <=0; revive grants its own configured time. It does not activate a hoverboard or consume board inventory

**Persistence and economy:** Run-only; shield-duration upgrade persisted separately. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Separate shield timer, revive grace and board-hit protection; do not merge their counts

**Verification/limits:** TEST-016;TEST-010. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-034 — Sprint/hover-bike elevated route

**Purpose/status:** Travel rapidly on timed bike/rocket pickup. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** ItemSprint collider. Not already isSprint; transition disables control and pauses run.

**Authoritative ownership:** D3Controller.Sprint/CancelSprint/timeSprint; pattern rocket lanes; HoverBike. [D3Controller.cs:1302](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L1302). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** speed=itemEffectValue; time=duration+Sprint upgrade; transition to configured rocket Y=5.8 over1 s; board disabled; elevated item pattern shown; timer decrements even while paused. Exit restores starter plus speedAdd loop countAddSpeed+1 (no cap in that loop), clears configured floors, returns gravity

**Persistence and economy:** No bike inventory/purchase key; run-only pickup; Sprint upgrade stored. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show transition/active/countdown/return; distinguish rocket icon board-use button from actual sprint pickup

**Verification/limits:** Source/config search only; no runtime test claimed. Source/config verified; natural first-run encountered special context but no complete independent bike pickup/exit validation in this audit.

## FEAT-035 — Special/jetpack alternate route

**Purpose/status:** Enter timed alternate environment/equipment context. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** ItemSpecial collider. !IsSpecial; transition takes configured1 s; controls gated.

**Authoritative ownership:** D3Controller.ItemSpecial/InitSpecial/timeSpecial; pattern FloorSpecial/sky/music. [D3Controller.cs:1489](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L1489). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Speed=itemEffectValue; timer=duration+Special upgrade. Raises to PositionAnimationY=4 then calls GUI.Revival, enables IsSpecial; swaps floor/items/buildings/sky/music. Expiry calls Revival and enemy-reset timing; not a separately purchasable jetpack

**Persistence and economy:** No special inventory key; retains run distance through Revival; upgrade persisted. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Show pickup transition/remaining time/exit and equipment state; alternate environment is not a selectable extra level

**Verification/limits:** TEST-010. Natural special state observed during initial 65 s failure wait; complete transition/expiry/catch combinations not independently verified.

## FEAT-036 — Coin pickup, run coins and bank

**Purpose/status:** Collect and later spend currency. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Coin collider or magnet absorption; optional ad grant. itemActive; !deleyDetect; multiplier state.

**Authoritative ownership:** D3Item.HitCoin; attributes.coin/Totalcoin; D3GUIManager.WinGame. [D3Item.cs:256](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Item.cs#L256). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** scoreAdd (configured coin value) adds to run coin, multiplied only when isMultiply. HUD Totalcoin is banked balance, TextCoinCollect is this run. Win banks integer Totalcoin+coin; ordinary GameOver does not. Title reward grants bank, gameplay coin reward adds run coin

**Persistence and economy:** Coin int default0 persisted; run coin float reset per new run; no gem currency. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Display banked versus unbanked run coins and outcome banking semantics; coin counter is display, no inferred coin-store plus callback

**Verification/limits:** TEST-016;TEST-017. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-037 — Affordability/owned/equipped/max states

**Purpose/status:** Prevent misleading purchase controls. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Generated shop row and static upgrade controls. Title coin or game Totalcoin cached; ownership key; current upgrade/cap.

**Authoritative ownership:** D3ListItemShop.Update; D3HeroController.UpdateText; GUI.UpdateText. [D3ListItemShop.cs:85](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Shop/D3ListItemShop.cs#L85). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Virtual insufficient disables with NO COIN; owned selected disables IN USE; owned other SELECT; upgrades MAX disables. No general failure popup/transaction confirmation or inventory capacity check

**Persistence and economy:** Writes only through invoked buy handlers; no separate purchase queue. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-056;PANEL-057;PANEL-058;PANEL-059;PANEL-060;PANEL-078;PANEL-083;PANEL-085;PANEL-088;PANEL-089;PANEL-090;PANEL-091;PANEL-092;PANEL-093;PANEL-094;PANEL-095;PANEL-096;PANEL-097;PANEL-098;PANEL-099;PANEL-100;PANEL-101;PANEL-102;PANEL-103;PANEL-109;PANEL-110;PANEL-111;PANEL-112;PANEL-113;PANEL-117;PANEL-161;PANEL-162;PANEL-163;PANEL-164;PANEL-165;PANEL-183;PANEL-188;PANEL-190;PANEL-193;PANEL-194;PANEL-195;PANEL-196;PANEL-197;PANEL-198;PANEL-199;PANEL-200;PANEL-201;PANEL-202;PANEL-203;PANEL-204;PANEL-205;PANEL-206;PANEL-207;PANEL-208;PANEL-214;PANEL-215;PANEL-216;PANEL-217;PANEL-218;PANEL-222;PANEL-266;PANEL-267;PANEL-268;PANEL-269;PANEL-270;PANEL-321;PANEL-322;PANEL-323;PANEL-324;PANEL-325;PANEL-376;PANEL-377;PANEL-378;PANEL-379;PANEL-380;PANEL-398;PANEL-403;PANEL-405;PANEL-408;PANEL-409;PANEL-410;PANEL-411;PANEL-412;PANEL-413;PANEL-414;PANEL-415;PANEL-416;PANEL-417;PANEL-418;PANEL-419;PANEL-420;PANEL-421;PANEL-422;PANEL-423;PANEL-429;PANEL-430;PANEL-431;PANEL-432;PANEL-433;PANEL-437;PANEL-445;PANEL-490;PANEL-491;PANEL-492;PANEL-493;PANEL-494;PANEL-511;PANEL-516;PANEL-518;PANEL-521;PANEL-522;PANEL-523;PANEL-524;PANEL-525;PANEL-526;PANEL-527;PANEL-528;PANEL-529;PANEL-530;PANEL-531;PANEL-532;PANEL-533;PANEL-534;PANEL-535;PANEL-536;PANEL-542;PANEL-543;PANEL-544;PANEL-545;PANEL-546;PANEL-550;PANEL-594;PANEL-595;PANEL-596;PANEL-597;PANEL-598;PANEL-651;PANEL-652;PANEL-653;PANEL-654;PANEL-655;PANEL-668;PANEL-669;PANEL-670;PANEL-671;PANEL-672;PANEL-673;PANEL-674;PANEL-675;PANEL-676;PANEL-677;PANEL-678;PANEL-679;PANEL-680;PANEL-681;PANEL-682;PANEL-683;PANEL-684;PANEL-685;PANEL-686;PANEL-687;PANEL-688;PANEL-689;PANEL-690;PANEL-691;PANEL-692;PANEL-693;PANEL-694;PANEL-695;PANEL-696;PANEL-697;PANEL-698;PANEL-699;PANEL-700;PANEL-701;PANEL-702;PANEL-703;PANEL-704;PANEL-705;PANEL-706;PANEL-707;PANEL-708;PANEL-709;PANEL-710;PANEL-711;PANEL-712;PANEL-713;PANEL-714;PANEL-715;PANEL-716;PANEL-718;PANEL-719;PANEL-720;PANEL-721;PANEL-722;PANEL-723;PANEL-724`; actions `ACT-0027;ACT-0028;ACT-0029;ACT-0030;ACT-0031;ACT-0032;ACT-0033;ACT-0034;ACT-0035;ACT-0036;ACT-0046;ACT-0053;ACT-0056;ACT-0057;ACT-0058;ACT-0059;ACT-0060;ACT-0061;ACT-0062;ACT-0063;ACT-0064;ACT-0065;ACT-0066;ACT-0067;ACT-0068;ACT-0069;ACT-0070;ACT-0072;ACT-0073;ACT-0074;ACT-0075;ACT-0076;ACT-0077;ACT-0078;ACT-0079;ACT-0080;ACT-0081;ACT-0088;ACT-0107;ACT-0108;ACT-0109;ACT-0110;ACT-0111;ACT-0112;ACT-0113;ACT-0114;ACT-0115;ACT-0116;ACT-0126;ACT-0133;ACT-0136;ACT-0137;ACT-0138;ACT-0139;ACT-0140;ACT-0141;ACT-0142;ACT-0143;ACT-0144;ACT-0145;ACT-0146;ACT-0147;ACT-0148;ACT-0149;ACT-0150;ACT-0152;ACT-0153;ACT-0154;ACT-0155;ACT-0156;ACT-0157;ACT-0158;ACT-0159;ACT-0160;ACT-0161;ACT-0168;ACT-0187;ACT-0188;ACT-0189;ACT-0190;ACT-0191;ACT-0192;ACT-0193;ACT-0194;ACT-0195;ACT-0196;ACT-0218;ACT-0219;ACT-0220;ACT-0221;ACT-0222;ACT-0223;ACT-0224;ACT-0225;ACT-0226;ACT-0227;ACT-0249;ACT-0250;ACT-0251;ACT-0252;ACT-0253;ACT-0254;ACT-0255;ACT-0256;ACT-0257;ACT-0258;ACT-0268;ACT-0275;ACT-0278;ACT-0279;ACT-0280;ACT-0281;ACT-0282;ACT-0283;ACT-0284;ACT-0285;ACT-0286;ACT-0287;ACT-0288;ACT-0289;ACT-0290;ACT-0291;ACT-0292;ACT-0294;ACT-0295;ACT-0296;ACT-0297;ACT-0298;ACT-0299;ACT-0300;ACT-0301;ACT-0302;ACT-0303;ACT-0310;ACT-0335;ACT-0336;ACT-0337;ACT-0338;ACT-0339;ACT-0340;ACT-0341;ACT-0342;ACT-0343;ACT-0344;ACT-0354;ACT-0360;ACT-0363;ACT-0364;ACT-0365;ACT-0366;ACT-0367;ACT-0368;ACT-0369;ACT-0370;ACT-0371;ACT-0372;ACT-0373;ACT-0374;ACT-0375;ACT-0376;ACT-0377;ACT-0379;ACT-0380;ACT-0381;ACT-0382;ACT-0383;ACT-0384;ACT-0385;ACT-0386;ACT-0387;ACT-0388;ACT-0395;ACT-0414;ACT-0415;ACT-0416;ACT-0417;ACT-0418;ACT-0419;ACT-0420;ACT-0421;ACT-0422;ACT-0423;ACT-0449;ACT-0450;ACT-0451;ACT-0452;ACT-0453;ACT-0454;ACT-0455;ACT-0456;ACT-0457;ACT-0458;ACT-0466;ACT-0467;ACT-0468;ACT-0469;ACT-0470;ACT-0471;ACT-0472;ACT-0473;ACT-0474;ACT-0475;ACT-0476;ACT-0477;ACT-0478;ACT-0479;ACT-0480;ACT-0481;ACT-0482;ACT-0483;ACT-0486;ACT-0487;ACT-0488;ACT-0489;ACT-0490;ACT-0491;ACT-0492;ACT-0493;ACT-0494;ACT-0495;ACT-0496;ACT-0497;ACT-0498;ACT-0499;ACT-0500;ACT-0501;ACT-0502;ACT-0503;ACT-0504;ACT-0505;ACT-0506;ACT-0507;ACT-0508;ACT-0509;ACT-0513;ACT-0514;ACT-0515;ACT-0516;ACT-0517;ACT-0518;ACT-0519;ACT-0520;ACT-0521;ACT-0522;ACT-0523;ACT-0524;ACT-0525;ACT-0526;ACT-0527;ACT-0528;ACT-0529;ACT-0530;ACT-0531;ACT-0532;ACT-0533;ACT-0534;ACT-0535;ACT-0536;ACT-0537;ACT-0538;ACT-0539;ACT-0540;ACT-0541;ACT-0542;ACT-0543;ACT-0544;ACT-0545;ACT-0546;ACT-0547;ACT-0548;ACT-0549;ACT-0550;ACT-0551;ACT-0552;ACT-0553;ACT-0554;ACT-0555;ACT-0556`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Use consistent explicit availability/data refresh; every CTA needs backend-specific response; general confirmation UI would be a new requirement, not existing functionality

**Verification/limits:** TEST-003;TEST-004. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-038 — Distance/targets/inventory/effects HUD

**Purpose/status:** Read current run and available equipment. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Loaded game HUD and contextual result labels. loadingComplete and live attributes/controller.

**Authoritative ownership:** D3GUIManager.RefreshHudNumbers/SetDistanceText/itemStateSet. [D3GUIManager.cs:204](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GUIManager.cs#L204). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Distance display integer; finite target advances Q->2Q->4Q based star flags; heart lifeSave; bank CoinT separate from run coins; board count; powerup icon + rounded seconds. HUD numeric text updates on changed values

**Persistence and economy:** Display owners in attributes/controller; no independent HUD save authority. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-001;PANEL-005;PANEL-009;PANEL-010;PANEL-014;PANEL-018;PANEL-021;PANEL-022;PANEL-073;PANEL-074;PANEL-122;PANEL-123;PANEL-126;PANEL-127;PANEL-178;PANEL-179;PANEL-227;PANEL-228;PANEL-231;PANEL-232;PANEL-283;PANEL-286;PANEL-287;PANEL-338;PANEL-341;PANEL-342;PANEL-393;PANEL-394;PANEL-442;PANEL-443;PANEL-446;PANEL-447;PANEL-448;PANEL-452;PANEL-455;PANEL-456;PANEL-507;PANEL-555;PANEL-556;PANEL-559;PANEL-560;PANEL-616;PANEL-619;PANEL-717`; actions `ACT-0015;ACT-0095;ACT-0175;ACT-0206;ACT-0237;ACT-0316;ACT-0317;ACT-0323;ACT-0402;ACT-0437;ACT-0511`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Specify each displayed value, refresh source and visibility by Ready/Running/Paused/transition/results; preserve existing portrait/top reservation

**Verification/limits:** TEST-006;TEST-008;TEST-009;TEST-016. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-039 — Title rewarded top-ups

**Purpose/status:** Earn lives/uses/coins through optional ad. IMPLEMENTED / DISABLED_BY_CONFIG;SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** NoLife window ad buttons. EnableADSOnScene/EnableRewardedADOnScene; initialized manager; ad loaded; listener attached at Awake.

**Authoritative ownership:** D3TitleCharacter.ListRewardedADButtons; D3ADSVideoReward. [D3ADSVideoReward.cs:14](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Ads/D3ADSVideoReward.cs#L14). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Configured rewards Life+3, board uses+1, Coin+10000; D3ADSVideoReward listener registered only if manager exists; no cooldown or daily/streak gate

**Persistence and economy:** Grant handlers add relevant bank/inventory and update title; completion only grants; skip does not. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-114;PANEL-116;PANEL-219;PANEL-221;PANEL-434;PANEL-436;PANEL-547;PANEL-549`; actions `ACT-0084;ACT-0085;ACT-0086;ACT-0087;ACT-0091;ACT-0092;ACT-0164;ACT-0165;ACT-0166;ACT-0167;ACT-0171;ACT-0172;ACT-0306;ACT-0307;ACT-0308;ACT-0309;ACT-0313;ACT-0314;ACT-0391;ACT-0392;ACT-0393;ACT-0394;ACT-0398;ACT-0399`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Service-loaded/unavailable/showing/completed/skipped/failed states; do not show daily gift language or guarantee a reward without completion

**Verification/limits:** Source/config search only; no runtime test claimed. All title reward/ad flags currently off. Source/serialized callbacks inspected; SDK/network/ad callbacks deliberately not invoked.

## FEAT-040 — Timed gameplay random-ad offer

**Purpose/status:** Offer an optional contextual reward. IMPLEMENTED / DISABLED_BY_CONFIG;SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** HUD PanelRewardAds runtime listener. Scene rewarded flag; manager ready; panel enabled; !pause.

**Authoritative ownership:** D3PanelRewardADS.TimeActivatePanel/SelectRandomReward; game.ListRandomRewardedAD. [D3PanelRewardADS.cs:81](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Ads/D3PanelRewardADS.cs#L81). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** 15 s interval selects configured random entry, then recurring panel presentation. Per-route reward data in CONFIGURATION_CATALOG.csv. Game rewards include life/uses/run coin or jump/magnet/multiplier/shield; countdown uses pause gate

**Persistence and economy:** No daily key; completed grant updates corresponding runtime/cache/prefs; choice stored only in RewardSelect. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-028;PANEL-029;PANEL-030;PANEL-031;PANEL-133;PANEL-134;PANEL-135;PANEL-136;PANEL-238;PANEL-239;PANEL-240;PANEL-241;PANEL-293;PANEL-294;PANEL-295;PANEL-296;PANEL-348;PANEL-349;PANEL-350;PANEL-351;PANEL-462;PANEL-463;PANEL-464;PANEL-465;PANEL-566;PANEL-567;PANEL-568;PANEL-569;PANEL-625;PANEL-626;PANEL-627;PANEL-628`; actions `ACT-0016;ACT-0096;ACT-0176;ACT-0207;ACT-0238;ACT-0324;ACT-0403;ACT-0438`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Offer timer, selected reward, service readiness and skip/failure recovery; no separate missions or daily system

**Verification/limits:** Source/config search only; no runtime test claimed. Currently disabled in all five routes; source-only, no live ad tested.

## FEAT-041 — Reward result window

**Purpose/status:** Acknowledge an ad-related grant. IMPLEMENTED / DISABLED_BY_CONFIG;SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** Existing title/game OpenRewardWindow callbacks. Called by grant path; AutoClose optional.

**Authoritative ownership:** D3RewardWindow.TextReward/ImageReward/AutoClose. [D3RewardWindow.cs:17](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Title/D3RewardWindow.cs#L17). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Popup only, not reward scheduler. Game helper sets AutoClose=true, 3 s timer; close gated on !pause and references game attributes; title default manual close

**Persistence and economy:** Popup stores no reward itself; grants occur in ADSManager. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-068;PANEL-069;PANEL-070;PANEL-118;PANEL-119;PANEL-120;PANEL-121;PANEL-173;PANEL-174;PANEL-175;PANEL-223;PANEL-224;PANEL-225;PANEL-226;PANEL-278;PANEL-279;PANEL-280;PANEL-333;PANEL-334;PANEL-335;PANEL-388;PANEL-389;PANEL-390;PANEL-438;PANEL-439;PANEL-440;PANEL-441;PANEL-502;PANEL-503;PANEL-504;PANEL-551;PANEL-552;PANEL-553;PANEL-554;PANEL-606;PANEL-607;PANEL-608;PANEL-665;PANEL-666;PANEL-667`; actions `ACT-0089;ACT-0090;ACT-0169;ACT-0170;ACT-0311;ACT-0312;ACT-0396;ACT-0397`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Display actual granted kind/amount and close/back action; hide unsupported daily/streak assumptions

**Verification/limits:** Source/config search only; no runtime test claimed. No normal reward path reached with current flags; display-only ShowReward button has no purchase callback.

## FEAT-042 — Unity Ads startup/integration

**Purpose/status:** Provide optional advertising. IMPLEMENTED / DISABLED_BY_CONFIG;SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** Scene ADSManager Start singleton DontDestroyOnLoad. Serialized scene ads off; InitializeAds itself reads EnableUnityADS key.

**Authoritative ownership:** D3ADSManager.Start/InitializeAds and IUnityAds listeners. [D3ADSManager.cs:78](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Ads/D3ADSManager.cs#L78). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Start calls InitializeAds regardless inspector flag; key0 re-enables bool and Advertisement.Initialize executes. Scene feature flags separately gate ad loads. Complete/skip/failure callbacks implemented; load/show errors mostly log and do not consistently resume/re-enable UI

**Persistence and economy:** EnableUnityADS int0 means ads allowed; no-consumable entitlement sets1. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-028;PANEL-029;PANEL-030;PANEL-031;PANEL-133;PANEL-134;PANEL-135;PANEL-136;PANEL-238;PANEL-239;PANEL-240;PANEL-241;PANEL-293;PANEL-294;PANEL-295;PANEL-296;PANEL-348;PANEL-349;PANEL-350;PANEL-351;PANEL-462;PANEL-463;PANEL-464;PANEL-465;PANEL-566;PANEL-567;PANEL-568;PANEL-569;PANEL-625;PANEL-626;PANEL-627;PANEL-628`; actions `ACT-0016;ACT-0085;ACT-0086;ACT-0087;ACT-0096;ACT-0165;ACT-0166;ACT-0167;ACT-0176;ACT-0207;ACT-0238;ACT-0307;ACT-0308;ACT-0309;ACT-0324;ACT-0392;ACT-0393;ACT-0394;ACT-0403;ACT-0438`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Initialize/service availability and failure recovery require explicit ownership; imported SDK does not establish working placements

**Verification/limits:** Source/config search only; no runtime test claimed. Isolated from runtime audit before Start; no actual service request or availability/pass claim.

## FEAT-043 — Banner ads

**Purpose/status:** Optional banner placement. IMPLEMENTED / DISABLED_BY_CONFIG;SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** Title/game scene banner flags. UseBanner and ads allowed/ready; configured platform unit.

**Authoritative ownership:** D3ADSManager.RequestBanner/DestroyBanner. [D3ADSManager.cs:470](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Ads/D3ADSManager.cs#L470). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Set banner position; load callbacks; RequestBanner also calls ShowUnityBanner immediately; hidden on route transitions. All current scene banner flags false

**Persistence and economy:** No economy reward; no separate UI safe-area provider. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Preserve reserved top area; enabled banner lifecycle remains a service/device verification dependency

**Verification/limits:** Source/config search only; no runtime test claimed. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-044 — Interstitial ads

**Purpose/status:** Optional start/results interruption. IMPLEMENTED / DISABLED_BY_CONFIG;SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** Title start or Win/GameOver configured flags. Interstitial ready; per-scene flag.

**Authoritative ownership:** D3ADSManager.ShowUnityInterstitialADS/TryProceedAfterInterstitial. [D3ADSManager.cs:418](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Ads/D3ADSManager.cs#L418). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Unavailable path loads and proceeds; completed invokes event/reloads/proceeds; skipped title returns OpenTitle; show/load errors log; not verified on a device

**Persistence and economy:** No direct coin/life reward. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Represent pending/unavailable/cancel/error and resumed navigation; keep results/start flow intact

**Verification/limits:** Source/config search only; no runtime test claimed. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-045 — IAP store lifecycle and purchasing

**Purpose/status:** Buy configured real-money rows. PARTIAL / SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** Runtime real-money item listener. EnableInAppPurchasing=true in three titles; UnityServices production initialization; connected StoreController and product availability.

**Authoritative ownership:** D3ShopCharacter.InitializeIAP/OnInitiatePurchaseItem/OnPurchasePending. [D3ShopCharacter.cs:523](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Shop/D3ShopCharacter.cs#L523). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Purchasing5.4.2 Connect/FetchProducts/FetchPurchases; pending fulfillment then PlayerPrefs.Save and ConfirmPurchase; failures/deferred/disconnect handled by logging/state flags; useReceiptValidation and platform/debug fields are not consumed in active fulfillment. UI uses configured $ Price, not localized storefront price

**Persistence and economy:** Life/board-use consumables; character/board ownership; NoADS entitlement; unsupported None consumable can return fulfilled without a grant. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-078;PANEL-083;PANEL-085;PANEL-086;PANEL-087;PANEL-088;PANEL-089;PANEL-101;PANEL-102;PANEL-103;PANEL-117;PANEL-183;PANEL-188;PANEL-190;PANEL-191;PANEL-192;PANEL-193;PANEL-194;PANEL-206;PANEL-207;PANEL-208;PANEL-222;PANEL-398;PANEL-403;PANEL-405;PANEL-406;PANEL-407;PANEL-408;PANEL-409;PANEL-421;PANEL-422;PANEL-423;PANEL-437;PANEL-445;PANEL-511;PANEL-516;PANEL-518;PANEL-519;PANEL-520;PANEL-521;PANEL-522;PANEL-534;PANEL-535;PANEL-536;PANEL-550;PANEL-682;PANEL-683;PANEL-689;PANEL-690;PANEL-710;PANEL-711;PANEL-718;PANEL-719`; actions `ACT-0046;ACT-0053;ACT-0054;ACT-0055;ACT-0056;ACT-0057;ACT-0058;ACT-0064;ACT-0069;ACT-0070;ACT-0088;ACT-0126;ACT-0133;ACT-0134;ACT-0135;ACT-0136;ACT-0137;ACT-0138;ACT-0144;ACT-0149;ACT-0150;ACT-0168;ACT-0268;ACT-0275;ACT-0276;ACT-0277;ACT-0278;ACT-0279;ACT-0280;ACT-0286;ACT-0291;ACT-0292;ACT-0310;ACT-0354;ACT-0360;ACT-0361;ACT-0362;ACT-0363;ACT-0364;ACT-0365;ACT-0371;ACT-0376;ACT-0377;ACT-0395;ACT-0483;ACT-0491;ACT-0509;ACT-0518;ACT-0556`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Store-loading/ready/unavailable/pending/deferred/cancelled/failed/owned states need authoritative responses; do not infer a working coin bundle or verified receipt backend

**Verification/limits:** Source/config search only; no runtime test claimed. SDK/source/config present, service setup/receipt/security/idempotency/real fulfillment unverified; IAP disabled only in-memory during audit.

## FEAT-046 — Remove-ads entitlement

**Purpose/status:** Persist no-ads purchase. IMPLEMENTED / SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** No ADS real-money non-consumable template. Store purchase/restored confirmed order matches configured row.

**Authoritative ownership:** D3ShopCharacter.GrantNoAdsEntitlement; D3ADSManager.DisableADS. [D3ShopCharacter.cs:670](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Shop/D3ShopCharacter.cs#L670). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Sets EnableUnityADS=1 and disables scene flags/hides banners through manager; current scene ad flags already off; exact product metadata in catalog

**Persistence and economy:** EnableUnityADS int1 entitlement; preserved destination values; IAP Save explicit. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-086;PANEL-087;PANEL-191;PANEL-192;PANEL-406;PANEL-407;PANEL-519;PANEL-520`; actions `ACT-0054;ACT-0055;ACT-0134;ACT-0135;ACT-0276;ACT-0277;ACT-0361;ACT-0362`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Owned/restoring/unavailable states; no fake Remove Ads purchase or automatic granting from artwork

**Verification/limits:** Source/config search only; no runtime test claimed. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-047 — Restore purchases

**Purpose/status:** Recover supported no-ads entitlement. IMPLEMENTED / UNWIRED;SERVICE_DEPENDENT / SOURCE_ONLY.

**Entry and gates:** Public method; no persistent restore button found in native action scan. Controller exists; Apple RestoreTransactions or other-platform FetchPurchases.

**Authoritative ownership:** D3ShopCharacter.RestorePurchases/RestoreNonConsumableEntitlements. [D3ShopCharacter.cs:497](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Shop/D3ShopCharacter.cs#L497). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Confirmed-order restoration grants only RealMoneyNoADS; characters/boards are configured RealMoneyConsumable, not restored as non-consumables. Pending purchases processed through fulfillment

**Persistence and economy:** EnableUnityADS int; no separate restore timestamp. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Restore control would need explicit wiring and availability/error feedback; acknowledge consumable/non-consumable semantics

**Verification/limits:** Source/config search only; no runtime test claimed. Public method exists; no current player-facing restore callback found; no store requests run.

## FEAT-048 — Imported/hidden content and empty runtime shells

**Purpose/status:** Avoid inventing features from assets. STUB / UNWIRED;DEMO_ONLY / SOURCE_ONLY.

**Entry and gates:** Legacy data/editor templates and unregistered source. Only serialized consumers/source callers establish reachability.

**Authoritative ownership:** D3RunnerGame reference holder; empty D3TitleScene/D3RunnerShopScene/D3PatternSystemRocket. [D3PatternSystemRocket.cs:6](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3PatternSystemRocket.cs#L6). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Rocket gameplay is inside D3PatternSystem/D3Controller, not empty Rocket class; New Character/old Karl and SantaClaus demo scene are not extra shipped player routes; URP packages/profile assets do not indicate active pipeline

**Persistence and economy:** No additional save/economy backend in empty shells. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-611`; actions `ACT-0431;ACT-0485;ACT-0512;ACT-0563;ACT-0564`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Do not surface imported art, empty classes or unbuilt demonstration scenes as working features

**Verification/limits:** Source/config search only; no runtime test claimed. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-049 — Authoring and diagnostics utilities

**Purpose/status:** Configure game content in the Editor. IMPLEMENTED / EDITOR_ONLY / SOURCE_ONLY.

**Entry and gates:** Inspector/EditorWindow/MenuItem controls only. UNITY_EDITOR; author actions; not a player screen.

**Authoritative ownership:** 54 runner Editor scripts plus SantaEditorPreferences and EnvironmentTheme. [SantaEditorPreferences.cs:16](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/Runner/Editor/SantaEditorPreferences.cs#L16). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Character creator/preview, pattern lanes and prefab editors, shop/reward/level/settings inspectors, diagnostic/repair tools, UI visual preview, save clear/import actions. See EDITOR_TOOL_ENTRY_POINTS.json; no authoring action invoked

**Persistence and economy:** Editor reset/import can affect prefs/assets; not a runtime player reset backend. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Keep out of player UI requirements; future authoring requests are separate

**Verification/limits:** Source/config search only; no runtime test claimed. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-050 — Daily rewards/streak calendar

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: daily/streak/DateTime/TimeSpan. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-051 — Gems/premium currency

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: gem/diamond keys, fields and UI semantics. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-052 — Missions/quests/battle pass

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: mission/quest/task progression. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-053 — Achievements

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: achievement APIs/data/callbacks. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-054 — Leaderboards/social scores

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: leaderboard/authenticated score submission. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-055 — Vibration/haptics settings

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: vibrat/haptic/Handheld calls. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-056 — Language/accessibility settings

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: language/localization/accessibility controls. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-057 — Account/login/cloud progress

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: account/login/cloud/auth/save transport. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-058 — Rate/share/more-games/credits player actions

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: OpenURL/share/rate/more-games/credits callbacks. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-059 — Help/tutorial/touch settings screen

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: tutorial/help/rebind/settings menu backend. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-060 — Application quit/confirmation screen

**Purpose/status:** Do not promise an unimplemented backend. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** None found after all111 C# files, build scenes/prefabs and runtime UI search. Not available.

**Authoritative ownership:** No first-party owner/data/control found. [D3GameData.cs:3](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameData.cs#L3). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Search scope: Application.Quit/back-confirmation UI. See FEATURE_SEARCH.json, source/callback inventory and UI action map; earlier concept images are not implementation evidence

**Persistence and economy:** No corresponding authoritative key/type/default or transaction found. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Exclude from implemented UI scope; any addition needs explicit backend/product approval

**Verification/limits:** Source/config search only; no runtime test claimed. NOT_FOUND applies to current first-party functionality; SDK/package presence or artwork is not proof. Editor help and start prompt do not constitute a tutorial backend.

## FEAT-061 — Curved world and existing presentation

**Purpose/status:** Render current world without UI inventing settings. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** ExecuteAlways shader globals and current gameplay camera. Existing scene Curvature/Distance/scaling; Built-in/Gamma active.

**Authoritative ownership:** D3WorldCurver.PushGlobals; GraphicsSettings; existing materials. [D3WorldCurver.cs:29](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3WorldCurver.cs#L29). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Globals _Curvature and _Distance pushed; current shadow distance60/material instancing and snow materials preserved. URP packages and unused volume assets are imported, not current pipeline

**Persistence and economy:** No player-facing quality/theme save key in first-party code. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** New UI must preserve world/camera presentation and existing performance settings; no quality toggle backend implied

**Verification/limits:** Source/config search only; no runtime test claimed. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-062 — Snow apply/restore utility

**Purpose/status:** Author environment material assignments. IMPLEMENTED / EDITOR_ONLY / SOURCE_ONLY.

**Entry and gates:** Tools/Santa Endless Runner/Environment Theme menus. Editor-only validated GUID mapping; native asset operations.

**Authoritative ownership:** EnvironmentTheme Apply Snow / Restore Original registry tool. [EnvironmentTheme.cs:41](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/Art/Themes/SantaSnow/Editor/EnvironmentTheme.cs#L41). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Shared snow variants and registry exist from prior work; current audit only reads consumers and files, does not apply or restore theme

**Persistence and economy:** Editor changes prefab assignments; no player theme-ownership/settings key. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Do not add runtime seasonal toggle/storefront from this Editor utility

**Verification/limits:** Source/config search only; no runtime test claimed. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-063 — Approaching-best-score toast

**Purpose/status:** Show distance to prior best during a run. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Passive HUD panel animator. !pause; previous best positive; one-shot Enabled.

**Authoritative ownership:** D3PanelBestScore.BestScore/ScoreToActivatePanel. [D3PanelBestScore.cs:46](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3PanelBestScore.cs#L46). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Counts down prior best by speed*deltaTime, shows within configured300 and exits at0; no separate leaderboard or reward

**Persistence and economy:** Reads BestScore; no grant/save write. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-024;PANEL-025;PANEL-026;PANEL-027;PANEL-038;PANEL-046;PANEL-064;PANEL-065;PANEL-066;PANEL-067;PANEL-129;PANEL-130;PANEL-131;PANEL-132;PANEL-143;PANEL-151;PANEL-169;PANEL-170;PANEL-171;PANEL-172;PANEL-234;PANEL-235;PANEL-236;PANEL-237;PANEL-248;PANEL-256;PANEL-274;PANEL-275;PANEL-276;PANEL-277;PANEL-289;PANEL-290;PANEL-291;PANEL-292;PANEL-303;PANEL-311;PANEL-329;PANEL-330;PANEL-331;PANEL-332;PANEL-344;PANEL-345;PANEL-346;PANEL-347;PANEL-358;PANEL-366;PANEL-384;PANEL-385;PANEL-386;PANEL-387;PANEL-458;PANEL-459;PANEL-460;PANEL-461;PANEL-472;PANEL-480;PANEL-498;PANEL-499;PANEL-500;PANEL-501;PANEL-562;PANEL-563;PANEL-564;PANEL-565;PANEL-576;PANEL-584;PANEL-602;PANEL-603;PANEL-604;PANEL-605;PANEL-621;PANEL-622;PANEL-623;PANEL-624;PANEL-634;PANEL-642;PANEL-659;PANEL-660;PANEL-661;PANEL-662`; actions `ACT-0043;ACT-0123;ACT-0203;ACT-0234;ACT-0265;ACT-0351;ACT-0430;ACT-0465`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Represent local record proximity only; keep separate from result record popup

**Verification/limits:** Source/config search only; no runtime test claimed. Native panel and source traced; toast threshold not independently replayed with a real prior best.

## FEAT-064 — Application focus/pause handling gap

**Purpose/status:** Avoid assuming mobile lifecycle pause support. NOT_FOUND / UNWIRED / SOURCE_ONLY.

**Entry and gates:** OS focus/pause, distinct from HUD pause. No first-party lifecycle handler found.

**Authoritative ownership:** No OnApplicationPause/OnApplicationFocus in first-party runtime source. [D3InputSystem.cs:9](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Input/D3InputSystem.cs#L9). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Input settings background policy exists in project; UI pause is explicit. No audited app-background automatic save/pause/resume path

**Persistence and economy:** Unity may flush PlayerPrefs on application exit; no explicit first-party background transaction. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Future UI flow must not claim lifecycle-safe pause/resume without separate implementation/device validation

**Verification/limits:** Source/config search only; no runtime test claimed. Source-only absence; no device/background lifecycle testing requested or run.

## FEAT-065 — Pointer/swipe and runtime UI module

**Purpose/status:** Operate existing touch-style inputs and menus. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Runtime sceneLoaded event replaces legacy input module. InputAction asset exists; UI Point/Click/Navigate/Submit/Cancel; configured key overrides.

**Authoritative ownership:** D3InputSystem Resources InputActions and ConfigureEventSystem; D3Controller.DirectionAngleInput. [D3InputSystem.cs:96](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Input/D3InputSystem.cs#L96). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Creates InputSystemUIInputModule when missing and InputActionReference objects; gameplay uses WasPressed/IsPressed polling, no performed delegates. Swipe threshold20px and angle branches; pure vertical exact dx0 has no branch setting direction; Ready pointer press ignores UI hit check

**Persistence and economy:** No player rebinding/gesture-threshold prefs; GUI per-scene keys are config. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `ACT-0560;ACT-0561;ACT-0562`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Document existing inputs and per-state gates; no new binding/settings feature assumed; distinguish Editor mouse simulation from phone multitouch

**Verification/limits:** TEST-001;TEST-007. Mouse UI and keyboard used. Touchscreen swipes, exact-vertical edge and UI/start pointer leakage source-only; not claimed device-verified.

## FEAT-066 — Character/statistics preview generation

**Purpose/status:** Show selected actor and upgrade data. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Hero/shop/paused/results previews. Preview camera has matching consumers; actor Avatar; layout bounds.

**Authoritative ownership:** D3ShopCharacter.InstantiatePlayerCam; SantaPreviewCamera/SantaPreviewLayout. [SantaPreviewCamera.cs:48](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/Runner/Scripts/SantaPreviewCamera.cs#L48). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Runtime preview strips D3Controller, animation manager and CharacterController; existing Animator UI states retained; preview cameras only render visible consumers and use measured motion envelopes

**Persistence and economy:** Reads selection/upgrades; no separate preview save ownership. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-004;PANEL-008;PANEL-013;PANEL-017;PANEL-024;PANEL-025;PANEL-026;PANEL-027;PANEL-038;PANEL-039;PANEL-046;PANEL-051;PANEL-053;PANEL-054;PANEL-055;PANEL-056;PANEL-057;PANEL-058;PANEL-059;PANEL-060;PANEL-064;PANEL-065;PANEL-066;PANEL-067;PANEL-077;PANEL-090;PANEL-091;PANEL-092;PANEL-093;PANEL-094;PANEL-104;PANEL-106;PANEL-107;PANEL-108;PANEL-109;PANEL-110;PANEL-111;PANEL-112;PANEL-113;PANEL-129;PANEL-130;PANEL-131;PANEL-132;PANEL-143;PANEL-144;PANEL-151;PANEL-156;PANEL-158;PANEL-159;PANEL-160;PANEL-161;PANEL-162;PANEL-163;PANEL-164;PANEL-165;PANEL-169;PANEL-170;PANEL-171;PANEL-172;PANEL-182;PANEL-195;PANEL-196;PANEL-197;PANEL-198;PANEL-199;PANEL-209;PANEL-211;PANEL-212;PANEL-213;PANEL-214;PANEL-215;PANEL-216;PANEL-217;PANEL-218;PANEL-234;PANEL-235;PANEL-236;PANEL-237;PANEL-248;PANEL-249;PANEL-256;PANEL-261;PANEL-263;PANEL-264;PANEL-265;PANEL-266;PANEL-267;PANEL-268;PANEL-269;PANEL-270;PANEL-274;PANEL-275;PANEL-276;PANEL-277;PANEL-289;PANEL-290;PANEL-291;PANEL-292;PANEL-303;PANEL-304;PANEL-311;PANEL-316;PANEL-318;PANEL-319;PANEL-320;PANEL-321;PANEL-322;PANEL-323;PANEL-324;PANEL-325;PANEL-329;PANEL-330;PANEL-331;PANEL-332;PANEL-344;PANEL-345;PANEL-346;PANEL-347;PANEL-358;PANEL-359;PANEL-366;PANEL-371;PANEL-373;PANEL-374;PANEL-375;PANEL-376;PANEL-377;PANEL-378;PANEL-379;PANEL-380;PANEL-384;PANEL-385;PANEL-386;PANEL-387;PANEL-397;PANEL-410;PANEL-411;PANEL-412;PANEL-413;PANEL-414;PANEL-424;PANEL-426;PANEL-427;PANEL-428;PANEL-429;PANEL-430;PANEL-431;PANEL-432;PANEL-433;PANEL-451;PANEL-458;PANEL-459;PANEL-460;PANEL-461;PANEL-472;PANEL-473;PANEL-480;PANEL-485;PANEL-487;PANEL-488;PANEL-489;PANEL-490;PANEL-491;PANEL-492;PANEL-493;PANEL-494;PANEL-498;PANEL-499;PANEL-500;PANEL-501;PANEL-510;PANEL-523;PANEL-524;PANEL-525;PANEL-526;PANEL-527;PANEL-537;PANEL-539;PANEL-540;PANEL-541;PANEL-542;PANEL-543;PANEL-544;PANEL-545;PANEL-546;PANEL-562;PANEL-563;PANEL-564;PANEL-565;PANEL-576;PANEL-577;PANEL-584;PANEL-589;PANEL-591;PANEL-592;PANEL-593;PANEL-594;PANEL-595;PANEL-596;PANEL-597;PANEL-598;PANEL-602;PANEL-603;PANEL-604;PANEL-605;PANEL-621;PANEL-622;PANEL-623;PANEL-624;PANEL-634;PANEL-635;PANEL-642;PANEL-646;PANEL-648;PANEL-649;PANEL-650;PANEL-651;PANEL-652;PANEL-653;PANEL-654;PANEL-655;PANEL-659;PANEL-660;PANEL-661;PANEL-662;PANEL-670;PANEL-671;PANEL-672;PANEL-673;PANEL-674;PANEL-677;PANEL-678;PANEL-679;PANEL-680;PANEL-681;PANEL-684;PANEL-685;PANEL-686;PANEL-687;PANEL-688;PANEL-691;PANEL-692;PANEL-693;PANEL-694;PANEL-695;PANEL-698;PANEL-699;PANEL-700;PANEL-701;PANEL-702;PANEL-705;PANEL-706;PANEL-707;PANEL-708;PANEL-709;PANEL-712;PANEL-713;PANEL-714;PANEL-715;PANEL-716;PANEL-720;PANEL-721;PANEL-722;PANEL-723;PANEL-724`; actions `ACT-0018;ACT-0026;ACT-0027;ACT-0028;ACT-0029;ACT-0030;ACT-0031;ACT-0032;ACT-0033;ACT-0034;ACT-0035;ACT-0036;ACT-0037;ACT-0038;ACT-0043;ACT-0045;ACT-0059;ACT-0060;ACT-0061;ACT-0062;ACT-0063;ACT-0071;ACT-0072;ACT-0073;ACT-0074;ACT-0075;ACT-0076;ACT-0077;ACT-0078;ACT-0079;ACT-0080;ACT-0081;ACT-0082;ACT-0083;ACT-0098;ACT-0106;ACT-0107;ACT-0108;ACT-0109;ACT-0110;ACT-0111;ACT-0112;ACT-0113;ACT-0114;ACT-0115;ACT-0116;ACT-0117;ACT-0118;ACT-0123;ACT-0125;ACT-0139;ACT-0140;ACT-0141;ACT-0142;ACT-0143;ACT-0151;ACT-0152;ACT-0153;ACT-0154;ACT-0155;ACT-0156;ACT-0157;ACT-0158;ACT-0159;ACT-0160;ACT-0161;ACT-0162;ACT-0163;ACT-0178;ACT-0186;ACT-0187;ACT-0188;ACT-0189;ACT-0190;ACT-0191;ACT-0192;ACT-0193;ACT-0194;ACT-0195;ACT-0196;ACT-0197;ACT-0198;ACT-0203;ACT-0209;ACT-0217;ACT-0218;ACT-0219;ACT-0220;ACT-0221;ACT-0222;ACT-0223;ACT-0224;ACT-0225;ACT-0226;ACT-0227;ACT-0228;ACT-0229;ACT-0234;ACT-0240;ACT-0248;ACT-0249;ACT-0250;ACT-0251;ACT-0252;ACT-0253;ACT-0254;ACT-0255;ACT-0256;ACT-0257;ACT-0258;ACT-0259;ACT-0260;ACT-0265;ACT-0267;ACT-0281;ACT-0282;ACT-0283;ACT-0284;ACT-0285;ACT-0293;ACT-0294;ACT-0295;ACT-0296;ACT-0297;ACT-0298;ACT-0299;ACT-0300;ACT-0301;ACT-0302;ACT-0303;ACT-0304;ACT-0305;ACT-0326;ACT-0334;ACT-0335;ACT-0336;ACT-0337;ACT-0338;ACT-0339;ACT-0340;ACT-0341;ACT-0342;ACT-0343;ACT-0344;ACT-0345;ACT-0346;ACT-0351;ACT-0353;ACT-0366;ACT-0367;ACT-0368;ACT-0369;ACT-0370;ACT-0378;ACT-0379;ACT-0380;ACT-0381;ACT-0382;ACT-0383;ACT-0384;ACT-0385;ACT-0386;ACT-0387;ACT-0388;ACT-0389;ACT-0390;ACT-0405;ACT-0413;ACT-0414;ACT-0415;ACT-0416;ACT-0417;ACT-0418;ACT-0419;ACT-0420;ACT-0421;ACT-0422;ACT-0423;ACT-0424;ACT-0425;ACT-0430;ACT-0440;ACT-0448;ACT-0449;ACT-0450;ACT-0451;ACT-0452;ACT-0453;ACT-0454;ACT-0455;ACT-0456;ACT-0457;ACT-0458;ACT-0459;ACT-0460;ACT-0465;ACT-0466;ACT-0467;ACT-0468;ACT-0469;ACT-0470;ACT-0472;ACT-0473;ACT-0474;ACT-0475;ACT-0476;ACT-0478;ACT-0479;ACT-0480;ACT-0481;ACT-0482;ACT-0484;ACT-0486;ACT-0487;ACT-0488;ACT-0489;ACT-0490;ACT-0492;ACT-0493;ACT-0494;ACT-0495;ACT-0496;ACT-0498;ACT-0499;ACT-0500;ACT-0501;ACT-0502;ACT-0504;ACT-0505;ACT-0506;ACT-0507;ACT-0508;ACT-0513;ACT-0514;ACT-0515;ACT-0516;ACT-0517;ACT-0520;ACT-0521;ACT-0522;ACT-0523;ACT-0524;ACT-0526;ACT-0527;ACT-0528;ACT-0529;ACT-0530;ACT-0532;ACT-0533;ACT-0534;ACT-0535;ACT-0536;ACT-0538;ACT-0539;ACT-0540;ACT-0541;ACT-0542;ACT-0544;ACT-0545;ACT-0546;ACT-0547;ACT-0548;ACT-0550;ACT-0551;ACT-0552;ACT-0553;ACT-0554`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Use selected character/upgrade values and context animation; preserve ~90px reserved top and current preview behavior

**Verification/limits:** TEST-003;TEST-023. Native720x1280 captures only in this audit; no new layout/all-animation/1080x2400 acceptance claim.

## FEAT-067 — Chunk/pattern/pickup generation

**Purpose/status:** Supply recycled gameplay content. IMPLEMENTED / PLAYER_REACHABLE / SOURCE_ONLY.

**Entry and gates:** Scene Start generates pools then recycled floors. Configured nonempty pattern/prefab tables; loadingComplete; player position.

**Authoritative ownership:** D3PatternSystem pools/queneFloor/patternItem/ListItemsToInstantiate. [D3PatternSystem.cs:402](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3PatternSystem.cs#L402). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Five routes consume existing floors/buildings/items. Patterns9 except NoEnemy8; rocket3; special2; buildings4. Initial randomItem rejection while<=1 can hang with <=2 patterns; configured production counts exceed2. Special randomItemSpecial has no randomized assignment beyond initial0. Infinity distance-based insert equality may skip a threshold

**Persistence and economy:** Procedural selections run-only; no seed/procedural-level save backend. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Loading progress and contextual item/HUD data; chunk authoring remains Editor-only; do not expose imaginary selectable environments

**Verification/limits:** TEST-006;TEST-012;TEST-013;TEST-014;TEST-015. All five pools actually loaded; initial natural Infinity reached486 distance with pickups/special state. <=2-pattern hang not invoked; long/max-speed recycling combinations untested.

## FEAT-068 — Death detection and results dispatch

**Purpose/status:** Stop a failed run. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** life<=0, below-floor failure or chaser arrest. Living loop ends; TimeToShowTheWindowDeath configured.

**Authoritative ownership:** D3Controller.UpdateAction/Dead; D3GameController.ResetGame. [D3Controller.cs:720](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L720). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Stops input loop, plays Dead/catch, removes board, waits configured delay then ResetGame -> showSumGUI and Gameover. Pause true; Best/Win/Loss chosen by distance rules

**Persistence and economy:** Run counters retained for results; saved-life/coin effects owned by GUI handlers. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-041;PANEL-042;PANEL-043;PANEL-044;PANEL-045;PANEL-146;PANEL-147;PANEL-148;PANEL-149;PANEL-150;PANEL-251;PANEL-252;PANEL-253;PANEL-254;PANEL-255;PANEL-306;PANEL-307;PANEL-308;PANEL-309;PANEL-310;PANEL-361;PANEL-362;PANEL-363;PANEL-364;PANEL-365;PANEL-475;PANEL-476;PANEL-477;PANEL-478;PANEL-479;PANEL-579;PANEL-580;PANEL-581;PANEL-582;PANEL-583;PANEL-637;PANEL-638;PANEL-639;PANEL-640;PANEL-641`; actions `ACT-0022;ACT-0102;ACT-0182;ACT-0213;ACT-0244;ACT-0330;ACT-0409;ACT-0444`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Specify failure-to-results delay, caught/dead pose, record popup ordering and unavailable revive state

**Verification/limits:** TEST-010;TEST-023. Editor/source scope; see validation method and per-feature detail. No phone or external service verification.

## FEAT-069 — Loading, fade and window animation

**Purpose/status:** Coordinate actual existing panels. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Pattern loading -> BGLoading slider -> player init; restart/revive fade. Pattern loadingComplete and configured fade/window Animators.

**Authoritative ownership:** D3GameController.WaitLoading; D3GUIManager.FadeIn/FadeOut; Animator Appear/Disappear. [D3GameController.cs:56](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GameController.cs#L56). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** LoadingBar Lerp toward loadingPercent; optional percent text. Ready and loading separate. Most close methods SetActive(false) immediately after Disappear. FadeIn only waits; FadeOut loop while(i>=1) performs one decrement then exits, enables collision/resumes/enemy reset

**Persistence and economy:** No save backend; animation state only. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `PANEL-019;PANEL-020;PANEL-033;PANEL-052;PANEL-071;PANEL-072;PANEL-084;PANEL-105;PANEL-115;PANEL-124;PANEL-125;PANEL-138;PANEL-157;PANEL-176;PANEL-177;PANEL-189;PANEL-210;PANEL-220;PANEL-229;PANEL-230;PANEL-243;PANEL-262;PANEL-281;PANEL-282;PANEL-284;PANEL-285;PANEL-298;PANEL-317;PANEL-336;PANEL-337;PANEL-339;PANEL-340;PANEL-353;PANEL-372;PANEL-391;PANEL-392;PANEL-404;PANEL-425;PANEL-435;PANEL-444;PANEL-453;PANEL-454;PANEL-467;PANEL-486;PANEL-505;PANEL-506;PANEL-517;PANEL-538;PANEL-548;PANEL-557;PANEL-558;PANEL-571;PANEL-590;PANEL-609;PANEL-610;PANEL-617;PANEL-618;PANEL-630;PANEL-647;PANEL-663;PANEL-664`; actions `ACT-0013;ACT-0093;ACT-0173;ACT-0204;ACT-0235;ACT-0321;ACT-0400;ACT-0435`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Keep native progress/state owners; avoid treating decorative fades as completion/service guarantees; modal stack is ad hoc

**Verification/limits:** TEST-006;TEST-011. Source fade-loop concern noted without patch; all modal combination/back-key sequences not exhaustively played.

## FEAT-070 — Power-up timers during Pause

**Purpose/status:** Understand effect availability after pause. IMPLEMENTED / PLAYER_REACHABLE / EDITOR_VERIFIED.

**Entry and gates:** Pause during active magnet/double/multiply/shield/special/sprint. HUD pause uses bool, Time.timeScale remains1.

**Authoritative ownership:** D3Controller named effect coroutines/Update; Time.deltaTime. [D3Controller.cs:1414](https://github.com/asadsheikh257/SantaEndless/blob/3531b02a41a0e5683da4e5fb0bbeb0da2aa20def/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3Controller.cs#L1414). Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).

**Rules, transitions and outcomes:** Magnet/double/multiply coroutines and shield/special Update timers have no pause gate; durations continue while game distance/movement stop. D3PanelRewardADS timer DOES gate pause

**Persistence and economy:** Run-only timers; consumable already spent is not refunded. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).

**Current UI/control ownership:** Panels `None found / passive source behavior`; actions `None found / passive source behavior`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.

**New UI requirement:** Represent actual paused timer behavior; new UI must not promise frozen effects until product approves a correction

**Verification/limits:** TEST-019. Magnet measured1.484->0.483 across1 paused game-second with distance unchanged; other timers source-traced. This records current behavior; intended future pause semantics require a product decision.
