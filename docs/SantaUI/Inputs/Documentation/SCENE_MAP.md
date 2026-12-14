# Santa scene and loading contract

The production flow is LoadingScene → MainScene ↔ GameScene. These are three saved, editable scenes, not three always-running worlds. Keep one production scene and one foreground content panel active after each handoff. A loading-only overlap is permitted while the source and requested destination coexist under the visible loader.

| Scene | Saved content | Loading view |
| --- | --- | --- |
| LoadingScene | Initial loading Canvas and scene transition component; no SDK/plugin initialization | InitialLoadingPanel prefab asset |
| MainScene | Home, Settings, Characters, Shop, Boards, Upgrades, Modes, Levels, existing inventory/feedback contexts and existing preview owners | TransitionLoadingPanel prefab asset |
| GameScene | Gameplay world, actual player, cameras, controllers/pools, route configuration; HUD/Ready, Pause, Fail, Complete, shared Settings and paused Upgrades | The same TransitionLoadingPanel prefab asset |

Create exactly two loading prefab assets. They share logo, background, Santa cutout, bar and text styles. InitialLoadingPanel has its own serialized minimum duration. TransitionLoadingPanel has a separate serialized minimum duration and is referenced in both MainScene and GameScene. Zero duration must remain valid. Do not duplicate the secondary prefab or source art for Retry/Next/Home.

Both loaders wait for two conditions: the destination is genuinely ready, and the configured minimum display duration has elapsed. Use unscaled time so a transition from Pause works at Time.timeScale = 0. Fill must reflect actual async loading/readiness and the minimum display time, remain monotonic, and reach full only when handoff can complete. Do not implement a fake timer that hides an unfinished load.

Sequence:

1. Guard against duplicate requests, retain destination mode/level/selected character/board in the existing authoritative data owners, and show the appropriate loading view with input blocked.
2. Stop source gameplay/input; silence or disable duplicate cameras/listeners and EventSystems as necessary. Load the destination additively during this temporary handoff.
3. Initialize the destination behind the loader with gameplay start/scoring gated. Activate it when needed for initialization. Do not hold allowSceneActivation false while waiting for readiness that only its Awake/Start can produce.
4. Wait for real readiness plus elapsed minimum duration. Transfer the camera/UI/input owner cleanly, set the destination active, unload the old production scene, and reveal only its entry panel.
5. Returning to Main always reveals Home. Cold startup or selecting a mode/level must never start a run. Infinity alone keeps its existing manual Ready state. A run starts only through the proper explicit action.

SetActiveScene alone does not deactivate or unload the source scene. Do not keep all three scenes enabled, persist an entire old scene through DontDestroyOnLoad, or let hidden run distance/coins/timers advance. Preserve only the minimum existing persistent managers/data. Restore timeScale consistently at completed Main/game entry, not by letting a hidden run tick behind a loader.

MainScene/GameScene may own inactive instances of the same secondary prefab. If ownership is transferred between them, preserve a continuous visible loader and ensure no second content panel becomes interactable. Reuse the existing UI system and sound/persistence owners.

GameScene must preserve all five current routes: Infinity, NoEnemy, Levels1, Levels2, Levels3. Inspect and move each route's real objects, obstacles, targets, lighting, enemy options and settings into a saved route configuration/root/prefab arrangement inside GameScene. Do not replace Levels2/3 with duplicates of Infinity. Archive legacy scenes as source if needed; production Build Settings list the three new scenes in order.

Apply safe area once to the UI content root. Reserve the next 90 units on the 720×1280 reference Canvas for optional noninteractive branding/future banner space. All wallets, Back, settings and gameplay controls remain below it. The full-screen background still covers that area. No ad SDK or banner logic is part of this task.
