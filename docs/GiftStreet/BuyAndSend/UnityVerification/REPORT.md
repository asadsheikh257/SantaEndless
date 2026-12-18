# Buy Gift on Home and manual delivery

Unity 6000.6.12f1, Windows Editor, 18 December 2026 · [Branch review](../REPORT.md) · [Test matrix](TESTS.md) · [Character and arm review](BODY_REVIEW.md) · [File hashes](EVIDENCE.csv)

**Buy Gift is saved in MainScene.** Its quote applies savings first. Sending the paid queue through Gift Street charges nothing. Both local ten-door streets completed, and earnings went fully to the balance as soon as all twenty gifts were funded. One unrelated Modes tap missed after a finale and succeeded on retest. Santa's high elbow is reproducible and remains in the approved delivery animation.

[Watch the continuous 28.77 s purchase and visit](Videos/NaturalBuySend.mp4) · [Touch, balance and delivery by frame](Videos/NaturalBuySend.csv) · [Actual coin collection](PickupRun.csv)

| Result of 60 track coins | Price 100, savings 30, due 70 | Handoff | Back at 60 |
|---|---|---|---|
| ![NoEnemy settlement](Screens/Natural60.png) | ![Fresh quote](Screens/NaturalQuote.png) | ![Teddy parcel](Videos/NaturalTransfer.png) | ![Returned Home](Screens/NaturalReturn.png) |

## Saved work

- Fetched `codex/santa-gift-split-buy-send` from [origin](https://github.com/asadsheikh257/SantaEndless) at [e727ccea283c94530627d4054d92bd64016ab18c](https://github.com/asadsheikh257/SantaEndless/commit/e727ccea283c94530627d4054d92bd64016ab18c). Started a local tracking branch after checking the owner's changes. The branch supplied all nine code paths. No patch or bundle applied. The initial main revision was `72cced030ea4255057b2503f222c2f15eb9d082e`.
- [MainScene.unity](../../../../Assets/SantaUI/Scenes/MainScene.unity) was clean and active in Edit Mode. Called `GiftAuthoring.InstallBuyGift()` once, opened LoadingScene, then reopened the saved MainScene. Rechecked after adjusting the existing coin label. [Saved bindings and validation](SceneVerification.json) show one `BuySendGift` under HomePanel, both GiftHome references and one `buySendGift` action. Gift Street, Later and Send Santa each have one action. All four have zero serialized click callbacks. The button uses the existing sliced Later sprite and display font. Native format and scene GUID are preserved.
- The maximum balance overflowed or wrapped in the original Home counter. The [original measurements](Before/LongBalanceChecks.json) and [label settings](BalanceFit.json) show why. The existing TMP label now stays on one line and can shrink to 16 instead of 28. Its maximum of 42, font, bounds and position are unchanged. Compare [before](Before/360x640Home.png) and [after](Layout/360x640Home.png).
- [GiftHome.cs](../../../../Assets/SantaGiftStreet/Runtime/GiftHome.cs#L145-L171) now uses singular wording for one saved coin, one missing coin and one balance coin due. No change to the transaction or delivery logic in this follow-up.

## Results

| Question | Editor finding |
|---|---|
| Can Santa go out by himself? | The tested Home idle, progress, Later, result, Retry, unlock and relaunch paths waited for a tap. Free chocolates worked at zero balance and zero lives. Paid dispatch was free even with insufficient funds for a new wish. |
| Is the price correct? | NoEnemy collected 60 from track triggers at 702.48 m, zero revives. Starting at 100 produced 130 in the bank and 30 saved. Later preserved both. One subsequent purchase spent 70, delivered the teddy once and left 60. On a fresh Play session the teddy and chocolate houses were both lit at the next visit. |
| Which routes split? | Infinity, NoEnemy and Levels 1–3 each credited 50 / 50 from a controlled total of 100. At 120 after revive only the new 20 split. Record and final settlement paid once. The level wins used controlled distances. |
| What happens at the cap? | A controlled run total of 7,100 covered both streets, leaving 3,550 in the bank. The next 17, 101, 107 and 11 were fully banked across lock, unlock, finale and relaunch. With one coin still due in a separate test, 103 sent one to the gift and 102 to the balance. |
| Did the local streets really play? | Both approved stage prefabs validated with ten doors each. Two full sets of visits at the game's 2× setting reached both finales. The filmed individual visits ran at normal speed. No permit edits or substitute stages. |
| What needs attention? | [One Modes tap](Traces/SecondTour.json) after Lantern Lane's finale had a valid raycast and zero clicks. [Immediate repeats](Traces/PostStreet.json) and both later tour checks worked. No reproducible cause established. [The body assessment](BODY_REVIEW.md) isolates the high-elbow issue and documents stiff recipient poses. Delivery poses and camera remain unchanged. |

[Editor validation](SceneVerification.json) passed 553 accounting and 206 protection assertions plus the saved street and Home validator. [Separate .NET 8 run](Net8.txt) passed the same 553 and 206 plus 104 wallet and Home tests using doubles. [Trace index](TraceIndex.csv) records 522 successful Boolean observations and the one failed Modes action across 24 retained traces. They include repeated checks and controlled inputs. They are not 523 independent scenarios. See [methods and limits](TESTS.md).

## Preservation and limits

The [backup and comparison](Preservation.json) cover 2,791 input files, including untracked local dependencies. The private archive contains 1,119 verified files. Of the originals, 2,778 remained byte-identical. Changes comprise the nine review code paths including the caption edit, the saved MainScene, and three temporary GDK files that the existing package removes when leaving Play. No other file differences were found. The private assets, permit, model, animation, camera, settings and eight previously modified tracked files stayed out of the follow-up.

[Restoration](ProgressRestoration.json) compared all 37 original game keys by raw name, storage type and value. Zero differences. Three test-only keys were removed. The Editor was initially playing on Home. It was left stopped in clean LoadingScene so the new migration cannot run against the owner's restored data until their next Play. The original Game view selection, mute, frame settings, time scale, scene history and disabled automatic ticking were restored. Private snapshots and the kit remain outside the repository.

[Console evidence](Console.json) shows two deliberate failure-path exceptions, recurring Unity AI Toolkit account-access warnings and zero errors in the final Editor snapshot. No new unexpected game errors were observed. Editor-only evidence. No device, APK, external payment or runtime performance claims.
