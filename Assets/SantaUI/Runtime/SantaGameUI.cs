using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    public sealed class SantaGameUI : SantaScreen
    {
        public SantaRouteConfig[] routes;
        public string[] characterNames;
        public GameObject readyPrompt;
        public Button boardButton, reviveButton, nextButton;
        public TMP_Text distance, runCoins, bankCoins, lives, health, boards, goal;
        public TMP_Text levelLabel;
        public GameObject hudBranding, goalTrack;
        public SantaSlicedFill goalProgress;
        public Image[] stars;
        public Image[] completeStars;
        public Sprite starOn, starOff;
        public TMP_Text[] effectTimes;
        public GameObject[] effectRoots;
        public Image[] effectFills;
        public Image fade;
        public D3GUIManager gui { get; private set; }
        public GameObject World { get; private set; }
        public string Route { get; private set; }
        public int DistanceLevel { get; private set; }
        public int ActiveDistanceLevel { get; private set; }
        bool levelReached;
        D3AnimationManager introAnimation;
        bool turning, introCollider, configuredAutoRun;
        public string RetryRoute => DistanceLevel > 0 ? "Distance" + DistanceLevel : Route;
        readonly SantaEndless.Gifts.GiftRun giftRun = new SantaEndless.Gifts.GiftRun();
        void SaveRunResult()
        {
            if(!World || !gui || gui!=D3GUIManager.instance || !isActiveAndEnabled || !World.activeInHierarchy) return;
            var attributes=World.GetComponentInChildren<D3GameAttribute>(true);
            if(attributes!=D3GameAttribute.gameAttribute) return;
            AdvanceDistanceTargets(attributes.distance);
            SantaEndless.Gifts.GiftWallet.Result(giftRun, Route, D3GameAttribute.gameAttribute);
        }
        bool result, revived;
        bool priorPause;
        readonly System.Collections.Generic.List<MonoBehaviour> suspendedScripts=new System.Collections.Generic.List<MonoBehaviour>();
        readonly System.Collections.Generic.List<GameObject> suspendedPlayers=new System.Collections.Generic.List<GameObject>();
        float nextRefresh;
        readonly float[] effectMaximum=new float[6];
        SantaSlicedFill[] effectViews;
        CanvasGroup[] effectGroups;
        readonly bool[] visibleEffects=new bool[6];
        int lastDistance=int.MinValue, lastRunCoins=int.MinValue, lastBank=int.MinValue,
            lastLives=int.MinValue, lastHealth=int.MinValue, lastBoards=int.MinValue;
        readonly char[] numberBuffer=new char[32];
        readonly float[] lastEffectTime={float.NaN,float.NaN,float.NaN,float.NaN,float.NaN,float.NaN};
        int lastGoal=int.MinValue;
        void Awake()
        {
            effectViews=new SantaSlicedFill[effectFills.Length];
            effectGroups=new CanvasGroup[effectRoots.Length];
            for (int i=0;i<effectRoots.Length;i++) if(effectRoots[i])
            {
                var group=effectRoots[i].GetComponent<CanvasGroup>();
                if(!group) group=effectRoots[i].AddComponent<CanvasGroup>();
                group.alpha=0; group.interactable=false; group.blocksRaycasts=false;
                effectGroups[i]=group;
            }
            for(int i=0;i<effectFills.Length;i++) if(effectFills[i]) effectViews[i]=effectFills[i].GetComponent<SantaSlicedFill>();
        }
        static void Number(TMP_Text label,string format,float value,ref float previous)
        {
            if(previous.Equals(value)) return;
            label.SetText(format,value); previous=value;
        }
        void Integer(TMP_Text label,int value,ref int previous,bool meters=false)
        {
            if (previous==value) return;
            if (!value.TryFormat(numberBuffer.AsSpan(),out int length,"N0")) return;
            if (meters) { numberBuffer[length++]=' '; numberBuffer[length++]='m'; }
            label.SetCharArray(numberBuffer,0,length);
            previous=value;
        }
        bool AdvanceDistanceTargets(float meters)
        {
            bool changed=false;
            while (ActiveDistanceLevel > 0 && !levelReached && SantaDistanceLevels.AtTarget(ActiveDistanceLevel,meters))
            {
                if (!SantaDistanceLevels.Passed(ActiveDistanceLevel) &&
                    !SantaDistanceLevels.TryComplete(ActiveDistanceLevel,meters)) break;
                changed=true;
                if (ActiveDistanceLevel == SantaDistanceLevels.Count) levelReached=true;
                else ActiveDistanceLevel++;
            }
            return changed;
        }
        public override void Show(string id)
        {
            base.Show(id);
            if (hudBranding) hudBranding.SetActive(id!="GameplayHUD");
        }
        bool Owns(MonoBehaviour owner)
        {
            foreach(var script in suspendedScripts) if(ReferenceEquals(script,owner)) return true;
            return ReferenceEquals(gui,owner);
        }
        void OnDestroy()
        {
            if(Owns(D3GUIManager.instance)) D3GUIManager.instance=null;
            if(Owns(D3GameController.instace)) D3GameController.instace=null;
            if(Owns(D3GameAttribute.gameAttribute)) D3GameAttribute.gameAttribute=null;
            if(Owns(D3PatternSystem.instance)) D3PatternSystem.instance=null;
            if(Owns(D3Controller.instace)) D3Controller.instace=null;
            if(Owns(D3CameraFollow.instace)) D3CameraFollow.instace=null;
            if(Owns(D3SoundManager.instance)) D3SoundManager.instance=null;
            if(Owns(D3EnemyController.instance)) D3EnemyController.instance=null;
            if(Owns(D3Item.instance)) D3Item.instance=null;
            if(Owns(D3Building.instance)) D3Building.instance=null;
            if(Owns(D3WorldCurver.WorldCurver)) D3WorldCurver.WorldCurver=null;
        }
        public override IEnumerator Prepare(string route)
        {
            DistanceLevel=SantaFlow.DistanceLevel(route);
            ActiveDistanceLevel=DistanceLevel;
            Route=DistanceLevel>0 ? "Infinity" : route;
            levelReached=false;
            SantaRouteConfig config=null;
            foreach(var candidate in routes) if(candidate.id==Route) config=candidate;
            if(config==null) throw new InvalidOperationException("Unknown route "+route);
            config.Apply();
            var load=Resources.LoadAsync<GameObject>(config.resource);
            yield return load;
            if(!load.asset) throw new InvalidOperationException("Missing route resource "+config.resource);
            World=Instantiate((GameObject)load.asset);
            gui=World.GetComponentInChildren<D3GUIManager>(true); gui.santaUI=this;
            // Even the older automatically starting routes must wait for the
            // shared visual intro before the engine can create a pursuer.
            configuredAutoRun=gui.AutoRun;
            gui.AutoRun=false;
            var attributes=World.GetComponentInChildren<D3GameAttribute>(true);
            attributes.gateUntilUiReady=true;
            attributes.pause=true; attributes.isPlaying=false;
            var controller=World.GetComponentInChildren<D3GameController>(true);
            var pattern=World.GetComponentInChildren<D3PatternSystem>(true);
            World.SetActive(true);
            float began=Time.realtimeSinceStartup;
            while(D3GameAttribute.gameAttribute!=attributes || D3GameController.instace!=controller ||
                D3PatternSystem.instance!=pattern || D3GUIManager.instance!=gui || D3CameraFollow.instace!=controller.cameraFol || !pattern.loadingComplete || !controller.Player ||
                controller.Player.scene!=gameObject.scene || D3Controller.instace!=controller.Player.GetComponent<D3Controller>() ||
                !D3Controller.instace || !D3Controller.instace.isActiveAndEnabled || !D3Controller.instace.GetComponent<Animator>() ||
                controller.cameraFol.target!=controller.Player.transform)
            { if(Time.realtimeSinceStartup-began>90) throw new TimeoutException("Route pools/player initialization timed out"); yield return null; }
            yield return null;
            if(DistanceLevel>0) { attributes.UseRandomScore=false; attributes.UseSpecificScore=false; attributes.ScoreToWin=0; }
            gui.ConfigureSantaTargets();
            introAnimation=D3Controller.instace.GetComponent<D3AnimationManager>();
            turning=introAnimation && introAnimation.PrepareRunningIntro();
            if(turning)
            {
                introCollider=D3Controller.instace.ColActivate;
                D3Controller.instace.ColActivate=false;
                // Allow native Humanoid evaluation before revealing the held pose.
                yield return null;
                introAnimation.HoldPreparedIntro();
            }
            Show("GameplayHUD"); Refresh(); Ready=true;
        }
        public override void Reveal()
        {
            result=false;
            if(D3LevelSystemManager.Instance)
            {
                D3LevelSystemManager.Instance.EnabledLevelSystem=Route.StartsWith("Levels");
                if(Route.StartsWith("Levels")) D3LevelSystemManager.Instance.CurrentLevel=int.Parse(Route.Substring(6))-1;
            }
            var a=D3GameAttribute.gameAttribute; a.pause=turning; a.isPlaying=!turning;
            if(!turning && configuredAutoRun)
                D3Controller.instace.BeginRunningAfterIntro();
            Show("GameplayHUD"); Refresh();
        }
        public override void Suspend()
        {
            if(!World) return;
            priorPause=D3GameAttribute.gameAttribute.pause;
            D3GameAttribute.gameAttribute.pause=true;
            suspendedScripts.Clear(); suspendedPlayers.Clear();
            foreach(var root in gameObject.scene.GetRootGameObjects())
                if(root!=gameObject && !root.GetComponent<SantaFlow>() && root.activeSelf)
                {
                    // Preserve coroutine/Animator state for a failed-load return. Global time is frozen by the router.
                    foreach(var script in root.GetComponentsInChildren<MonoBehaviour>(true))
                        if(script && script.enabled) { suspendedScripts.Add(script); script.enabled=false; }
                    foreach(var t in root.GetComponentsInChildren<Transform>(true))
                        if(t.CompareTag("Player")) { suspendedPlayers.Add(t.gameObject); t.tag="Untagged"; }
                }
        }
        public override void Restore()
        {
            if(!World) return;
            // The router has restored its exact pre-overlap owner ledger. Do not
            // substitute the first pooled child or reconstruct global ownership here.
            D3GameAttribute.gameAttribute.pause=priorPause;
            if(turning && D3Controller.instace) D3Controller.instace.ColActivate=false;
            foreach(var player in suspendedPlayers) if(player) player.tag="Player";
            foreach(var script in suspendedScripts) if(script) script.enabled=true;
            suspendedPlayers.Clear(); suspendedScripts.Clear();
            base.Restore();
        }
        public void OnRunning() { SantaEndless.Gifts.GiftWallet.BeginRun(giftRun); if(readyPrompt) readyPrompt.SetActive(false); }
        public void EngineTick()
        {
            if(!Ready || SantaFlow.Busy || !gui || !D3Controller.instace) return;
            var a=D3GameAttribute.gameAttribute;
            if(CurrentPanel!="GameplayHUD") a.pause=true;
            if(D3InputSystem.PausePressedThisFrame)
            {
                if(CurrentPanel=="GameplayHUD" && !result) Pause();
                else if(CurrentPanel=="PausePanel") Resume();
                else if(CurrentPanel=="SettingsPanel") Command("settingsDone");
                else if(CurrentPanel=="UpgradesPanel") Show("PausePanel");
            }
            if(turning && CurrentPanel=="GameplayHUD" && introAnimation && introAnimation.AdvanceRunningIntro())
            {
                introAnimation.FinishRunningIntro();
                turning=false;
                D3Controller.instace.ColActivate=introCollider;
                D3Controller.instace.BeginRunningAfterIntro();
                Refresh();
            }
            if(DistanceLevel > 0 && !levelReached && !result && a.isPlaying && !a.pause && gui.AutoRun && a.life > 0 &&
                AdvanceDistanceTargets(a.distance))
            {
                Refresh();
            }
            if(DistanceLevel == 0 && !result && a.isPlaying && gui.AutoRun && a.UseStartSystem && (int)a.distance>a.ScoreToWin*4)
            {
                a.isPlaying=false; gui.pauseInSpecial();
                D3GameController.instace.StartCoroutine(D3GameController.instace.ResetGame());
                D3Controller.instace.GetComponent<Animator>().PlayInFixedTime("WinGameUI");
                if(D3EnemyController.instance) D3EnemyController.instance.GetComponent<Animator>().PlayInFixedTime("Idle");
            }
            for(int i=0;i<effectGroups.Length;i++) if(effectGroups[i] && CurrentPanel=="GameplayHUD")
            {
                var group=effectGroups[i];
                group.alpha=Mathf.MoveTowards(group.alpha,visibleEffects[i]?1:0,Time.deltaTime/.16f);
                if(!visibleEffects[i] && group.alpha<=0 && effectRoots[i].activeSelf) effectRoots[i].SetActive(false);
            }
            if(Time.unscaledTime>=nextRefresh) { nextRefresh=Time.unscaledTime+.15f; Refresh(); }
        }
        public void Refresh()
        {
            if(CurrentPanel!="GameplayHUD" || !gui || !D3GameAttribute.gameAttribute || !D3Controller.instace) return;
            var a=D3GameAttribute.gameAttribute; var c=D3Controller.instace;
            int meters=Mathf.FloorToInt(a.distance);
            Integer(distance,meters,ref lastDistance,true);
            Integer(runCoins,Mathf.RoundToInt(a.coin),ref lastRunCoins);
            Integer(bankCoins,D3GameData.LoadCoin(),ref lastBank);
            // The persisted wallet is the existing spendable-life authority.
            // The kit's per-run lifeSave cache can lag after a paid revive.
            Integer(lives,D3GameData.LoadLife(),ref lastLives);
            Integer(health,Mathf.RoundToInt(a.life),ref lastHealth);
            Integer(boards,a.HoveBoard,ref lastBoards);
            bool finite=a.UseRandomScore||a.UseSpecificScore;
            if(ActiveDistanceLevel > 0)
            {
                int target=SantaDistanceLevels.Target(ActiveDistanceLevel);
                int state=levelReached ? -ActiveDistanceLevel : ActiveDistanceLevel;
                if(lastGoal != state)
                {
                    levelLabel.SetText(levelReached ? "LEVEL {0} PASSED" : "LEVEL {0}",ActiveDistanceLevel);
                    goal.text=target.ToString("N0")+" m target";
                    lastGoal = state;
                }
                goalProgress.SetFraction(target > 0 ? Mathf.Clamp01((float)meters/target) : 0);
                if(!goalTrack.activeSelf) goalTrack.SetActive(true);
            }
            else if(finite)
            {
                if(lastGoal!=a.ScoreToWin)
                {
                    levelLabel.text="DISTANCE GOALS";
                    goal.text=a.ScoreToWin.ToString("N0")+" / "+(a.ScoreToWin*2).ToString("N0")+" / "+(a.ScoreToWin*4).ToString("N0")+" m";
                    lastGoal=a.ScoreToWin;
                }
                if(goalTrack.activeSelf) goalTrack.SetActive(false);
            }
            else if(lastGoal!=0)
            {
                bool completed=SantaDistanceLevels.Completed==SantaDistanceLevels.Count;
                levelLabel.text="ENDLESS";
                goal.text=completed?"ALL 500 LEVELS PASSED":"FREE RUN";
                goalProgress.SetFraction(completed?1:0);
                goalTrack.SetActive(completed);
                lastGoal=0;
            }
            for(int i=0;i<stars.Length;i++)
            {
                if(stars[i].gameObject.activeSelf!=finite) stars[i].gameObject.SetActive(finite);
                if(finite) stars[i].sprite=meters>a.ScoreToWin*(i==0?1:i==1?2:4)?starOn:starOff;
            }
            readyPrompt.SetActive(CurrentPanel=="GameplayHUD"&&!turning&&!gui.AutoRun&&!result);
            boardButton.interactable=CurrentPanel=="GameplayHUD"&&gui.AutoRun&&!a.pause&&!c.IsHoverboard&&!c.IsSpecial&&!c.isSprint&&!c.IsPowerMounting&&a.HoveBoard>0;
            SetEffect(0,c.timeMagnet); SetEffect(1,c.timeJump); SetEffect(2,c.timeMultiply); SetEffect(3,c._ImmortalityTime); SetEffect(4,c.timeSprint); SetEffect(5,c.timeSpecial);
        }
        void SetEffect(int index,float value)
        {
            bool active=value>0; visibleEffects[index]=active;
            if(active && !effectRoots[index].activeSelf) effectRoots[index].SetActive(true);
            if(active) { effectMaximum[index]=Mathf.Max(effectMaximum[index],value); float displayed=Mathf.Round(value*10)*.1f; Number(effectTimes[index],"{0:0.0}s",displayed,ref lastEffectTime[index]); if(effectViews[index]) effectViews[index].SetFraction(value/effectMaximum[index]); }
            else { effectMaximum[index]=0; lastEffectTime[index]=float.NaN; if(effectViews[index]) effectViews[index].SetFraction(0); }
        }
        public void Pause()
        {
            if(!Ready||result||CurrentPanel!="GameplayHUD"||D3GameAttribute.gameAttribute.life<=0) return;
            D3Controller.instace.GetComponent<D3AnimationManager>().FreezeMenuPose();
            D3GameAttribute.gameAttribute.Pause(true);
            Panel("PausePanel").Put("Summary",Summary()); Show("PausePanel");
        }
        public void Resume()
        {
            if(!Ready||result||SantaFlow.Busy) return;
            var player=D3Controller.instace;
            player.GetComponent<D3AnimationManager>().ResumeMenuPose();
            D3GameAttribute.gameAttribute.Pause(turning || player.IsPowerMounting);
            Show("GameplayHUD"); Refresh();
        }
        string Summary()
        {
            var a=D3GameAttribute.gameAttribute;
            string coins=result && SantaEndless.Gifts.GiftRun.Eligible(Route) && !SantaEndless.Gifts.GiftWallet.Blocked
                ? (giftRun.Credited-giftRun.ForGifts)+" kept / "+giftRun.ForGifts+" gifts"
                : ((int)a.coin)+" run coins";
            return ((int)a.distance).ToString("N0")+" m   –   "+coins+"\nBEST  "+D3GameData.LoadBestScore().ToString("N0")+" m";
        }
        void FitGiftSummary(SantaPanel panel, string key)
        {
            if (!SantaEndless.Gifts.GiftRun.Eligible(Route) || SantaEndless.Gifts.GiftWallet.Blocked) return;
            foreach (var value in panel.values)
                if (value && value.name==key)
                {
                    value.textWrappingMode=TextWrappingModes.NoWrap;
                    value.enableAutoSizing=true;
                    value.fontSizeMax=34;
                    value.fontSizeMin=22;
                    break;
                }
        }
        public void ShowFail()
        {
            SaveRunResult();
            result=true; revived=false; var p=Panel("FailPanel");
            FitGiftSummary(p,"Summary"); p.Put("Summary",Summary()); p.Put("ReviveCost","REVIVE – 1 LIFE ("+D3GameData.LoadLife()+" available)");
            reviveButton.interactable=D3GameData.LoadLife()>=1;
            Show("FailPanel");
        }
        public void ShowComplete()
        {
            SaveRunResult();
            result=true;
            FitGiftSummary(Panel("CompletePanel"),"Summary");
            var a=D3GameAttribute.gameAttribute;
            int earned=Rating(a.distance,a.ScoreToWin);
            for(int i=0;i<completeStars.Length;i++) completeStars[i].sprite=i<earned?starOn:starOff;
            Panel("CompletePanel").Put("Summary","LEVEL "+(D3LevelSystemManager.Instance.CurrentLevel+1)+"\n"+Summary()+"\n"+Rating(a.distance,a.ScoreToWin)+" / 3 STARS");
            nextButton.gameObject.SetActive(D3LevelSystemManager.Instance.CurrentLevel+1<D3LevelSystemManager.Instance.LevelSystenData.Count);
            Show("CompletePanel");
        }
        public static int Rating(float d,int q) => (int)d>q*4?3:(int)d>q*2&&(int)d<q*4?2:(int)d>q&&(int)d<q*2?1:0;
        public void Record() { SaveRunResult(); result=true; Feedback("NEW BEST!",Summary(),()=>gui.WinGame()); FitGiftSummary(feedback,"Detail"); }
        public void RefreshUpgrades()
        {
            if(!D3GameController.instace) return;
            int id=D3GameController.instace.selectPlayer;
            var c=D3GameController.instace.playerPref[id]; upgrades.Refresh(c,characterNames!=null&&id<characterNames.Length?characterNames[id]:c.name);
        }
        public void Revived()
        {
            string caller=CurrentPanel;
            bool keepPause=caller=="PausePanel"||caller=="SettingsPanel"||caller=="UpgradesPanel";
            result=false; gui.santaSettled=false;
            D3GameAttribute.gameAttribute.Revival(); D3Controller.instace.ActivateImmortality();
            if(keepPause) { D3GameAttribute.gameAttribute.pause=true;D3Controller.instace.GetComponent<D3AnimationManager>().FreezeMenuPose();Show(caller); }
            else Show("GameplayHUD");
            Refresh();
        }
        public IEnumerator FadeBack()
        {
            bool initialLoad=!Ready;
            yield return new WaitForSeconds(gui.TimeFade);
            if(fade) fade.gameObject.SetActive(false);
            // The pool's initial fade can finish after the turn has been
            // paused, or even after rollback. The start gate owns that collider
            // and the first chaser/receipt; a revive fade owns recovery only.
            if(initialLoad || turning || gui!=D3GUIManager.instance) yield break;
            var player=D3Controller.instace;
            if(!player || player.gameObject.scene!=gameObject.scene) yield break;
            player.ColActivate=true;
            if(CurrentPanel=="GameplayHUD" && !SantaFlow.Busy) gui.resumeInSpecial();
            if(D3EnemyController.instance && D3EnemyController.instance.gameObject.scene==gameObject.scene)
            { D3EnemyController.instance.statusPlay=true; D3EnemyController.instance.ReStart(); }
        }
        public void FadeIn() { if(fade) fade.gameObject.SetActive(true); }
        public override void Command(string action,int argument=0)
        {
            if(Common(action)) { if(CurrentPanel=="GameplayHUD"&&!result) Resume(); return; }
            switch(action)
            {
                case "start": if(!turning && !gui.AutoRun && CurrentPanel=="GameplayHUD" && Ready) D3Controller.instace.SendMessage("InitRunFirstTime"); break;
                case "pause": Pause(); break;
                case "resume": Resume(); break;
                case "retry": SantaFlow.RequestGame(RetryRoute); break;
                case "home": SantaFlow.Home(); break;
                case "board": if(boardButton.interactable) gui.ActivateHoverBoard(); Refresh(); break;
                case "settings": settings.Bind(gui.SoundManager); Show("SettingsPanel"); break;
                case "settingsDone": settings.Save(); Show("PausePanel"); break;
                case "upgrades": RefreshUpgrades(); Show("UpgradesPanel"); break;
                case "upgradesDone": Show("PausePanel"); break;
                case "upgrade":
                    RefreshUpgrades(); if(!upgrades.rows[argument].buy.interactable) return;
                    if(argument==0) gui.BuySprintTime(); else if(argument==1) gui.BuySpecialTime(); else if(argument==2) gui.BuyMultiplyTime(); else if(argument==3) gui.BuyMagnetTime(); else gui.BuyShieldTime();
                    PlayerPrefs.Save(); RefreshUpgrades(); break;
                case "revive":
                    if(CurrentPanel!="FailPanel"||revived||D3GameData.LoadLife()<1) return;
                    revived=true; reviveButton.interactable=false;
                    // Preserve the existing authority, cost and revive policy. Refresh its eligibility cache from the persisted wallet.
                    D3GameAttribute.gameAttribute.lifeSave=D3GameData.LoadLife(); gui.ClickOnSaveMeButtonUsingCoin(); break;
                case "next":
                    var m=D3LevelSystemManager.Instance;
                    if(m && CurrentPanel=="CompletePanel" && m.CurrentLevel+1<m.LevelSystenData.Count)
                    { SantaFlow.RequestGame("Levels"+(m.CurrentLevel+2)); } break;
            }
        }
    }
}
