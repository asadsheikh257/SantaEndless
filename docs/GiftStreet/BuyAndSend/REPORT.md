# Santa Endless Runner | Gift funding and Buy & Send

**Review branch** `codex/santa-gift-split-buy-send` based on [72cced030ea4255057b2503f222c2f15eb9d082e](https://github.com/asadsheikh257/SantaEndless/commit/72cced030ea4255057b2503f222c2f15eb9d082e).

**Status** — The C# correction passes isolated tests. The existing Home → Gift Street entry works with the new code when the private stages and activation permit are present. To add the separate Home button, run the included [Unity step](UNITY_HANDOFF.md) in the owner project. This branch leaves the binary MainScene untouched until that step. No native Unity run, owner save modification or device test was performed for this correction.

## Why sending appeared unavailable

The old Send control required an unlocked active street, a ready gift or pending celebration, and a valid presentation setup. There was no purchase from the bank. Both completed streets correctly offered no additional deliveries. The owner-only Street and LanternLane prefabs and Permit.asset are expressly excluded from the public snapshot. A clean clone alone cannot demonstrate a working visit.

I traced the previous behavior in [GiftHome](https://github.com/asadsheikh257/SantaEndless/blob/72cced030ea4255057b2503f222c2f15eb9d082e/Assets/SantaGiftStreet/Runtime/GiftHome.cs), [GiftBook](https://github.com/asadsheikh257/SantaEndless/blob/72cced030ea4255057b2503f222c2f15eb9d082e/Assets/SantaGiftStreet/Runtime/GiftBook.cs) and [D3GUIManager](https://github.com/asadsheikh257/SantaEndless/blob/72cced030ea4255057b2503f222c2f15eb9d082e/Assets/3D%20Runner%20Engine/Scripts/Gameplay/D3GUIManager.cs). Only Endless and No Chaser supplied 25%. A Santa level win made a separate full-bank write. A failed level could bypass payment altogether. The original pickup film logs 8 earned, 6 banked and 2 saved on an almost funded test profile. Its 98 exported observations match all 98 expected states for those old rules.

## New behavior

- Settle eligible coins once on win, fail or record for Infinity, NoEnemy and Levels1–3. The same run receipt credits only additional earnings after a revive. Remove the separate direct win payout for the Santa UI. Preserve the legacy non-Santa branch, rating, lives, timing, camera, environment, chaser and gift motion.
- Each new coin contributes half a coin toward gifts while a wish remains. Store fractions in quarters so previous 1/4 or 3/4 progress survives. Starting from zero, 101 earnings put 51 in the balance and 50 toward gifts. The next single coin completes the missing half. The two totals then equal 51 each.
- Keep the one-time free chocolates. The player can send them immediately or earn them with the first result. Subsequent purchases follow the original order. Ready gifts ship through Send Santa without paying again. Opening Home, opening progress, tapping Later or completing a run never forces delivery.
- Use **Buy Gift** on Home to review the next wish, savings, amount due and remaining balance. With zero ready, the regular Gift Street panel also offers the purchase. A 100-coin teddy with 30 already saved costs 70 from the balance. Confirmation buys one wish and dispatches it with any other ready gifts on that active street. Insufficient balance preserves the queue. Players can send existing gifts through Gift Street without buying another.
- Validate the active street and load the requested prefab before debiting. Recheck the quoted ledger and balance, then commit the exact shortfall and one purchase together. Abort on stale price or balance, cancellation, load failure or invalid bindings. If the session ends after the purchase, the paid gift is still ready until confirmed. Skip and Run retain their existing paid-queue behavior on active visits.
- There are 1,750 paid coins on Gift Street and 1,800 on Lantern Lane. If street one is paid up and awaits its finale, excess eligible savings wait for the next street, capped by its cost. The locked street receives no purchased gifts until it unlocks. No automatic tour starts on unlock. With valid stages and no manual spending, 7,100 earned coins fully fund both streets. Once all twenty wishes are paid, every additional coin stays in the balance, including any excess in the final result. Twenty completed homes remain complete until new content is added.
- When presentation is unavailable, new earnings stay in the balance and paid gifts are retained. A damaged or conflicting journal is a separate protected state. Resolve it before continuing. Never reset player data as a recovery strategy.

## Save safety

A new v3 state and migration marker preserve previous v1/v2 records. Complete old pending operations against their corresponding original keys before importing. The purchase journal stores the absolute before and after balances. Recovery independently derives the next wish and exact deduction. Ordinary credits continue to reject a reversed balance. Invalid receipts, mixed unrelated bank changes or a missing migrated save stop the operation. Do not switch a real player back to an older binary after v3 activity without restoring a matching backup of both progress and bank.

## Independent review of the previous submission

I compared source and raw measurements at the linked revision. I rechecked 55 downloaded evidence files against their recorded SHA-256 values. The following results apply to that earlier Editor capture, not to new Unity sessions on this branch.

| Area | Finding |
| --- | --- |
| Gift contact | Original pose replay reached 43.8763 mm inside a closed parcel part. I counted zero reported intersections in 6,160 final region rows across 616 sampled poses, including the 44 historical poses and House 7 focused replay. This covers samples only. |
| Rendering and camera | Home, both progress states, all five late-route images and three decoded running images had zero pixels matching the error-pink test. The project recorded a screen camera, RT preview and one listener at Home. No pink issue was visible in the checked images. |
| Runs and police | All six logs have contiguous Unity frame IDs and 660 or 1,320 unique source hashes at the specified speed over 22 seconds. The chaser test records a gap of 2.86 falling to 1.50, 0.95 and 0.52 on injected mistake callbacks. Speed-18 median toe slip improved, but the right-toe p95 increased from about 456 to 646 mm/s. The video logs represent controlled capture. I inspected selected frames, not every video frame or the audio. |
| Performance | Recomputed over 18,000 before and 17,999 after speed-18 frames, mean draws fell from 1,166.02 to 167.19. Triangles stayed around 605k. Frame p95 rose from 18.77 to 19.42 ms. The data supports fewer submissions. It does not show faster frame delivery. |
| Memory | Ten Home and ten street cycles recorded zero tracked surviving native worlds or stages. Whole-Editor memory includes profiler and VM overhead. The long run spans four segments. Phone memory and real-time phone FPS remain unverified. |
| Remaining work | Hold city removal until the final layout passes the city-free rebuild. The earlier independent copy predated the last Lantern Lane changes. The old strict Console check also retained a Pipeline HTTP error. No new game compilation error was recorded in the submitted evidence. Android and subjective audio checks remain open. |

## Verification on this branch

See [source data checks](SOURCE_CHECKS.txt), [standalone output](TEST_RESULTS.txt), the [repeatable test harness](QA/README.md) and [local Unity checks](UNITY_HANDOFF.md). The old isolated accounting suites also passed on the reviewed source. The earlier quarter-share fixtures remain untouched for historical comparison. The new checks exercise the half share, v1/v2 migration, odd totals, live balance changes, duplicates, crashes, both neighborhoods, full funding and unavailable stages.

Nine changed C# files were parsed under Editor and Player preprocessor symbols. The independent harness compiles and executes the accounting and simulated menu paths. Native UI authoring, real level callbacks, physical input and rendering still require the owner Editor. Keep this review branch separate from main until those checks pass.
