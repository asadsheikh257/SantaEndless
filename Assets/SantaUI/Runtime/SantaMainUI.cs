using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    public sealed class SantaMainUI : SantaScreen
    {
        public D3TitleCharacter title;
        public int[] levelMinimum, levelMaximum;
        public D3ShopCharacter shop;
        public D3HeroController hero;
        public D3SoundManager sound;
        public GameObject previewRoot;
        public RawImage homePreview, characterPreview;
        public SantaCatalogRow[] characters, boards, offers;
        public Button characterConfirm;
        public TMP_Text characterCaption;
        public ScrollRect characterScroll;
        public UnityEngine.UI.Image[] levelStars;
        public Button[] levelButtons;
        public TMP_Text[] levelLabels;
        int browsed;
        SantaDistanceLevelMenu distanceMenu;
        SantaEndlessRunner.SantaPreviewCamera[] previewCameras;
        void Awake()
        {
            HideLegacyMode();
            previewCameras = previewRoot ? previewRoot.GetComponentsInChildren<SantaEndlessRunner.SantaPreviewCamera>(true)
                : new SantaEndlessRunner.SantaPreviewCamera[0];
        }
        // Runtime guard also works before the native scene is re-saved.
        void HideLegacyMode()
        {
            var home = Panel("HomePanel");
            if (!home) return;
            foreach (var action in home.GetComponentsInChildren<SantaAction>(true))
                if (action.action == "modes" || action.action == "selectMode") action.gameObject.SetActive(false);
        }
        void OnDestroy()
        {
            // A destroyed MonoBehaviour wrapper can still retain its managed catalog and sprites through a static field.
            if(ReferenceEquals(D3ShopCharacter.instace,shop)) D3ShopCharacter.instace=null;
            if(ReferenceEquals(D3TitleCharacter.instance,title)) D3TitleCharacter.instance=null;
        }
        string caller="HomePanel";
        public override IEnumerator Prepare(string route)
        {
            title.InitializeSantaUI(); shop.InitializeSantaUI();
            if(D3LevelSystemManager.Instance) D3LevelSystemManager.Instance.LoadDataFronMemory();
            SantaDistanceLevels.PreserveLegacyProgress(D3LevelSystemManager.Instance);
            browsed=shop.selectPlayer; Refresh();
            Show("HomePanel");
            yield return null; Ready=true;
        }
        public override void Reveal()
        {
            Show("HomePanel");
            var gifts = GetComponent<SantaEndless.Gifts.GiftHome>();
            if (gifts) gifts.Schedule();
        }
        public override void Suspend()
        {
            if(previewRoot) previewRoot.SetActive(false);
            if(shop && shop.PlayerCam) shop.PlayerCam.SetActive(false);
        }
        public override void Show(string id)
        {
            base.Show(id);
            bool home=id=="HomePanel", character=id=="CharacterSelectionPanel";
            if(homePreview) homePreview.gameObject.SetActive(home);
            if(characterPreview) characterPreview.gameObject.SetActive(character);
            // The root owns Main's screen output and listener. The child RT camera
            // already follows RawImage visibility in SantaPreviewCamera.LateUpdate.
            if(previewRoot) previewRoot.SetActive(true);
            if(shop && (home||character)) shop.ShowSantaPreview(character?browsed:shop.selectPlayer);
            if(shop && shop.PlayerCam) shop.PlayerCam.SetActive(home||character);
            if(home||character) foreach(var camera in previewCameras) if(camera) camera.RefreshMenuIdle();
        }
        public void Refresh()
        {
            if(!title || !shop) return;
            title.coin=D3GameData.LoadCoin(); title.Life=D3GameData.LoadLife(); title.HoverBoard=D3GameData.LoadHoveBoard(); title.BestScore=D3GameData.LoadBestScore();
            foreach(var p in panels) { p.Put("Coins",title.coin.ToString("N0")); p.Put("Lives",title.Life.ToString()); p.Put("BoardUses","USES  "+title.HoverBoard); }
            var home=Panel("HomePanel");
            home.Put("Best","BEST: "+title.BestScore.ToString("N0")+" m");

            foreach(var r in characters) r.Refresh(shop,true);
            foreach(var r in boards) r.Refresh(shop);
            foreach(var r in offers) r.Refresh(shop);
            RefreshCharacter(); RefreshLevels();
            var gifts=GetComponent<SantaEndless.Gifts.GiftHome>(); if(gifts) gifts.Refresh();
        }
        void RefreshCharacter()
        {
            var row=characters[Mathf.Clamp(browsed,0,characters.Length-1)];
            var item=shop.ListItemShop[row.catalogIndex];
            var p=Panel("CharacterSelectionPanel");
            p.Put("CharacterName",item.Name); p.Put("CharacterIndex",(browsed+1)+" / "+characters.Length);
            bool owned=PlayerPrefs.GetInt(item.Name+item.ID)==1;
            bool selected=owned && item.ID==shop.selectPlayer;
            string price=""; bool paid=item.ProductType!=D3ItemShop.D3ProductType.VirtualMoney;
            bool available=!paid || shop.TryGetVerifiedPrice(item,out price);
            p.Put("Ownership",selected?"SELECTED":owned?"OWNED":paid?(available?price:"STORE UNAVAILABLE"):item.Price==0?"FREE TO CLAIM":item.Price.ToString("N0")+" coins");
            characterCaption.text=selected?"SELECTED":owned?"SELECT":paid&&!available?"UNAVAILABLE":item.Price==0?"CLAIM FREE":"UNLOCK";
            characterConfirm.interactable=!selected&&(owned||available)&&(paid||owned||D3GameData.LoadCoin()>=item.Price);
        }
        void RefreshLevels()
        {
            if (CurrentPanel != "LevelSelectionPanel") return;
            if (distanceMenu == null) distanceMenu = new SantaDistanceLevelMenu(this);
            distanceMenu.Refresh();
        }
        void OpenLevels()
        {
            Show("LevelSelectionPanel");
            if (distanceMenu == null) distanceMenu = new SantaDistanceLevelMenu(this);
            distanceMenu.Open();
        }
        void PlayDistanceLevel(int level)
        {
            if (!SantaDistanceLevels.Unlocked(level)) return;
            if (D3GameData.LoadLife() <= 0) { Show("GetLivesPanel"); Refresh(); return; }
            SantaFlow.RequestDistanceLevel(level);
        }
        public void RefreshUpgrades()
        {
            var item=shop.ListItemShop[characters[shop.selectPlayer].catalogIndex];
            upgrades.Refresh(item.OnlyForCharacterTypeAddPrefab,item.Name);
        }
        public void SelectionChanged() { Refresh(); if(CurrentPanel=="HomePanel"||CurrentPanel=="CharacterSelectionPanel") Show(CurrentPanel); }
        void Browse(int id)
        {
            browsed=Mathf.Clamp(id,0,characters.Length-1); RefreshCharacter(); shop.ShowSantaPreview(browsed);
            characterScroll.horizontalNormalizedPosition=(float)browsed/(characters.Length-1);
        }
        void Buy(SantaCatalogRow row)
        {
            var item=shop.ListItemShop[row.catalogIndex];
            item.Unlocked=PlayerPrefs.GetInt(item.Name+item.ID);
            bool cosmetic=item.TypeItem==D3ItemShop.TypeItemShop.Character||item.TypeItem==D3ItemShop.TypeItemShop.HoverBoard;
            if(item.ProductType!=D3ItemShop.D3ProductType.VirtualMoney && !(cosmetic&&item.Unlocked==1))
            {
                string price;
                if(shop.TryGetVerifiedPrice(item,out price)) shop.OnInitiatePurchaseItem(item);
                else Feedback("STORE UNAVAILABLE","The store is unavailable right now. Please try again later.");
                return;
            }
            if(item.Unlocked==0 && D3GameData.LoadCoin()<item.Price) { Feedback("NOT ENOUGH COINS","Collect more coins during a run."); return; }
            title.UpdateText(); row.transaction.Item=item;
            row.transaction.BuyOrSelectItem();
            PlayerPrefs.Save(); Refresh();
            if(item.TypeItem==D3ItemShop.TypeItemShop.Life || item.TypeItem==D3ItemShop.TypeItemShop.HoverboardKeyUse)
                Feedback("READY FOR YOUR RUN",item.Name+" ×"+item.Cant+" added to your inventory.");
        }
        public override void Command(string action,int argument=0)
        {
            var gifts = GetComponent<SantaEndless.Gifts.GiftHome>();
            if (gifts && gifts.Showing) return;
            if(Common(action)) return;
            switch(action)
            {
                case "home": Show("HomePanel"); Refresh(); break;
                case "giftStreet": if(gifts) gifts.Open(); break;
                case "buyAndSendGifts": if(gifts) gifts.BuyAndSend(); break;
                case "sendGifts": if(gifts) gifts.Dispatch(); break;
                case "laterGifts": if(gifts) gifts.Later(); break;
                case "giftNeighborhood": if(gifts) gifts.Choose(argument); break;
                case "characters": browsed=shop.selectPlayer; Show("CharacterSelectionPanel"); Refresh(); break;
                case "browse": Browse(argument); break;
                case "previousCharacter": Browse(browsed-1); break;
                case "nextCharacter": Browse(browsed+1); break;
                case "confirmCharacter": Buy(characters[browsed]); break;
                case "buyBoard": Buy(boards[argument]); break;
                case "buyOffer": Buy(offers[argument]); break;
                case "shop": Show("ShopPanel"); Refresh(); break;
                case "boards": Show("BoardSelectionPanel"); Refresh(); break;
                case "lives": Show("GetLivesPanel"); Refresh(); break;
                case "boardUses": Show("GetBoardUsesPanel"); Refresh(); break;
                case "settings": caller=CurrentPanel; settings.Bind(sound); Show("SettingsPanel"); break;
                case "settingsDone": settings.Save(); Show(caller); break;
                case "upgrades": caller=CurrentPanel; RefreshUpgrades(); Show("UpgradesPanel"); break;
                case "upgradesDone": Show(caller); Refresh(); break;
                case "upgrade":
                    RefreshUpgrades(); if(!upgrades.rows[argument].buy.interactable) return;
                    title.UpdateText();
                    if(argument==0) hero.BuySprintTime(); else if(argument==1) hero.BuySpecialTime(); else if(argument==2) hero.BuyMultiplyTime(); else if(argument==3) hero.BuyMagnetTime(); else hero.BuyShieldTime();
                    PlayerPrefs.Save(); Refresh(); RefreshUpgrades(); break;
                case "levels": OpenLevels(); break;
                case "distancePrevious": if(CurrentPanel=="LevelSelectionPanel") distanceMenu?.Change(-1); break;
                case "distanceNext": if(CurrentPanel=="LevelSelectionPanel") distanceMenu?.Change(1); break;
                case "selectDistanceLevel": if(CurrentPanel=="LevelSelectionPanel") PlayDistanceLevel(argument); break;
                case "play":
                    if (SantaDistanceLevels.Completed < SantaDistanceLevels.Count)
                        PlayDistanceLevel(SantaDistanceLevels.Current);
                    else if (D3GameData.LoadLife() <= 0) { Show("GetLivesPanel"); Refresh(); }
                    else SantaFlow.RequestGame("Infinity");
                    break;
            }
        }
    }
}
