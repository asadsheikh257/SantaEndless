# Shared running — final native evidence

Implemented against supplied commit `9f82e1082953882acea8a717b1766affb8e1c4bd` in the existing Unity 6000.6.12f1 project on `codex/santa-gift-split-buy-send`. The final recordings include the owner's reported left boot and stationary-road launch corrections.

## Results

- [Implementation report and root causes](IMPLEMENTATION_REPORT.md)
- [Native test results and measured limits](TEST_RESULTS.md)
- [Video index and full capture/decode proof](VIDEO_INDEX.md)
- [Running/left boot rear comparison](BeforeAfter/Santa-18-rear.jpg)
- [Close boot comparison](BeforeAfter/Santa-18-boots.jpg)
- [Start turn and road movement comparison](BeforeAfter/Intro-GroundSynchronization.jpg)
- [Native eight-player initial poses](VisualReview/Roster-Entry.jpg)
- [Native eight-player stance and motion measurements](Gait/FinalSummary.csv)
- [Native normal/flip/normal motion captures](Jumps/)
- [All five route final retest](RoutesFinalRetest.json)
- [Actual rollback and paused-turn retest](IntroRecoveryRetest.json)
- [Roster gear results](Roster/Results.json)
- [Level threshold data](Levels/Boundaries.csv)
- [Gift accounting and actual delivery trace](Gift/Accounting.json), [dispatch](Traces/GiftRegression.json)
- [Matched real-time Editor profile](Performance/MatchedComparison.json)
- [Protected native asset readback](AssetIntegrity.json)
- [Profile restoration](ProgressRestoration.json)
- [Final Editor and console state](FinalEditorState.json)

## Reproduction

The three clips and their published hashes are in the parent SharedRunning handoff. The native menu is `Santa/Gameplay/Install shared running animations`. Installer and calibration code live inside Assets. The scripts under [Tools](Tools/) are the actual isolated Editor checks and frame/measurement analysis used for delivery. They require the existing project assets, a connected Editor and a protected temporary PlayerPrefs profile. They contain fixed capture/test fixtures for repeatable diagnostics; the production player and cameras do not rely on them.

Private original assets and saved progression remain on the owner's computer. Native evidence here captures the connected project with the owner's pre-existing local renderer edits; publication is scoped to the animation, runner corrections and verification evidence.
