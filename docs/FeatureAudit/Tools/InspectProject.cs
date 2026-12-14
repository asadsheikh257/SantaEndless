using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Newtonsoft.Json;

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
