# Accounting and manual dispatch

The production ledger is `Assets/SantaGiftStreet/Runtime/GiftBook.cs`, adapted to the existing `D3GameData` bank by `GiftWallet.cs`. `SantaGameUI.SaveEndlessResult` retains the normal settlement boundary. A persisted run receipt credits only the positive difference after a revive or repeated result. Exact world/UI/attribute ownership prevents an old screen from settling a new run.

Only settled Infinity and NoEnemy earnings fund wishes. The quarter remainder carries 0–3 units; whole reserved coins buy wishes in order. Dispatch makes no deduction. Fully purchased or unavailable presentation banks eligible deltas without new reservations. Conflicting wallet journals enter the protective recovery path rather than guessing a bank balance. The unavailable-asset path and a blocked/corrupt ledger are distinguished in the UI.

The first street reserves 1,750 coins and has one free chocolates gift; Lantern Lane reserves 1,800 with no free gift. The first finale unlocks the second street. Funding the second requires subsequent eligible earnings. All purchased/delivered/saved/finale states use stable street and house IDs.

`Santa.GiftStreet.v2` is the versioned state; the v2 pending journal contains an absolute bank target and checksum. Legacy pending recovery finishes before migration. A rollback snapshot preserves v1. An existing migration marker prevents a deleted/reset v2 state from silently importing old progress again. Source v1 remains recoverable. Interrupted confirmation and stale same-street/other-street visit leases cannot deliver an unpaid house.

## Executed checks

- [553 existing production assertions](CORE_RESULTS.json), including conservation, legacy recovery and timing.
- 132 v2 assertions covering migration, every tested write boundary, checksums, corrupted/conflicting data, stale leases and cumulative receipts.
- [98 observed states](ActualGiftStates.csv) driven from the seven input columns in [the independent cases](QA/GiftEconomyCases.csv), through actual `GiftBook`, `GiftRun` and `GiftVisit`; the supplied comparer reports zero mismatches. Expected output columns are not used by the driver or implementation.
- [18 native PlayerPrefs migration assertions](NATIVE_MIGRATION.json), restoring the native fixture keys afterward.
- [Native flow checks](GIFT_FLOW_CHECKS.json): four separate 100-coin result inputs produce the documented 300 spendable / 100 reserved example; duplicate callbacks, pause, missing binding, failed Resources load/Retry, Later, interrupted loading, simulated OS pause, repeated Send, paid-only Skip/Run, unlock and no-lives gate.
- [Gameplay regression](REGRESSION.json): failure and revive retain their separate existing life charges. The corrected revive oracle measures the revive charge after failure; no life policy was rebalanced.

`GiftHome.Schedule` refreshes progress only. Home, result, cold entry and a pending finale do not dispatch. The saved progress panel opens without loading a stage. Send or Watch Celebration explicitly starts one generation-bound async request. Later/interruption cancels without `FinishPaid`; explicit Skip/Run completes only that street's purchased queue. A presentation fault persists across Home until a successful real stage validation.

## Continuous actual-pickup evidence

The final withdrawal-path fit affects delivery motion only; the complete funding/manual-dispatch film is repeated rather than relabelling the earlier take. Its final earned/reserved/bank/savings values come from the actual replacement trace and metadata. The independent 98-state accounting was also repeated after the Lane finale change in [POST_FINAL_ACCOUNTING](POST_FINAL_ACCOUNTING.json).

[Automatic funding and manual Send](Videos/Automatic_Funding_Manual_Send_30.mp4) is the final post-withdrawal-fit continuous 63.800-second replacement. Its isolated near-goal fixture begins with one purchased gift, savings 99/100 and quarter 3/4. The actual controller collects **8 coins**; normal settlement reserves **2**, credits **6** to the bank, buys the teddy and finishes with savings **1**, quarter **3**. Home waits for manual Send and both ready gifts are delivered. No result coin injection occurs. The [trace](Videos/Automatic_Funding_Manual_Send_30.csv) and [native metadata](Videos/Automatic_Funding_Manual_Send_30.json) expose every phase; failure is deliberately requested after 22 seconds of running. Earlier black-backdrop and pre-withdrawal-fit takes remain private diagnostics, not final acceptance footage. Final video SHA-256: `06bbbe59971ca61e3c989ec853712e3e0c0887063e042ffc1d468b99f602eb6c`.

The 100-coin result-input checks are event-boundary tests, not claims of 100 naturally collected coins. In-memory accounting uses synthetic profiles. Main-Editor gameplay uses a durably backed-up, temporary fixture in the project's Editor preference namespace; owner restoration is verified separately in the restoration report. The disposable city-copy tests use a separate company/product namespace.
