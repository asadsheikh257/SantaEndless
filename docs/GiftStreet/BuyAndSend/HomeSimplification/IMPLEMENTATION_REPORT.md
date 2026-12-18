# Gift Street Home simplification

Reviewed baseline [7ff54f828f831f7c6d58d7f3222067753f8d4264](https://github.com/asadsheikh257/SantaEndless/commit/7ff54f828f831f7c6d58d7f3222067753f8d4264) on `codex/santa-gift-split-buy-send`.

## Player flow

Home now has one Gift Street entry. The gift-ready badge and the active neighborhood's lit-house counter retain their existing objects, layout and behavior. Opening the entry selects the active neighborhood and shows its progress, savings and the next available wish.

| GiftProgressPanel state | Available action |
|---|---|
| First Gift Street wish | **Send Free Gift** confirms the free chocolates. |
| No ready gifts, affordable next wish | **Buy & Send** displays the balance shortfall in coins. The savings breakdown and projected remaining balance appear above it. |
| Ready gifts and another wish available | **Send Santa · No Charge** sends the paid queue. **Buy & Send** is a separate confirmation that adds one wish and sends the resulting queue. |
| Additional wish unaffordable | The priced action is disabled and shows the missing coins. Send Santa stays enabled whenever gifts are ready. |
| All wishes funded | Send Santa is the sole enabled gift action. |
| Ten homes lit, celebration pending | **Watch Celebration** resumes the existing finale. |
| Locked or completed neighborhood | Locked or Complete is displayed and disabled. Both tabs and Later remain available. |

The existing gold button is the primary action. The optional purchase uses the existing teal secondary sprite when the two actions appear beside each other. A single action occupies the original full-width slot. The panel uses the existing uGUI Canvas, sliced art and native TMP fonts. No new graphic assets were needed.

## Changed files

- [GiftHome.cs](../../../../Assets/SantaGiftStreet/Runtime/GiftHome.cs) removes Home-purchase fields and the opening-mode flag. It derives both actions from the current neighborhood, ready queue and exact next-gift quote. Only the purchase action can submit the displayed quote. The quote remains bound to the balance and ledger snapshot, and the existing stage validation and atomic purchase precede the charged visit. Both controls become disabled during loading.
- [SantaMainUI.cs](../../../../Assets/SantaUI/Runtime/SantaMainUI.cs) routes the existing Gift Street entry and the distinct progress action IDs. The obsolete `buySendGift` Home action was removed.
- [GiftAuthoring.cs](../../../../Assets/SantaGiftStreet/Editor/GiftAuthoring.cs) replaces the old Home installer with **Tools > Santa > Gift Street > 6 Install Gift Progress actions**. The Editor migration removes the legacy Home object, reuses the saved Send button template inside GiftProgressPanel and binds its new purchase caption. Validation requires exactly one Home entry, both badge/counter references, distinct purchase and ready-queue controls, registered captions and neighborhood tabs. Repeated installation cannot create another button or bring back the Home purchase action.
- [MainScene.unity](../../../../Assets/SantaUI/Scenes/MainScene.unity) was edited and saved through the connected Unity Editor and reopened after each installer invocation. The second save has the identical native scene hash and control IDs as the first. The Home entry, badge, counter and all other Home action IDs and anchors match the pre-install scene. The scene GUID remains `cfdaf04f9bdfe7b48b30f2494c995ad4`. [Scene verification](SceneVerification.json)

The working files for GiftBook, GiftWallet, GiftStage, GiftReach, both fitted neighborhoods, cameras, saves, production routes, art and performance settings matched their intake hashes. Their current behavior stays covered by the original accounting and persistence assertions and the new live tests. [Preservation](Preservation.json)

## Verification and scope

The project uses Unity 6000.6.12f1. Work used the installed Unity CLI pipeline and Unity's native scene APIs. The installed uGUI references read for the edit were Basic Layout (`UIBasicLayout.md`), Rect Transform, Graphics Raycaster, UI Multi Resolution and TextMesh Pro. We used existing button sprites and anchors so the 90-reference-unit top area remains reserved across the four tested sizes.

The full live checks and the before/after file comparison are linked from [TEST_RESULTS.md](TEST_RESULTS.md). The isolated profile exercised all twenty actual local deliveries, re-entry and both pending finales. The original owner's profile was restored through PlayerPrefs, with identical key types and raw values. The repository includes only scoped code, scene and test evidence. Replay of the fitted stages requires the existing authorized local assets.
