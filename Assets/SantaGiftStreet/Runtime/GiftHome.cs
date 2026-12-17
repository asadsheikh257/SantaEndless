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
        public TMP_Text homeBadge,homeDelivered;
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
        public bool Bound=>panel&&panel.id=="GiftStreetPanel"&&progressPanel&&progressPanel.id=="GiftProgressPanel"&&loadingCover&&heading&&detail&&speedLabel&&skip&&speed&&run&&send&&skip!=speed&&speed!=run&&skip!=run&&streetButtons!=null&&streetButtons.Length==WishList.StreetCount&&homeBadge&&homeDelivered&&savingsFill;
        void Awake(){home=GetComponent<SantaMainUI>();if(!Bound)return;skip.onClick.AddListener(Skip);speed.onClick.AddListener(Faster);run.onClick.AddListener(Play);}
        void OnDestroy(){if(skip)skip.onClick.RemoveListener(Skip);if(speed)speed.onClick.RemoveListener(Faster);if(run)run.onClick.RemoveListener(Play);}
        public void Schedule(){GiftWallet.ValidatePresentation(Bound&&home&&home.Panel(panel.id)==panel&&home.Panel(progressPanel.id)==progressPanel);Refresh();}
        public void Open(){if(Showing||SantaFlow.Busy||!home||!progressPanel||home.Panel(progressPanel.id)!=progressPanel)return;if(Bound&&!GiftWallet.Blocked)selected=WishList.StreetIndex(GiftWallet.Book.ActiveStreetId);Refresh();home.Show(progressPanel.id);}
        public void Choose(int index){if(Showing||SantaFlow.Busy||index<0||index>=WishList.StreetCount)return;selected=index;Refresh();}
        public void Later(){if(Showing){Close();return;}if(home){home.Show("HomePanel");home.Refresh();}}
        public void Refresh(){
            if(!Bound||GiftWallet.Blocked){if(homeBadge)homeBadge.text="RETRY";if(send)send.interactable=false;if(progressPanel){progressPanel.Put("StreetStatus","VISIT UNAVAILABLE");progressPanel.Put("StreetSavings","Paid gifts and savings are safe.");progressPanel.Put("StreetRule",GiftWallet.Blocked?"Gift progress needs recovery.\nGifts and balances are protected.":"Gift Street is unavailable. Please try again later.\nNew run coins go to your normal bank.");}return;}
            try{
                var active=GiftWallet.Book.Read();var p=GiftWallet.Book.ReadStreet(WishList.Street(selected).Id);bool unlocked=GiftWallet.Book.Unlocked(p.StreetId);
                if(homeDelivered)homeDelivered.text=active.Delivered+" / 10 LIT";
                savingsFill.SetFraction(!unlocked?0:p.Purchased==10?1:p.NextCost>0?(float)p.Saved/p.NextCost:0);
                if(homeBadge)homeBadge.text=active.Ready>0?active.Ready+" READY":active.FinalePending?"FINALE":GiftWallet.Book.CompletedStreets==WishList.StreetCount?"DONE":"0 READY";
                progressPanel.Put("StreetTitle",WishList.Street(selected).Name);
                progressPanel.Put("StreetStatus",!unlocked?"LOCKED – FINISH GIFT STREET FIRST":p.FinaleSeen?"NEIGHBORHOOD COMPLETE":p.FinalePending?"ALL HOMES LIT – CELEBRATION READY":p.Delivered+" / 10 HOMES LIT   |   "+p.Ready+" GIFTS READY");
                progressPanel.Put("StreetSavings",!unlocked?"Your first neighborhood's celebration unlocks this route.":p.Purchased==10?"Every wish purchased.":selected==0&&!GiftWallet.Book.IntroGranted?"FREE CHOCOLATES after your first eligible run.":"NEXT: "+WishList.Name(p.Purchased)+"   "+p.Saved+" / "+p.NextCost+" coins\nQuarter remainder: "+p.Quarter+" / 4");
                progressPanel.Put("StreetRule",GiftWallet.Ready?"Endless / No Chaser: 25% of new run coins\nautomatically saves and buys the next wish.\nGifts wait here until you send Santa.":"Gift Street is unavailable. Run coins go to your bank.\nPaid gifts and savings are safe.\nRetry when the local neighborhood is available.");
                progressPanel.Put("SendCaption",GiftWallet.PresentationFailed?"RETRY SANTA":p.FinalePending?"WATCH CELEBRATION":"SEND SANTA");send.interactable=unlocked&&(p.Pending||GiftWallet.PresentationFailed)&&GiftWallet.CanPresent&&p.StreetId==GiftWallet.Book.ActiveStreetId;
                for(int i=0;i<streetButtons.Length;i++){var t=streetButtons[i].GetComponentInChildren<TMP_Text>();if(t)t.text=(i==0?"GIFT STREET":"LANTERN LANE")+(GiftWallet.Book.Unlocked(WishList.Street(i).Id)?i==selected?"  – SELECTED":"":"  – LOCKED");}
            }catch(Exception e){GiftWallet.Fault(e);}
        }
        public void Dispatch(){
            if(Showing||SantaFlow.Busy||!Bound||home.CurrentPanel!=progressPanel.id)return;
            try{Schedule();var p=GiftWallet.Book.ReadStreet(WishList.Street(selected).Id);if(!GiftWallet.CanPresent||(!p.Pending&&!GiftWallet.PresentationFailed)||p.StreetId!=GiftWallet.Book.ActiveStreetId)return;visit=new GiftVisit(GiftWallet.Book,p.StreetId,++generation);Begin();}catch(Exception e){GiftWallet.PresentationFault(e.ToString());Close();}
        }
        void Update(){
            if(cleanupFrame>0&&Time.frameCount>=cleanupFrame){cleanupFrame=0;if(!SantaFlow.Busy&&!Showing)Resources.UnloadUnusedAssets();}
            if(!Showing||SantaFlow.Busy)return;
            try{
                if(loading!=null){
                    if(visit==null||!visit.Active||visit.Generation!=loadingGeneration||generation!=loadingGeneration)throw new OperationCanceledException("Superseded neighborhood load");
                    if(Time.unscaledTime-started>25)throw new TimeoutException("Gift Street load");if(!loading.isDone)return;
                    var prefab=loading.asset as GameObject;loading=null;if(!visit.Active)return;if(!prefab)throw new InvalidOperationException("Missing neighborhood stage");
                    if(home.previewRoot)home.previewRoot.SetActive(false);MutePreview();instance=Instantiate(prefab);instance.SetActive(true);stage=instance.GetComponent<GiftStage>();if(!stage)throw new InvalidOperationException("Street root has no GiftStage");
                    if(stage.streetId!=visit.StreetId)throw new InvalidOperationException("Stage/catalog street mismatch");stage.Begin(visit);stage.FitPortrait((float)Screen.width/Screen.height);GiftWallet.RestorePresentation();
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
        void Release(){Showing=false;++generation;visit?.Cancel();visit=null;if(loading!=null&&!loading.isDone)loading.completed+=ReleaseCancelledLoad;loading=null;stage=null;if(instance){instance.SetActive(false);Destroy(instance);instance=null;}foreach(var b in suspended)if(b)b.enabled=true;suspended.Clear();}
        void Close(){Release();if(home&&home.isActiveAndEnabled&&!SantaFlow.Busy){home.Show("HomePanel");home.Refresh();Refresh();cleanupFrame=Time.frameCount+2;}}
        void OnDisable(){Release();}
        void OnApplicationPause(bool paused){if(paused&&Showing)Close();}
    }
}
