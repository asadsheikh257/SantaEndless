using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SantaEndless.UI;

namespace SantaEndless.Gifts
{
    // Add to the always-active SantaMainUI object. Only an approved overlay lives on its canvas.
    [RequireComponent(typeof(SantaMainUI))]
    public sealed class GiftHome : MonoBehaviour
    {
        public SantaPanel panel;
        public GameObject loadingCover;
        public Image backdrop;
        public TMP_Text heading, detail, speedLabel;
        public Button skip, speed, run;
        public bool Showing { get; private set; }
        bool scheduled, fast;
        int cleanupFrame, lastIndex, lastToggle;
        float started;
        SantaMainUI home;
        ResourceRequest loading;
        GameObject instance;
        GiftStage stage;
        readonly List<Behaviour> suspended = new List<Behaviour>();

        public bool Bound => panel && panel.id=="GiftStreetPanel" && loadingCover && heading && detail &&
            speedLabel && skip && speed && run && skip!=speed && speed!=run && skip!=run;
        void Awake()
        {
            home=GetComponent<SantaMainUI>();
            if (!Bound) return;
            skip.onClick.AddListener(Skip);
            speed.onClick.AddListener(Faster);
            run.onClick.AddListener(Play);
        }
        void OnDestroy()
        {
            if (skip) skip.onClick.RemoveListener(Skip);
            if (speed) speed.onClick.RemoveListener(Faster);
            if (run) run.onClick.RemoveListener(Play);
        }
        public void Schedule()
        {
            if (!Bound || !home || home.Panel("GiftStreetPanel")!=panel)
            {
                GiftWallet.PresentationFault("GiftStreetPanel is not registered with SantaMainUI.");
                return;
            }
            scheduled=GiftWallet.Ready;
        }
        void Update()
        {
            if (cleanupFrame>0 && Time.frameCount>=cleanupFrame)
            {
                cleanupFrame=0;
                if (!SantaFlow.Busy && !Showing) Resources.UnloadUnusedAssets();
            }
            if (!Showing && !scheduled) return;
            try
            {
                if (scheduled && !SantaFlow.Busy)
                {
                    scheduled=false;
                    if (home.CurrentPanel!="HomePanel" || !GiftWallet.Ready || !GiftWallet.Book.Read().Pending) return;
                    Begin();
                }
                if (!Showing || SantaFlow.Busy) return;
                if (loading!=null)
                {
                    if (Time.unscaledTime-started>25) throw new TimeoutException("Gift Street load");
                    if (!loading.isDone) return;
                    var prefab=loading.asset as GameObject;
                    loading=null;
                    if (!prefab) throw new InvalidOperationException("Missing Resources/"+GiftPermit.Street);
                    if (home.previewRoot) home.previewRoot.SetActive(false);
                    MutePreview();
                    instance=Instantiate(prefab);
                    instance.SetActive(true);
                    stage=instance.GetComponent<GiftStage>();
                    if (!stage) throw new InvalidOperationException("Street root has no GiftStage");
                    stage.Begin(GiftWallet.Book.Read());
                    stage.FitPortrait((float)Screen.width/Screen.height);
                    if (backdrop && backdrop.isActiveAndEnabled) { suspended.Add(backdrop); backdrop.enabled=false; }
                    loadingCover.SetActive(false);
                    speed.interactable=true;
                }
                // Unity's frame recorder advances its capture clock independently of wall time.
                stage.Tick(GiftTiming.Delta);
                if (stage.Complete) { Close(); return; }
                if (lastIndex!=stage.CurrentHouse)
                {
                    lastIndex=stage.CurrentHouse;
                    if (stage.Parade)
                    {
                        heading.text="THE STREET IS AGLOW";
                        detail.text="10 / 10 HOMES";
                    }
                    else
                    {
                        var door=stage.doors[lastIndex];
                        heading.text=door.family;
                        detail.text=(lastIndex+1)+" / "+WishList.Count+"    "+WishList.Name(lastIndex)+
                            (lastIndex==0 ? "  -  FREE" : "  -  "+WishList.Cost(lastIndex));
                    }
                }
            }
            catch (Exception e) { GiftWallet.PresentationFault(e.ToString()); Close(); }
        }
        void Begin()
        {
            Showing=true;
            fast=false;
            lastIndex=-1;
            home.Show(panel.id);
            // The preview owns Main's only listener while the covered street loads.
            if (home.previewRoot) home.previewRoot.SetActive(true);
            heading.text="SANTA'S GIFT STREET";
            detail.text="Preparing gifts...";
            speedLabel.text="2X";
            speed.interactable=false;
            loadingCover.SetActive(true);
            started=Time.unscaledTime;
            loading=Resources.LoadAsync<GameObject>(GiftPermit.Street);
            if (loading==null) throw new InvalidOperationException("Street request failed");
        }
        void MutePreview()
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
                foreach (var b in root.GetComponentsInChildren<Behaviour>(false))
                    if (b && b.isActiveAndEnabled && (b is Camera || b is AudioListener || b is Light))
                    { suspended.Add(b); b.enabled=false; }
        }
        void Faster()
        {
            if (!stage || !Showing || Time.frameCount==lastToggle) return;
            lastToggle=Time.frameCount;
            fast=!fast;
            stage.SetRate(fast?2:1);
            speedLabel.text=fast ? "1X" : "2X";
        }
        void Skip()
        {
            if (!Showing || SantaFlow.Busy) return;
            try { GiftWallet.Book.FinishPaid(); }
            catch (Exception e) { GiftWallet.Fault(e); }
            Close();
        }
        void Play()
        {
            if (!Showing || SantaFlow.Busy) return;
            Skip();
            if (home) home.Command("play");
        }
        static void ReleaseCancelledLoad(AsyncOperation finished)
        {
            if (!SantaFlow.Busy && Application.isPlaying) Resources.UnloadUnusedAssets();
        }
        void Release()
        {
            scheduled=false;
            Showing=false;
            if (loading!=null && !loading.isDone) loading.completed+=ReleaseCancelledLoad;
            loading=null;
            stage=null;
            if (instance) { instance.SetActive(false); Destroy(instance); instance=null; }
            foreach (var b in suspended) if (b) b.enabled=true;
            suspended.Clear();
        }
        void Close()
        {
            Release();
            if (home && home.isActiveAndEnabled && !SantaFlow.Busy)
            {
                home.Show("HomePanel");
                home.Refresh();
                cleanupFrame=Time.frameCount+2;
            }
        }
        void OnDisable() { Release(); }
    }
}
