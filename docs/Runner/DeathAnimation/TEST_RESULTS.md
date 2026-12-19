# Unity Editor verification

**Result: 103 of 103 assertions passed on the final implementation.** Native compilation completed with zero errors. The final Console reports zero errors and one warning, matching the baseline Console warning count.

Tests ran in the connected Unity 6000.6.12f1 Editor using the actual LoadingScene, MainScene and the endless distance-level entry into GameScene. The isolated profile selected the production roster and seeded 50 lives and eight board uses through the existing save API for each run. Named hazards were placed ahead of the live capsule using the real route pool or the original local prefab. Health, the impact animation, the failure panel and revive were driven by the actual game logic. Speed fixtures used the established 7, 12.5 and 18 units/s range.

| Final suite | Assertions passed | Evidence |
| --- | ---: | --- |
| Santa, four different fatal obstacles, two revives and retry | 33 | [Checks](SantaHazards-Checks.json), [pose samples](SantaHazards-Frames.json) |
| Sofia, Maria, Brad, Ross, Mark, Karen and Peter | 49 | [Checks](Roster-Checks.json), [pose samples](Roster-Frames.json) |
| Board, shield and rocket/sprint protection | 11 | [Checks](Protections-Checks.json) |
| Santa jumping into a vehicle and falling to the road | 8 | [Checks](AirborneImpact-Checks.json), [pose samples](AirborneImpact-Frames.json) |
| Original police pursuit and catch | 2 | [Checks](PoliceCatch-Checks.json) |
| Total | **103** | [Machine-readable summary](VerificationSummary.json) |

## Actual impact playback

| Live hazard | Runner speed | Result |
| --- | ---: | --- |
| `Barrier` | 7 | Shared fall, existing failure screen, successful revive |
| `Zomebie_01` (zombie) | 12.5 | Shared fall, moving hazard holds at the fatal contact |
| `BusMoving` (the route's moving vehicle) | 18 | Shared fall, clear landing, unchanged life cost and successful revive |
| `Obstacle_Roll` | 7 | Standing impact against the overhead barrier, shared fall and real retry |
| `Bus` during the actual jump | 7 | Impact about 0.687 m above the road, visual fall to ground with the capsule's original terminal behavior |

Each of these used a real component collider. The four ordinary Santa hazards above were active route-pool instances. The airborne case used the exact original static vehicle prefab staged in the live scene before the normal jump could clear it. The board was consumed on its protected collision. Shield and mounted sprint retained health 1. The police-catch test reached its distinct `IsCatch` state through the existing pursuit-stage and proximity logic.

The failure panel still appeared at 1.00 game seconds after each recorded fatal impact. Every tested fatal impact reached normalized clip phase 1.0. Health remained at zero after the fatal contact, the normal capsule height and radius retained their values, and the original approximately 0.42 m measured controller setback remained consistent. The player used the existing normal running controller on revive/retry. The officer cleared the fall sightline during obstacle deaths.

The sampled lowest skinned surface during the fall was 3.9 mm above the flat road reference for the grounded Santa cases and 4.4 mm for the airborne case. The worst sampled penetration across all eight characters was 17.2 mm for Karen. The mesh measurements use the actual baked skin relative to the calibrated road height. Landing and gameplay images were inspected visually, including the final corrected airborne coat pose.

## Portrait gameplay evidence

All three MP4 files are native 720 × 1280 Play Mode captures using the Editor's 30 FPS capture time step. The videos were decoded and their frame sequences visually reviewed. Each has zero skipped capture frames.

| Capture | Frames | Video | Extracted review frames |
| --- | ---: | --- | --- |
| Barrier, speed 7 | 62 | [MP4](Videos/Santa-Barrier-7.mp4) | [Frame sheet](Videos/Santa-Barrier-7-Review.png) |
| Zombie, speed 12.5 | 59 | [MP4](Videos/Santa-Zombie-12_5.mp4) | [Frame sheet](Videos/Santa-Zombie-12_5-Review.png) |
| Moving vehicle, speed 18 | 62 | [MP4](Videos/Santa-MovingVehicle-18.mp4) | [Frame sheet](Videos/Santa-MovingVehicle-18-Review.png) |

- [Santa's vehicle impact](Screenshots/Santa-MovingVehicle-18-Landing.png)
- [Side inspection](Screenshots/Santa-MovingVehicle-18-Landing-Side.png)
- [Airborne landing before correction](Screenshots/InitialAirborneCoatStretch.png) and [corrected landing](Screenshots/Santa-AirborneBus-Landing.png)
- [Overhead barrier](Screenshots/Santa-OverheadBarrier-Landing.png)
- [Successful revive](Screenshots/Santa-MovingVehicle-18-Revived.png)

The other playable characters' actual landing frames are [Sofia](Screenshots/Sofia-Barrier-Landing.png), [Maria](Screenshots/Maria-Barrier-Landing.png), [Brad](Screenshots/Brad-Barrier-Landing.png), [Ross](Screenshots/Ross-Barrier-Landing.png), [Mark](Screenshots/Mark-Barrier-Landing.png), [Karen](Screenshots/Karen-Barrier-Landing.png) and [Peter](Screenshots/Peter-Barrier-Landing.png). [Karen's side view](Screenshots/Karen-Barrier-Landing-Side.png) shows the retargeted pose of a more disproportionate rig.

## Corrections and retesting

The first native recordings displayed officer and moving-vehicle occlusion. Another moving contact exposed a second damage callback during the already-failed presentation. The airborne view exposed Santa's coat stretching from a pelvis-only correction. These specific defects were corrected and the impact suites were rerun. Early harness attempts also found the kit's numbered pool names, reusable inactive items, and the fact that `HideObj` relocates an item while retaining its active flag. The fixture was corrected to use the actual prefab registry, an owned upcoming instance when available and the actual relocation result. An initial airborne attempt jumped clear of the staged bus, so the repeat placed the same collider closer to the live player. Final results above use the corrected fixture and final compiled production code.

The [native graph comparison](NativeGraphComparison.json) confirms the existing other states, parameters, transitions, roster references and all five route failure-delay values. The saved [route-binding inspection](RouteBindings.json) additionally verified all 40 player bindings across the five routes. [Console status](ConsoleStatus.json) records the final compilation and console counts.

## Restored owner state and limits

[The restoration verification](OwnerRestoration.json) records all 40 original typed progress values restored with zero raw key/type/value differences. The 67 test-generated keys were removed. The [final Editor status](FinalEditorStatus.json) confirms the original saved LoadingScene is clean in Edit Mode, with auto-tick restored.

The live tests cover the active Endless runner route. All player bindings and delay settings in the remaining four route definitions passed native asset inspection. A separately named train is absent from the inspected active pool; the production moving vehicle is `BusMoving`. Android/device behavior and phone performance were not measured.
