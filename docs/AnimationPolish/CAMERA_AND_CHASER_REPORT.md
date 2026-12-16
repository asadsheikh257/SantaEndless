# Camera and chaser

The production camera previously wrote its position in three places. FixedUpdate clamped the height, LateUpdate lagged the runner by roughly 0.2 seconds in both directions and the impact coroutine replaced the follow position. The police root also copied player height and its animated hip had a backward offset. During fast descent that combination brought the police body into the lens. See the [original A/B](../AnimationRefresh/Evidence/LEGACY_SECOND_JUMP_CAMERA_AB.json) and [live baseline](Evidence/RuntimeTests/CameraBaseline.json).

## Correction

D3CameraFollow now writes one follow pose in LateUpdate. Forward position follows directly. Horizontal, vertical and pursuit offsets use exponential response times of 105, 95 and 170 ms exposed in the Inspector. The vertical tracking error is bounded to 45 cm on ascent and 32 cm on descent. Impact is a 200 ms decaying lateral disturbance. No FOV change, extra gameplay camera, input smoothing, physics or curvature changes. Replacing random shake with a deterministic offset stops shake consuming the global random stream. Later randomly generated layouts can consequently differ after an impact. No generator rules were edited.

D3EnemyController offsets only the collider-free Bip001 visual after animation and restores the local pose before the next evaluation. The pursuit root, eligibility flag, collision, chase timer, ResetCount and arrest decisions retain their owners. During pursuit the body stays to one side, keeps the authored police motion and does not inherit the player's high flight a second time. The camera can lose sight of the chaser during the high arc by design. The catch uses closer separation. No transparent replacement or material instance.

## Barrier regression found during recording

The overhead obstacle could fill the view *after* passing the player. Compare [first recording](Evidence/RuntimeTests/PassedBarrierBefore.mp4) with [corrected slides](Evidence/Videos/Slide.mp4). A bounded nonallocating corridor query immediately before culling suppresses the intersecting passed obstacle meshes for this camera. Post-render and disable restore them. No forward obstacle is intentionally hidden before its collider centre crosses the runner. The obstacle remains active and collidable. The deliberate cutoff can be visible as the barrier leaves play. Only recognised kit obstacles are handled, not arbitrary architecture or more than 32 simultaneous overlapping colliders.

## Verification

[Framing records](Evidence/RuntimeTests/Framing.json) contain end-of-frame baked mesh projections for all five routes. These are undeformed mesh projections, supplemented by real curved-world framebuffer captures. See [double jump](Evidence/Videos/Double.mp4), [lanes](Evidence/Videos/Lanes.mp4), [pursuit and catch](Evidence/Videos/Chase.mp4) and [mixed gameplay](Evidence/Videos/Mixed.mp4). The chase recording pulses the existing ResetCount method three times to stage pursuit. The game decides the catch. In the JSON, enemyStopped can also indicate a boost, so it is not by itself proof of arrest. The chaser is intentionally absent on NoEnemy. Coverage is sampled and cannot rule out every possible random layout or input sequence.
