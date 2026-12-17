using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
public static class FUInspectNative {
 public static string Run(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit mode required");
  var paths=AssetDatabase.FindAssets("MainScene t:Scene").Select(AssetDatabase.GUIDToAssetPath).Where(x=>x.StartsWith("Assets/SantaUI/")).ToArray();
  var scene=EditorSceneManager.OpenScene(paths.Single(),OpenSceneMode.Additive);try{
   var ui=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<SantaMainUI>(true)).Single();
   var stage=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab").GetComponent<GiftStage>();
   string Name(UnityEngine.Object o)=>o?o.name:null;
   object Rect(RectTransform r)=>new{name=r.name,parent=r.parent?.name,anchors=new[]{r.anchorMin,r.anchorMax},pos=r.anchoredPosition,size=r.sizeDelta,pivot=r.pivot,sprite=Name(r.GetComponent<UnityEngine.UI.Image>()?.sprite),action=r.GetComponent<SantaAction>()?.action,text=r.GetComponent<TMPro.TMP_Text>()?.text,font=Name(r.GetComponent<TMPro.TMP_Text>()?.font)};
   var data=new{main=paths[0],panels=ui.panels.Select(p=>new{p.id,rects=p.GetComponentsInChildren<RectTransform>(true).Select(Rect)}),stage=stage.transform.Cast<Transform>().Select(x=>new{x.name,p=x.localPosition,r=x.localEulerAngles,s=x.localScale}),doors=stage.doors.Select(d=>new{d.name,p=d.transform.localPosition,r=d.transform.localEulerAngles,path=d.path.Select(x=>x.position),face=d.faceDoor.position,greet=d.greet.position,behind=d.behindDoor.position,exchange=d.exchange.position,views=d.views.Select(x=>x.transform.position)}),santaCarry=stage.santa.carry.localPosition,residents=stage.residents.Select(r=>new{r.name,carry=r.carry.localPosition,rotation=r.carry.localEulerAngles}),packages=stage.packages.Select(p=>new{p.name,p.body,sl=p.santaLeft.localPosition,sr=p.santaRight.localPosition,rl=p.residentLeft.localPosition,rr=p.residentRight.localPosition})};
   File.WriteAllText("docs/GiftStreet/RunnerAndDeliveryV2/NATIVE_INPUTS.json",JsonConvert.SerializeObject(data,Formatting.Indented,new JsonSerializerSettings{ReferenceLoopHandling=ReferenceLoopHandling.Ignore}));return "Native input catalog saved";
  }finally{EditorSceneManager.CloseScene(scene,true);}
 }
}
