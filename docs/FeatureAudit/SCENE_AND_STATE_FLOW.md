# Current scene and state flow

Audited starting revision `3531b02a41a0e5683da4e5fb0bbeb0da2aa20def`. The authoritative native list is [SCENE_REGISTER.csv](SCENE_REGISTER.csv), with [ASSET_INDEX.json](Evidence/ASSET_INDEX.json) and exact hierarchy/callback CSVs. All nine build entries are enabled. Names containing Demo are currently player-reachable through the actual startup menu.

```mermaid
flowchart TD
    M["Build 0: Menu — three demo/mode buttons"] --> TI[TitleInfintyRunner]
    M --> TN[TitleNoEnemy]
    M --> TL[TitleScene — level system]
    TI -->|PLAY, Life greater than 0| GI[GameSceneinfintyRunner]
    TN -->|PLAY, Life greater than 0| GN[GameSceneNoEnemy]
    TL -->|PLAY, Life greater than 0| LS[Runtime level selection]
    LS -->|ID1 unlocked by default| V1[GamePlayCurvedVariant1]
    LS -->|ID2 unlocked by positive rating| V2[GamePlayCurvedVariant2]
    LS -->|ID3 unlocked by positive rating| V3[GamePlayCurvedVariant3]
    LS -->|CloseLevelSystemWindow| TL
    TI -->|Select Demo| M
    TN -->|Select Demo| M
    TL -->|Select Demo| M
    GI -->|Exit or result Exit| TI
    GN -->|Exit or result Exit| TN
    V1 -->|Exit| TL
    V2 -->|Exit| TL
    V3 -->|Exit| TL
    V1 -->|Win NewLevel, next exists| V2
    V2 -->|Win NewLevel, next exists| V3
```

Runtime initialization before scene load installs input actions/UI module handling and Santa ownership migration. Title Start initializes first-use Life and refreshes counts, then opens TitleGUI. Shop Start unconditionally attempts UnityServices initialization before local setup; IAP configuration is true in all three current titles. ADSManager Start also attempts Ads initialization independently of its serialized off flag. Those service starts were bypassed by an explicit in-memory sceneLoaded fixture guard during audit; the Menu startup and real UI inputs still ran. Normal online title-service startup is not claimed verified.

Title panels: TitleGUI/text counters; Settings; Shop (Hero/board/items tabs and optional no-ads template); Hero/upgrades; WindowNoLife; RewardWindow; and LevelSystem only on the configured level title. Most open methods leave underlying title/counters active. Settings and Hero open do not create a navigation stack. OpenRewardWindow hides Shop/Hero/NoLife; OpenTitle hides most windows and reloads level data. No-life PLAY or plus buttons use OpenNoLifeWindow, which opens Shop while rewarded ads are disabled. Shop button's serialized call order also sets its scrollbar; do not drop secondary callbacks during future UI work.

```mermaid
stateDiagram-v2
    [*] --> Loading
    Loading --> Ready: Infinity AutoRun false
    Loading --> Running: other four AutoRun true
    Ready --> Running: allowed Space or pointer press
    Running --> Paused: HUD pause or configured input
    Paused --> Running: Resume
    Paused --> Loading: Restart current scene
    Running --> EquipmentTransition: sprint or special pickup
    EquipmentTransition --> Running: transition/revive/fade completion
    Running --> Death: health depleted or catch
    Death --> RecordPopup: new integer best
    Death --> GameOver: below goal or endless outcome
    Death --> WinResults: finite goal eligible
    RecordPopup --> WinResults: close, finite eligible
    RecordPopup --> GameOver: close, no finite win
    GameOver --> Running: Save Me with Life, reset pools/player, keep distance
    GameOver --> Title: Exit
    WinResults --> Title: Main Menu
    WinResults --> Loading: NewLevel if next exists
    Paused --> Title: Exit
```

This is a behavior diagram, not a newly introduced state machine. Existing flags (`pause`, `isPlaying`, `AutoRun`, life, StopPlayer, equipment booleans, active panels) own different parts of the state and can disagree. During special transitions and results, direct callbacks change multiple flags and panel activity. Opening Settings/Hero alone does not assert pause; the current reachable game controls normally originate in Pause. Pause freezes movement/distance through flags; Time.timeScale remains 1 and effect timers continue. Pause/result handlers initially hide InGameGui, but Update reactivates it every loaded frame, so the HUD remains active underneath those overlays. Escape toggles pause/resume directly, not a modal-aware back action.

Loading is a panel within each game scene, driven by pooled pattern loading; it is not a dedicated build scene. Ready prompt is synchronized through BeginRunning. Fade/window Animators are presentation mechanisms, not authoritative loading/service completion. Most close methods immediately deactivate the panel after setting Disappear. Native controls and secondary SetActive/value callbacks are all retained in UI_ACTION_MAP.csv.

Results have distinct record, GameOver and Win panels. Endless can show a new-record panel before returning to loss because its ScoreToWin is 0. Level star/goal logic allows winning on a death after the first goal, while automatic completion occurs beyond 4Q. No new end-of-content screen exists: the last NEXT button is hidden. Exit means return to configured title, not Application.Quit. No universal hardware-back/modal-cancel or app-background handler was found; InputSystem UI Cancel support alone does not implement those actions.

Four recovery scenes, SantaClaus demonstration scene and Assets/Scenes/New Scene are not in the build list. They were inspected read-only and classified separately. Empty D3ControlScene legacy routing to a `Shop` scene is not a registered standalone shop journey; the active shops are title panels. No new proposed Loading/Main/Game architecture or other scenes were created.
