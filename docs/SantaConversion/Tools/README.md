# Validation and migration tools

`Invoke-Unity.ps1` runs the connected Unity CLI against this checkout and records the command arguments, exit status and returned native data in Evidence. It does not clear the Console. The installed tool version was 1.0.1.

The C# files are **Editor eval scripts outside Assets**, not runtime packages. `IntegrateSanta`, shared-asset moves, Avatar corrections, presentation corrections and removal scripts record one-time migration steps, including intermediate paths and failed-then-corrected approaches. Do not run them blindly against an already converted checkout. Final production paths/settings are in CHARACTER_RIG_AUDIT.json.

Reusable checks include CharacterScenario, VerifyNonzeroProgress, ExtendedFeatures, VerifyVariantTransitions, RecordMotion, VisualProbe, VerifyNavigation and ValidateReferences. They require the owned Editor/Play state described by their guards. Tests use real InputSystem events and advancing frames; controlled pickup/duration/win fixtures are recorded in their output. Restore progress after any rerun. No test uses the phone or makes a build.

`checkpoint.py` and restoration scripts require the **private original checkpoint outside the repository** and refuse to overwrite it. No saved values or recovery ZIP are committed. The final save namespace is Santa Endless Runner; the original namespace exists solely for compatibility. Do not restore a historical checkpoint over newer owner progress.

`encode_motion.py <existing-ffmpeg-executable>` encodes the frame/time manifest and verifies decoded pixels. It installs nothing. Native PNGs are the authoritative capture evidence. `finalize_reports.py` aggregates assertions, compares reference findings with their baseline classification, redacts private recovery locations and builds the removal register; it does not create passed assertions.

Baseline and failed/intermediate evidence are retained for review. Only the latest final rig audit, final texture metrics, final test JSON files and final motion/video manifest describe the delivered state. Initial_RenderFault contains logic-only results with an invisible skin and is not a visual pass. The early integration bounds diagnostic in INTEGRATION_BASELINE applied scale twice and is not used as a character-height measurement.
