# Home simplification verification

Unity 6000.6.12f1 on Windows. The native saved MainScene was reopened, validated, installed again and reopened a second time. All Play tests used the existing production entry flow and Input System touchscreen events. Values shown in the captures are isolated fixtures.

## Results

| Test suite | Passing checks | Evidence |
|---|---:|---|
| Core purchase and dispatch | 319 | [Core trace](Traces/Core.json) |
| Native layout and input fit | 362 | [Layout trace](Traces/Layout.json) |
| Both neighborhoods through completion | 250 | [Tours trace](Traces/Tours.json) |
| Completed progression after restart | 35 | [Reload trace](Traces/Reload.json) |
| Shared hold and pending celebrations | 43 | [DeliveryViews trace](Traces/DeliveryViews.json) |
| **Total live assertions** | **1,009** | No failing checks |
| Existing accounting, recovery, conservation and timing | 553 | [Scene verification](SceneVerification.json) |
| Existing two-street migration, crash-boundary, protection, lease and receipt | 206 | [Scene verification](SceneVerification.json) |

### Purchases and ready gifts

- Fresh isolated entry retained the FREE badge without starting a visit. Opened and cancelled the free quote, then confirmed it using the new progress purchase action. The first house lit once with zero balance and zero lives.
- With 30 gift-savings coins and 130 balance coins, Buy & Send confirmed the 100-coin teddy wish for 70 balance coins. An immediate repeated touch did not duplicate the charge. The resulting balance was 60.
- With one gift ready, 40 savings and 500 balance, the 110-coin additional wish was displayed beside Send Santa. The no-charge action delivered only the paid gift and retained 500 balance and 40 savings. Repeating the fixture and choosing Buy & Send charged exactly 110 and delivered both gifts, ending at 390 balance.
- With 20 balance and 30 savings against a 100-coin wish, Need 50 More Coins was disabled. The disabled control's real tap produced no callback, purchase or balance change.
- With one ready gift and insufficient balance for the additional wish, Buy & Send remained disabled while Send Santa remained usable. Skip finished the paid queue with 10 balance and 40 savings intact.
- Later preserved the exact ledger and balance. Changing the balance from 130 to 129 after the quote was displayed caused the actual priced tap to be rejected by the existing stale-quote check. No gift or balance deduction was made.

### All twenty homes

The Tours suite used the actual GiftRun result accounting, the new native panel and the two production fitted stages. Small result transactions for Infinity, NoEnemy and Levels 1–3 each retained one of two earned coins and placed one in gift savings.

| Progression | Observed result |
|---|---|
| First street receives 3,580 run coins | Balance 1,790, ten wishes funded, 40 saved for the locked street |
| Send Santa from GiftProgressPanel | Ten Gift Street confirmations in order, finale and return, balance 1,790 |
| Lantern Lane unlock | First chocolates wish costs 50, 40 already saved |
| Confirm Lantern Lane purchase | Debit 10, balance 1,780, first house delivered |
| Remaining 3,500 run coins | Nine remaining gifts funded, balance 3,530 |
| 101 new coins after all twenty funded | Entire amount kept, balance 3,631 |
| Send Santa through Lantern Lane | Nine remaining confirmations, finale and return, all twenty homes lit, balance 3,631 |
| 107 more run coins | Entire amount kept, balance 3,738 |
| Exit and re-enter normal LoadingScene | Both streets complete, balance 3,738, DONE badge and purchase control hidden |

A separate normal-speed delivery at the Chens used the ready button while another priced option was available. The screenshot records the actual corrected shared hold. Pending celebrations in Gift Street and Lantern Lane were both recoverable through the single Watch Celebration action at no charge. [Chens](Screens/GiftStreet-SharedHold.png) · [Gift Street](Screens/gift-street-Celebration.png) · [Lantern Lane](Screens/lantern-lane-Celebration.png)

### Layout and saved scene

32 native screenshots include actual Home states, free and paid quotes, disabled and dual actions, both tabs, completed progression, shared holding and the two finales. Lay out assertions read the rendered TMP dimensions, safe area, active panel, button bounds and raycast target. Both actions and Later fit without intersecting. The 90-reference-unit top reservation measured 45, 90, 96 and 135 pixels at 360×640, 720×1280, 768×1024 and 1080×2400 respectively. The 2,147,483,647 balance fixture and the one-coin and 500-coin shortfalls fit the progress actions. [Screens and metadata](Screens/README.md)

The saved scene has one Gift Street Home action, no obsolete purchase control, one Buy & Send control in GiftProgressPanel and one bound Send Santa control. Each installer/validation pass used the actual MainScene. The second installation was byte-identical. [Scene verification](SceneVerification.json)

## Preservation and remaining limits

All 39 original game keys were restored with zero value or type differences. The saved LoadingScene was left clean in Edit Mode, the original Game view setting restored and the Editor auto-tick returned to off. Only the three intended scripts and MainScene differed from intake under Assets, Packages and ProjectSettings. Three ephemeral GDK files were automatically removed when Unity exited Play Mode. The prior unrelated local source, scene assets and UserSettings bytes were retained. [Progress restoration](ProgressRestoration.json) · [Hash comparison](Preservation.json)

The connected Editor reported zero new console errors from the recorded baseline cursor and no failed compilation. It repeated its Account API accessibility timeout warning three times. The temporary Author script also emitted two deprecation diagnostics for an Editor object enumeration overload. Both installer runs and all five live suites completed. [Console](Console.json)

This pass used actual Editor delivery flow and direct calls to the existing result-accounting API for mode-specific earnings. These checks concern the UI and financial transitions. Device layout, phone performance and fresh full runner-mode sessions were outside this pass. The existing hand-contact correction remains at the reviewed baseline and was visually sampled once during the normal-speed Chens handoff. [Hand-contact review](../HandContactCorrection/TEST_RESULTS.md)
