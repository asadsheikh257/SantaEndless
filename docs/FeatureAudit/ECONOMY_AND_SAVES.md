# Economy and saves

Audited source revision: `3531b02a41a0e5683da4e5fb0bbeb0da2aa20def`. All numeric examples below are configured defaults or explicitly isolated fixtures, never the owner's balances/progress.

## Authoritative meanings

| Value | Authority | Actual use and limits | Persistence |
| --- | --- | --- | --- |
| Banked coins | `D3GameData.LoadCoin`, title `coin`, game `Totalcoin` | Virtual purchases/upgrades. Distinct from current run coins. No gem wallet found. | `Coin`, int, missing default 0 |
| Current-run coins | `D3GameAttribute.coin`; `D3Item.HitCoin` | `scoreAdd`, or `scoreAdd * multiplyValue`; resets on new run. `WinGame` banks `(int)Totalcoin + (int)coin`; ordinary loss does not bank them. | Run-only float until winning-bank path |
| Run health | `D3GameAttribute.life` | Starts at 1; obstacle/chaser damage can end run. Shield/board/sprint alter damage rules. | Run-only float |
| Heart/saved lives | `D3GameData.LoadLife`, title `Life`, game `lifeSave` | Title needs >0 to start. First title grants 3 once. Loss deducts one; SAVE ME deducts another. No cap, replenishment clock, energy regeneration or daily entitlement found. | `Life`, int, missing 0; `FirstTime`, int, missing 0 |
| Board-use inventory | `D3GameData.LoadHoveBoard`, game `HoveBoard` | Rocket-looking HUD button spends one to activate a board. Protection survives until hit/death/equipment transition; no board timer/cooldown. | `HoveBoard`, int, missing 0 |
| Selected character | `D3ShopCharacter.selectPlayer`, game `selectPlayer` | Index 0..7 into gameplay prefab list. Instantiation itself does not enforce shop ownership. | `SelectPlayer`, int, missing 0 |
| Selected board appearance | `D3ShopCharacter.selectHoverBoardr`, controller `selectHoverBoardr` | Index into ten attachments; cosmetic ownership is independent of available uses. No per-board speed stat consumed. | `selectHoverBoardr`, int, missing 0 |
| Ownership | `D3ListItemShop.Item.Unlocked` | `Item.Name + Item.ID`; defaults to 0. Locked/BUY, owned/SELECT, selected/IN USE. Zero-price items still use the ownership claim path. | Int keys such as `Santa0`, `Sofia1`, `BM2000` |
| Best distance | GUI result dispatch and `D3GameData` | Integer distance record; separate approach-to-best HUD and result popup. Not a global leaderboard score. | `BestScore`, int, missing 0 |

The title heart and rocket-counter plus buttons both call `OpenNoLifeWindow`. With current rewarded flags off, this opens the shop. The scanned coin counter has no corresponding coin-store plus button. The gift/reward popup displays a grant; it has no date, daily/streak or claim-calendar authority.

## Configured catalog and transactions

[SHOP_CATALOG.csv](SHOP_CATALOG.csv) gives every exact serialized row, scene/prefab, index, product type, quantity, price, ID, prefab reference and ownership key. It contains 71 rows from the three current titles (Infinity 23, NoEnemy 24, Level title 24), plus the 23-row reusable title-prefab blueprint. Those blueprint rows are not a fourth reachable shop.

Common virtual rows are Life Free (1 life, price 0, repeatable without timer), Hoverboard Key (1 use, 2,000 coins), and Life (3 lives, 2,000 coins). Character rows are Santa/0 and Sofia/1 at 0; Maria/2 and Brad/3 at 5,000; Ross/4 and Mark/5 at 10,000. Karen/6 and Peter/7 are configured real-money consumable products. NoEnemy and the level title also contain a second Life Free row at index23; the catalog retains this difference.

Virtual board cosmetics: BM200/0 = 0; XM-5/1 = 5,000; X-2024/2 = 10,000; VX-Xtreme/3 = 10,000; Fast-2000/4 = 15,000; Rabby-2000/5 = 20,000. Guitar 2000/6, Fly XV-5758/7, Car Pink 1896/8 and Car Red 5000/9 are real-money rows. Configured real-money values are developer catalog fields, not verified storefront prices or localized currency. See the CSV for per-title extra rows and exact product codes.

`D3ListItemShop.Start` registers `BuyOrSelectItem` for virtual rows and `BuyConsumableOrNoConsumableItem` for real-money rows. Virtual buy checks cached title coins against float price, subtracts `(int)Price`, grants quantity/ownership and updates title. Character/board purchase can select in the same call. There is no purchase confirmation, rollback transaction service, stock capacity or rate limiter. Insufficient funds disables the native button; already equipped items show IN USE. These are actual runtime registrations, retained in the UI map.

## Per-character upgrades

[ROSTER_AND_UPGRADES.csv](ROSTER_AND_UPGRADES.csv) preserves all ten D3Controller prefab configurations (eight active roster sources, inactive original Karl/Player(1), and New Character template), including each maximum, default and price. The active Santa prefab is `Assets/Runner/Characters/Santa/Player(1).prefab`; its upgrade namespace remains **Player(1)**.

| Santa upgrade | Initial value / cap | Initial price | Actual gameplay effect |
| --- | --- | --- | --- |
| Sprint | 0 / 10 | 200 | Adds to sprint/bike pickup duration |
| Special | 0 / 10 | 350 | Adds to special/jetpack duration |
| Multiply | 0 / 10 | 350 | Adds to multiplier **value**, not its duration |
| Magnet | 0 / 10 | 450 | Adds to magnet duration |
| Shield | 0 / 10 | 500 | Adds to shield duration |

All five `Add*TimeVoid` methods first execute `CurrentAdd*Time += 2`, then add another 2 when the resulting value is below cap; otherwise they clamp. Current price is multiplied by the UI owner's configured multiplier (2). The native Sprint purchase fixture observed **0 -> 4**, **200 coins spent**, next price **400**. The current label does not prove an increment of 2. For cap values not divisible by the effective step, the below-cap branch can overshoot. Buy callbacks do not independently recheck the cap, relying on button gating.

Each upgrade uses `<prefabGameObjectName><Kind>Time` (float) and `<prefabGameObjectName>CurrentPrice<Kind>Time` (int), with `<prefabGameObjectName>FirstLaunchData` (int) controlling initialization. Missing data initializes from that prefab's `Add*Time`/`InitialPrice*Time`. Once FirstLaunchData=1, missing individual fields use PlayerPrefs' zero defaults, not an individual fallback. The Editor first-launch branch calls `PrefabUtility.RecordPrefabInstancePropertyModifications`, `AssetDatabase.SaveAssets` and `Refresh`; the audit seeded public configured defaults and FirstLaunchData to bypass this asset-saving branch.

## Run/result/progression rules

All five game scenes start speed 7, add 0.5 each 300 distance, cap ordinary progression at 18. Only Running with alive player, loaded pools, positive z, `isPlaying` and no pause accrues distance. Infinity is manual Ready; the other four auto-start. No finite goal is configured for Infinity/NoEnemy.

The level title owns three `D3LevelSystemData` rows in the persistent `DemoRunner` JSON key (`{"Items":[...]}` via `D3JsonHelper`). Defaults: ID 1 unlocked, IDs 2 and 3 locked, all ratings zero. Stored fields include IDLevel, LevelLocked, LevelRating, LevelScene and the Editor reference field (runtime strings are the loading authority). In-memory CurrentLevel is zero-based and is not an independent saved selection key.

For variants 1/2/3, Q is a random integer in [300,600), [600,1200), [1000,1800). Stars target Q, 2Q and 4Q. The automatic stop requires **integer distance >4Q**; a death after reaching Q can produce a win/results with fewer stars. `WinGame` rating bands exclude exact Q/2Q/4Q boundaries. Positive ratings overwrite the stored rating and unlock next; they do not preserve the maximum rating. Last-level NEW LEVEL is hidden in UI, but `LoadNewLevel` itself has no upper-bound guard. No extra configured star reward, level unlock price, mission reward or independent level wallet was found. Full production-goal runs were not repeated for this read-only audit.

Loss/revive fixture: saved Life **5 -> 4 on GameOver -> 3 on SAVE ME**, while `lifeSave` stayed 4 after revive. Distance persisted, run health returned to 1 and Santa became temporarily immortal. A forced progression-counter diagnostic (23 increments) yielded revive speed **300**, against cap **18**, because `D3GameAttribute.Revival` assigns `speedAddEveryDistance` in its over-cap branch. These are documented defects; no corrections were made.

## Save APIs, scope, defaults and reset

[SAVE_KEY_REGISTER.csv](SAVE_KEY_REGISTER.csv) lists types/defaults/write owners. [PREFERENCE_ACCESS_SITES.json](Evidence/PREFERENCE_ACCESS_SITES.json) records every first-party preference access with exact source line; it contains source expressions only, never a registry dump.

PlayerPrefs are cache-based. `D3GameData.Save*`, virtual purchases/upgrades, level JSON and volume accept use SetInt/SetFloat/SetString without their own explicit `PlayerPrefs.Save`. Unity's later flush/exit behavior is therefore part of durability. IAP pending fulfillment/confirmed-order restoration and changed ownership migration explicitly call Save. No cloud save, account association, encryption, transactional journal, receipt server or global data-version migration was found in first-party code.

Windows Editor data is scoped under `Software\Unity\UnityEditor\DefaultCompany\Santa Endless Runner`. This is not evidence of phone persistence behavior. The owner's actual key contents and private progress are not published. Runtime migration copies missing Santa0 from Karl0, keeps existing Santa0, clamps only SelectPlayer outside 0..7 and saves when changed. Upgrade namespaces remain neutral Player(n).

The Windows legacy-product import is an **explicit Editor menu** (`SantaEditorPreferences`). It copies missing registry values from the old product namespace with raw type/bytes and preserves existing destinations. There is no automatic domain/Play import, so a deliberate reset is not silently undone by that importer. It was source-reviewed, not run against owner legacy data. Runtime migration was exercised on isolated cache fixtures, preserving destination ownership and clamping invalid selection.

No player reset screen/control was found. Level-system ClearMemory deletes only its configured key. Inspector/diagnostic/import/reset utilities are Editor-only and are indexed separately; they are not player feature approval. The audit restored all 29 original typed cached values and exact raw registry values, removed 91 temporary keys, and verified the original unsaved scene/materials/settings. See VALIDATION_RESULTS.md.
