# Endless-only distance milestones and animation transition pass

Reviewed input: `1938e397abe19315b1c596e09dca33df350c983d`.

## Exact-revision review

The previous HomeSimplification report describes 1,009 live assertions, 553 accounting assertions and 206 persistence assertions. Its scene verification says the previous purchase button is absent, the Gift Street Home entry is unique, and Buy & Send is in the Gift Progress panel. The actual downloaded binary MainScene SHA-256 is `d95e39c2151a0dde6ab14835eaddc2ae73b1c610c84abc731c0eb07248572490`, matching the submitted report. Read-only inspection of the saved binary HomePanel and LevelSelectionPanel prefabs confirmed the legacy Mode action and three original level actions, and the old subtitle "Three original worlds – choose, then Play". The previous report did not validate fresh full runner sessions or Android performance. I did not replay its videos or independently rerun its Unity tests.

## Owner decision, confirmed 2026-12-18

- Home Play and every level button use the existing Infinity world; no selectable alternative modes in the player UI.
- L1=300 m; L2=450 m; L3=500 m; thereafter +50 m per level; L500=25,350 m. See LEVEL_TARGETS.csv.
- The chosen level completes when its distance is reached. Save instantly, unlock next, do not stop, freeze, load, play a result pose, or award another coin receipt at that moment. The same level remains active during that run; the next unfinished level is offered automatically at the next Home Play. Replay an unlocked earlier level or retry the same run target. All targets count from a new run's distance zero. After level 500, Endless remains playable.
- Existing contiguous completed legacy levels (maximum 3) are preserved in the new versioned preference without deleting or mutating the legacy preferences. The new progression is not granted by historical Best Score.
- All gift splitting, purchase, dispatch, receiver contact, environmental art, camera, approved screen assets and the previous gift UI remain unchanged.

## Implemented source

1. The legacy Mode action is hidden on Home at runtime; no public UI commands expose the selector or No Chaser/legacy level worlds. The separate internal route IDs remain available for historical regression fixtures. The native Editor menu `Santa/Gameplay/Save Endless-only Home` saves the old control inactive on the existing MainScene. It has not been executed here.
2. The Level Selection panel exposes 500 entries through 25 pages of 20 recyclable native uGUI controls, displaying level ID, exact meter target and Locked/Play/Passed. The first open lands on the current unlocked level's page. Old controls/stars are hidden, the misleading subtitle is replaced, the existing background/header/wallets/Back stay in place. No repeated creation on page change.
3. SantaFlow carries the level through its existing transactional scene handoff as a logical Distance ID, loading exactly the Infinity resource. SantaGameUI tracks that level separately from the world route, checks the authoritative distance at full game tick, writes level progress once, and retains normal result and gift settlement logic. HUD target text changes without opening a panel. Retry retains the target. No finite-level completion coroutine starts on the distance routes.
4. SantaAthleticRun no longer rotates hips, knees or ankles through a world-space two-bone solver. It retains the existing authored run-speed blend and reads the fitted boot points for a bounded 35 mm whole-visual clearance in D3AnimationManager. This removes the identified post-animation distortion mechanism. Other characters and the original animation state machine are preserved. Native visual confirmation, source clip retargeting and any mesh/weight corrections are still required before signoff.
5. Rocket and special mount ascent are eased over the same original duration, named mount/float/hover/board action poses use short fixed-time blends, and equipment pose ownership is preserved on internal resume. Magnet animator blend parameter ramps in/out (0.10 s damping), while the actual pickup collider and timer retain their original authority. All six existing power-up timer tiles fade in/out instead of popping (0.16 s). Repeated timed magnet, double-jump and multiplier pickups now replace coroutine handles correctly instead of mixing string and IEnumerator cancellation. The user menu freezes timed power-ups, unlike internal mounted transitions. Concurrent competing rides cannot start during a mount or active ride. Reset clears stale equipment timers and flags.
6. Physical rocket/board/magnet prop appearance still uses the existing activation hooks. This pass does not claim authored mesh/prop fades, improved source clips, exact foot contact, or perfect hand contact. Those need live Editor review and fitting.

## Checks performed here

- Exact production milestone class compiled and ran in .NET 8 with in-memory PlayerPrefs/legacy manager doubles: **6,515 assertions passed**. It checks target schedule, exact and just-below boundaries for every level, no skips, one-time saves, no automatic cascade, level 500, corrupt range handling and idempotent legacy migration. Reproduce with `dotnet run --project docs/Runner/Distance500/LogicChecks/LogicChecks.csproj`.
- Roslyn C# 9 parse checks (Editor and Android/Player defines): 10 changed C# assets; 0 errors. This is syntax only, not native Unity compilation.
- SHA-256 confirmation of the reviewed saved MainScene and read-only prefab layout inspection.
- Source review of route/Retry/settlement integration. New assets include .meta files.

## Blockers / required local work

No Unity executable or connected Unity session was available here. No native scene/prefab, controller, source FBX, skin weights, project settings, or binary assets were overwritten. No Play Mode run, fresh footage, real touch testing, 30/60 fps verification, memory profiling or Android test was performed. The menu coordinates were reasoned from the exact prefab anchors and must be verified at real aspect ratios. Animator state transitions, animation input coverage and power prop visual correctness require native testing. Follow NATIVE_CODEX.md before merging or treating animations as fixed.
