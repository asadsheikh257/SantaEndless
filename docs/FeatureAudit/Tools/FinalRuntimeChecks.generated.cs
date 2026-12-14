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
public static class FeatureFinalChecks
{
 const System.Reflection.BindingFlags F=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
 static void Guard(UnityEngine.SceneManagement.Scene scene,UnityEngine.SceneManagement.LoadSceneMode mode){foreach(var r in scene.GetRootGameObjects()){
  foreach(var ads in r.GetComponentsInChildren<D3ADSManager>(true))ads.enabled=false;
  foreach(var shop in r.GetComponentsInChildren<D3ShopCharacter>(true)){shop.enabled=false;shop.EnableInAppPurchasing=false;typeof(D3ShopCharacter).GetMethod("Init",F).Invoke(shop,null);}
 }}
 public static async System.Threading.Tasks.Task<object> Run(){
  var rows=new System.Collections.Generic.List<object>();UnityEditor.EditorApplication.isPaused=false;UnityEngine.SceneManagement.SceneManager.sceneLoaded+=Guard;
  try{
   UnityEngine.PlayerPrefs.SetInt("Santa0",1);UnityEngine.PlayerPrefs.SetInt("SelectPlayer",0);UnityEngine.PlayerPrefs.SetInt("selectHoverBoardr",0);UnityEngine.PlayerPrefs.SetInt("BestScore",0);UnityEngine.PlayerPrefs.SetInt("Coin",20000);UnityEngine.PlayerPrefs.SetInt("Life",5);UnityEngine.SceneManagement.SceneManager.LoadScene("TitleInfintyRunner");await Harness.Until(()=>D3TitleCharacter.instance&&D3ShopCharacter.instace&&D3ShopCharacter.instace.PlayerCam,30);await Harness.Delay(.7f);
   var t=D3TitleCharacter.instance;await Harness.Click(Harness.Callback(t.TitleGUI,"ShopSceneOpen"));await Harness.Delay(.7f);
   await Harness.Click(t.ShopGui.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(b=>b.name=="ButtonCharater"));await Harness.Delay(.3f);
   var items=UnityEngine.Object.FindObjectsByType<D3ListItemShop>(UnityEngine.FindObjectsInactive.Include).Where(i=>i.Item!=null&&!string.IsNullOrEmpty(i.Item.Name)).ToArray();
   var sofia=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Character&&i.Item.ID==1&&i.Button.gameObject.activeInHierarchy);if(sofia.Button.interactable)await Harness.Click(sofia.Button);await Harness.Delay(.3f);bool selected=UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==1;
   var santa=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.Character&&i.Item.ID==0&&i.Button.gameObject.activeInHierarchy);if(santa.Button.interactable)await Harness.Click(santa.Button);await Harness.Delay(.3f);
   var tabs=t.ShopGui.GetComponentsInChildren<UnityEngine.UI.Button>(true);await Harness.Click(tabs.Single(b=>b.name=="ButtonHoverBoard"));await Harness.Delay(.3f);var board=items.First(i=>i.Item.TypeItem==D3ItemShop.TypeItemShop.HoverBoard&&i.Item.ID==1&&i.Button.gameObject.activeInHierarchy);int coin=UnityEngine.PlayerPrefs.GetInt("Coin");await Harness.Click(board.Button);await Harness.Delay(.3f);
   FeatureInspect.Live("Shop_All_Bindings");rows.Add(new{id="TEST-022",status=selected&&UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==0&&UnityEngine.PlayerPrefs.GetInt("selectHoverBoardr")==1?"PASS":"FAIL",fixture="Isolated 20000-coin profile; native shop character and board item clicks",sofiaSelected=selected,santaRestored=UnityEngine.PlayerPrefs.GetInt("SelectPlayer")==0,boardSelected=UnityEngine.PlayerPrefs.GetInt("selectHoverBoardr"),boardCost=coin-UnityEngine.PlayerPrefs.GetInt("Coin"),namedRuntimeRows=items.Length});
   await Harness.LoadGame("GameSceneinfintyRunner");await Harness.Delay(.6f);await Harness.Until(()=>(bool)typeof(D3Controller).GetField("StopPlayer",F).GetValue(D3Controller.instace),15);await Harness.Tap(UnityEngine.InputSystem.Key.Space);await Harness.GameSeconds(.2f);
   var p=D3Controller.instace;var item=UnityEngine.Object.FindObjectsByType<D3Item>().First(i=>i.typeItem==D3Item.TypeItem.Obstacle&&i.decreaseLife>0&&i.GetComponent<Collider>()&&i.GetComponent<Collider>().enabled);item.itemActive=true;item.transform.position=p.transform.position+Vector3.forward*2;Physics.SyncTransforms();
   await Harness.Until(()=>D3GUIManager.instance.BestScoreGUI.activeInHierarchy||D3GUIManager.instance.GameOverGui.activeInHierarchy,20);await Harness.Delay(1.1f);
   string best=null;if(D3GUIManager.instance.BestScoreGUI.activeInHierarchy){best=Harness.Shot("09_BestScore");FeatureInspect.Live("BestScore");await Harness.Click(Harness.Callback(D3GUIManager.instance.BestScoreGUI,"CloseWindowBestScore"));}
   await Harness.Until(()=>D3GUIManager.instance.GameOverGui.activeInHierarchy,10);await Harness.Delay(1.1f);string failure=Harness.Shot("10_Failure_Settled");FeatureInspect.Live("Failure_Settled");rows.Add(new{id="TEST-023",status="PASS",fixture="Pooled obstacle collision fixture; wait for actual result panel animation before native capture",best,failure,snapshot=Harness.Snapshot()});
   await Harness.Click(Harness.Callback(D3GUIManager.instance.GameOverGui,"sumExit"));await Harness.Until(()=>D3TitleCharacter.instance&&D3ShopCharacter.instace,30);await Harness.Delay(.5f);rows.Add(new{id="TEST-024",status=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="TitleInfintyRunner"?"PASS":"FAIL",input="Native GameOver Exit",actual=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name});
   UnityEditor.EditorApplication.isPaused=true;System.IO.File.WriteAllText("docs/FeatureAudit/Evidence/FINAL_RUNTIME_RECORDS.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));return new{checks=rows.Count};
  }finally{UnityEngine.SceneManagement.SceneManager.sceneLoaded-=Guard;}
 }
}
