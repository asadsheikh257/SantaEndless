using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SantaEndless.UI
{
    /// <summary>Scene-local navigation. No SDK initialization or persistent art/catalog singleton.</summary>
    public sealed class SantaFlow : MonoBehaviour
    {
        public bool coldEntry;
        public SantaLoader initialLoader;
        [Tooltip("The one shared secondary prefab. A resource key avoids pinning its large art during play.")]
        public string transitionLoaderResource = "SantaUI/TransitionLoadingPanel";
        public static bool Busy { get; private set; }
        public static string SelectedRoute { get; private set; } = "Infinity";
        public static readonly List<string> TransitionLog = new List<string>();
        static string pendingRoute;
        static bool authorizedGame;
        void Start()
        {
            if (coldEntry) Go("MainScene", null, true);
            else if (!Busy && gameObject.scene.name == "GameScene" && !authorizedGame) Go("MainScene");
        }
        public static void Select(string route) { if (!Busy) SelectedRoute = route; }
        public static void RequestGame(string route)
        {
            if (Busy || !ValidRoute(route)) return;
            var flow=Current();
            if (flow) flow.Go("GameScene", route);
        }
        public static void RequestDistanceLevel(int level)
        {
            if (!SantaDistanceLevels.Unlocked(level)) return;
            RequestGame("Distance" + level);
        }
        public static int DistanceLevel(string route)
        {
            return route != null && route.StartsWith("Distance", StringComparison.Ordinal) &&
                int.TryParse(route.Substring(8), out int level) && SantaDistanceLevels.Valid(level)
                ? level : 0;
        }
        public static void Home()
        {
            if (Busy) return;
            var flow=Current(); if (flow) flow.Go("MainScene");
        }
        static SantaFlow Current()
        {
            foreach(var root in SceneManager.GetActiveScene().GetRootGameObjects())
            { var flow=root.GetComponent<SantaFlow>(); if(flow) return flow; }
            return null;
        }
        IEnumerator ReleaseUnusedAfterHandoff()
        {
            // The loader must be destroyed before its background/cutout pages can be reclaimed.
            yield return null;
            yield return Resources.UnloadUnusedAssets();
        }
        public static bool ValidRoute(string route) => route=="Infinity" || route=="NoEnemy" || route=="Levels1" || route=="Levels2" || route=="Levels3" || SantaDistanceLevels.Unlocked(DistanceLevel(route));
        public void Go(string scene, string route=null, bool initial=false)
        {
            if (Busy) return;
            if ((scene!="MainScene" && scene!="GameScene") || (scene=="GameScene" && !ValidRoute(route)))
            {
                var caller=FindAnyObjectByType<SantaScreen>(); if (caller) caller.Feedback("UNAVAILABLE", "This mode is unavailable. Please choose another mode."); return;
            }
            Busy=true; pendingRoute=route; StartCoroutine(Transition(scene, initial));
        }
        static void Log(string value) { TransitionLog.Add(value); if (TransitionLog.Count>200) TransitionLog.RemoveAt(0); Debug.Log("[SantaUI] "+value); }
        IEnumerator Transition(string sceneName, bool initial)
        {
            var source=gameObject.scene;
            string sourceName=source.name;
            var sourceScreen=FindScreen(source);
            float oldTime=Time.timeScale;
            string oldRoute=SelectedRoute;
            bool oldAuthorization=authorizedGame;
            var owners=new SantaOwnerState(source);
            SantaLoader loader=initial?initialLoader:null;
            if (!loader)
            {
                var load=Resources.LoadAsync<GameObject>(transitionLoaderResource); yield return load;
                if (!load.asset) { owners.Release(); Busy=false; pendingRoute=null; if(sourceScreen) sourceScreen.Feedback("PLEASE TRY AGAIN", "The loading screen is unavailable. Please try again."); Log("loader missing; source retained"); yield break; }
                loader=Instantiate((GameObject)load.asset).GetComponent<SantaLoader>();
                load=null;
            }
            if (!loader) { owners.Release(); Busy=false; pendingRoute=null; yield break; }
            loader.ResetProgress();
            float minimum=loader.minimumDuration;
            float start=Time.realtimeSinceStartup;
            DontDestroyOnLoad(gameObject); DontDestroyOnLoad(loader.gameObject);
            Time.timeScale=0;
            owners.PauseAudio();
            if(sourceScreen) sourceScreen.Suspend();
            var suspended=new List<Behaviour>();
            Suspend(source,suspended);
            Scene destination=default;
            AsyncOperation sceneLoad=null;
            Exception failure=null;
            try { sceneLoad=SceneManager.LoadSceneAsync(sceneName,LoadSceneMode.Additive); }
            catch(Exception e) { failure=e; }
            if (failure==null && sceneLoad!=null)
            {
                // Activation remains enabled: readiness cannot depend on an unactivated scene.
                while(!sceneLoad.isDone) { loader.Progress(Mathf.Min(.4f,sceneLoad.progress*.4f)); yield return null; }
                destination=SceneManager.GetSceneAt(SceneManager.sceneCount-1);
                SceneManager.SetActiveScene(destination);
                var target=FindScreen(destination);
                if (!target) failure=new InvalidOperationException("Destination has no saved SantaScreen");
                else
                {
                    target.canvas.enabled=false; if(target.events) target.events.enabled=false;
                    IEnumerator prepare=target.Prepare(pendingRoute);
                    bool preparing=true;
                    while(preparing)
                    {
                        object step=null;
                        try { preparing=prepare.MoveNext(); if(preparing) step=prepare.Current; }
                        catch(Exception e) { failure=e; preparing=false; }
                        Suspend(destination,suspended);
                        loader.Progress(.4f + (target.Ready?.45f:.25f));
                        if (preparing) yield return step;
                    }
                    while(failure==null && (!target.Ready || Time.realtimeSinceStartup-start<minimum))
                    {
                        if(Time.realtimeSinceStartup-start>120) { failure=new TimeoutException("Destination readiness timeout"); break; }
                        loader.Progress(Mathf.Min(.95f,.85f+.1f*(Time.realtimeSinceStartup-start)/Mathf.Max(.01f,minimum))); yield return null;
                    }
                    if(failure==null)
                    {
                        // Release the source's atlas/preview references before reclaiming unused resources.
                        var unload=SceneManager.UnloadSceneAsync(source);
                        if(unload!=null) yield return unload;
                        sourceScreen=null;
                        foreach(var component in suspended) if(component && component.gameObject.scene==destination) component.enabled=true;
                        if(sceneName=="GameScene") SelectedRoute=DistanceLevel(pendingRoute)>0 ? "Infinity" : pendingRoute;
                        authorizedGame=sceneName=="GameScene";
                        target.canvas.enabled=true; if(target.events) target.events.enabled=true;
                        target.Reveal(); Time.timeScale=1;
                        suspended.Clear();
                        owners.Release();
                        loader.Progress(1);
                        Log("handoff "+sourceName+" -> "+destination.name+" route="+(pendingRoute??"Home")+" elapsed="+(Time.realtimeSinceStartup-start).ToString("F3")+" min="+minimum.ToString("F3")+" ready="+target.Ready+" scenes="+SceneManager.sceneCount+" panel="+target.CurrentPanel+" input="+(target.events?target.events.name:"missing"));
                    }
                }
            }
            if(failure!=null || sceneLoad==null)
            {
                if(destination.IsValid() && destination.isLoaded) { var undo=SceneManager.UnloadSceneAsync(destination); if(undo!=null) yield return undo; }
                if(source.IsValid()&&source.isLoaded) SceneManager.SetActiveScene(source);
                owners.Restore();
                SelectedRoute=oldRoute; authorizedGame=oldAuthorization;
                foreach(var component in suspended) if(component) component.enabled=true;
                owners.RestoreInputOwner();
                Time.timeScale=oldTime;
                if(sourceScreen) sourceScreen.Restore();
                suspended.Clear(); owners.Release();
                var caller=FindScreen(source); if(caller) caller.Feedback("PLEASE TRY AGAIN", "We could not open that screen. Please try again.");
                Log("transition failed; source retained: "+failure?.Message);
            }
            bool keepInitial=initial && failure!=null;
            if(!keepInitial) { Destroy(loader.gameObject); initialLoader=null; }
            Busy=false; pendingRoute=null;
            if(failure==null && sceneLoad!=null) { var next=Current(); if(next) next.StartCoroutine(next.ReleaseUnusedAfterHandoff()); }
            if(keepInitial) { initialLoader=loader; SceneManager.MoveGameObjectToScene(loader.gameObject,source); loader.Failed(()=>Go("MainScene",null,true)); }
            if(failure==null && sceneLoad!=null) Destroy(gameObject); // Destination owns its own scene-local flow.
            else if(source.IsValid()&&source.isLoaded) SceneManager.MoveGameObjectToScene(gameObject,source);
        }
        static SantaScreen FindScreen(Scene scene)
        {
            if(!scene.IsValid()) return null;
            foreach(var root in scene.GetRootGameObjects()) { var s=root.GetComponentInChildren<SantaScreen>(true); if(s) return s; }
            return null;
        }
        static void Suspend(Scene scene,List<Behaviour> list)
        {
            if(!scene.IsValid() || !scene.isLoaded) return;
            foreach(var root in scene.GetRootGameObjects())
                foreach(var b in root.GetComponentsInChildren<Behaviour>(true))
                    if(b && b.enabled && (b is Camera || b is AudioListener || b is UnityEngine.EventSystems.EventSystem || b is Canvas))
                    { b.enabled=false; if(!list.Contains(b)) list.Add(b); }
        }
    }
}
