# Movement quality

## Contact, cadence and lanes

The current gameplay root is responsible for motion. The existing Humanoid retargeting and authored XZ extraction are retained. Speed testing uses the real Rum blend trees and each player's own Avatar. The earlier exact source-travel calibration led to extremely rapid limb cycles at cap. [Ten-cycle measurements](Evidence/VERIFIED_PRODUCTION_SPEED_MATRIX.json) confirm increasing target-specific rates with zero accumulated root travel. Santa measured 2.50, 3.05 and 3.55 cycles/s at 7, 12.5 and 18. See [character matrix](CHARACTER_TEST_MATRIX.csv).

This is a deliberate animation compromise. Santa's source stride at 3.55 cycles/s accounts for about 8.25 units/s versus 18 of gameplay travel. The discrepancy is about 54% at cap. This measures extracted clip travel, not the instantaneous displacement of a planted toe. Some foot slip relative to road detail remains possible, especially at high speeds. Exact planted-foot locking is **partial**. Increasing cadence back to 7.74 cycles/s to remove that discrepancy defeats the smoothness goal. Extending the skeleton, changing world speed or adding full procedural leg solving was avoided. Left and right actions now blend in without delaying the actual lane input.

The first attempt to move the visual before animation was ineffective. [End-of-frame probe](Evidence/RuntimeTests/SoleProbe.json) shows the reset position, current mesh minimum, a temporary 22 mm lift and the measured response at 60 Hz. It placed the running contact near phase 0.31–0.51 and the deepest slide contact near 0.57. The delivered correction acts after animation on the existing SantaVisual only. It uses smooth contact intervals up to 22 mm for running and 27 mm for the deeper slide dip. There is no mesh baking, foot raycast or gameplay root motion in production.

Measured native mesh extrema in the straight-road Game view sequences follow. The y values are in metres, relative to the flat y=0 road. The mesh includes clothing. They do not measure GPU curvature or every possible transition.

| Recording | Lowest | Highest | Samples |
|---|---:|---:|---:|
| [7](Evidence/Videos/Run70.json) | 0.00032 | 0.0683 | 86 |
| [12.5](Evidence/Videos/Run125.json) | 0.00029 | 0.0742 | 86 |
| [18](Evidence/Videos/Run180.json) | 0.00036 | 0.0772 | 86 |
| [Two slides including recovery](Evidence/Videos/Slide.json) | 0.00070 | 0.0649 | 105 |

The higher sole positions are brief flight or recovery phases. The controlled sequences showed no persistent whole-body hover. The correction excludes other Avatars, board, sprint and special movement. The menu uses the original animated idle envelope and illustrated ground. It does not have a physical floor.

## Jumps and slides

The existing jump and JumpSecond motion duration derives from controller velocity and gravity. A second vertical arc is not added. Flight, rotation, landing, lane changes and recovery are visible in the [Game view](EVIDENCE_INDEX.md). Sliding retains the 1.5333-second source, its existing state-local rate and one-second action gate. Two S inputs on separate passes produced two 30-frame active windows at 30 Hz. The overhead barrier kept its existing trigger. Pausing does not change the existing roll timer semantics.

## Solid rendering and character coverage

Live Santa has one skinned mesh. Cloth and face/hands use the opaque curved surface shader in queue 2000. Only the supplier's beard/eyes material uses the transparent queue 3000. The opaque Standard surface writes depth. The project uses Built-in rendering with no new temporal effect, trail or second gameplay camera. Shield, boost, pickup and revive feedback can overlap the body intentionally. The [framing inventory](Evidence/RuntimeTests/Framing.json) tracks visibility, culling and root motion. The previous foreground geometry and hover were presentation issues. The frame samples did not establish a skin-weight fault or a duplicate Santa. No Blender or re-rig operation was warranted.

All eight characters were inspected with the six source motions. Walking stays preview-only. [Roster motion](Evidence/Videos/Roster.mp4) covers deformation and orientation in front, side and rear views. Gameplay root movement is exercised separately. Observational checks on the sampled poses cannot exclude every minor cloth intersection or every visual artifact between frames.
