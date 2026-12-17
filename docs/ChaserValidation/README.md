# Chaser implementation and publication

Publication requested on December 17, 2026. The pursuit implementation is saved; the original seven-section acceptance remains **PARTIAL**, not fully passed. The six full recordings and earlier smokes below are real Editor evidence, but precede the last stall-handling correction. Do not treat them as recordings of every byte in this commit. [Tests.csv](Tests.csv) separates completed checks from pending work.

Starting revision: `4840b5946ceede6bd6b3498806bdd804900c7e62`, branch `main`, [SantaEndless](https://github.com/asadsheikh257/SantaEndless). No reset or history rewrite. Unity 6000.6.12f1, RX 570 / Direct3D 11, Fantastic quality, shadow distance 60. These are Editor checks, not phone or GPU performance results.

Implementation commit [a7ec209839735481adf99572d30aab958ad8e36d](https://github.com/asadsheikh257/SantaEndless/commit/a7ec209839735481adf99572d30aab958ad8e36d) was pushed to origin/main and independently resolved through GitHub. [RemoteBytes.json](Verification/RemoteBytes.json) records successful public HTTPS retrieval and matching SHA-256/byte counts for all fifteen videos, all four pursuit scripts, README and Tests.csv at that exact revision. The subsequent publication-verification commit changes reports/tools only; it does not change those source or video blobs. [RemoteBranch.json](Verification/RemoteBranch.json) records the branch readback before that reporting commit.

## Cause and behavior

The old officer spawned ten metres ahead, used Santa's live lateral position for its visible body, hid after a short presentation timer, and mixed follow distance, display offsets and catch eligibility. The live serialized gaps were 1.5 / 1.5 / 0.5 / -1 metres. The recorded baseline crosses ahead and has about 1.79 metres of trail error.

The officer now starts behind the actual runner and follows a bounded 192-sample horizontal trail. Clean running releases the gap; eligible nonfatal contacts close it. Visibility follows separation, independently of the preserved two-second camera cue. The officer anticipates its own obstacles with existing clips. Catch requires visible, grounded, unprotected close contact and uses the existing consequence path. See [Chaser.md](Chaser.md) for exact rules and four changed source files. No camera, UI, scene, environment, spawning-layout, player-physics, economy or stride asset changes are included.

The last correction accounts for expected travel when detecting resets: a 350 ms stall at speed 18 previously reseeded an ordinary six-metre advance as a teleport, pulling the officer forward. [BeforeStall.json](Verification/BeforeStall.json) and [AfterStall.json](Verification/AfterStall.json) show the corrected gap progressing from 4.554 to 5.021 m instead of resetting to 2.35 m. The saved source was retested for that case; the longer movies have not been repeated after it.

## Recordings

All six full takes are independent consecutive Game view exports, 720 × 1280, H.264, fixed 1/30 or 1/60 simulation, with normal collision and inputs. Playback is 1× simulation time. They establish motion, not live frame rate. Source hashes, render-frame indices, speed, input, health and pursuit state accompany each MP4. [VideoRegister.csv](VideoRegister.csv) gives duration, cadence, frame count, gaps, duplicates, wall time and file SHA-256. Each has over 60 seconds, 1,801 or 3,601 decoded frames and zero source gaps/duplicates. Visual review was sampled with event inspection; a complete normal-speed watch of every final take is still pending.

| Speed | 30 FPS | 60 FPS |
|---|---|---|
| 7 | [Santa_07_30fps](Videos/Santa_07_30fps.mp4) | [Santa_07_60fps](Videos/Santa_07_60fps.mp4) |
| 12.5 | [Santa_12p5_30fps](Videos/Santa_12p5_30fps.mp4) | [Santa_12p5_60fps](Videos/Santa_12p5_60fps.mp4) |
| 18 | [Santa_18_30fps](Videos/Santa_18_30fps.mp4) | [Santa_18_60fps](Videos/Santa_18_60fps.mp4) |

Compare [Before30](Videos/Before30.mp4) / [After30](Videos/After30.mp4) and [Before60](Videos/Before60.mp4) / [After60](Videos/After60.mp4). The original defect is visible during the opening two seconds. Corrected clean separation occurs at about 5.60 / 5.63 s. In [Recovery30](Videos/Recovery30.mp4) / [Recovery60](Videos/Recovery60.mp4), a real consumed board renews pursuit. In [Revive30](Videos/Revive30.mp4) / [Revive60](Videos/Revive60.mp4), three real board losses lead to a catch near 6.43 / 6.45 s, Fail near 7.47 s and paid revive near 7.50 s. Wallet 20 → 19 on failure → 18 on revive follows existing policy. These recordings do not call ResetCount to stage the chase. [Natural](Videos/Natural.mp4) is normal-timing footage without a speed hold, but only about 10.5 s: it does not reach the first natural speed increase and does not satisfy the requested progression recording.

[Events.csv](Verification/Events.csv) and [Path.csv](Verification/Path.csv) provide timecodes and movement measurements. In the full takes there are no clean-run arrests or officer crossings ahead. Measured lateral trail errors are below 0.1 mm for sampled visible roots. This is root/path evidence, not proof that every animated limb or random obstacle is clear. `visible` means the presentation object is active; it is not a measured camera-frustum test. Revive resets position, so aggregate root speed across that reset is not a valid running-speed measurement.

## Tests and performance limits

Earlier [Smoke.json](Verification/Smoke.json) covers all eight characters and all five routes, three view sizes, pause, Home cleanup and re-entry. These are brief smokes, not full level completions or a complete fail/revive/retry matrix. Actual follower flags: Infinity, Levels1 and Levels2 enabled; NoEnemy and Levels3 disabled. More extensive `Routes` automation is present in the tools but **was not successfully run** for this delivery.

The six-second 120 Hz foot diagnostics and [Contact120.csv](Verification/Contact120.csv) contain sparse or transition-contaminated contact windows. Missing samples are inconclusive. They cannot prove that all high-speed heel/toe drift or every pose fault is eliminated. The player's existing stride code is preserved.

| Editor timing, normal delta, 30 s warm-up + 120 s measured | Actual FPS | P95 frame ms | Status |
|---|---:|---:|---|
| BaselineV2 Home, target 60 | 59.973 | 18.764 | One baseline trial |
| BaselineV2 speed 7, target 60 | 59.988 | 19.502 | One baseline trial |
| Final matched 7 / 12.5 / 18, 30 and 60 targets | — | — | Not completed |

[Profiling/README.md](Profiling/README.md) explains other partial and rejected trials. There is no valid before/after performance claim, no final allocation-stack attribution and no phone result.

## Memory finding

The test harness itself retained destroyed scene wrappers and prefab references across separate dynamically loaded assemblies. Clearing only those helper references followed by one ordinary scene round trip reduced used memory by approximately 67.57 MiB. The separately overlapping texture counter fell about 119.33 MiB. Do not add those categories. [Memory/README.md](Memory/README.md) documents the retaining fields and raw counter evidence. This does not explain all of the historical +81.73 or +145.17 MiB differences or prove the production game leak-free. The corrected fresh-process before/after soak and cycle comparison remains pending.

## Preservation and publication checks

Only the four pursuit scripts and this report/evidence directory belong to the chaser commit. Santa material code, shaders, mask, metadata and material reports remain local, independently backed up and hash-verified in [MaterialPreservation.json](Verification/MaterialPreservation.json). The local D3GameController retains its SantaSurface binding. The staged chaser-only version omits that one unrelated line so the remote code compiles without an uncommitted dependency. [PublicationSource.json](Verification/PublicationSource.json) compares the chaser source, staged blobs and private test copy. No material working file is rewritten by staging.

The [publication Console](Verification/PublicationConsole.txt) reports no current errors or compilation failure. The owner Editor remained stopped on LoadingScene, and no owner Play session or save mutation was performed during publication. Historical SAVE_RESTORATION_FINAL_READBACK.json is a failed comparison from an earlier session; it is retained as a limit, not claimed as a pass. Later owner progress was not overwritten with an older checkpoint.

A fresh private Editor launch was blocked by `Mobile Dependency Resolver required`; after reopening that private copy in batch mode, Pipeline status requests timed out at 60 and 10 seconds. The owner Editor remained responsive. The private process was closed; no new regression pass is claimed from that attempt. No package, build, device or live-service work was performed. The remaining regression, final recordings, profiling and memory checks are pending acceptance work, not Git publication blockers.
