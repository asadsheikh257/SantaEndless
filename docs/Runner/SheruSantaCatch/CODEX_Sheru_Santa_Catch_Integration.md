# Integrate the approved Sheru and Santa catch

Work in [asadsheikh257/SantaEndless](https://github.com/asadsheikh257/SantaEndless) using the owner's local Unity Editor. Implement, play, inspect, correct, retest, record and push the integration. Return the actual gameplay video in your reply.

## Start from the correct code

1. Read AGENTS.md and inspect git status, remotes, current Unity version and installed packages. The reviewed project is Unity 6000.6.12f1. Fetch origin. The approved motion branch is codex/sheru-santa-four-hit-catch, based on codex/santa-ui-scroll-redesign at 009e7a9bcff6572850982decb8a7836c0258667d. That revision includes the rigged Sheru. Do not assume main contains him.
2. Create a working branch codex/integrate-sheru-santa-catch from the latest compatible runner work, or continue that integration branch if it already exists. Include the motion commit and any later compatible runner changes. Inspect ancestry and merge or cherry-pick only what is missing. Preserve other work, including local changes, and never force-push. Use a clean worktree when needed.
3. Capture a baseline natural catch, life count, UI order and revive on the current game before editing. Check console and distinguish pre-existing issues. Do not replace the police prefab, change chase difficulty, alter monetization, change approved panels, or import another character.

## Approved material

- Assets/Runner/SheruSantaCatch contains FourHitCatch.cs and FourHit.bytes. This is a preview player with two synchronized motion tracks. It is not yet connected to gameplay. Read the code before using it. Set playOnStart false for production. Never let the animation run on scene start.
- Use the existing PoliceStartEnemy prefab with SheruPolice_Rig and the selected Santa Player(1) instance. Keep current skins, materials, curved world, lights, snow and route. Source skeletons have different proportions. Reference heights are 1.76 m for Sheru and roughly 1.74 m for Santa. Match contact by adapting the visual staging without permanently scaling player physics.
- See the accompanying README and REPORT for source files and checks. The reference movie is an offline render. Match its choreography in the real game. The source tracks are specific to Santa and Sheru. Keep the original behavior for every other runner and any missing rig.
- Both tracks have 145 samples at 30 Hz including the endpoint. Play one shared clock with interpolation, independent of render rate. The stage uses X for the action direction and Y up. Use the actual route direction at capture and check handedness, actor order, scale and orientation in Unity. Check for mirrored meshes or bone roll differences before tuning timing.

| Seconds | Sample | Required action |
| --- | --- | --- |
| 0–1.1 | 0–33 | Sheru reaches the shoulder from behind. Santa stops and turns to face him. |
| 1.40 | 42 | First face punch. Santa's head and shoulders recoil. |
| 1.97 | 59 | First belly punch. Santa folds forward. |
| 2.57 | 77 | Second face punch. Santa recoils in the other direction. |
| 3.23 | 97 | Final belly punch. Santa doubles over and holds his stomach. |
| 4.80 | 144 | Santa settles on his knees. Hand control to the existing result or recovery flow. |

## Find the real trigger and keep it authoritative

Trace Assets/3D Runner Engine/Scripts/Gameplay from D3EnemyController through runner.InitArrest(), D3Controller.Arrest(), D3AnimationManager, D3GameController, D3GUIManager and Assets/SantaUI/Runtime/SantaGameUI.cs. Inspect all writers of life, IsArrest, showSumGUI, pause, animator speed and result flags. Confirm the branch still follows this path.

- Keep existing grounded, distance, lane, collision, power-up, cooldown, pause and life checks. Only an accepted Sheru capture of Santa may start the sequence. A nearby officer, a stumble, an obstacle-only death or a level completion must not trigger it.
- Establish one capture token before starting any coroutine, callback or result transition. Prevent double starts from repeated collisions in the same frame. The baseline mixes StopCoroutine by name with StartCoroutine by enumerator. Track the actual handle or use an explicit state with idempotent cancellation.
- D3EnemyController.Arrest currently marks caught, stops pursuit, triggers IsCatch, plays audio, subtracts decreaseLife and shakes the camera. Preserve one authorized gameplay outcome. Separate presentation from the existing deduction if needed. Never subtract life once per punch. No impact should add rewards or reset a run.
- D3Controller currently invokes IsSArrest and waits 0.5 seconds. Extending that wait alone is insufficient. Trace any independent game-over polling and result UI. Prevent the standard clips, camera shake, result panel, ads, automatic hiding or pause from cutting the sequence short. Release a deferred outcome once on completion or safe fallback. Preserve ordinary nonterminal recovery and terminal fail/revive eligibility.
- Freeze movement, scrolling, pickups, new hazards, scoring and player input during capture using existing game state. Preserve previous pause and speed. FourHitCatch uses scaled delta time. If the kit stops time during arrest, use an explicitly controlled presentation clock that still respects a real pause and background suspension. Do not unconditionally set timeScale to one.

## Adapt and polish

Prefer a small coordinator with one owner for start, completion and cancellation. Reuse clean visual copies if this avoids conflicting Animator, IK, physics or pooling writes. Do not instantiate entire gameplay prefabs with duplicate managers or triggers. If posing live skins, cache and restore every affected transform, enabled flag, animator setting and camera value. Bind once, invalidate the cache on a skin swap, and release event subscriptions.

Validate the motion data and required deform bones before hiding live characters. Optional unweighted helpers may be absent. Check bind pose orientation, nonuniform scales and parent order. The preview writes world positions on each frame. Verify against the imported rigs for stretching and retarget if needed. If a skin is missing, optimized, or incompatible, recover through the original arrest flow without losing a life twice. Do not leave actors invisible or the game frozen.

Align the opening with actual contact. The clip contains forward movement, so offset the stage to avoid teleporting backward or replaying a long chase. Keep boots and knees on the visible ground. Correct sliding, wrists, fists, hand penetration, hat clearance and Santa's hands at the belly. Check samples around all impacts from the side and front. Use a short camera blend to a readable side or three-quarter shot with both full bodies visible in the actual portrait viewport. Check walls and obstacles, near clipping, safe areas and existing banners. Restore the normal camera before playable recovery. Keep one active camera and audio listener.

Use the four Impact events once each, even across skipped frames. Use existing suitable sounds or original light cartoon effects, respecting mute and volume. Avoid overlapping the original catch cue or excessive shake. Keep the action non-graphic. Confirm cancel, retry, revive, scene exit and destruction restore all owned state. No delayed callbacks from the previous run. Avoid per-frame allocations or searches. Record first-use cost, steady-state GC and repeated-run memory.

## Test, inspect and deliver

Run Editor compile and Play Mode in this project. Fix and rerun failures. Use genuine gameplay collisions. Automated inputs are acceptable. Calling Play(), invoking Arrest() directly or forcing the fail panel does not demonstrate integration.

| Run | Evidence required |
| --- | --- |
| Real catches | Levels1, Levels2, Levels3 and Infinity wherever the chaser is enabled. Include left, middle and right lanes, turns and representative speeds 7, 12.5 and 18 where supported. |
| Negative controls | NoEnemy, clean pursuit, near miss, shield/board or other protected state, another character, ordinary obstacle loss and a level win. Verify original behavior. |
| Lifecycle | Terminal catch, remaining-life outcome if supported, paid revive, second catch, retry, return to menu, pause/resume and interrupted scene. Confirm exact life and wallet deltas. |
| Timing | At 30 and 60 fps and under a frame hitch, verify one start, four ordered impacts, one finish, no early panel or duplicate rewards. Record timestamps, contact gaps, clipping and total duration. |
| Stability | Repeat at least ten cycles. Check console, camera, listener, input, pooled objects, memory and event duplication. Compare against baseline. |

Save evidence under docs/Runner/SheruSantaCatch/Integration/. Include REPORT.md, TEST_RESULTS.csv with route, character, speed, lane, frame rate, expected, actual, status and evidence path, plus timings, profiler observations and screenshots at the four contacts. Mark missing evidence as unverified. Record the tested code SHA and publish the evidence commit.

**Required video** — Gameplay_Sheru_Catches_Santa.mp4. Record a continuous real Unity Game view with game audio and visible HUD. Start several seconds before the mistake, show pursuit, real catch, turn, all four impacts and reactions, then hold on the actual result and show revive or retry returning to play. Capture native portrait, preferably 1080×1920 at stable 60 fps or 30 fps if necessary. Use H.264/AAC. Include a second capture for a repeat catch or recovery if needed. Watch the exported file, confirm duration, audio and framing. Never substitute the offline preview, a standalone rig test or a montage for gameplay. Label Editor footage accurately. If blocked, document the exact failure and continue every available check.

Commit only intended assets, required Unity metadata, scripts and evidence. Push to the integration branch, verify remote reachability, and open a review PR against the active compatible runner branch. Do not merge. Return the playable video first, then the repository, branch, full SHA, PR, report and test links, results and remaining issues. Follow repository media size and LFS conventions. Provide an accessible direct video link if the capture needs separate hosting.
