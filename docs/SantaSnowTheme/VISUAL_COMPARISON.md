# Approved reference and actual Unity output

The owner-approved image is the design reference, not an after screenshot. All other linked PNGs below came from native Unity GameView rendering with consistent capture code and no image repainting, filtering or color correction. The exact reference SHA-256 is recorded in the implementation report.

| Approved concept | Original native frame | Snow native frame |
|---|---|---|
| ![Approved](Evidence/Approved_Snow_Gameplay.png) | ![Original](Evidence/Screenshots/Matched720_Opening_Original.png) | ![Snow](Evidence/Screenshots/Matched720_Opening_Snow.png) |

The two native frames share resolution, paused game frame/time, camera matrix/pose, lights and quality. Original control and original restored images are pixel-identical, including at 1080x2400. Their native render/resource counts also match. See `Evidence/PIXEL_RESTORE_COMPARISON.json` and `PERFORMANCE_SANITY.csv`.

| Native view | Before | After |
|---|---|---|
| 1080x2400 gameplay | [Original](Evidence/Screenshots/Matched1080_Opening_Original.png) | [Snow](Evidence/Screenshots/Matched1080_Opening_Snow.png) |
| Bridge approach, gameplay camera | [Original](Evidence/Screenshots/Matched720_Bridge_Approach_Original.png) | [Snow](Evidence/Screenshots/Matched720_Bridge_Approach_Snow.png) |
| Roofs, ridges, facades and warm windows | [Original](Evidence/Screenshots/Detail_Roof_Facade_Original.png) | [Snow](Evidence/Screenshots/Detail_Roof_Facade_Snow.png) |
| Fence/post snow caps and rail edges | [Original](Evidence/Screenshots/Detail_Actual_Fence_Posts_Original.png) | [Snow](Evidence/Screenshots/Detail_Actual_Fence_Posts_Snow.png) |
| Near-road stone detail and curbs | [Original](Evidence/Screenshots/Detail_Near_Road_Original.png) | [Snow](Evidence/Screenshots/Detail_Near_Road_Snow.png) |
| Additional facade/ledge angle | [Original](Evidence/Screenshots/Detail_Fence_Ledge_Original.png) | [Snow](Evidence/Screenshots/Detail_Fence_Ledge_Snow.png) |

Detail camera poses/canvas toggles are inspection fixtures, not a delivered camera/UI change. The dedicated fence pair contains the final measured-UV snow-cap bake. Roof/road/bridge pairs were recaptured with the final delivered texture files.

| Final ordinary route, no controlled shield pickup | Actual 720x1280 view |
|---|---|
| Infinity runner | [Snow](Evidence/Screenshots/Final_Snow_GameSceneinfintyRunner.png) |
| NoEnemy | [Snow](Evidence/Screenshots/Final_Snow_GameSceneNoEnemy.png) |
| Variant1 | [Snow](Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant1.png) |
| Variant2 | [Snow](Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant2.png) |
| Variant3 | [Snow](Evidence/Screenshots/Final_Snow_GamePlayCurvedVariant3.png) |

Visible roofs/ledges now have white/pale-blue snow, existing walls remain detailed lighter materials, windows remain warm, road stone/worn detail remains readable, and fence tops retain wood contrast beneath their frost. The original mesh silhouettes, lanes, curb proportions, curved rendering and actual obstacles remain.

The concept's illustrated overhang thickness is absent because no geometry was added. Existing route-specific sky/light colors remain, so NoEnemy dusk is more blue/purple and Variant3 retains its cyan sky. The production chaser presentation and HUD remain as established, rather than copying illustrated character/HUD changes from the concept. These are retained constraints, not hidden model or pipeline changes.

The road's sharp bright/dark bands come from existing hard shadows. A temporary receiveShadows-off diagnostic removed them using the same texture; all flags were restored. `Diagnostic_Road_ReceiveShadows_Off.png` is labeled diagnostic and is not the delivered after appearance. No lighting/shadow adjustment was retained to mimic the concept.

Source UV overlays, the measured fence coverage mask, protected monster/spider/owl pixel comparisons and original-alpha checks are available in `Evidence/UVLayouts` and `ALPHA_DIMENSION_AND_PROTECTED_PIXEL_CHECKS.json`. No added footprints, new road markings, opaque screenshot background or global white-filter substitute was used.
