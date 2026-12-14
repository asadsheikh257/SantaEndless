using System;using System.IO;using System.Linq;using System.Reflection;using System.Collections.Generic;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using UnityEngine.SceneManagement;using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;using UnityEngine.UI;using UnityEngine.EventSystems;using Unity.Pipeline.Scripting;using Newtonsoft.Json;using Newtonsoft.Json.Linq;using Object=UnityEngine.Object;using System.Collections;using UnityEngine.Events;using UnityEditor.SceneManagement;
public static class Harness {
 public const string Doc="docs/FeatureAudit";
 public static async Task Until(Func<bool> test,double seconds=12){double end=EditorApplication.timeSinceStartup+seconds;await Wait.Until(()=>test()||EditorApplication.timeSinceStartup>=end,timeoutMs:(int)(seconds*1000)+1000,pollMs:0);if(!test())throw new TimeoutException("Condition not reached within "+seconds+"s");}
 public static async Task Frames(int n){int first=Time.frameCount;await Until(()=>Time.frameCount>=first+n,10);}
 public static async Task Delay(float seconds){float end=Time.realtimeSinceStartup+seconds;await Until(()=>Time.realtimeSinceStartup>=end,seconds+8);}
 public static async Task GameSeconds(float seconds){float end=Time.time+seconds;await Until(()=>Time.time>=end,seconds*5+10);}
 public static async Task Tap(Key key){Action apply=null;bool down=true;apply=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Keyboard.current,down?new KeyboardState(key):new KeyboardState());};InputSystem.onAfterUpdate+=apply;try{await Delay(.07f);down=false;await Delay(.07f);}finally{InputSystem.onAfterUpdate-=apply;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());}}
 public static async Task Pointer(Vector2 point,bool down){Action apply=()=>{if(InputState.currentUpdateType==InputUpdateType.Dynamic)InputState.Change(Mouse.current,new MouseState{position=point,buttons=(ushort)(down?1:0)});};InputSystem.onAfterUpdate+=apply;try{await Delay(.07f);}finally{InputSystem.onAfterUpdate-=apply;}}
 public static async Task Click(Button button){if(!button)throw new Exception("Unavailable button");await Until(()=>button&&button.gameObject.activeInHierarchy&&button.IsInteractable(),8);var scroll=button.GetComponentInParent<ScrollRect>();if(scroll&&scroll.viewport){Canvas.ForceUpdateCanvases();scroll.StopMovement();var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,button.GetComponent<RectTransform>());var content=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,scroll.content);var viewport=scroll.viewport.rect;float dx=viewport.center.x-bounds.center.x,dy=viewport.center.y-bounds.center.y;if(scroll.horizontal&&(bounds.min.x<viewport.xMin||bounds.max.x>viewport.xMax)&&content.size.x>viewport.width+1)scroll.horizontalNormalizedPosition=Mathf.Clamp01(scroll.horizontalNormalizedPosition-dx/(content.size.x-viewport.width));if(scroll.vertical&&(bounds.min.y<viewport.yMin||bounds.max.y>viewport.yMax)&&content.size.y>viewport.height+1)scroll.verticalNormalizedPosition=Mathf.Clamp01(scroll.verticalNormalizedPosition-dy/(content.size.y-viewport.height));await Frames(3);}Vector3 last=button.transform.position;double stable=EditorApplication.timeSinceStartup;await Until(()=>{Vector3 current=button.transform.position;if(Vector3.Distance(last,current)>.1f)stable=EditorApplication.timeSinceStartup;last=current;return EditorApplication.timeSinceStartup-stable>.25;},6);Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;Vector2 point=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));await Until(()=>{var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=point},hits);if(hits.Count>0&&(hits[0].gameObject==button.gameObject||hits[0].gameObject.transform.IsChildOf(button.transform)))return true;foreach(float fx in new[]{.1f,.3f,.5f,.7f,.9f})foreach(float fy in new[]{.1f,.3f,.5f,.7f,.9f}){Vector2 candidate=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(new Vector3(rect.rect.xMin+rect.rect.width*fx,rect.rect.yMin+rect.rect.height*fy)));hits.Clear();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=candidate},hits);if(hits.Count>0&&(hits[0].gameObject==button.gameObject||hits[0].gameObject.transform.IsChildOf(button.transform))){point=candidate;return true;}}return false;},6);await Pointer(point,false);await Pointer(point,true);await Pointer(point,false);}
 public static Button Callback(GameObject root,string method)=>root.GetComponentsInChildren<Button>(true).FirstOrDefault(b=>b.gameObject.activeInHierarchy&&b.interactable&&Enumerable.Range(0,b.onClick.GetPersistentEventCount()).Any(i=>b.onClick.GetPersistentMethodName(i)==method));
 public static async Task Resolution(int width,int height){var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var asm=typeof(EditorWindow).Assembly;var gv=asm.GetType("UnityEditor.GameView");var sizes=asm.GetType("UnityEditor.GameViewSizes");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();var singleton=sizes.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);var group=sizes.GetProperty("currentGroup",flags).GetValue(singleton);var gt=group.GetType();int count=(int)gt.GetMethod("GetTotalCount",flags).Invoke(group,null),selected=-1;for(int i=0;i<count;i++){var size=gt.GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i});string text=(string)size.GetType().GetProperty("displayText",flags).GetValue(size);if(text.Contains("FeatureAudit "+width+"x"+height))selected=i;}if(selected<0)throw new Exception("Owned portrait size missing");gv.GetProperty("selectedSizeIndex",flags).SetValue(view,selected);view.Focus();view.Repaint();await Frames(5);await Until(()=>Screen.width==width&&Screen.height==height,10);}
 public static object Snapshot(){var p=D3Controller.instace;var a=D3GameAttribute.gameAttribute;var g=D3GUIManager.instance;return new{utc=DateTime.UtcNow.ToString("o"),scene=SceneManager.GetActiveScene().path,frame=Time.frameCount,time=Time.time,width=Screen.width,height=Screen.height,player=p?new{entity=p.GetEntityId().ToString(),x=p.transform.position.x,y=p.transform.position.y,z=p.transform.position.z,p.IsHoverboard,p.isSprint,p.IsSpecial,p.isRoll,p.timeMagnet,p.IsImmortality,p.EnableControl}:null,game=a?new{a.distance,a.coin,a.speed,a.starterSpeed,a.ScoreToWin,a.UseRandomScore,a.UseSpecificScore,a.MinScoreToWin,a.MaxScoreToWin,a.pause,a.life,a.lifeSave,a.isPlaying}:null,ui=g?new{ready=!g.AutoRun,pause=g.PauseGui.activeInHierarchy,loss=g.GameOverGui.activeInHierarchy,win=g.WinGameGui.activeInHierarchy,best=g.BestScoreGUI.activeInHierarchy}:null};}
 public static string Shot(string label){bool paused=EditorApplication.isPaused;EditorApplication.isPaused=true;var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var gv=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");var view=Resources.FindObjectsOfTypeAll(gv).Cast<EditorWindow>().First();var render=gv.GetMethod("RenderView",flags,null,new[]{typeof(Vector2),typeof(bool)},null);int w=Screen.width,h=Screen.height;var image=new Texture2D(w,h,TextureFormat.RGBA32,false);var previous=RenderTexture.active;string path=Doc+"/Evidence/Screenshots/"+label+".png";Directory.CreateDirectory(Path.GetDirectoryName(path));try{Canvas.ForceUpdateCanvases();RenderTexture.active=(RenderTexture)render.Invoke(view,new object[]{new Vector2(w,h),false});image.ReadPixels(new Rect(0,0,w,h),0,0);image.Apply();if(SystemInfo.graphicsUVStartsAtTop){var pixels=image.GetRawTextureData<Color32>();for(int y=0;y<h/2;y++)for(int x=0;x<w;x++){int a=y*w+x,b=(h-1-y)*w+x;var value=pixels[a];pixels[a]=pixels[b];pixels[b]=value;}image.Apply();}File.WriteAllBytes(path,image.EncodeToPNG());}finally{RenderTexture.active=previous;Object.DestroyImmediate(image);EditorApplication.isPaused=paused;}return path.Substring(Doc.Length+1);}
 public static async Task LoadGame(string name){string previous=D3GameController.instace?D3GameController.instace.GetEntityId().ToString():null;SceneManager.LoadScene(name);await Until(()=>SceneManager.GetActiveScene().name==name&&D3GameController.instace&&D3GameController.instace.GetEntityId().ToString()!=previous&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,30);await Frames(10);if(D3GUIManager.instance)await Until(()=>!D3GUIManager.instance.PanelFade.activeInHierarchy,20);}
 public static async Task EnterGameRoute(string scene){string title=scene=="GameSceneinfintyRunner"?"TitleInfintyRunner":scene=="GameSceneNoEnemy"?"TitleNoEnemy":"TitleScene";SceneManager.LoadScene(title);await Until(()=>SceneManager.GetActiveScene().name==title&&D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,40);await Delay(.5f);await Click(D3TitleCharacter.instance.BtnPlay);if(title=="TitleScene"){int id=int.Parse(scene.Substring(scene.Length-1));await Until(()=>Object.FindObjectsByType<D3LevelObject>().Any(l=>l.LevelID==id&&l.LevelButton.gameObject.activeInHierarchy&&l.LevelButton.interactable),15);await Click(Object.FindObjectsByType<D3LevelObject>().Single(l=>l.LevelID==id&&l.LevelButton.gameObject.activeInHierarchy).LevelButton);}await Until(()=>SceneManager.GetActiveScene().name==scene&&D3Controller.instace&&D3PatternSystem.instance&&D3PatternSystem.instance.loadingComplete,40);await Frames(5);if(D3GUIManager.instance)await Until(()=>!D3GUIManager.instance.PanelFade.activeInHierarchy,20);}

}

// Read-only native-asset and live-runtime inspection. Never saves/imports an asset.
public static class FeatureInspect
{
    const string Out="docs/FeatureAudit/Evidence/";
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    public static string PathOf(UnityEngine.Object o)
    {
        if(!o)return "null";
        string asset=AssetDatabase.GetAssetPath(o);
        var c=o as Component;var go=o as GameObject;
        if(c)go=c.gameObject;
        string path=go?AnimationUtility.CalculateTransformPath(go.transform,null):o.name;
        return (string.IsNullOrEmpty(asset)?"":asset+":")+path+(c?" ["+c.GetType().Name+"]":"");
    }
    static object Value(SerializedProperty p)
    {
        switch(p.propertyType){
            case SerializedPropertyType.ObjectReference:return PathOf(p.objectReferenceValue);
            case SerializedPropertyType.Integer:return p.longValue;
            case SerializedPropertyType.Boolean:return p.boolValue;
            case SerializedPropertyType.Float:return p.doubleValue;
            case SerializedPropertyType.String:return p.stringValue;
            case SerializedPropertyType.Enum:return p.enumNames.Length>p.enumValueIndex&&p.enumValueIndex>=0?p.enumNames[p.enumValueIndex]:p.intValue.ToString();
            case SerializedPropertyType.Vector2:return p.vector2Value.ToString("R");
            case SerializedPropertyType.Vector3:return p.vector3Value.ToString("R");
            default:return p.isArray?(object)("array["+p.arraySize+"]"):p.type;
        }
    }
    static object[] Persistent(Component c)
    {
        var result=new List<object>();var so=new SerializedObject(c);var p=so.GetIterator();bool enter=true;
        while(p.Next(enter)){
            enter=p.propertyType==SerializedPropertyType.Generic;
            if(!p.propertyPath.EndsWith("m_PersistentCalls.m_Calls")||!p.isArray)continue;
            for(int i=0;i<p.arraySize;i++){
                var call=p.GetArrayElementAtIndex(i);var target=call.FindPropertyRelative("m_Target");var method=call.FindPropertyRelative("m_MethodName");
                var args=call.FindPropertyRelative("m_Arguments");
                result.Add(new{eventName=p.propertyPath.Replace(".m_PersistentCalls.m_Calls",""),index=i,target=PathOf(target.objectReferenceValue),method=method.stringValue,mode=call.FindPropertyRelative("m_Mode").intValue,state=call.FindPropertyRelative("m_CallState").intValue,
                    stringArg=args.FindPropertyRelative("m_StringArgument").stringValue,intArg=args.FindPropertyRelative("m_IntArgument").intValue,floatArg=args.FindPropertyRelative("m_FloatArgument").floatValue,boolArg=args.FindPropertyRelative("m_BoolArgument").boolValue,objectArg=PathOf(args.FindPropertyRelative("m_ObjectArgument").objectReferenceValue)});
            }
        }return result.ToArray();
    }
    static Dictionary<string,object> Config(Component c)
    {
        var result=new Dictionary<string,object>();var p=new SerializedObject(c).GetIterator();bool enter=true;
        while(p.Next(enter)){
            enter=p.propertyType==SerializedPropertyType.Generic;
            if(p.propertyPath=="m_Script"||p.propertyPath.Contains("m_PersistentCalls"))continue;
            if(p.propertyPath.IndexOf("UNITY_ADSID",StringComparison.OrdinalIgnoreCase)>=0||p.propertyPath=="_gameId")continue;
            result[p.propertyPath]=Value(p);
        }return result;
    }
    static object[] RuntimeEvents(Component c)
    {
        var rows=new List<object>();
        for(var type=c.GetType();type!=null&&type!=typeof(UnityEngine.Object);type=type.BaseType)
        foreach(var f in type.GetFields(Flags|BindingFlags.DeclaredOnly)){
            if(!typeof(UnityEventBase).IsAssignableFrom(f.FieldType))continue;
            var evt=f.GetValue(c) as UnityEventBase;if(evt==null)continue;
            var calls=typeof(UnityEventBase).GetField("m_Calls",Flags).GetValue(evt);
            var list=calls.GetType().GetField("m_RuntimeCalls",Flags).GetValue(calls) as IEnumerable;
            foreach(var inv in list){
                var delegates=new List<object>();
                for(var it=inv.GetType();it!=null;it=it.BaseType)
                foreach(var df in it.GetFields(Flags|BindingFlags.DeclaredOnly)){
                    if(!typeof(Delegate).IsAssignableFrom(df.FieldType))continue;
                    var d=df.GetValue(inv) as Delegate;if(d==null)continue;
                    foreach(var part in d.GetInvocationList())delegates.Add(new{target=part.Target is UnityEngine.Object?PathOf((UnityEngine.Object)part.Target):part.Target?.GetType().FullName,method=part.Method.DeclaringType.FullName+"."+part.Method.Name});
                }
                rows.Add(new{eventName=f.Name,invokable=inv.GetType().FullName,delegates});
            }
        }return rows.ToArray();
    }
    public static object Scan(string asset,IEnumerable<GameObject> roots,bool runtime=false)
    {
        var configs=new List<object>();var controls=new List<object>();var panels=new List<object>();var events=new List<object>();int missing=0;
        foreach(var go in roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Select(t=>t.gameObject)){
            var comps=go.GetComponents<Component>();missing+=comps.Count(c=>!c);
            var rt=go.transform as RectTransform;
            if(rt&&(go.GetComponent<Canvas>()||System.Text.RegularExpressions.Regex.IsMatch(go.name,"GUI|Window|Panel|Canvas|Menu|Shop|Hero|Loading|Title|Reward|Content|HUD|Pause|Gameover|Win|Settings|In-Game|BestScore|NoLife|TextObject",System.Text.RegularExpressions.RegexOptions.IgnoreCase)))
                panels.Add(new{path=PathOf(go),go.activeSelf,go.activeInHierarchy,components=comps.Where(c=>c).Select(c=>c.GetType().Name).ToArray()});
            foreach(var c in comps.Where(c=>c)){
                string type=c.GetType().Name;bool firstParty=type.StartsWith("D3")||type.StartsWith("Santa")||type=="DemoGotoScene";
                if(firstParty&&(!runtime||type=="D3TitleCharacter"||type=="D3GUIManager"||type=="D3ShopCharacter"||type=="D3HeroController"||type=="D3LevelObject"||type=="D3ListItemShop"||type=="D3LevelSystemManager"))configs.Add(new{path=PathOf(c),type,go.activeSelf,go.activeInHierarchy,enabled=c is Behaviour?((Behaviour)c).enabled:true,properties=Config(c)});
                var pc=Persistent(c);if(pc.Length>0)events.Add(new{path=PathOf(c),type,persistent=pc});
                if(c is Selectable||c is ScrollRect||c is EventTrigger||c is IPointerDownHandler||c is IPointerUpHandler||c is ISubmitHandler){
                    var texts=go.GetComponentsInChildren<Text>(true).Select(t=>t.text).Concat(go.GetComponentsInChildren<TMPro.TMP_Text>(true).Select(t=>t.text));
                    var shopRow=c.GetComponentInParent<D3ListItemShop>();var level=c.GetComponentInParent<D3LevelObject>();
                    string context=shopRow&&shopRow.Item!=null?shopRow.Item.Name+"|"+shopRow.Item.ID+"|"+shopRow.Item.TypeItem+"|"+shopRow.Item.ProductType:level?"Level "+level.LevelID:"";
                    controls.Add(new{path=PathOf(c),type,context,go.activeSelf,go.activeInHierarchy,enabled=c is Behaviour?((Behaviour)c).enabled:true,interactable=c is Selectable?((Selectable)c).interactable:true,labels=texts.ToArray(),persistent=pc,runtime=runtime?RuntimeEvents(c):new object[0]});
                }
            }
        }return new{asset,runtime,missingScripts=missing,configs,controls,panels,events};
    }
    public static object Project()
    {
        if(EditorApplication.isPlaying)throw new Exception("Run in stopped Editor");
        Directory.CreateDirectory(Out+"NativeAssets");
        var scenePaths=AssetDatabase.FindAssets("t:Scene",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(x=>x).ToArray();
        var prefabs=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(x=>x).ToArray();var rows=new List<object>();int index=0;
        foreach(var path in scenePaths){
            var scene=EditorSceneManager.OpenPreviewScene(path);
            try{string file="NativeAssets/Scene_"+(index++).ToString("D3")+".json";File.WriteAllText(Out+file,JsonConvert.SerializeObject(Scan(path,scene.GetRootGameObjects()),Formatting.Indented));rows.Add(new{path,kind="Scene",file});}
            finally{EditorSceneManager.ClosePreviewScene(scene);}
        }
        foreach(var path in prefabs){
            var go=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!go)continue;
            bool relevant=go.GetComponentsInChildren<MonoBehaviour>(true).Any(c=>c&&(c.GetType().Name.StartsWith("D3")||c.GetType().Name.StartsWith("Santa")))||go.GetComponentsInChildren<Selectable>(true).Length>0;
            if(!relevant){rows.Add(new{path,kind="PrefabNoFirstPartyOrControl",file=""});continue;}
            string file="NativeAssets/Prefab_"+(index++).ToString("D3")+".json";File.WriteAllText(Out+file,JsonConvert.SerializeObject(Scan(path,new[]{go}),Formatting.Indented));rows.Add(new{path,kind="Prefab",file});
        }
        var data=AssetDatabase.FindAssets("t:ScriptableObject",new[]{"Assets"}).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(x=>x).ToArray();
        var result=new{utc=DateTime.UtcNow.ToString("o"),buildScenes=EditorBuildSettings.scenes.Select((s,i)=>new{index=i,s.path,s.enabled}),scenes=scenePaths.Length,prefabs=prefabs.Length,rows,data,resources=AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/")&&p.Contains("/Resources/")).ToArray()};
        File.WriteAllText(Out+"ASSET_INDEX.json",JsonConvert.SerializeObject(result,Formatting.Indented));return new{scenes=scenePaths.Length,prefabs=prefabs.Length,inspected=rows.Count,dataAssets=data.Length};
    }
    public static object Live(string label)
    {
        var roots=Enumerable.Range(0,SceneManager.sceneCount).SelectMany(i=>SceneManager.GetSceneAt(i).GetRootGameObjects()).ToList();
        var result=Scan(SceneManager.GetActiveScene().path,roots,true);File.WriteAllText(Out+"Runtime_UI_"+label+".json",JsonConvert.SerializeObject(result,Formatting.Indented));return new{label,Time.frameCount,Time.time,scene=SceneManager.GetActiveScene().path};
    }
}
public static class FeatureFollowups
{
 static readonly System.Collections.Generic.List<object> Results=new System.Collections.Generic.List<object>();
 static readonly System.Collections.Generic.List<object> Guards=new System.Collections.Generic.List<object>();
 const System.Reflection.BindingFlags F=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 static void Save(){System.IO.File.WriteAllText(Harness.Doc+"/Evidence/RUNTIME_FOLLOWUPS.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{results=Results,serviceIsolation=Guards},Newtonsoft.Json.Formatting.Indented));}
 static void Guard(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode)
 {
  foreach(var root in scene.GetRootGameObjects()){
   foreach(var ads in root.GetComponentsInChildren<D3ADSManager>(true)){ads.enabled=false;Guards.Add(new{scene=scene.name,type="D3ADSManager",method="disabled before Start; InitializeAds never invoked"});}
   foreach(var shop in root.GetComponentsInChildren<D3ShopCharacter>(true)){
    shop.enabled=false;shop.EnableInAppPurchasing=false;
    typeof(D3ShopCharacter).GetMethod("Init",F).Invoke(shop,null);
    Guards.Add(new{scene=scene.name,type="D3ShopCharacter",method="Start disabled before execution; private Init invoked for local virtual shop only; UnityServices.InitializeAsync and InitializeIAP bypassed"});
   }
  }
 }
 static async System.Threading.Tasks.Task Check(string id,string name,string features,string method,System.Func<System.Threading.Tasks.Task<object>> test)
 {
  try{var observation=await test();Results.Add(new{id,name,features,method,status="PASS",observation});}
  catch(System.Exception e){Results.Add(new{id,name,features,method,status="FAIL",error=e.ToString(),snapshot=Harness.Snapshot()});}
  Save();
 }
 static void Require(bool yes,string message){if(!yes)throw new System.Exception(message);}
 static async System.Threading.Tasks.Task StartReady(){await Harness.Until(()=>D3Controller.instace&&D3Controller.instace.EnableControl&&(bool)typeof(D3Controller).GetField("StopPlayer",F).GetValue(D3Controller.instace),15);await Harness.Tap(UnityEngine.InputSystem.Key.Space);await Harness.Until(()=>D3GUIManager.instance.AutoRun&&!D3GameAttribute.gameAttribute.pause,10);}
 static async System.Threading.Tasks.Task Title(string name){UnityEngine.SceneManagement.SceneManager.LoadScene(name);await Harness.Until(()=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().name==name&&D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,30);await Harness.Frames(15);}
 static async System.Threading.Tasks.Task ClearBest(){if(D3GUIManager.instance.BestScoreGUI.activeInHierarchy)await Harness.Click(Harness.Callback(D3GUIManager.instance.BestScoreGUI,"CloseWindowBestScore"));}
 public static async System.Threading.Tasks.Task<object> Run(){
 UnityEditor.EditorApplication.isPaused=false;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
 try{await Title("TitleInfintyRunner");
   await Check("TEST-002","Settings sliders accept and close","FEAT-030","Native open/accept clicks; slider.value fixture calls configured UnityEvent",async()=>{
    var t=D3TitleCharacter.instance;await Harness.Click(Harness.Callback(t.TitleGUI,"OpenSettings"));var sound=D3SoundManager.instance;var before=new{sound.musicVolume,sound.SFXVolume};sound.musicVolumeSlider.value=.37f;sound.SFXVolumeSlider.value=.46f;await Harness.Frames(2);await Harness.Click(t.SettingGUI.GetComponentsInChildren<UnityEngine.UI.Button>().First(b=>b.onClick.GetPersistentEventCount()>1));Require(UnityEngine.PlayerPrefs.GetFloat("MusicVolume")==.37f||UnityEngine.PlayerPrefs.GetFloat("musicVolume")==.37f||sound.musicVolume==.37f,"Music did not update");return new{before,after=new{sound.musicVolume,sound.SFXVolume},closed=!t.SettingGUI.activeInHierarchy};
   });
   await Check("TEST-003","Hero upgrade purchase and max/insufficient states","FEAT-024;FEAT-025;FEAT-026;FEAT-027;FEAT-028","Native Hero/upgrade clicks; explicit temporary affordable, insufficient and max preference fixtures",async()=>{
    var t=D3TitleCharacter.instance;await Harness.Click(Harness.Callback(t.TitleGUI,"OpenHeroWindow"));var h=t.HeroController.GetComponent<D3HeroController>();var c=D3ShopCharacter.instace.ListItemShop.First(i=>i.TypeItem==D3ItemShop.TypeItemShop.Character&&i.ID==0).OnlyForCharacterTypeAddPrefab;
    c.LoadData();int old=UnityEngine.PlayerPrefs.GetInt("Coin"),price=c.CurrentPriceSprintTime;float amount=c.CurrentAddSprintTime;await Harness.Click(h.ButtonSprintTime);c.LoadData();int delta=old-UnityEngine.PlayerPrefs.GetInt("Coin");Require(delta==price,"Upgrade price not debited");var purchase=new{before=amount,after=c.CurrentAddSprintTime,price,coinDelta=delta,nextPrice=c.CurrentPriceSprintTime};
    UnityEngine.PlayerPrefs.SetInt("Coin",0);t.UpdateText();h.UpdateText();bool insufficient=!h.ButtonSprintTime.interactable;
    UnityEngine.PlayerPrefs.SetFloat(c.name+"SprintTime",c.AddSprintTimeMax);h.UpdateText();bool max=!h.ButtonSprintTime.interactable&&h.ButtonTextSprintTime.text==h.FinishUpgradeText;
    UnityEngine.PlayerPrefs.SetFloat(c.name+"SprintTime",c.AddSprintTime);UnityEngine.PlayerPrefs.SetInt(c.name+"CurrentPriceSprintTime",c.InitialPriceSprintTime);UnityEngine.PlayerPrefs.SetInt("Coin",10000);t.UpdateText();h.UpdateText();FeatureInspect.Live("Hero");string shot=Harness.Shot("02_Hero");await Harness.Click(Harness.Callback(t.HeroController,"CloseHeroWindow"));Require(insufficient&&max,"State gate missing");return new{purchase,insufficient,max,shot};
   });
   await Check("TEST-004","Virtual shop free life, priced consumable and owned Santa","FEAT-019;FEAT-020;FEAT-021;FEAT-022","Native Shop/tab/item clicks; IAP disabled in-memory, virtual-only generation",async()=>{
    var t=D3TitleCharacter.instance;await Harness.Click(Harness.Callback(t.TitleGUI,"ShopSceneOpen"));var items=UnityEngine.Resources.FindObjectsOfTypeAll<D3ListItemShop>().Where(i=>i.gameObject.scene.IsValid()&&i.Item!=null&&i.Item.ProductType==D3ItemShop.D3ProductType.VirtualMoney).ToArray();
    var tabs=t.ShopGui.GetComponentsInChildren<UnityEngine.UI.Button>(true);await Harness.Click(tabs.Single(b=>b.name=="ButtonItems"));await Harness.Frames(5);
    var free=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Life&&i.Item.Price==0&&i.Button.gameObject.activeInHierarchy);int oldLife=UnityEngine.PlayerPrefs.GetInt("Life"),oldCoin=UnityEngine.PlayerPrefs.GetInt("Coin");await Harness.Click(free.Button);Require(UnityEngine.PlayerPrefs.GetInt("Life")==oldLife+free.Item.Cant&&UnityEngine.PlayerPrefs.GetInt("Coin")==oldCoin,"Free life mismatch");
    var paid=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.HoverboardKeyUse&&i.Button.gameObject.activeInHierarchy);int oldBoard=UnityEngine.PlayerPrefs.GetInt("HoveBoard");await Harness.Click(paid.Button);Require(UnityEngine.PlayerPrefs.GetInt("HoveBoard")==oldBoard+paid.Item.Cant,"Board count mismatch");
    await Harness.Click(tabs.Single(b=>b.name=="ButtonCharater"));await Harness.Frames(5);FeatureInspect.Live("Shop");string shot=Harness.Shot("03_Shop");var santa=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Character&&i.Item.ID==0&&i.Button.gameObject.activeInHierarchy);bool owned=!santa.Button.interactable&&santa.ButtonText.text==santa.InUseText;await Harness.Click(Harness.Callback(t.ShopGui,"ShopSceneClose"));Require(owned,"Santa owned/equipped state mismatch");return new{virtualRows=items.Length,freeLifeDelta=free.Item.Cant,boardDelta=paid.Item.Cant,boardPrice=paid.Item.Price,owned,shot};
   });

 await Check("TEST-010","Failure/revive accounting with physical obstacle fixture","FEAT-006;FEAT-009;FEAT-018","Native gameplay start; existing pooled obstacle placed in running lane; real trigger collision and native Save Me click. No natural-failure claim",async()=>{
  UnityEngine.PlayerPrefs.SetInt("Life",5);await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);await StartReady();await Harness.GameSeconds(.3f);
  var a=D3GameAttribute.gameAttribute;int initial=UnityEngine.PlayerPrefs.GetInt("Life");var p=D3Controller.instace;
  var item=UnityEngine.Object.FindObjectsByType<D3Item>().First(i=>i.typeItem==D3Item.TypeItem.Obstacle&&i.decreaseLife>0&&i.GetComponent<Collider>()&&i.GetComponent<Collider>().enabled);item.itemActive=true;item.transform.position=p.transform.position+Vector3.forward*2;Physics.SyncTransforms();
  await Harness.Until(()=>D3GUIManager.instance.GameOverGui.activeInHierarchy||D3GUIManager.instance.BestScoreGUI.activeInHierarchy,20);await ClearBest();await Harness.Until(()=>D3GUIManager.instance.GameOverGui.activeInHierarchy,10);
  int failedSaved=UnityEngine.PlayerPrefs.GetInt("Life"),failedCache=a.lifeSave;float distance=a.distance;FeatureInspect.Live("Failure");string shot=Harness.Shot("07_Failure");await Harness.Click(D3GUIManager.instance.ButtonRevival);await Harness.Until(()=>a.life>0&&!a.pause,20);int revivedSaved=UnityEngine.PlayerPrefs.GetInt("Life"),revivedCache=a.lifeSave;Require(a.distance>=distance,"Revive reset distance");return new{initial,failedSaved,failedCache,revivedSaved,revivedCache,distance,snapshot=Harness.Snapshot(),shot};
 });
 await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);await StartReady();await Harness.GameSeconds(.2f);
   await Check("TEST-011","Restart twice","FEAT-008","Native pause/restart controls, fresh player and zero Ready distance each time",async()=>{
    var observations=new System.Collections.Generic.List<object>();for(int i=0;i<2;i++){
     await Harness.Click(Harness.Callback(D3GUIManager.instance.InGameGui,"pause"));var old=D3GameController.instace;await Harness.Click(Harness.Callback(D3GUIManager.instance.PauseGui,"restart"));await Harness.Until(()=>D3GameController.instace&&D3GameController.instace!=old&&D3Controller.instace&&D3PatternSystem.instance.loadingComplete,40);await Harness.Delay(.6f);Require(D3GameAttribute.gameAttribute.distance==0&&!D3GUIManager.instance.AutoRun,"Restart Ready mismatch");observations.Add(Harness.Snapshot());await StartReady();await Harness.GameSeconds(.3f);
    }return new{observations};
   });

 await Check("TEST-018","First-time title lives and no-life saved-state refresh","FEAT-018;FEAT-031","Isolated cache FirstTime=0 then native title startup, upgrade defaults preseeded; no owner save data",async()=>{UnityEngine.PlayerPrefs.DeleteKey("FirstTime");UnityEngine.PlayerPrefs.SetInt("Life",0);await Title("TitleInfintyRunner");Require(UnityEngine.PlayerPrefs.GetInt("Life")==3,"Initial life count mismatch");FeatureInspect.Live("Title_Retry");return new{FirstTime=UnityEngine.PlayerPrefs.GetInt("FirstTime"),initialLives=UnityEngine.PlayerPrefs.GetInt("Life"),configured=D3TitleCharacter.instance.lifeInitial};});
 await Check("TEST-019","Pause timer observation","FEAT-008;FEAT-015","Magnet(2) fixture then native pause; existing game time continues; report observed countdown",async()=>{await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);await StartReady();D3Controller.instace.Magnet(2);await Harness.Click(Harness.Callback(D3GUIManager.instance.InGameGui,"pause"));float before=D3Controller.instace.timeMagnet;float d=D3GameAttribute.gameAttribute.distance;await Harness.GameSeconds(1);float after=D3Controller.instace.timeMagnet;Require(d==D3GameAttribute.gameAttribute.distance,"Distance accrued in pause");return new{before,after,timerContinued=after<before,paused=D3GameAttribute.gameAttribute.pause,distanceUnchanged=true};});
 await Check("TEST-020","Runtime ownership migration","FEAT-032","Isolated preference fixture, direct existing MigrateLegacyPreferences; no raw private data",async()=>{await Harness.Frames(1);UnityEngine.PlayerPrefs.DeleteKey("Santa0");UnityEngine.PlayerPrefs.SetInt("Karl0",1);UnityEngine.PlayerPrefs.SetInt("SelectPlayer",9);bool migrated=SantaEndlessRunner.SantaSaveCompatibility.MigrateLegacyPreferences();bool copied=UnityEngine.PlayerPrefs.GetInt("Santa0")==1&&UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==0;UnityEngine.PlayerPrefs.SetInt("Santa0",0);bool protectedDestination=!SantaEndlessRunner.SantaSaveCompatibility.MigrateLegacyPreferences()&&UnityEngine.PlayerPrefs.GetInt("Santa0")==0;Require(copied&&protectedDestination,"Migration mismatch");return new{migrated,copied,protectedDestination};});
 await Check("TEST-021","Revive speed-cap branch diagnostic","FEAT-009;FEAT-010","Explicit counter fixture 23 increments; direct existing Revival; no natural maximum-speed reach claim",async()=>{await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);var a=D3GameAttribute.gameAttribute;D3GameController.instace.countAddSpeed=23;a.pause=true;a.Revival();await Harness.Frames(1);return new{countFixture=23,a.starterSpeed,speedAdd=D3GameController.instace.speedAdd,cap=D3GameController.instace.speedMax,actual=a.speed,assignmentSource="D3GameAttribute.Revival speedAddEveryDistance",exceedsCap=a.speed>D3GameController.instace.speedMax};});
 UnityEditor.EditorApplication.isPaused=true;Save();return new{checks=Results.Count};
 }finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Guard;Save();}
 }
}
