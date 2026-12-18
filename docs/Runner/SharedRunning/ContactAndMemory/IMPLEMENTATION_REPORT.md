# Planted running contact and Editor memory investigation

Reviewed baseline `f558976c3b35c7a418f19a53549b71d45b688cd1`, on `codex/santa-gift-split-buy-send`. Unity 6000.6.12f1 was used through its connected native Pipeline/Codex CLI. The previous 319 MiB increase was the difference between the earlier long-lived Editor's Distance500 and shared-motion warm-Home samples.

## Diagnosed motion

The previous solver recomputed the ankle's ground target from normalized phase. When the source shoe approached or left the stance window, blending toward the raw ankle trajectory could move an almost-grounded shoe along the road. In addition, pitching the shoe around the ankle displaced the actual heel or toe contact, and horizontal reach clamping could drag the shoe back toward the hip. The existing model calibration and flat anatomical shoe orientations were valid.

The updated visual contact pass retains a world-space footprint for each stance. It compensates for the current rolled sole point using the corresponding point in the flat boot, transfers smoothly into the original swing, and lifts the shoe when the physical reach of the animated leg is exhausted. The contact buffer resets on interrupted animation and landing, and remains coherent across a paused run. The original 0.994 limb-reach limit and capped 85 mm visual pelvis correction remain in place. The actual physics capsule, jump impulse, running speed, state rates, root, camera and curved-world rendering retain their existing behavior.

Within the run fit, segment lengths are measured once and reused for pelvis fitting and the two-bone solve. Full-weight solutions assign the existing calculated rotations directly. The production contact pass adds two small runtime value fields and a footprint anchor per shoe, with no per-frame managed collections, mesh baking, texture generation or native asset copies.

## Actual contact comparison

The before and after owner-project Play Mode captures use the same catalog, routes, physical speeds, native skinned mesh vertex indexes, and camera offsets. Each character/speed has 120 fixed-clock actual gameplay frames at 120 Hz. Santa also has a 384-frame 240 Hz close measurement at speed 18 on a fresh flat approach. Two shoes and both distance cutoffs are measured separately. Actual skinned vertices that lie within a cutoff in consecutive frames contribute their world-space planar displacement divided by the actual capture step. The figures below average the 16 per-shoe means, each of which is weighted by the number of contact-vertex pairs.

| Physical speed | Within 25 mm before / after (m/s) | Reduction | Within 12 mm before / after (m/s) | Reduction | Final minimum sole clearance |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 7 | 1.228 / 0.090 | 92.7% | 0.572 / 0.023 | 96.1% | 4.14 mm |
| 12.5 | 2.364 / 0.159 | 93.3% | 0.928 / 0.037 | 96.0% | 4.03 mm |
| 18 | 3.436 / 0.218 | 93.7% | 1.219 / 0.064 | 94.7% | 4.06 mm |

At speed 18 in the additional 240 Hz Santa measurement, the left/right 25 mm surface means changed from 3.288/4.210 to 0.211/0.229 m/s. The stricter 12 mm surface means changed from 1.716/2.602 to 0.031/0.046 m/s. The final left and right shoe each had 49 frames inside the 12 mm support region, compared with 66 and 65 originally. The original longer low-height intervals included sliding during the approach and release. The final footprint and roll keep the load-bearing contact nearly stationary during the shorter stance and the swing clears the road smoothly. At the measured high speed, some genuine heel/toe roll motion and sampling residual remain.

All 50 measured foot/clock rows (48 base sweep rows and two high-resolution Santa rows) had zero inverted-foot frames and zero penetrating frames at the -2 mm measurement threshold. Root movement before/after differed by at most 0.00000019 units/s and normalized cycle cadence by at most 0.00000054 cycles/s in the fixed-clock samples.

- [Complete per-shoe comparison](FootContactComparison-After.csv)
- [Source measurement rows](Before/Gait/)
- [Corrected measurement rows](After/Gait/)
- [Actual Santa side-view comparison](VisualReview/Santa-18-Contact-Comparison.jpg)
- [Actual rear-view roster comparison](VisualReview/Roster-18-Rear-Comparison.jpg)

## Measured allocation corrections

The fresh published-version CPU capture contains 102 native main-thread PlayerLoop frames. The resolved GC.Alloc stack for `D3Item.Update` identifies `Transform.GetEnumerator` called by `ShowMesh` (32 bytes for the recorded representative allocation, 1,472 direct bytes attributed to the callback in the captured window). The resolved `D3CoinRotation.OnTriggerEnter` stack identifies `Component.get_tag` and the marshalled string constructor (804 direct bytes from that callback). Additional item-start and item-trigger stacks include repeated component lookup. The native trace also includes real pattern instantiation and list growth, which are retained to preserve world generation.

The item mesh show/hide uses indexed direct-child traversal, retaining the order and active-state changes. Coin activation and moving-obstacle collision now use the configured Item tag through CompareTag and cache the same D3Item component through TryGetComponent. The item initialization loop caches the existing child reference. These changes preserve pickup handling, collider checks, obstacle damage, pool lifecycle, moving-item coroutine timing and the coin animation callback.

Production paths:

- `Assets/Runner/Scripts/SharedRunningContact.cs`
- `Assets/3D Runner Engine/Scripts/Gameplay/D3Item.cs`
- `Assets/3D Runner Engine/Scripts/Gameplay/D3CoinRotation.cs`

The production clips, controllers, prefabs, original Santa and roster artwork, UI, saved scenes, environment, camera, shader and performance settings are preserved. The existing user's uncommitted renderer edits stayed in the project and were also copied into the isolated profiling project. The tests do not use additional packages, builds or phones.

## Native test coverage

See [test results](TEST_RESULTS.md) for individual native outcomes and [memory report](MEMORY_INVESTIGATION.md) for measured resource attribution, the fresh historical comparison and final resource counters. The recorded harness compilation and physical-road diagnostic failures are retained with explanations and the subsequent successful retests. The installed Unity Pipeline documentation consulted covered connectivity, lifecycle and observability, scripts, build/compilation and capture.
