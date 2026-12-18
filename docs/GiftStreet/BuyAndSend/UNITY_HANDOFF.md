# Local Codex task | Santa Endless Runner, Buy & Send

Finish the saved Home button and verify the C# changes in the owner's Unity project. Run the Editor work, correct in-scope issues you observe, save the outcome and report real evidence. Leave main unchanged.

## Start safely

1. Read the project instructions and `docs/GiftStreet/BuyAndSend/REPORT.md` on the review branch. If using the offline package, the review is in `SantaEndless_72cced0_Review.md`. Read the supplied UI guidelines if present. Keep the approved art, layout, camera, environment, Santa, police, runner controls and delivery animation intact. Keep the imported city until a separate dependency check clears the final layout.
2. Locate the existing owner checkout of [SantaEndless](https://github.com/asadsheikh257/SantaEndless) with private assets, Unity 6000.6.12f1 and the calibrated streets. Inspect the remote, current branch, status, open scenes, unsaved changes and available Editor controls. Keep unrelated edits and unsaved work safe. Back up MainScene, private stages, permit and original preference data outside the repository before first Play. Preserve typed keys for the coin bank, lives, progression, all Santa.GiftStreet states v1–v3, journals, markers and rollback. Exercise test scenarios in isolated profiles. Restore and compare the original protected data afterward. Never use DeleteAll, publish private data or downgrade a live v3 save.
3. Use the following Git commands only in a safe working tree with the correct origin. Check for an existing local review branch first. If it exists, switch to it and fast-forward only when safe. If it does not exist, use the tracking command below. Retain any newer work and local dependencies. Resolve divergent history without rewriting it.

```text
git status --short --branch
git remote -v
git fetch origin codex/santa-gift-split-buy-send
git branch --list codex/santa-gift-split-buy-send
git switch --track origin/codex/santa-gift-split-buy-send
```

The review branch already has the C# patch. Do not apply it twice. If offline and starting from the exact base `72cced030ea4255057b2503f222c2f15eb9d082e` on a new separate review branch, run `git apply --check "<kit>/SantaEndless_BuyAndSend.patch"` and, only after a clean check, `git apply "<kit>/SantaEndless_BuyAndSend.patch"`. The patch changes nine C# files. Keep the extracted kit outside Assets. Reconcile with the remote review branch before publishing any follow-up. Never force, hard reset, clean owner files or merge to main.

## Author in the Editor

- Use the connected Unity Editor or its supported automation. Check compilation and resolve errors from this task. In the owner's `Assets/SantaGiftStreet/Resources/GiftStreet/`, verify Catalog.json, Street.prefab, LanternLane.prefab and Permit.asset. The public repository deliberately excludes the licensed stages and activation permit. Never fake stage readiness. The Home authoring and isolated tests can still proceed if playback is blocked.
- With Play Mode off, open the saved `Assets/SantaUI/Scenes/MainScene.unity` as the active scene. Preserve any prior unsaved work. Run **Tools → Santa → Gift Street → 6  Install Buy Gift on Home** or invoke `SantaEndless.Gifts.Editor.GiftAuthoring.InstallBuyGift()`. It saves an editable uGUI control beneath Gift Street using the existing Later artwork and TMP styling. Reopen the saved scene. Verify exactly one BuySendGift, one SantaAction with action `buySendGift`, both GiftHome references and no duplicate onClick path. Check the existing Gift Street and Later actions. Keep the native scene format and GUIDs. Use Editor APIs for all scene adjustments.
- Run **1  Test accounting without player saves** and **3  Validate saved street and Home** in the same menu. Retain an existing approved permit. If activation is needed for the intended local setup, use **4  Enable validated street** only after successful validation of both owner stages. Keep owner-only assets private. Inspect the console and verify a relaunch.
- Test real pointer input at 360×640, 720×1280, 768×1024 and 1080×2400 portrait with the project's safe areas. Inspect long amounts and captions, no overlap, clipped text, blocked touches, duplicate feedback or interference with Santa, Levels, Play or the footer. Keep one interactive panel at a time. Check Home before and after a run. Capture the new button, confirmation and return from an actual visit.

## Acceptance tests

| Test | Required observation |
| --- | --- |
| Manual delivery | With zero lives and on a fresh profile send the free chocolates once. Open Home with paid gifts ready, select Gift Street → Send Santa and confirm no extra charge. Opening Home or progress, ending a run, Later and Retry must never start a delivery. |
| Paid wish | After chocolates, earn 60 coins starting at a balance of 100. Expect 130 in the bank and 30 saved. Home → Buy Gift shows a 100-coin teddy, 30 saved, 70 due and 60 remaining. Cancel and confirm no change. Confirm Buy & Send once. Verify one debit of 70 and one teddy. Santa walks, knocks, hands it over and the house stays lit after reopening. |
| Queue | With paid gifts ready, Gift Street offers free dispatch. The separate purchase button buys one additional wish on confirmation and sends the active queue. Never double-charge. With insufficient funds show the missing amount and keep existing gifts sendable. |
| Run accounting | Play Infinity, NoEnemy, Levels1, Levels2 and Levels3. Test wins, losses, record, revive and Retry wherever supported. 100 newly earned coins split 50/50 from zero carry. 101 followed by 1 totals 51/51. Check the result text and persistent bank. Record and final result for the same total pay only once. Revive pays only new coins. Shop and existing balance stay outside the split. |
| Safety | Try duplicate taps, a changed balance before confirm, Back, pause during load, missing or wrong stage and a forced interruption after a successful purchase in an isolated profile. No unconfirmed debit. A paid, undelivered gift remains ready. Prove v1/v2 savings, fractions and pending recovery survive. Never repair by clearing preferences. |
| Both streets | Prove the tenth handoff, finale and Lantern Lane unlock. Check capped savings while the next street is locked. Confirm no unsolicited visit. With no bank purchases, 7,100 new coins cover the 3,550 paid cost across both streets. Check the last partial payment, any excess and full banking once all 20 are funded. The twentieth delivery stays complete and subsequent earnings go 100% to the bank. |

Where available, run `python docs/GiftStreet/BuyAndSend/QA/run.py` from the repository root with .NET 8. For the local kit use `python "<kit>/QA/run.py" --project "<project root>"`. The isolated tests complement real Editor input and playback.

## Finish

Place actual results, console summary, screenshots, a short continuous purchase-to-delivery recording and any unresolved issues under `docs/GiftStreet/BuyAndSend/UnityVerification/`. Distinguish simulated tests from Editor observations. Inspect the diff and stage only the saved scene, necessary task fixes, applicable metadata and safe evidence. Follow existing LFS policy. Commit and push the follow-up only to `codex/santa-gift-split-buy-send`. Verify the remote SHA. Report the URL, full SHA, test results, report paths and blockers. Preserve main, licensed resources and private saves. Stay in the Editor for this pass.
