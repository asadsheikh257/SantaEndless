using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;
using Newtonsoft.Json.Linq;
using SantaEndless.UI;

public static class AuthorUI
{
 const string Root="Assets/SantaUI", Pref=Root+"/Prefabs", Scenes=Root+"/Scenes";
 static SantaUIAssets art;
 static Scene work;
 static GameObject primary,secondary,square,wallet;
 static string[] characterNames;
 static readonly List<object> register=new List<object>();
 static readonly string[] RouteIDs={"Infinity","NoEnemy","Levels1","Levels2","Levels3"};
 static readonly string[] SourceScenes={"DemoInfinityRunner/GameSceneinfintyRunner","DemoNoEnemy/GameSceneNoEnemy","DemoRunnerLevelSystem/GamePlayCurvedVariant1","DemoRunnerLevelSystem/GamePlayCurvedVariant2","DemoRunnerLevelSystem/GamePlayCurvedVariant3"};
 static string Source(string suffix)=>"Assets/3D Runner Engine/SceneGame/"+suffix+".unity";
 static void Folder(string path){Directory.CreateDirectory(path);AssetDatabase.Refresh();}
 static GameObject GO(string name,Transform parent=null,params Type[] components)
 {
  var g=new GameObject(name,new[]{typeof(RectTransform)}.Concat(components).ToArray());
  if(parent)g.transform.SetParent(parent,false);else SceneManager.MoveGameObjectToScene(g,work);
  return g;
 }
 static RectTransform Region(GameObject g,float x0,float y0,float x1,float y1,float margin=0)
 {
  var r=(RectTransform)g.transform;r.anchorMin=new Vector2(x0,y0);r.anchorMax=new Vector2(x1,y1);r.pivot=new Vector2(.5f,.5f);r.offsetMin=new Vector2(margin,margin);r.offsetMax=new Vector2(-margin,-margin);return r;
 }
 static UnityEngine.UI.Image Image(Transform parent,string key,float x0,float y0,float x1,float y1,bool slice=false)
 {
  var g=GO(key,parent,typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));Region(g,x0,y0,x1,y1);
  var i=g.GetComponent<UnityEngine.UI.Image>();i.sprite=art.Find(key);i.raycastTarget=false;i.type=slice?UnityEngine.UI.Image.Type.Sliced:UnityEngine.UI.Image.Type.Simple;i.preserveAspect=!slice;if(slice)i.pixelsPerUnitMultiplier=2;return i;
 }
 static TMP_Text Text(Transform parent,string name,string value,float x0,float y0,float x1,float y1,int size=34,bool body=false,bool gold=false)
 {
  var g=GO(name,parent,typeof(CanvasRenderer),typeof(TextMeshProUGUI));Region(g,x0,y0,x1,y1,2);
  var t=g.GetComponent<TextMeshProUGUI>();t.text=value;t.font=body?art.bodyFont:art.displayFont;t.fontSharedMaterial=body?art.bodyCream:gold?art.displayGold:art.displayCream;t.color=Color.white;t.fontSize=size;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.textWrappingMode=TextWrappingModes.Normal;t.overflowMode=TextOverflowModes.Ellipsis;
  if(gold){t.enableVertexGradient=true;t.colorGradient=new VertexGradient(new Color32(255,240,175,255),new Color32(255,240,175,255),new Color32(255,179,11,255),new Color32(255,179,11,255));}
  return t;
 }
 static GameObject Save(GameObject g,string path)
 {
  string p=path+".prefab";var result=PrefabUtility.SaveAsPrefabAsset(g,p);if(!result)throw new Exception("Prefab save failed "+p);UnityEngine.Object.DestroyImmediate(g);return result;
 }
 static GameObject Instance(GameObject prefab,Transform parent=null)
 {
  var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab,work);if(parent)g.transform.SetParent(parent,false);return g;
 }
 static Button Button(Transform parent,string name,string label,string action,int argument,float x0,float y0,float x1,float y1,string icon=null,bool gold=false)
 {
  var g=Instance(gold?primary:secondary,parent);g.name=name;Region(g,x0,y0,x1,y1,3);
  var b=g.GetComponent<Button>();var t=g.GetComponentsInChildren<TMP_Text>(true).First();t.text=label;
  var i=g.transform.Find("Icon").GetComponent<UnityEngine.UI.Image>();i.gameObject.SetActive(icon!=null);i.sprite=icon==null?null:art.Find(icon);
  Region(t.gameObject,icon==null?.06f:.22f,.12f,.94f,.9f,2);
  var a=g.GetComponent<SantaAction>();a.action=action;a.argument=argument;return b;
 }
 static Button IconButton(Transform parent,string name,string action,string icon,float x0,float y0,float x1,float y1,int arg=0)
 {
  var g=Instance(square,parent);g.name=name;Region(g,x0,y0,x1,y1,3);g.transform.Find("Icon").GetComponent<UnityEngine.UI.Image>().sprite=art.Find(icon);
  Region(g.transform.Find("Icon").gameObject,.18f,.18f,.82f,.82f);
  var a=g.GetComponent<SantaAction>();a.action=action;a.argument=arg;return g.GetComponent<Button>();
 }
 static void Wallet(Transform p,string value,string icon,float x0,float y0,float x1,float y1)
 {
  var g=Instance(wallet,p);g.name=value+"Wallet";Region(g,x0,y0,x1,y1,3);
  g.transform.Find("Icon").GetComponent<UnityEngine.UI.Image>().sprite=art.Find(icon);g.GetComponentInChildren<TMP_Text>().name=value;
  Region(g.transform.Find("Icon").gameObject,.015f,.08f,.27f,.92f);
  Region(g.GetComponentInChildren<TMP_Text>().gameObject,.27f,.12f,.97f,.9f);
 }
 static GameObject Control(string sprite,bool button,bool icon)
 {
  var g=GO(sprite,null,typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));var img=g.GetComponent<UnityEngine.UI.Image>();img.sprite=art.Find(sprite);img.type=UnityEngine.UI.Image.Type.Sliced;img.pixelsPerUnitMultiplier=2;img.raycastTarget=button;
  ((RectTransform)g.transform).sizeDelta=new Vector2(600,96);
  if(button){var b=g.AddComponent<Button>();b.targetGraphic=img;var c=b.colors;c.pressedColor=new Color(.8f,.9f,.95f);c.disabledColor=new Color(.65f,.7f,.72f,1);b.colors=c;g.AddComponent<SantaAction>();}
  if(icon){var i=Image(g.transform,"icon_play",.04f,.13f,.2f,.87f);i.name="Icon";}
  if(sprite!="button_square")Text(g.transform,"Caption","BUTTON",.2f,.1f,.95f,.9f,42);
  return g;
 }
 static RectTransform CanvasRoot(string name,bool background,out Canvas canvas,out RectTransform safe,out RectTransform content)
 {
  var g=GO(name,null,typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas=g.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=10;
  var scale=g.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(720,1280);scale.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;scale.matchWidthOrHeight=0;
  if(background){var bg=Image(g.transform,"solid_white",0,0,1,1);bg.name="SharedSnowBackground";bg.sprite=art.snowBackground;bg.preserveAspect=false;var aspect=bg.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;aspect.aspectRatio=art.snowBackground.rect.width/art.snowBackground.rect.height;}
  safe=Region(GO("SafeArea",g.transform),0,0,1,1);content=Region(GO("ContentBelow90",safe),0,0,1,1);content.offsetMax=new Vector2(0,-90);
  var branding=Image(safe,"branding_top",.12f,1,.88f,1);var b=(RectTransform)branding.transform;b.pivot=new Vector2(.5f,1);b.anchoredPosition=new Vector2(0,-5);b.sizeDelta=new Vector2(0,76);
  var fitter=g.AddComponent<SantaSafeArea>();fitter.safeAreaRoot=safe;fitter.contentRoot=content;return (RectTransform)g.transform;
 }
 static EventSystem Events()
 {
  var g=new GameObject("UIInput",typeof(EventSystem),typeof(InputSystemUIInputModule));SceneManager.MoveGameObjectToScene(g,work);var m=g.GetComponent<InputSystemUIInputModule>();m.AssignDefaultActions();return g.GetComponent<EventSystem>();
 }
 static SantaPanel Panel(string id,string heading=null,string subtitle=null,bool surface=true)
 {
  var g=GO(id);Region(g,0,0,1,1);((RectTransform)g.transform).sizeDelta=new Vector2(720,1190);
  var p=g.AddComponent<SantaPanel>();p.id=id;
  if(surface)Image(g.transform,"panel_base",.025f,.015f,.975f,.9f,true);
  if(heading!=null){Image(g.transform,"title_banner",.035f,.79f,.965f,.93f,true);Text(g.transform,"Heading",heading,.09f,.835f,.91f,.905f,56,false,true);if(subtitle!=null)Text(g.transform,"Subtitle",subtitle,.1f,.795f,.9f,.835f,22,true);}
  return p;
 }
 static void FinishPanel(SantaPanel p) {
  foreach(var image in p.GetComponentsInChildren<RawImage>(true))
   if(!image.GetComponent<AspectRatioFitter>()){
    var r=image.rectTransform;var slot=GO(image.name+"Bounds",r.parent);var rect=(RectTransform)slot.transform;rect.anchorMin=r.anchorMin;rect.anchorMax=r.anchorMax;rect.pivot=r.pivot;rect.offsetMin=r.offsetMin;rect.offsetMax=r.offsetMax;
    r.SetParent(rect,false);Region(image.gameObject,0,0,1,1);var fit=image.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=image.texture?(float)image.texture.width/image.texture.height:1;
   }
  p.values=p.GetComponentsInChildren<TMP_Text>(true);foreach(var text in p.values){float size=text.fontSize;text.enableAutoSizing=true;text.fontSizeMax=size;text.fontSizeMin=size>40?Mathf.Max(28,size*.6f):size>26?Mathf.Max(22,size*.7f):16;}
 }
 static GameObject SavePanel(SantaPanel p) { FinishPanel(p);return Save(p.gameObject,Pref+"/Panels/"+p.id); }
 static SantaPanel PutPanel(GameObject prefab,Transform content,List<SantaPanel> list,bool active=false)
 {var p=Instance(prefab,content).GetComponent<SantaPanel>();Region(p.gameObject,0,0,1,1);p.gameObject.SetActive(active);list.Add(p);return p;}
 static void Navigation(SantaPanel p,bool lives=true)
 {
  IconButton(p.transform,"Back","home","icon_back",.025f,.92f,.15f,.995f);
  Wallet(p.transform,"Coins","icon_coin",.2f,.925f,.57f,.99f);
  if(lives){Wallet(p.transform,"Lives","icon_heart",.62f,.925f,.91f,.99f);IconButton(p.transform,"GetLives","lives","icon_plus",.91f,.93f,.99f,.99f);}
 }
 static ScrollRect Scroll(Transform parent,string name,float x0,float y0,float x1,float y1,bool horizontal,out RectTransform content)
 {
  var g=GO(name,parent,typeof(UnityEngine.UI.Image),typeof(ScrollRect));Region(g,x0,y0,x1,y1);
  var graphic=g.GetComponent<UnityEngine.UI.Image>();graphic.color=new Color(0,0,0,.001f);graphic.raycastTarget=true;
  var view=GO("Viewport",g.transform,typeof(RectMask2D));Region(view,0,0,1,1);
  content=Region(GO("Content",view.transform),0,horizontal?0:1,horizontal?0:1,1);
  content.pivot=horizontal?new Vector2(0,.5f):new Vector2(.5f,1);
  var scroll=g.GetComponent<ScrollRect>();scroll.viewport=(RectTransform)view.transform;scroll.content=content;scroll.horizontal=horizontal;scroll.vertical=!horizontal;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=35;return scroll;
 }
 static Slider Slider(Transform p,string name,float y)
 {
  var g=GO(name,p,typeof(Slider));Region(g,.23f,y,.85f,y+.075f);
  var hit=g.AddComponent<UnityEngine.UI.Image>();hit.sprite=art.Find("solid_white");hit.color=Color.clear;hit.raycastTarget=true;
  var track=Image(g.transform,"slider_track",0,.5f,1,.5f,true);track.rectTransform.sizeDelta=new Vector2(0,20);
  var area=GO("FillArea",g.transform);Region(area,0,.5f,1,.5f).sizeDelta=new Vector2(0,20);
  var fill=Image(area.transform,"progress_fill",0,0,1,1,true);
  var handles=GO("HandleArea",g.transform);Region(handles,0,.5f,1,.5f).sizeDelta=new Vector2(-52,52);
  var handle=Image(handles.transform,"control_thumb",0,0,0,1);
  ((RectTransform)handle.transform).sizeDelta=new Vector2(52,0);handle.raycastTarget=true;
  var s=g.GetComponent<Slider>();s.fillRect=(RectTransform)fill.transform;s.handleRect=(RectTransform)handle.transform;s.targetGraphic=handle;s.minValue=0;s.maxValue=1;return s;
 }
 static UnityEngine.UI.Image SlicedBar(Transform parent,float x0,float y0,float x1,float y1)
 {
  var area=GO("FillArea",parent);Region(area,x0,y0,x1,y1);
  var image=Image(area.transform,"progress_fill",0,0,1,1,true);image.gameObject.AddComponent<SantaSlicedFill>().image=image;return image;
 }
 static GameObject Settings()
 {
  var p=Panel("SettingsPanel","SETTINGS","Make it sound just right");var component=p.gameObject.AddComponent<SantaSettings>();
  Image(p.transform,"icon_music",.1f,.6f,.22f,.71f);Text(p.transform,"MusicLabel","MUSIC",.25f,.7f,.8f,.76f,36);component.music=Slider(p.transform,"MusicSlider",.61f);
  Image(p.transform,"icon_sfx",.1f,.37f,.22f,.48f);Text(p.transform,"SfxLabel","SOUND EFFECTS",.25f,.47f,.8f,.54f,36);component.sfx=Slider(p.transform,"SfxSlider",.38f);
  Button(p.transform,"SettingsDone","DONE","settingsDone",0,.16f,.08f,.84f,.2f,null,true);
  return SavePanel(p);
 }
 static GameObject Upgrades()
 {
  var p=Panel("UpgradesPanel","UPGRADES","Make your next run even better");var u=p.gameObject.AddComponent<SantaUpgrades>();
  u.characterName=Text(p.transform,"CharacterName","SANTA",.08f,.74f,.55f,.79f,30);u.balance=Text(p.transform,"Balance","BANK",.55f,.74f,.92f,.79f,30);
  RectTransform c;Scroll(p.transform,"UpgradeScroll",.07f,.19f,.93f,.73f,false,out c);c.sizeDelta=new Vector2(0,710);u.rows=new SantaUpgrades.Row[5];
  string[] icons={"icon_sprint","icon_jetpack","icon_multiplier","icon_magnet","icon_shield"};
  for(int i=0;i<5;i++){
   var row=GO("Upgrade"+i,c);var rt=Region(row,0,1,1,1);rt.pivot=new Vector2(.5f,1);rt.anchoredPosition=new Vector2(0,-i*142);rt.sizeDelta=new Vector2(0,134);
   Image(row.transform,"card_inset",0,0,1,1,true);Image(row.transform,icons[i],.015f,.15f,.16f,.9f);
   var description=Text(row.transform,"Description","BONUS",.18f,.57f,.98f,.95f,26,true);
   Image(row.transform,"progress_track",.19f,.35f,.64f,.5f,true);var fill=SlicedBar(row.transform,.19f,.35f,.64f,.5f);
   var price=Text(row.transform,"Price","0",.2f,.04f,.6f,.32f,26);
   var buy=Button(row.transform,"BuyUpgrade"+i,"UPGRADE","upgrade",i,.65f,.04f,.99f,.53f,null,true);buy.GetComponentInChildren<TMP_Text>().fontSize=24;
   u.rows[i]=new SantaUpgrades.Row{description=description,price=price,fill=fill,buy=buy,caption=buy.GetComponentInChildren<TMP_Text>()};
  }
  Button(p.transform,"UpgradesDone","BACK","upgradesDone",0,.2f,.04f,.8f,.15f,"icon_back");return SavePanel(p);
 }
 static GameObject Feedback()
 {
  var p=Panel("ExistingFeedback","READY","",true);Text(p.transform,"Detail","Your inventory is ready.",.1f,.28f,.9f,.73f,34,true);
  Image(p.transform,"icon_check",.4f,.64f,.6f,.79f);Button(p.transform,"Continue","CONTINUE","feedbackDone",0,.15f,.07f,.85f,.2f,null,true);return SavePanel(p);
 }
 static GameObject Loading(string name,string path,float minimum)
 {
  Canvas cv;RectTransform safe,c;var root=CanvasRoot(name,true,out cv,out safe,out c);cv.sortingOrder=1000;var loader=root.gameObject.AddComponent<SantaLoader>();loader.minimumDuration=minimum;
  Image(c,"logo_full",.13f,.67f,.87f,.9f);var hero=Image(c,"solid_white",.14f,.17f,.86f,.71f);hero.name="SantaCutout";hero.sprite=art.santaCutout;
  Image(c,"progress_track",.12f,.075f,.88f,.11f,true);var fill=SlicedBar(c,.135f,.08f,.865f,.105f);loader.progressFill=fill;
  loader.progressText=Text(c,"Progress","LOADING  0%",.15f,.02f,.85f,.07f,32);loader.retry=Button(c,"RetryLoading","RETRY","",0,.25f,.12f,.75f,.2f,null,true);loader.retry.gameObject.SetActive(false);return Save(root.gameObject,path);
 }
 static void ClearSceneRefs(Component c)
 {
  var serialized=new SerializedObject(c);var p=serialized.GetIterator();while(p.Next(true)) if(p.propertyType==SerializedPropertyType.ObjectReference && p.objectReferenceValue && !EditorUtility.IsPersistent(p.objectReferenceValue) && p.name!="m_GameObject" && p.name!="m_Script") p.objectReferenceValue=null;
  serialized.ApplyModifiedPropertiesWithoutUndo();
 }
 static T Copy<T>(T source,string name,Transform parent=null) where T:Component
 {
  var g=new GameObject(name);SceneManager.MoveGameObjectToScene(g,work);if(parent)g.transform.SetParent(parent,false);var c=g.AddComponent<T>();EditorUtility.CopySerialized(source,c);ClearSceneRefs(c);return c;
 }
 static GameObject Clone(GameObject source,Transform parent=null)
 {var g=UnityEngine.Object.Instantiate(source);SceneManager.MoveGameObjectToScene(g,work);if(parent)g.transform.SetParent(parent,false);g.name=source.name;return g;}
 static SantaCatalogRow Catalog(Transform parent,D3ShopCharacter shop,int index,string action,int arg,float x0,float y0,float x1,float y1,string imageKey,bool portrait=false)
 {
  var g=GO("Catalog_"+index,parent);Region(g,x0,y0,x1,y1,4);Image(g.transform,"card_inset",0,0,1,1,true);
  Image(g.transform,imageKey,.12f,.3f,.88f,.88f);
  var row=g.AddComponent<SantaCatalogRow>();row.catalogIndex=index;row.title=Text(g.transform,"Name",shop.ListItemShop[index].Name,.05f,.8f,.95f,.98f,portrait?22:30);
  row.detail=Text(g.transform,"Detail","",.04f,.22f,.96f,.34f,portrait?19:24,true);
  if(portrait){var graphic=g.transform.Find("card_inset").GetComponent<UnityEngine.UI.Image>();graphic.raycastTarget=true;row.button=g.AddComponent<Button>();row.button.targetGraphic=graphic;var a=g.AddComponent<SantaAction>();a.action=action;a.argument=arg;Region(row.title.gameObject,.03f,.025f,.97f,.18f);row.caption=Text(g.transform,"Status","",.03f,.85f,.97f,.98f,19);Region(row.detail.gameObject,.03f,.17f,.97f,.3f);}
  else {row.button=Button(g.transform,"Action","BUY",action,arg,.04f,.015f,.96f,.21f,null,true);row.caption=row.button.GetComponentInChildren<TMP_Text>();row.caption.fontSize=28;}
  row.selected=Image(g.transform,"portrait_selected_border",0,0,1,1,true);row.selected.enabled=false;row.selected.transform.SetSiblingIndex(1);
  row.transaction=g.AddComponent<D3ListItemShop>();row.transaction.enabled=false;return row;
 }
 static void Main(GameObject sharedSettings,GameObject sharedUpgrades,GameObject sharedFeedback)
 {
  work=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(work);
  Canvas cv;RectTransform safe,c;var root=CanvasRoot("SantaMainUI",true,out cv,out safe,out c);var ui=root.gameObject.AddComponent<SantaMainUI>();ui.canvas=cv;ui.events=Events();
  var source=EditorSceneManager.OpenPreviewScene(Source("DemoInfinityRunner/TitleInfintyRunner"));
  try{
   var sr=source.GetRootGameObjects()[0];var oldshop=sr.GetComponentInChildren<D3ShopCharacter>(true);
   ui.title=Copy(sr.GetComponentInChildren<D3TitleCharacter>(true),"TitleData");ui.title.santaUI=ui;var targetRows=JArray.Parse(File.ReadAllText("docs/SantaUI/Evidence/SOURCE_ROUTE_SETTINGS.json")).Skip(2).ToArray();ui.levelMinimum=targetRows.Select(t=>(int)t["MinScoreToWin"]).ToArray();ui.levelMaximum=targetRows.Select(t=>(int)t["MaxScoreToWin"]).ToArray();
   ui.shop=Copy(oldshop,"ShopData");ui.shop.santaUI=ui;ui.shop.EnableInAppPurchasing=false;
   characterNames=ui.shop.ListItemShop.Where(item=>item.TypeItem==D3ItemShop.TypeItemShop.Character).OrderBy(item=>item.ID).Select(item=>item.Name).ToArray();
   ui.hero=Copy(sr.GetComponentInChildren<D3HeroController>(true),"UpgradeTransactions");ui.hero.santaUI=ui;ui.hero.ShopContoller=ui.shop;ui.hero.enabled=false;
   ui.sound=Clone(sr.GetComponentInChildren<D3SoundManager>(true).gameObject).GetComponent<D3SoundManager>();
   var oldcamera=sr.GetComponentsInChildren<Camera>(true).First(cam=>cam.name=="MainCamera");var camera=Clone(oldcamera.gameObject);ui.previewRoot=camera;
   var viewPath=AnimationUtility.CalculateTransformPath(oldshop.PlayerView.transform,oldcamera.transform);ui.shop.PlayerView=camera.transform.Find(viewPath).gameObject;
   camera.GetComponent<Camera>().enabled=false;
   foreach(var previewCamera in camera.GetComponentsInChildren<SantaEndlessRunner.SantaPreviewCamera>(true)){previewCamera.shop=ui.shop;previewCamera.game=null;previewCamera.santaMenuPreview=true;previewCamera.menuPoseTime=0;
    var envelopePath="docs/AnimationRefresh/Evidence/LIVE_IDLE_ENVELOPES.json";
    if(File.Exists(envelopePath)) previewCamera.menuEnvelopes=JArray.Parse(File.ReadAllText(envelopePath)).Select(r=>new SantaEndlessRunner.SantaPreviewCamera.MenuEnvelope { avatar=AssetDatabase.LoadAllAssetsAtPath((string)r["avatar"]).OfType<Avatar>().Single(a=>a.isHuman&&a.isValid),bounds=new Bounds(new Vector3((float)r["center"]["x"],(float)r["center"]["y"],(float)r["center"]["z"]),new Vector3((float)r["size"]["x"],(float)r["size"]["y"],(float)r["size"]["z"])) }).ToArray();
    previewCamera.GetComponent<Camera>().cullingMask=1<<31;}
   var key=new GameObject("PreviewKeyLight",typeof(Light));SceneManager.MoveGameObjectToScene(key,work);key.transform.SetParent(camera.transform,false);key.transform.localEulerAngles=new Vector3(30,180,0);var light=key.GetComponent<Light>();light.type=LightType.Directional;light.shadows=LightShadows.None;light.intensity=.25f;light.color=new Color(1,.94f,.86f);light.cullingMask=1<<31;
  }finally{EditorSceneManager.ClosePreviewScene(source);}
  var level=EditorSceneManager.OpenPreviewScene(Source("DemoRunnerLevelSystem/TitleScene"));
  try{var manager=level.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<D3LevelSystemManager>(true)).First();Copy(manager,"LevelSystemData");}finally{EditorSceneManager.ClosePreviewScene(level);}
  var lighting=JObject.Parse(File.ReadAllText("docs/SantaUI/Evidence/SOURCE_TITLE_RENDER.json"));Func<string,Color> color=k=>new Color((float)lighting[k][0],(float)lighting[k][1],(float)lighting[k][2],(float)lighting[k][3]);
  RenderSettings.ambientMode=(UnityEngine.Rendering.AmbientMode)(int)lighting["ambientMode"];RenderSettings.ambientSkyColor=color("sky");RenderSettings.ambientEquatorColor=color("equator");RenderSettings.ambientGroundColor=color("ground");RenderSettings.ambientLight=color("ambient");RenderSettings.ambientIntensity=(float)lighting["ambientIntensity"];RenderSettings.fog=(bool)lighting["fog"];
  RenderSettings.skybox=(string)lighting["skybox"]=="Resources/unity_builtin_extra"?AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat"):AssetDatabase.LoadAssetAtPath<Material>((string)lighting["skybox"]);
  var probe=new UnityEngine.Rendering.SphericalHarmonicsL2();for(int channel=0;channel<3;channel++)for(int coefficient=0;coefficient<9;coefficient++)probe[channel,coefficient]=(float)lighting["coefficients"][channel*9+coefficient];RenderSettings.ambientProbe=probe;
  var list=new List<SantaPanel>();
  var home=Panel("HomePanel",null,null,false);Wallet(home.transform,"Coins","icon_coin",.04f,.92f,.37f,.99f);Wallet(home.transform,"Lives","icon_heart",.43f,.92f,.69f,.99f);IconButton(home.transform,"GetLives","lives","icon_plus",.68f,.93f,.77f,.99f);IconButton(home.transform,"Settings","settings","icon_settings",.84f,.92f,.97f,.995f);
  Image(home.transform,"logo_full",.15f,.73f,.85f,.92f);
  var preview=GO("SelectedCharacterPreview",home.transform,typeof(CanvasRenderer),typeof(RawImage));Region(preview,.16f,.31f,.84f,.75f);var target=ui.previewRoot.GetComponentsInChildren<Camera>(true).First(cam=>cam.targetTexture).targetTexture;preview.GetComponent<RawImage>().texture=target;preview.GetComponent<RawImage>().raycastTarget=false;
  Button(home.transform,"Levels","LEVELS","levels",0,.77f,.46f,.98f,.57f,"icon_star_on").GetComponentInChildren<TMP_Text>().fontSize=21;
  Image(home.transform,"wallet_pill",.24f,.265f,.76f,.32f,true);Image(home.transform,"icon_trophy",.27f,.27f,.35f,.315f);Text(home.transform,"Best","BEST: 0 m",.35f,.27f,.73f,.315f,27);
  Button(home.transform,"Mode","MODE: ENDLESS","modes",0,.25f,.21f,.75f,.266f,"icon_chevron_right").GetComponentInChildren<TMP_Text>().fontSize=25;
  Button(home.transform,"Play","PLAY","play",0,.13f,.105f,.87f,.21f,"icon_play",true).GetComponentInChildren<TMP_Text>().fontSize=64;
  Button(home.transform,"Characters","CHARACTERS","characters",0,.035f,.005f,.34f,.103f,"icon_santa_portrait").GetComponentInChildren<TMP_Text>().fontSize=21;
  Button(home.transform,"Shop","SHOP","shop",0,.35f,.005f,.65f,.103f,"icon_shop_bag").GetComponentInChildren<TMP_Text>().fontSize=26;
  Button(home.transform,"Upgrades","UPGRADES","upgrades",0,.66f,.005f,.965f,.103f,"icon_upgrades").GetComponentInChildren<TMP_Text>().fontSize=22;
  var modeIcon=home.transform.Find("Mode/Icon");Region(modeIcon.gameObject,.83f,.18f,.96f,.82f);modeIcon.localEulerAngles=new Vector3(0,0,-90);Region(home.transform.Find("Mode").GetComponentInChildren<TMP_Text>().gameObject,.03f,.12f,.82f,.9f);var playIcon=home.transform.Find("Play/Icon");Region(playIcon.gameObject,.2f,.2f,.4f,.8f);Region(home.transform.Find("Play").GetComponentInChildren<TMP_Text>().gameObject,.42f,.12f,.9f,.9f);var homeSaved=PutPanel(SavePanel(home),c,list,true);ui.homePreview=homeSaved.GetComponentInChildren<RawImage>(true); foreach(var name in new[]{"Characters","Shop","Upgrades"}) { var tile=homeSaved.transform.Find(name); Region(tile.Find("Icon").gameObject,.33f,.38f,.67f,.94f); Region(tile.GetComponentInChildren<TMP_Text>().gameObject,.035f,.03f,.965f,.36f); } var levelTile=homeSaved.transform.Find("Levels"); Region(levelTile.Find("Icon").gameObject,.35f,.45f,.65f,.95f); Image(levelTile,"icon_star_on",.12f,.4f,.4f,.78f); Image(levelTile,"icon_star_on",.6f,.4f,.88f,.78f); Region(levelTile.GetComponentInChildren<TMP_Text>().gameObject,.04f,.08f,.96f,.4f);
  var chars=Panel("CharacterSelectionPanel","CHARACTERS","Choose your runner",false);Navigation(chars);var charPreview=GO("BrowsedCharacterPreview",chars.transform,typeof(CanvasRenderer),typeof(RawImage));Region(charPreview,.2f,.38f,.8f,.8f);charPreview.GetComponent<RawImage>().texture=target;charPreview.GetComponent<RawImage>().raycastTarget=false;
  IconButton(chars.transform,"Previous","previousCharacter","icon_back",.055f,.51f,.17f,.6f);IconButton(chars.transform,"Next","nextCharacter","icon_chevron_right",.83f,.51f,.945f,.6f);
  Text(chars.transform,"CharacterName","SANTA",.2f,.335f,.8f,.395f,44,false,true);Text(chars.transform,"Ownership","SELECTED",.17f,.295f,.83f,.34f,26);Text(chars.transform,"CharacterIndex","1 / 8",.78f,.335f,.95f,.385f,22);
  RectTransform content;Scroll(chars.transform,"RosterScroll",.045f,.125f,.955f,.29f,true,out content);content.sizeDelta=new Vector2(1320,0);
  for(int i=0;i<8;i++)Catalog(content,ui.shop,ui.shop.ListItemShop.FindIndex(item=>item.TypeItem==D3ItemShop.TypeItemShop.Character&&item.ID==i),"browse",i,i/8f,0,(i+1)/8f,1,"portrait_character_"+i,true);
  Button(chars.transform,"ConfirmCharacter","SELECTED","confirmCharacter",0,.12f,.015f,.88f,.115f,null,true);
  var rosterRect=(RectTransform)chars.transform.Find("RosterScroll"); Region(rosterRect.gameObject,.045f,0,.955f,0); rosterRect.sizeDelta=new Vector2(0,190);rosterRect.anchoredPosition=new Vector2(0,205); var footer=Region(chars.transform.Find("ConfirmCharacter").gameObject,.12f,0,.88f,0);footer.sizeDelta=new Vector2(0,100);footer.anchoredPosition=new Vector2(0,58); foreach(var name in new[]{"CharacterName","CharacterIndex","Ownership"}) { var t=chars.transform.Find(name); var r=(RectTransform)t; r.anchorMin=new Vector2(r.anchorMin.x,0);r.anchorMax=new Vector2(r.anchorMax.x,0);r.sizeDelta=new Vector2(r.sizeDelta.x,name=="Ownership"?40:58);r.anchoredPosition=new Vector2(r.anchoredPosition.x,name=="Ownership"?382:335); } var previewRect=(RectTransform)charPreview.transform;previewRect.anchorMin=new Vector2(.2f,0);previewRect.anchorMax=new Vector2(.8f,1);previewRect.offsetMin=new Vector2(0,405);previewRect.offsetMax=new Vector2(0,-260); var cp=PutPanel(SavePanel(chars),c,list);ui.characterPreview=cp.GetComponentInChildren<RawImage>(true);ui.characters=cp.GetComponentsInChildren<SantaCatalogRow>(true);ui.characterScroll=cp.GetComponentInChildren<ScrollRect>(true);ui.characterConfirm=cp.transform.Find("ConfirmCharacter").GetComponent<Button>();ui.characterCaption=ui.characterConfirm.GetComponentInChildren<TMP_Text>(true);
  var boards=Panel("BoardSelectionPanel","BOARDS","Cosmetic ownership â€“ uses sold separately");Navigation(boards);Scroll(boards.transform,"BoardScroll",.06f,.15f,.94f,.78f,false,out content);content.sizeDelta=new Vector2(0,1450);
  for(int i=0;i<10;i++){int col=i%2,row=i/2;Catalog(content,ui.shop,ui.shop.ListItemShop.FindIndex(item=>item.TypeItem==D3ItemShop.TypeItemShop.HoverBoard&&item.ID==i),"buyBoard",i,col*.5f,1-(row+1)*.2f,(col+1)*.5f,1-row*.2f,"portrait_board_"+i);}
  Text(boards.transform,"BoardUses","USES 0",.07f,.075f,.4f,.13f,30);Button(boards.transform,"GetUses","GET USES","boardUses",0,.43f,.04f,.93f,.135f,"icon_hoverboard");ui.boards=PutPanel(SavePanel(boards),c,list).GetComponentsInChildren<SantaCatalogRow>(true);
  var offerRows=new List<SantaCatalogRow>();
  foreach(string id in new[]{"ShopPanel","GetLivesPanel","GetBoardUsesPanel"})
  {
   var p=Panel(id,id=="ShopPanel"?"SHOP":id=="GetLivesPanel"?"GET LIVES":"BOARD USES","Get ready for your next run");Navigation(p);
   if(id=="ShopPanel")Button(p.transform,"BrowseBoards","BROWSE BOARDS","boards",0,.12f,.66f,.88f,.77f,"icon_hoverboard");
   int cashLife=ui.shop.ListItemShop.FindIndex(item=>item.TypeItem==D3ItemShop.TypeItemShop.Life&&item.ProductType==D3ItemShop.D3ProductType.RealMoneyConsumable);var indices=(id=="ShopPanel"?new[]{1,2,0}:id=="GetLivesPanel"?new[]{2,0}:new[]{1}).Concat(id!="GetBoardUsesPanel"&&cashLife>=0?new[]{cashLife}:new int[0]).ToArray();
   Scroll(p.transform,"OffersScroll",.075f,.13f,.925f,id=="ShopPanel"?.64f:.78f,false,out content);content.sizeDelta=new Vector2(0,indices.Length*295);
   for(int j=0;j<indices.Length;j++){var row=Catalog(content,ui.shop,indices[j],"buyOffer",offerRows.Count,.015f,1-(j+1f)/indices.Length,.985f,1-j/(float)indices.Length,indices[j]==1?"icon_hoverboard":indices[j]==2?"icon_heart_pack":"icon_heart");offerRows.Add(row);}
   Text(p.transform,"BoardUses","USES",.15f,.04f,.85f,.1f,27);var saved=PutPanel(SavePanel(p),c,list);var actual=saved.GetComponentsInChildren<SantaCatalogRow>(true);for(int j=0;j<actual.Length;j++)offerRows[offerRows.Count-actual.Length+j]=actual[j];
  }ui.offers=offerRows.ToArray();
  var modes=Panel("ModeSelectionPanel","MODE","Choose your next run");Navigation(modes);Button(modes.transform,"Endless","ENDLESS","selectMode",0,.1f,.57f,.9f,.72f,"icon_play",true);Button(modes.transform,"NoChaser","NO CHASER","selectMode",1,.1f,.37f,.9f,.52f,"icon_play");Button(modes.transform,"Levels","LEVELS","levels",0,.1f,.17f,.9f,.32f,"icon_star_on");PutPanel(SavePanel(modes),c,list);
  var levels=Panel("LevelSelectionPanel","LEVELS","Three original worlds â€“ choose, then Play");Navigation(levels);
  for(int i=0;i<3;i++){float y=.55f-i*.21f;var b=Button(levels.transform,"Level"+i,"LEVEL "+(i+1),"selectLevel",i,.12f,y,.88f,y+.15f,null,true);b.GetComponentInChildren<TMP_Text>().fontSize=30;for(int j=0;j<3;j++){var image=Image(levels.transform,"icon_star_on",.34f+j*.11f,y-.045f,.44f+j*.11f,y+.005f);image.name="Rating"+i+j;}}
  var lp=PutPanel(SavePanel(levels),c,list);ui.levelButtons=lp.GetComponentsInChildren<SantaAction>(true).Where(a=>a.action=="selectLevel").OrderBy(a=>a.argument).Select(a=>a.GetComponent<Button>()).ToArray();ui.levelLabels=ui.levelButtons.Select(b=>b.GetComponentInChildren<TMP_Text>()).ToArray();ui.levelStars=lp.GetComponentsInChildren<UnityEngine.UI.Image>(true).Where(i=>i.name.StartsWith("Rating")).ToArray();
  ui.settings=PutPanel(sharedSettings,c,list).GetComponent<SantaSettings>();ui.upgrades=PutPanel(sharedUpgrades,c,list).GetComponent<SantaUpgrades>();ui.feedback=PutPanel(sharedFeedback,c,list);ui.panels=list.ToArray();
  var flow=new GameObject("SceneFlow",typeof(SantaFlow));SceneManager.MoveGameObjectToScene(flow,work);
  EditorSceneManager.SaveScene(work,Scenes+"/MainScene.unity");EditorSceneManager.CloseScene(work,true);
 }
 static SantaRouteConfig[] Worlds()
 {
  var data=JArray.Parse(File.ReadAllText("docs/SantaUI/Evidence/SOURCE_ROUTE_SETTINGS.json"));var extras=JArray.Parse(File.ReadAllText("docs/SantaUI/Evidence/SOURCE_ROUTE_LIGHTING_EXTRA.json"));var configs=new List<SantaRouteConfig>();
  for(int i=0;i<5;i++){
   var scene=EditorSceneManager.OpenPreviewScene(Source(SourceScenes[i]));
   try{
    var roots=scene.GetRootGameObjects();if(roots.Length!=1)throw new Exception("Review multi-root route before authoring "+scene.name);
    var root=roots[0];if(PrefabUtility.IsPartOfPrefabInstance(root))PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.OutermostRoot,InteractionMode.AutomatedAction);foreach(var canvas in root.GetComponentsInChildren<Canvas>(true))if(canvas)UnityEngine.Object.DestroyImmediate(canvas.gameObject);
    foreach(var ads in root.GetComponentsInChildren<D3ADSManager>(true))if(ads)UnityEngine.Object.DestroyImmediate(ads.gameObject);
    foreach(var preview in root.GetComponentsInChildren<SantaEndlessRunner.SantaPreviewCamera>(true))if(preview)UnityEngine.Object.DestroyImmediate(preview.gameObject);
    foreach(var e in root.GetComponentsInChildren<EventSystem>(true))if(e)UnityEngine.Object.DestroyImmediate(e.gameObject);
    var g=root.GetComponentInChildren<D3GameController>(true);g.SpawnPlayerOnDead=false;g.PlayerView=null;g.PlayerCam=null;
    var attr=root.GetComponentInChildren<D3GameAttribute>(true);attr.gateUntilUiReady=true;attr.SceneTitleToload="MainScene";
    var gui=root.GetComponentInChildren<D3GUIManager>(true);gui.menuButtonSet.Clear();gui.itemStateSet.Clear();
    gui.TouchInputContinueRun=false; // The saved Ready button owns pointer start; Space keeps the existing native start action.
    // Clear only public presentation fields. Never edit Unity's prefab bookkeeping references.
    foreach(var field in typeof(D3GUIManager).GetFields(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public))
     if(typeof(UnityEngine.Object).IsAssignableFrom(field.FieldType) && field.Name!="SoundManager")field.SetValue(gui,null);
    root.SetActive(false);var path=Root+"/Resources/Routes/"+RouteIDs[i]+".prefab";if(!PrefabUtility.SaveAsPrefabAsset(root,path))throw new Exception("Route prefab failed");
    var saved=PrefabUtility.LoadPrefabContents(path);try{var owners=saved.GetComponentsInChildren<D3GUIManager>(true);foreach(var extraOwner in owners.Skip(1))UnityEngine.Object.DestroyImmediate(extraOwner);PrefabUtility.SaveAsPrefabAsset(saved,path);}finally{PrefabUtility.UnloadPrefabContents(saved);}
    if(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<D3GUIManager>(true).Length!=1)throw new Exception("Route must have one GUI authority");
    var r=data[i]["render"];Func<string,Color> color=k=>new Color((float)r[k][0],(float)r[k][1],(float)r[k][2],(float)r[k][3]);
    configs.Add(new SantaRouteConfig{id=RouteIDs[i],resource="Routes/"+RouteIDs[i],skybox=AssetDatabase.LoadAssetAtPath<Material>((string)r["skybox"]),ambientMode=(UnityEngine.Rendering.AmbientMode)(int)r["ambientMode"],sky=color("ambientSky"),equator=color("ambientEquator"),ground=color("ambientGround"),ambientIntensity=(float)r["ambientIntensity"],reflectionIntensity=(float)r["reflectionIntensity"],fog=(bool)r["fog"],fogColor=color("fogColor"),fogMode=(FogMode)(int)r["fogMode"],fogDensity=(float)r["fogDensity"],fogStart=(float)r["fogStartDistance"],fogEnd=(float)r["fogEndDistance"]});
    var extra=extras[i];if((int)extra["lightmaps"]!=0)throw new Exception("Review baked lightmaps before scene consolidation");var config=configs[configs.Count-1];config.ambient=new Color((float)extra["ambient"][0],(float)extra["ambient"][1],(float)extra["ambient"][2],(float)extra["ambient"][3]);config.ambientProbe=extra["coefficients"].Select(v=>(float)v).ToArray();config.reflectionMode=(UnityEngine.Rendering.DefaultReflectionMode)(int)extra["reflectionMode"];
    register.Add(new{route=RouteIDs[i],source=Source(SourceScenes[i]),prefab=path,patterns=g.patSysm.patternItem.Select(p=>new{left=p.itemType_Left.Select(v=>new[]{v.x,v.y}).ToArray(),middle=p.itemType_Middle.Select(v=>new[]{v.x,v.y}).ToArray(),right=p.itemType_Right.Select(v=>new[]{v.x,v.y}).ToArray()}).ToArray(),starter=attr.starterSpeed,targetMin=attr.MinScoreToWin,targetMax=attr.MaxScoreToWin,chaser=g.UseEnemyFollower,gui.AutoRun});
   }finally{EditorSceneManager.ClosePreviewScene(scene);}
  }return configs.ToArray();
 }
 static void Game(GameObject sharedSettings,GameObject sharedUpgrades,GameObject sharedFeedback,SantaRouteConfig[] routes)
 {
  work=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(work);
  Canvas cv;RectTransform safe,c;var root=CanvasRoot("SantaGameUI",false,out cv,out safe,out c);var ui=root.gameObject.AddComponent<SantaGameUI>();ui.canvas=cv;ui.events=Events();ui.routes=routes;ui.characterNames=characterNames;var list=new List<SantaPanel>();
  var hud=Panel("GameplayHUD",null,null,false);
  Image(hud.transform,"wallet_pill",.025f,.925f,.49f,.995f,true);Image(hud.transform,"icon_distance",.04f,.934f,.14f,.986f);Text(hud.transform,"Distance","0 m",.15f,.93f,.48f,.99f,42);
  IconButton(hud.transform,"Pause","pause","icon_pause",.84f,.925f,.975f,.995f);
  Image(hud.transform,"wallet_pill",.52f,.925f,.81f,.995f,true);Image(hud.transform,"icon_coin",.54f,.935f,.63f,.985f);Text(hud.transform,"RunCoins","RUN 0",.63f,.935f,.8f,.985f,27);
  Text(hud.transform,"BankCoins","BANK 0",.025f,.88f,.36f,.925f,26);Text(hud.transform,"Lives","LIFE 0",.37f,.88f,.65f,.925f,26);Text(hud.transform,"Health","HEALTH 1",.66f,.88f,.975f,.925f,26);
  Text(hud.transform,"Goals","GOALS",.06f,.83f,.94f,.88f,25,true);
  for(int i=0;i<3;i++){var img=Image(hud.transform,"icon_star_off",.38f+i*.08f,.79f,.46f+i*.08f,.835f);img.name="GoalStar"+i;}
  var ready=GO("ReadyPrompt",hud.transform);Region(ready,.12f,.26f,.88f,.39f);Button(ready.transform,"StartRun","TAP TO RUN","start",0,0,0,1,1,"icon_play",true).GetComponentInChildren<TMP_Text>().fontSize=31;
  IconButton(hud.transform,"Board","board","icon_hoverboard",.81f,.035f,.975f,.15f);Text(hud.transform,"Boards","0",.82f,.005f,.97f,.045f,32);
  string[] icons={"icon_magnet","icon_double_jump","icon_multiplier","icon_shield","icon_sprint","icon_jetpack"};
  for(int i=0;i<6;i++){var e=GO("Effect"+i,hud.transform);Region(e,.025f+i*.125f,.035f,.145f+i*.125f,.16f);Image(e.transform,icons[i],.1f,.4f,.9f,1);Text(e.transform,"Timer","0s",0,.1f,1,.4f,22);SlicedBar(e.transform,0,0,1,.08f);}
  var hp=PutPanel(SavePanel(hud),c,list,true);Func<string,TMP_Text> value=n=>hp.values.First(t=>t.name==n);ui.distance=value("Distance");ui.runCoins=value("RunCoins");ui.bankCoins=value("BankCoins");ui.lives=value("Lives");ui.health=value("Health");ui.goal=value("Goals");ui.boards=value("Boards");ui.readyPrompt=hp.transform.Find("ReadyPrompt").gameObject;ui.boardButton=hp.transform.Find("Board").GetComponent<Button>();ui.stars=hp.GetComponentsInChildren<UnityEngine.UI.Image>(true).Where(i=>i.name.StartsWith("GoalStar")).ToArray();ui.starOn=art.Find("icon_star_on");ui.starOff=art.Find("icon_star_off");
  ui.effectRoots=Enumerable.Range(0,6).Select(i=>hp.transform.Find("Effect"+i).gameObject).ToArray();ui.effectTimes=ui.effectRoots.Select(g=>g.GetComponentInChildren<TMP_Text>(true)).ToArray();ui.effectFills=ui.effectRoots.Select(g=>g.GetComponentInChildren<SantaSlicedFill>(true).image).ToArray();foreach(var e in ui.effectRoots)e.SetActive(false);
  var pause=Panel("PausePanel","PAUSED","Take a breath");Text(pause.transform,"Summary","0 m",.1f,.65f,.9f,.77f,32,true);Button(pause.transform,"Resume","RESUME","resume",0,.13f,.49f,.87f,.63f,"icon_play",true);Button(pause.transform,"Retry","RESTART","retry",0,.13f,.34f,.87f,.47f,"icon_replay");Button(pause.transform,"Home","HOME","home",0,.13f,.2f,.87f,.33f,"icon_home");IconButton(pause.transform,"Settings","settings","icon_settings",.24f,.055f,.44f,.18f);IconButton(pause.transform,"Upgrades","upgrades","icon_upgrades",.56f,.055f,.76f,.18f);PutPanel(SavePanel(pause),c,list);
  var fail=Panel("FailPanel","RUN FINISHED","A new run is one tap away");Text(fail.transform,"Summary","0 m",.1f,.56f,.9f,.76f,34,true);Text(fail.transform,"ReviveCost","REVIVE â€“ 1 LIFE",.1f,.47f,.9f,.55f,28);Button(fail.transform,"Revive","REVIVE","revive",0,.13f,.32f,.87f,.46f,"icon_heart",true);Button(fail.transform,"Retry","RETRY","retry",0,.13f,.17f,.87f,.3f,"icon_replay");Button(fail.transform,"Home","HOME","home",0,.13f,.035f,.87f,.16f,"icon_home");var fp=PutPanel(SavePanel(fail),c,list);ui.reviveButton=fp.transform.Find("Revive").GetComponent<Button>();
  var complete=Panel("CompletePanel","LEVEL COMPLETE","Keep the good run going");for(int i=0;i<3;i++){var star=Image(complete.transform,"icon_star_off",.33f+i*.12f,.6f,.43f+i*.12f,.67f);star.name="EarnedStar"+i;}Image(complete.transform,"icon_victory_laurel",.37f,.68f,.63f,.8f);Text(complete.transform,"Summary","LEVEL 1",.09f,.37f,.91f,.61f,31,true);Button(complete.transform,"Next","NEXT LEVEL","next",0,.13f,.245f,.87f,.37f,"icon_chevron_right",true);Button(complete.transform,"Retry","REPLAY","retry",0,.13f,.115f,.87f,.24f,"icon_replay");Button(complete.transform,"Home","HOME","home",0,.13f,.015f,.87f,.115f,"icon_home");var comp=PutPanel(SavePanel(complete),c,list);ui.nextButton=comp.transform.Find("Next").GetComponent<Button>();ui.completeStars=comp.GetComponentsInChildren<UnityEngine.UI.Image>(true).Where(image=>image.name.StartsWith("EarnedStar")).ToArray();
  ui.settings=PutPanel(sharedSettings,c,list).GetComponent<SantaSettings>();ui.upgrades=PutPanel(sharedUpgrades,c,list).GetComponent<SantaUpgrades>();ui.feedback=PutPanel(sharedFeedback,c,list);ui.panels=list.ToArray();
  ui.fade=Image(root,"solid_white",0,0,1,1);ui.fade.name="SpecialFade";ui.fade.gameObject.SetActive(false);
  var flow=new GameObject("SceneFlow",typeof(SantaFlow));SceneManager.MoveGameObjectToScene(flow,work);
  EditorSceneManager.SaveScene(work,Scenes+"/GameScene.unity");EditorSceneManager.CloseScene(work,true);
 }
 public static object Run()
 {
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Stop Play before native authoring");
  var original=SceneManager.GetActiveScene();var originalDirty=original.isDirty;
  for(int i=SceneManager.sceneCount-1;i>=0;i--){var temporary=SceneManager.GetSceneAt(i);if(temporary!=original && ((string.IsNullOrEmpty(temporary.path) && temporary.rootCount==0)||temporary.path.StartsWith(Scenes+"/")))EditorSceneManager.CloseScene(temporary,true);}
  Folder(Pref+"/Controls");Folder(Pref+"/Panels");Folder(Root+"/Resources/Routes");Folder(Root+"/Resources/SantaUI");Folder(Scenes);
  art=AssetDatabase.LoadAssetAtPath<SantaUIAssets>(Root+"/Generated/SantaUIAssets.asset");if(!art)throw new Exception("Native catalog missing");
  work=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(work);
  try{
   primary=Save(Control("button_primary",true,true),Pref+"/Controls/PrimaryButton");secondary=Save(Control("button_secondary",true,true),Pref+"/Controls/SecondaryButton");square=Save(Control("button_square",true,true),Pref+"/Controls/IconButton");wallet=Save(Control("wallet_pill",false,true),Pref+"/Controls/WalletPill");
   var settings=Settings();var upgrades=Upgrades();var feedback=Feedback();
   var initial=Loading("InitialLoadingPanel",Pref+"/InitialLoadingPanel",1.5f);Loading("TransitionLoadingPanel",Root+"/Resources/SantaUI/TransitionLoadingPanel",.75f);
   EditorSceneManager.SaveScene(work,Scenes+"/LoadingScene.unity");
   var holder=work;
   Main(settings,upgrades,feedback);
   var routes=Worlds();Game(settings,upgrades,feedback,routes);
   work=holder;SceneManager.SetActiveScene(work);
   var loader=Instance(initial).GetComponent<SantaLoader>();Events();var flow=new GameObject("SceneFlow",typeof(SantaFlow));SceneManager.MoveGameObjectToScene(flow,work);flow.GetComponent<SantaFlow>().coldEntry=true;flow.GetComponent<SantaFlow>().initialLoader=loader;
   EditorSceneManager.SaveScene(work,Scenes+"/LoadingScene.unity");EditorSceneManager.CloseScene(work,true);
   EditorBuildSettings.scenes=new[]{"LoadingScene","MainScene","GameScene"}.Select(n=>new EditorBuildSettingsScene(Scenes+"/"+n+".unity",true)).ToArray();
   File.WriteAllText("docs/SantaUI/Evidence/NATIVE_WORLD_AUTHORING.json",Newtonsoft.Json.JsonConvert.SerializeObject(register,Newtonsoft.Json.Formatting.Indented));
   return new{scenes=EditorBuildSettings.scenes.Select(s=>s.path).ToArray(),routes=register.Count,initial=AssetDatabase.GetAssetPath(initial),ownerScenePreserved=original.IsValid()&&original.isLoaded&&original.isDirty==originalDirty};
  }finally{if(original.IsValid()&&original.isLoaded)SceneManager.SetActiveScene(original);art=null;primary=secondary=square=wallet=null;}
 }
}


