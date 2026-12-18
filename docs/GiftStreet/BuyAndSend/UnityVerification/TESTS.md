# Editor test matrix and evidence guide

[Summary](REPORT.md) · [Body review](BODY_REVIEW.md) · [Trace counts](TraceIndex.csv) · [Console](Console.json)

## How to read the tests

The connected Windows Unity Editor used real MainScene, GameScene, the existing controls, both owner prefabs, permit and catalog. Unity CLI and Pipeline ran temporary Editor scripts outside Assets. The scripts waited for the correct scene and panel, cast a UI ray at the selected control, and sent press and release positions through a virtual Touchscreen device and `InputSystemUIInputModule`. A temporary listener counted callbacks. Control actions ran through the game's EventSystem. For most taps the press was held three frames, for the two recorded taps four. There was no physical touchscreen test.

Game data came from isolated Editor fixtures. The owner profile was backed up with exact types, tested against the intake snapshot before isolation and checked again after restoration. Only named fixture keys were used. No blanket preference clearing. One early rehearsal had an already-delivered first gift before the next automation began. Its cause is unknown. The retained free test explicitly starts its **measured** interval at the empty fixture row, then checks 300 idle frames. The earlier state is visible in its Initial row. The retained tests do not establish the source of that earlier delivery.

## Visits and safety

| Case | Method and observation | Evidence |
|---|---|---|
| Free start | Empty ledger, bank 0, lives 0. Waited on Home. Gift Street and Send Free Gift granted one chocolate upon valid load. Played through handoff, house lit, 1/10, next price 100, still zero lives and bank. | [Trace](Traces/Free.json) · [Start](Screens/FreeHome.png) · [Quote](Screens/FreeQuote.png) · [Hand over](Screens/FreeHandoff.png) · [Return](Screens/FreeReturn.png) |
| Earn 60 on the track | NoEnemy, opening bank 100, chocolates delivered. Automated keyboard inputs drove the actual runner through pickup triggers. Zero revives. 94.1 simulation seconds measured after crossing 11 m. At 702.48 m the test set run life to zero to settle exactly 60. Cancelled the quote through Later. Bank 130, saved 30. | [Trace](Traces/Natural.json) · [Per-frame input](PickupRun.csv) · [Result](Screens/Natural60.png) |
| Buy & Send | Started from the cancelled quote's unchanged state. Bought one teddy. One confirmation, one debit after validation, 130 → 60. Walk, knock audio source, exchange, light and Home 2/10, zero ready. Reopened progress. | [Trace](Traces/NaturalFilm.json) · [Video](Videos/NaturalBuySend.mp4) · [Quote](Screens/NaturalQuote.png) · [Reopen](Screens/NaturalReopened.png) |
| Persistence | Stopped and restarted Play. Confirmed the same two deliveries and balance. A controlled +300 funded the next gift. Sent manually, saw both earlier lights restored in a new stage and the third handoff. | [Trace](Traces/ReopenTeddy.json) · [New visit](Screens/ThirdWalk.png) |
| Separate Infinity test | Invoked live one-coin item pickup handlers to reach 60. Verified record and failure paid once, repeated cancellation and filmed a second actual purchase. | [Earnings](Traces/TeddyEarn.json) · [Visit](Traces/Film.json) · [Recording](Videos/BuyAndSend.mp4) |
| Existing queue | At zero bank with one gift ready, a shortfall of 170 disabled purchase. Touch did nothing. Normal Send Santa dispatched free. A second case with 40 saved bought one extra at 110, sent both and left 390 of 500. Each pair of rapid confirmation taps produced one action. | [Trace](Traces/Queue.json) · [Disabled](Screens/Insufficient.png) · [Free dispatch](Screens/SendSanta.png) · [Add](Screens/BuyAdditional.png) · [Second](Screens/QueueSecond.png) |
| Cancel and revalidate | Escape left the panel open without charge. Later closed it. Injected application pause during validation cancelled the request. Changing the bank before confirmation or during validation invalidated the quote without an additional debit. | [Trace](Traces/Guards.json) · [Stale](Screens/Stale.png) |
| Failed stage requests | Replaced the pending resource request in memory with a missing path, then the other real neighborhood. Both reported an expected error and retained the exact ledger. Retry on the empty queue validated without charge or walk. | [Missing](Screens/Missing.png) · [Mismatch](Screens/Wrong.png) · [Console](Console.json) |
| Interruption after payment | Forced interruption after 128 → 58 and before handoff. A subsequent Play session still had one ready. Only explicit Send Santa resumed, delivered, and left 58. | [Interruption](Screens/Interrupted.png) · [Restart](Screens/RelaunchPaid.png) · [Trace](Traces/ResumePaid.json) |
| Migration | v1 and v2 fixtures, ¼ and ¾ carry, with and without a pending journal. Repeated recovery preserved credits, savings and fractions. Checked v1 rollback journal. A migrated marker with missing v3 state blocked stale replay. Restored that fixture from the known matching state. | [Eight combinations](Traces/Migration.json) |
| Shop | A 2,000-coin Hoverboard Key charged the existing 100,000 balance, leaving 98,000. Savings stayed at 38¾ with identical serialized gift state. Virtual currency only. | [Trace](Traces/Shop.json) · [Before](Screens/ShopBefore.png) · [After](Screens/ShopAfter.png) |

## Five route settlement tests

Each row used the real selector and Play button, started the live route, crossed 11 m, then assigned **controlled run totals** for exact boundary assertions. Setting the run life to zero triggered failure. The initial bank of 1,000 rose to 1,050, with 50 saved. Revive spent one life and retained the receipt. A cumulative 120 left 1,060 and 60 saved. Retry kept the queue and assigned a fresh receipt at settlement. Returning Home, viewing progress and choosing Later did not dispatch.

| Route | Loss at 100 | After revive at 120 | Additional result |
|---|---|---|---|
| [Infinity](Traces/Infinity.json) | [50 / 50](Screens/InfinityLoss.png) | [60 / 60](Screens/InfinityRevived.png) | [101](Screens/InfinityOdd101.png) then [1](Screens/InfinityOdd1.png) yielded 51 / 51 in total |
| [NoEnemy](Traces/NoEnemy.json) | [50 / 50](Screens/NoEnemyLoss.png) | [60 / 60](Screens/NoEnemyRevived.png) | [101](Screens/NoEnemyOdd101.png) then [1](Screens/NoEnemyOdd1.png) yielded 51 / 51 in total |
| [Levels1](Traces/Levels1.json) | [50 / 50](Screens/Levels1Loss.png) | [60 / 60](Screens/Levels1Revived.png) | [Record](Screens/Levels1WinRecord.png) and [win](Screens/Levels1Win.png), one 50 / 50 payment |
| [Levels2](Traces/Levels2.json) | [50 / 50](Screens/Levels2Loss.png) | [60 / 60](Screens/Levels2Revived.png) | [Record](Screens/Levels2WinRecord.png) and [win](Screens/Levels2Win.png), one 50 / 50 payment |
| [Levels3](Traces/Levels3.json) | [50 / 50](Screens/Levels3Loss.png) | [60 / 60](Screens/Levels3Revived.png) | [Record](Screens/Levels3WinRecord.png) and [win](Screens/Levels3Win.png), one 50 / 50 payment |

The level test placed the live distance at `4 × ScoreToWin + 3` for each retry. The controller ran its ordinary result and star logic. The test did not play the entire distance unaided. Endless record dialogs also settled once. The Home label in the returned footage shows Endless. The route used to collect the 60 is recorded directly in the GameScene trace and pickup CSV as NoEnemy. No navigation or mode behavior changed.

## Two complete streets

| Step | Bank after settlement | Observation |
|---|---:|---|
| [7,100 earned](Screens/FundBoth.png) | 3,550 | 1,750 funds Gift Street, 1,800 held for the locked street, no purchase from the bank |
| [17 more](Screens/HeldCap.png) | 3,567 | Held funds capped, 17 fully banked |
| [First tour](Traces/FirstTour.json) | 3,567 | Progress and Later waited. Send Santa, 2×, [tenth handoff](Tours/GiftStreet10.png), [finale](Tours/GiftStreetFinale.png). Unlock funded Lantern Lane once without dispatch. |
| [101 more](Screens/TwentyFunded.png) | 3,668 | All twenty funded, ten still waiting. 101 fully banked. |
| [Second tour](Traces/SecondTour.json) | 3,668 | Separate Send Santa, 2×, [tenth handoff](Tours/LanternLane10.png), [finale](Tours/LanternLaneFinale.png) and two completed streets persisted. |
| [107 more](Traces/PostStreet.json) | 3,775 | [All delivered](Tours/BothComplete.png). Full credit, no repeat tour. |
| [11 after Play restart](Traces/CompletionBoot.json) | 3,786 | Completion retained and all 11 banked. |
| [Separate last-coin test](Screens/AlmostFunded.png) | 1,799 → 1,901 | 3,598 with street one complete left the last wish at 499 of 500. An additional [103](Screens/LastPartial.png) gave the gift 1 and the bank 102. |

One Modes tap after the second tour at frame 49437 hit the intended button but had zero observed clicks. This stopped the trace **after** the persisted finale. The next trace repeated the action on the same state, including four mode-selection cycles and the next run. Two additional [first](Traces/BodyFirst.json) and [second](Traces/BodySecond.json) street tours tested Modes after the finales successfully. The single miss remains unexplained. No change to Modes was made.

## Portrait and capture checks

- **360×640** [Home](Layout/360x640Home.png) · [Buy](Layout/360x640Buy.png) · [Queue](Layout/360x640Queue.png) · [Shortfall](Layout/360x640Need.png)
- **720×1280** [Home](Layout/720x1280Home.png) · [Buy](Layout/720x1280Buy.png) · [Queue](Layout/720x1280Queue.png) · [Shortfall](Layout/720x1280Need.png)
- **768×1024** [Home](Layout/768x1024Home.png) · [Buy](Layout/768x1024Buy.png) · [Queue](Layout/768x1024Queue.png) · [Shortfall](Layout/768x1024Need.png)
- **1080×2400** [Home](Layout/1080x2400Home.png) · [Buy](Layout/1080x2400Buy.png) · [Queue](Layout/1080x2400Queue.png) · [Shortfall](Layout/1080x2400Need.png)
- **Simulated inset 360×640** [Home](Layout/Inset360x640Home.png) · [Buy](Layout/Inset360x640Buy.png) · [Queue](Layout/Inset360x640Queue.png) · [Shortfall](Layout/Inset360x640Need.png)

[All 22 final measurements](Traces/Layout.json) include [one saved](Layout/OneSaved.png) and [one missing](Layout/OneShort.png). No reported fit or hit-test issues. The tests checked one active foreground panel, the 90-unit reservation after safe area, visible control bounds, purchase overlap, center raycasts, TMP overflow, relevant ink and sliced savings fill width. Screen safe areas were full in the Editor. One extra test temporarily set the safe root anchors to (0.04, 0.03) and (0.96, 0.92). Each PNG with a capture sidecar was read at end of frame. The sidecar records the actual panel, dimensions, frame, UTC and SHA-256.

Both films use 720×1280, 30 fps, 863 consecutive captured Unity frames, a fixed capture clock and 48 kHz stereo mixer input. [Primary metadata](Videos/NaturalBuySend.json) · [Primary decode check](Videos/NaturalBuySend-encoded.json) · [Secondary frame log](Videos/BuyAndSend.csv) · [Secondary decode check](Videos/BuyAndSend-encoded.json). H.264 4:2:0 compression introduces small color differences. Compare [native frame 30](Videos/NaturalBuySend-NativeFrame30.png) with [decoded frame 30](Videos/NaturalBuySend-DecodedFrame30.png). The first capture reached audio peak 1.0. The primary capture used lower temporary music and SFX levels. Both decoded through the end. Visual inspection used sampled video frames and native captures. This was not a listening test or a real-time device benchmark.

Tools included using-unity, Unity CLI, Unity Pipeline, Unity's bundled .NET 8 SDK and video-understanding. The supporting guidance covered the CLI and Pipeline integration, common workflows, Play Mode verification, diagnostics, connectivity, Editor lifecycle, scripts, compilation, scenes, runtime and capture. Test scripts and private profile data stayed outside the runtime project assets. The isolated [QA runner](../QA/run.py) was run against the checkout. Earlier temporary automation compilation and input-teardown issues were corrected before the retained runs.
