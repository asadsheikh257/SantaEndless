using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SantaEndless.UI;
using SantaEndless.Gifts;
using SantaEndless.Gifts.Editor;
using Object=UnityEngine.Object;
using TMPro;
public static class PorchUI {
 const string UI="Assets/SantaUI/";
 const string path=UI+"Scenes/MainScene.unity";
 static RectTransform Rect(Transform p,string name,float x=0,float y=0,float w=0,float h=0,bool top=false){
 var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(p,false);r.gameObject.layer=p.gameObject.layer;
 if(w>0){r.anchorMin=r.anchorMax=new Vector2(.5f,top?1:0);r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x,y);}
 else{r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}return r;
 }
 static Image Picture(RectTransform r,string asset,bool sliced=true){
 var im=r.gameObject.AddComponent<Image>();
 im.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(UI+"Art/"+asset+".png");if(!im.sprite)throw new Exception(asset);
 if(sliced)im.type=Image.Type.Sliced; im.raycastTarget=false;return im;}
 static TMP_Text Text(RectTransform r,string content,int size,bool body=false){
 var text=r.gameObject.AddComponent<TextMeshProUGUI>();text.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UI+"Generated/Fonts/Santa_"+(body?"Body":"Display")+".asset");
 text.text=content;text.fontSize=size;text.enableAutoSizing=true;text.fontSizeMax=size;text.fontSizeMin=18;
 text.color=new Color32(255,244,214,255);text.alignment=TextAlignmentOptions.Center;text.textWrappingMode=TextWrappingModes.NoWrap;text.raycastTarget=false;return text;}
 static Button Btn(RectTransform p,int x,string name,bool primary=false){
 var r=Rect(p,name,x,70,182,83);var im=Picture(r,"Sprites/core/button_"+(primary?"primary":"secondary"));im.raycastTarget=true;
 var b=r.gameObject.AddComponent<Button>();b.targetGraphic=im;
 var t=Text(Rect(r,"Label"),name,34);if(primary)t.color=new Color32(78,33,11,255);return b;}
 public static string Save(){
 if(EditorApplication.isPlaying)throw new Exception("Edit mode only");
 var prior=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);
 try{
 string tests=SantaEndless.Gifts.Tests.GiftChecks.Run();GiftAuthoring.Inventory();
 var ui=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<SantaMainUI>(true)).Single();
 var existing=ui.GetComponent<GiftHome>();
 if(existing){ Bind(ui,existing,scene);return "Rebound"; }
 var owner=ui.gameObject.AddComponent<GiftHome>();
 var safe=ui.canvas.GetComponentInChildren<SantaSafeArea>(true);
 var rect=Rect(safe.contentRoot,"GiftStreetPanel");
 var panel=rect.gameObject.AddComponent<SantaPanel>();panel.id=rect.name;panel.values=Array.Empty<TMP_Text>();owner.panel=panel;
 ui.panels=ui.panels.Concat(new[]{panel}).ToArray();
 var cover=Rect(rect,"Loading illustration");
 cover.offsetMax=new Vector2(0,safe.reservedTop);
 owner.loadingCover=Picture(cover,"Backgrounds/background_snow_street",false).gameObject;
 var header=Rect(rect,"Visit",0,-68,520,115,true);Picture(header,"Sprites/core/button_secondary");
 owner.heading=Text(Rect(header,"Family",0,-39,450,44,true),"SANTA'S GIFT STREET",33);
 owner.detail=Text(Rect(header,"Wish",0,36,450,35),"Preparing gifts...",25,true);
 owner.skip=Btn(rect,-212,"SKIP");owner.speed=Btn(rect,0,"2X");owner.run=Btn(rect,212,"RUN",true);
 owner.speedLabel=owner.speed.GetComponentInChildren<TMP_Text>();rect.gameObject.SetActive(false);
 Bind(ui,owner,scene);
 return tests+" / "+ui.canvas.renderMode+" / "+ui.panels.Length+" / "+string.Join(",",ui.canvas.GetComponentsInChildren<Image>(true).Where(i=>i.isActiveAndEnabled).Take(10).Select(i=>i.name));
 }finally{SceneManager.SetActiveScene(prior);EditorSceneManager.CloseScene(scene,true);}
 }
 static void Bind(SantaMainUI ui,GiftHome owner,Scene scene){
 owner.backdrop=ui.canvas.GetComponentsInChildren<Image>(true).Single(i=>i.name=="SharedSnowBackground");
 EditorUtility.SetDirty(owner);
 EditorSceneManager.MarkSceneDirty(scene);
 if(!EditorSceneManager.SaveScene(scene))throw new Exception("Save failed");
 }
 public static string Enable(){
 var prior=SceneManager.GetActiveScene();var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);SceneManager.SetActiveScene(scene);
 try{GiftAuthoring.ValidateMenu();GiftAuthoring.Enable();return SantaEndless.Gifts.Tests.GiftChecks.Run();}
 finally{SceneManager.SetActiveScene(prior);EditorSceneManager.CloseScene(scene,true);}
 }
}
