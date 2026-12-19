using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SantaEndless.UI;

namespace SantaEndless.Gifts
{
    [RequireComponent(typeof(SantaMainUI))]
    public sealed class GiftHome : MonoBehaviour
    {
        public SantaPanel panel, progressPanel;
        public GameObject loadingCover;
        public Image backdrop;
        public TMP_Text heading,detail,speedLabel;
        public Button skip,speed,run,send;
        public Button buyAndSend;
        public Sprite secondaryPurchaseSprite;
        public TMP_Text homeBadge,homeDelivered;
        public Image[] homeProgress, houseLights, streetLocks;
        public Sprite progressOn, progressOff, selectedTabSprite;
        public ScrollRect progressScroll;
        public GameObject purchaseConfirmation;
        public GameObject wishPriceIcon;
        public Button confirmPurchase;
        GiftQuote displayedQuote, confirmingQuote, loadingQuote;
        public SantaSlicedFill savingsFill;
        public Button[] streetButtons;
        public bool Showing {get;private set;}
        bool fast;
        int cleanupFrame,lastIndex,lastToggle,generation,selected,loadingGeneration;
        float started;
        SantaMainUI home;
        ResourceRequest loading;
        GameObject instance;
        GiftStage stage;
        GiftVisit visit;
        readonly List<Behaviour> suspended=new List<Behaviour>();
        public bool Bound=>panel&&panel.id=="GiftStreetPanel"&&progressPanel&&progressPanel.id=="GiftProgressPanel"&&
            loadingCover&&heading&&detail&&speedLabel&&skip&&speed&&run&&send&&buyAndSend&&
            send!=buyAndSend&&send.image&&buyAndSend.image&&secondaryPurchaseSprite&&
            send.transform.IsChildOf(progressPanel.transform)&&buyAndSend.transform.IsChildOf(progressPanel.transform)&&
            skip!=speed&&speed!=run&&skip!=run&&streetButtons!=null&&streetButtons.Length==WishList.StreetCount&&
            homeBadge&&homeDelivered&&savingsFill&&
            homeProgress!=null&&homeProgress.Length==WishList.Count&&houseLights!=null&&houseLights.Length==WishList.Count&&
            streetLocks!=null&&streetLocks.Length==WishList.StreetCount&&progressOn&&progressOff&&selectedTabSprite&&
            progressScroll&&purchaseConfirmation&&confirmPurchase&&wishPriceIcon;
        void Awake(){home=GetComponent<SantaMainUI>();if(!Bound)return;skip.onClick.AddListener(Skip);speed.onClick.AddListener(Faster);run.onClick.AddListener(Play);}
        void OnDestroy(){if(skip)skip.onClick.RemoveListener(Skip);if(speed)speed.onClick.RemoveListener(Faster);if(run)run.onClick.RemoveListener(Play);}
        public void Schedule(){GiftWallet.ValidatePresentation(Bound&&home&&home.Panel(panel.id)==panel&&home.Panel(progressPanel.id)==progressPanel);Refresh();}
        public void Open()
        {
            if (Showing || SantaFlow.Busy || !home || !progressPanel ||
                home.CurrentPanel!="HomePanel" || home.Panel(progressPanel.id)!=progressPanel) return;
            try
            {
                if (Bound && !GiftWallet.Blocked)
                    selected=WishList.StreetIndex(GiftWallet.Book.ActiveStreetId);
            }
            catch(Exception e) { GiftWallet.Fault(e); }
            Refresh();
            home.Show(progressPanel.id);
            if(progressScroll)
            {
                progressScroll.StopMovement();
                progressScroll.content.anchoredPosition=Vector2.zero;
            }
        }
        public void Choose(int index)
        {
            if (Showing || confirmingQuote!=null || SantaFlow.Busy || !home || !progressPanel ||
                home.CurrentPanel!=progressPanel.id || index<0 || index>=WishList.StreetCount) return;
            selected=index;
            Refresh();
        }
        public void Later()
        {
            displayedQuote=null;
            confirmingQuote=null;
            ShowConfirmation(false);
            if(Showing){Close();return;}
            if(home){home.Show("HomePanel");home.Refresh();}
        }
        void Unavailable()
        {
            if(homeBadge) { homeBadge.text="RETRY"; homeBadge.transform.parent.gameObject.SetActive(true); }
            SetActionRow(true,false,false,false);
            if(!progressPanel) return;
            progressPanel.Put("StreetStatus","VISIT UNAVAILABLE");
            progressPanel.Put("StreetSavings","YOUR GIFTS ARE SAFE");
            progressPanel.Put("WishPrice","");
            if(wishPriceIcon) wishPriceIcon.SetActive(false);
            progressPanel.Put("SendCaption","UNAVAILABLE");
            progressPanel.Put("StreetRule",GiftWallet.Blocked?
                "Gift progress needs recovery.\nNo purchase was started.":
                "Gift Street is unavailable.\nNew earnings go to your balance.");
        }

        // The full-width primary action is shared by the single-action states.
        // When a ready queue and a next wish coexist, each gets its own button.
        static void SetButtonWidth(Button button, float left, float right)
        {
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(left,rect.anchorMin.y);
            rect.anchorMax = new Vector2(right,rect.anchorMax.y);
        }

        void SetActionRow(bool showSend, bool enableSend, bool showBuy, bool enableBuy)
        {
            bool both = showSend && showBuy;
            if (send)
            {
                SetButtonWidth(send,.07f,both ? .48f : .93f);
                send.interactable=enableSend&&!Showing;
                send.gameObject.SetActive(showSend);
            }
            if (buyAndSend)
            {
                SetButtonWidth(buyAndSend,both ? .52f : .07f,.93f);
                if (buyAndSend.image && send && send.image)
                    buyAndSend.image.sprite=both?secondaryPurchaseSprite:send.image.sprite;
                buyAndSend.interactable=enableBuy&&!Showing;
                buyAndSend.gameObject.SetActive(showBuy);
            }
        }

        public void Refresh()
        {
            // Keep the exact displayed quote while the player decides. The ledger
            // validates that same quote again before a purchase can be committed.
            if(confirmingQuote!=null) return;
            displayedQuote=null;
            if(!Bound || GiftWallet.Blocked){Unavailable();return;}
            try
            {
                var book=GiftWallet.Book;
                var active=book.Read();
                var street=WishList.Street(selected);
                var p=book.ReadStreet(street.Id);
                bool unlocked=book.Unlocked(street.Id), current=active.StreetId==street.Id;
                bool canPresent=GiftWallet.CanPresent;
                bool retry=GiftWallet.PresentationFailed;
                bool funded=active.Purchased==WishList.Count;
                bool allDone=book.CompletedStreets==WishList.StreetCount;
                if(homeDelivered) homeDelivered.text=active.Delivered+" / "+WishList.Count+" LIT";
                if(homeBadge) homeBadge.text=allDone?"DONE":!canPresent?"CHECK":retry?"RETRY":
                    active.Ready>0?active.Ready+" READY":active.FinalePending?"FINALE":
                    active.NextCost==0?"FREE":"0 READY";
                homeBadge.transform.parent.gameObject.SetActive(homeBadge.text!="0 READY");
                for(int i=0;i<WishList.Count;i++)
                {
                    homeProgress[i].sprite=i<active.Delivered?progressOn:progressOff;
                    houseLights[i].color=i<p.Delivered?Color.white:new Color32(53,80,88,255);
                }
                savingsFill.SetFraction(!unlocked?0:p.Purchased==WishList.Count?1:
                    p.NextCost>0?(float)p.Saved/p.NextCost:0);
                int balance=D3GameData.LoadCoin();
                progressPanel.Put("Coins",balance.ToString("N0"));
                progressPanel.Put("HomesCount",p.Delivered+" / "+WishList.Count);
                progressPanel.Put("ReadyCount",p.Ready+(p.Ready==1?" gift ready":" gifts ready"));
                progressPanel.Put("StreetTitle",!unlocked?"NEIGHBORHOOD":p.Purchased==WishList.Count?"GIFT STATUS":"NEXT WISH");
                progressPanel.Put("SavingsAmount",p.Purchased==WishList.Count?"FUNDED":p.Saved.ToString("N0")+" / "+p.NextCost.ToString("N0"));
                progressPanel.Put("StillNeeded",(Mathf.Max(0,p.NextCost-p.Saved)).ToString("N0")+" coins");
                progressPanel.Put("AvailableBank",balance.ToString("N0")+" coins");
                string status="Homes lit";
                string savings=p.Purchased==WishList.Count?"EVERY WISH FUNDED":WishList.Name(p.Purchased);
                string price=p.Purchased==WishList.Count?"":p.NextCost==0?"FREE":p.NextCost.ToString("N0")+" coins";
                string rule="50% of your run coins go toward gifts.";
                string caption="SEND SANTA";
                string buyCaption="BUY & SEND";
                bool showSend=true, enableSend=false, showBuy=false, enableBuy=false;
                if(!unlocked)
                {
                    status="NEIGHBORHOOD LOCKED";
                    savings="NEIGHBORHOOD LOCKED";
                    price="";
                    rule="Finish the previous celebration to unlock this street.";
                    caption="LOCKED";
                }
                else if(p.FinaleSeen)
                {
                    status="NEIGHBORHOOD COMPLETE";
                    rule=allDone?"All "+(WishList.Count*WishList.StreetCount)+
                        " homes are lit.\nYou keep 100% of new coins until more homes arrive.":
                        "Choose the next neighborhood for more deliveries.";
                    caption="COMPLETE";
                }
                else if(!current || !canPresent || retry)
                {
                    status="VISIT UNAVAILABLE";
                    rule="Paid gifts and savings are safe.\nNew run coins go to your balance.\nCheck the local street and retry.";
                    caption=canPresent && retry?"RETRY SANTA":"UNAVAILABLE";
                    enableSend=current && canPresent && retry;
                }
                else if(p.FinalePending)
                {
                    status="ALL HOMES LIT";
                    caption="WATCH CELEBRATION";
                    enableSend=true;
                }
                else if(!funded)
                {
                    var q=book.QuoteNext();
                    if(q==null){Unavailable();return;}
                    displayedQuote=q;
                    showSend=enableSend=p.Ready>0;
                    showBuy=true;
                    enableBuy=q.Affordable;
                    if(showSend) caption="SEND SANTA\nNO CHARGE";
                    if(q.Due==0)
                    {
                        buyCaption="SEND FREE GIFT";
                        rule="No coins needed.\nSanta delivers when you confirm.";
                    }
                    else if(!q.Affordable)
                    {
                        int missing=q.Due-q.Balance;
                        buyCaption="NEED "+missing.ToString("N0")+(showSend?"\n":" ")+
                            (missing==1?"MORE COIN":"MORE COINS");
                        if(showSend) rule+="\nSend ready gifts at no charge.";
                    }
                    else
                    {
                        buyCaption="BUY & SEND"+(showSend?"\n":"   ")+q.Due.ToString("N0")+
                            (q.Due==1?" COIN":" COINS");
                        if(showSend) rule+="\nBuy & Send includes all ready gifts.";
                    }
                }
                else enableSend=p.Ready>0;
                if(current && funded && !p.FinaleSeen && canPresent && !retry)
                {
                    int held=book.WaitingCoins;
                    rule=selected+1<WishList.StreetCount?
                        "Saved for the next street   "+held+" coins\nFinish this street to unlock it.":
                        "Every gift is funded.\nYou keep 100% of new coins.";
                }
                progressPanel.Put("StreetStatus",status);
                progressPanel.Put("StreetSavings",savings);
                progressPanel.Put("WishPrice",price);
                wishPriceIcon.SetActive(!string.IsNullOrEmpty(price));
                progressPanel.Put("StreetRule",rule);
                progressPanel.Put("SendCaption",caption);
                progressPanel.Put("BuyCaption",buyCaption);
                SetActionRow(showSend,enableSend,showBuy,enableBuy);
                for(int i=0;i<streetButtons.Length;i++)
                {
                    var t=streetButtons[i].GetComponentInChildren<TMP_Text>(true);
                    bool open=book.Unlocked(WishList.Street(i).Id);
                    bool activeTab=open&&i==selected;
                    streetButtons[i].image.sprite=activeTab?selectedTabSprite:secondaryPurchaseSprite;
                    streetButtons[i].image.color=open?Color.white:new Color32(123,161,172,255);
                    streetLocks[i].gameObject.SetActive(!open);
                    if(t)
                    {
                        t.text=i==0?"GIFT STREET":"LANTERN LANE";
                        t.color=activeTab?new Color32(67,34,0,255):open?new Color32(255,240,208,255):new Color32(183,215,219,255);
                    }
                }
            }
            catch(Exception e){GiftWallet.Fault(e);Unavailable();}
        }
        public void Dispatch() => StartVisit(false);
        public void BuyAndSend()
        {
            if(Showing||SantaFlow.Busy||confirmingQuote!=null||!Bound||!buyAndSend.isActiveAndEnabled||
                !buyAndSend.IsInteractable()||home.CurrentPanel!=progressPanel.id||displayedQuote==null||
                !displayedQuote.Affordable||!GiftWallet.Ready) return;
            confirmingQuote=displayedQuote;
            var q=confirmingQuote;
            progressPanel.Put("PurchaseTitle",q.Price==0?"SEND FREE GIFT?":"BUY & SEND?");
            progressPanel.Put("PurchaseDetail",WishList.Name(q.House)+"\n\nGift price    "+q.Price.ToString("N0")+" coins\n"+
                "Gift savings    "+q.Savings.ToString("N0")+" coins\nFrom your balance    "+q.Due.ToString("N0")+" coins\n\n"+
                "Balance after sending    "+(q.Balance-q.Due).ToString("N0")+" coins");
            ShowConfirmation(true);
        }
        public void ConfirmPurchase() => StartVisit(true);
        public void CancelPurchase()
        {
            confirmingQuote=null;
            ShowConfirmation(false);
            Refresh();
        }
        void ShowConfirmation(bool active)
        {
            if(purchaseConfirmation) purchaseConfirmation.SetActive(active);
            if(progressScroll) progressScroll.gameObject.SetActive(!active);
            if(streetButtons!=null) foreach(var tab in streetButtons) if(tab) tab.gameObject.SetActive(!active);
            if(active)
            {
                send.gameObject.SetActive(false);
                buyAndSend.gameObject.SetActive(false);
            }
        }

        void StartVisit(bool purchase)
        {
            var action = purchase ? confirmPurchase : send;
            if(Showing || SantaFlow.Busy || !Bound || !action.isActiveAndEnabled || !action.IsInteractable() ||
                !home || home.CurrentPanel!=progressPanel.id) return;
            try
            {
                // Never silently replace a price that the player already saw.
                var book=GiftWallet.Book;
                var p=book.ReadStreet(WishList.Street(selected).Id);
                if (!GiftWallet.CanPresent || p.StreetId!=book.ActiveStreetId)
                {
                    if(purchase) CancelPurchase(); else Refresh();
                    return;
                }
                // The ready-queue button can never submit the purchase quote.
                // Only the confirmation action authorizes its immutable displayed quote.
                var quote = purchase ? confirmingQuote : null;
                if(purchase && (quote==null || !GiftWallet.Ready || !quote.Affordable ||
                    quote.StreetId!=p.StreetId)){CancelPurchase();return;}
                if(!purchase && !p.Pending && !GiftWallet.PresentationFailed){Refresh();return;}
                loadingQuote=quote;
                displayedQuote=confirmingQuote=null;
                ShowConfirmation(false);
                send.interactable=false;
                buyAndSend.interactable=false;
                ++generation;
                // Free dispatch retains the original skip/run behavior during loading.
                // A purchase creates the visit only after validating the requested stage.
                if(loadingQuote==null) visit=new GiftVisit(book,p.StreetId,generation);
                Begin();
            }
            catch(Exception e){GiftWallet.PresentationFault(e.ToString());Close();}
        }
        void Update(){
            if(cleanupFrame>0&&Time.frameCount>=cleanupFrame){cleanupFrame=0;if(!SantaFlow.Busy&&!Showing)Resources.UnloadUnusedAssets();}
            if(!Showing||SantaFlow.Busy)return;
            try{
                if(loading!=null){
                    if(generation!=loadingGeneration || (loadingQuote==null &&
                        (visit==null || !visit.Active || visit.Generation!=loadingGeneration)))throw new OperationCanceledException("Superseded neighborhood load");
                    if(Time.unscaledTime-started>25)throw new TimeoutException("Gift Street load");if(!loading.isDone)return;
                    var prefab=loading.asset as GameObject;loading=null;if(!prefab)throw new InvalidOperationException("Missing neighborhood stage");
                    if(home.previewRoot)home.previewRoot.SetActive(false);MutePreview();instance=Instantiate(prefab);instance.SetActive(true);stage=instance.GetComponent<GiftStage>();if(!stage)throw new InvalidOperationException("Street root has no GiftStage");
                    if(stage.streetId!=WishList.Street(selected).Id)throw new InvalidOperationException("Stage/catalog street mismatch");
                    if(loadingQuote!=null)
                    {
                        string problem=stage.Problem();
                        if(problem!=null)throw new InvalidOperationException(problem);
                        if(!GiftWallet.Ready || generation!=loadingGeneration){Close();return;}
                        bool paid;
                        try { paid=GiftWallet.Book.TryBuy(loadingQuote); }
                        catch(Exception e) { GiftWallet.Fault(e);Close();return; }
                        if(!paid)
                        {
                            Close();
                            home.Feedback("GIFT UPDATED","Check your balance and gift progress again.");
                            return;
                        }
                        loadingQuote=null;
                        visit=new GiftVisit(GiftWallet.Book,stage.streetId,generation);
                    }
                    if(visit==null || !visit.Active || stage.streetId!=visit.StreetId){Close();return;}
                    stage.Begin(visit);stage.FitPortrait((float)Screen.width/Screen.height);GiftWallet.RestorePresentation();
                    if(backdrop&&backdrop.isActiveAndEnabled){suspended.Add(backdrop);backdrop.enabled=false;}loadingCover.SetActive(false);speed.interactable=true;
                }
                if(!stage)return;stage.Tick(GiftTiming.Delta);if(stage.Complete){Close();return;}
                if(lastIndex!=stage.CurrentHouse){lastIndex=stage.CurrentHouse;if(stage.Parade){heading.text=WishList.Street(selected).Name+" IS AGLOW";detail.text="10 / 10 HOMES";}else{var door=stage.doors[lastIndex];heading.text=door.family;detail.text=(lastIndex+1)+" / 10    "+WishList.Name(lastIndex)+(WishList.Street(selected).Cost(lastIndex)==0?"  –  FREE":"  –  "+WishList.Street(selected).Cost(lastIndex));}}
            }catch(OperationCanceledException){Close();}catch(Exception e){GiftWallet.PresentationFault(e.ToString());Close();}
        }
        void Begin(){Showing=true;fast=false;lastIndex=-1;home.Show(panel.id);if(home.previewRoot)home.previewRoot.SetActive(true);heading.text=WishList.Street(selected).Name;detail.text="Preparing gifts...";speedLabel.text="2X";speed.interactable=false;loadingCover.SetActive(true);started=Time.unscaledTime;loadingGeneration=generation;loading=Resources.LoadAsync<GameObject>(WishList.Street(selected).Resource);if(loading==null)throw new InvalidOperationException("Street request failed");}
        void MutePreview(){foreach(var root in gameObject.scene.GetRootGameObjects())foreach(var b in root.GetComponentsInChildren<Behaviour>(false))if(b&&b.isActiveAndEnabled&&(b is Camera||b is AudioListener||b is Light)){suspended.Add(b);b.enabled=false;}}
        void Faster(){if(!stage||!Showing||Time.frameCount==lastToggle)return;lastToggle=Time.frameCount;fast=!fast;stage.SetRate(fast?2:1);speedLabel.text=fast?"1X":"2X";}
        void Skip(){if(!Showing||SantaFlow.Busy)return;try{visit?.FinishPaid();}catch(Exception e){GiftWallet.Fault(e);}Close();}
        void Play(){if(!Showing||SantaFlow.Busy)return;Skip();if(home)home.Command("play");}
        static void ReleaseCancelledLoad(AsyncOperation finished){if(!SantaFlow.Busy&&Application.isPlaying)Resources.UnloadUnusedAssets();}
        void Release(){if(confirmingQuote!=null)ShowConfirmation(false);Showing=false;displayedQuote=confirmingQuote=loadingQuote=null;++generation;visit?.Cancel();visit=null;if(loading!=null&&!loading.isDone)loading.completed+=ReleaseCancelledLoad;loading=null;stage=null;if(instance){instance.SetActive(false);Destroy(instance);instance=null;}foreach(var b in suspended)if(b)b.enabled=true;suspended.Clear();}
        void Close(){Release();if(home&&home.isActiveAndEnabled&&!SantaFlow.Busy){home.Show("HomePanel");home.Refresh();Refresh();cleanupFrame=Time.frameCount+2;}}
        void OnDisable(){Release();}
        void OnApplicationPause(bool paused)
        {
            if(!paused) return;
            if(Showing) Close();
            else if(home && progressPanel && home.CurrentPanel==progressPanel.id) Later();
        }
    }
}
