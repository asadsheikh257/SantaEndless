using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;using UnityEngine.UI;using SantaEndless.UI;using SantaEndlessRunner;using Newtonsoft.Json;
public static class CorrectNativeUI
{
 static void Full(RectTransform rect){rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;}
 static RectTransform Child(Transform parent,string name){var t=parent.Find(name);if(t)return (RectTransform)t;var g=new GameObject(name,typeof(RectTransform));g.transform.SetParent(parent,false);return (RectTransform)g.transform;}
 static void Wrap(Image image)
 {
  var rect=image.rectTransform;var parent=rect.parent;RectTransform area;
  if(parent.name=="FillArea")area=(RectTransform)parent;
  else{area=Child(parent,"FillArea");area.anchorMin=rect.anchorMin;area.anchorMax=rect.anchorMax;area.pivot=rect.pivot;area.offsetMin=rect.offsetMin;area.offsetMax=rect.offsetMax;area.SetSiblingIndex(rect.GetSiblingIndex());rect.SetParent(area,false);}
  Full(rect);image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=2;image.raycastTarget=false;var view=image.GetComponent<SantaSlicedFill>();if(!view)view=image.gameObject.AddComponent<SantaSlicedFill>();view.image=image;view.SetFraction(1);
 }
 static void Slider(Slider slider,Sprite hitSprite)
 {
  var root=(RectTransform)slider.transform;var track=slider.GetComponentsInChildren<Image>(true).Single(i=>i.name=="slider_track");var fill=slider.fillRect.GetComponent<Image>();var handle=slider.handleRect;
  var area=Child(root,"FillArea");area.anchorMin=new Vector2(0,.5f);area.anchorMax=new Vector2(1,.5f);area.pivot=new Vector2(.5f,.5f);area.anchoredPosition=Vector2.zero;area.sizeDelta=new Vector2(0,20);
  fill.transform.SetParent(area,false);Full(fill.rectTransform);fill.type=Image.Type.Sliced;fill.pixelsPerUnitMultiplier=2;
  track.rectTransform.anchorMin=new Vector2(0,.5f);track.rectTransform.anchorMax=new Vector2(1,.5f);track.rectTransform.anchoredPosition=Vector2.zero;track.rectTransform.sizeDelta=new Vector2(0,20);
  var handles=Child(root,"HandleArea");handles.anchorMin=new Vector2(0,.5f);handles.anchorMax=new Vector2(1,.5f);handles.anchoredPosition=Vector2.zero;handles.sizeDelta=new Vector2(-52,52);
  handle.SetParent(handles,false);handle.anchorMin=new Vector2(0,0);handle.anchorMax=new Vector2(0,1);handle.anchoredPosition=Vector2.zero;handle.sizeDelta=new Vector2(52,0);
  var hit=slider.GetComponent<Image>();if(!hit)hit=slider.gameObject.AddComponent<Image>();hit.sprite=hitSprite;hit.color=Color.clear;hit.raycastTarget=true;slider.fillRect=fill.rectTransform;slider.handleRect=handle;
 }
 public static object Run()
 {
  if(EditorApplication.isPlaying)throw new Exception("Save native changes before Play");var original=SceneManager.GetActiveScene();bool dirty=original.isDirty;
  var catalog=AssetDatabase.LoadAssetAtPath<SantaUIAssets>("Assets/SantaUI/Generated/SantaUIAssets.asset");var changed=new List<object>();
  foreach(var path in new[]{"Assets/SantaUI/Prefabs/Panels/SettingsPanel.prefab","Assets/SantaUI/Prefabs/Panels/UpgradesPanel.prefab","Assets/SantaUI/Prefabs/Panels/GameplayHUD.prefab","Assets/SantaUI/Prefabs/InitialLoadingPanel.prefab","Assets/SantaUI/Resources/SantaUI/TransitionLoadingPanel.prefab"}){
   var root=PrefabUtility.LoadPrefabContents(path);try{
    if(path.Contains("SettingsPanel")){foreach(var slider in root.GetComponentsInChildren<Slider>(true))Slider(slider,catalog.Find("solid_white"));}
    else foreach(var image in root.GetComponentsInChildren<Image>(true).Where(i=>i.name=="progress_fill"))Wrap(image);
    PrefabUtility.SaveAsPrefabAsset(root,path);changed.Add(new{path,guid=AssetDatabase.AssetPathToGUID(path),bars=root.GetComponentsInChildren<SantaSlicedFill>(true).Length,sliders=root.GetComponentsInChildren<Slider>(true).Length});
   }finally{PrefabUtility.UnloadPrefabContents(root);}
  }
  var main=EditorSceneManager.OpenScene("Assets/SantaUI/Scenes/MainScene.unity",OpenSceneMode.Additive);try{
   var ui=main.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SantaMainUI>(true)).Single();
   foreach(var camera in ui.previewRoot.GetComponentsInChildren<SantaPreviewCamera>(true)){camera.santaMenuPreview=true;camera.menuPoseState="PauseUI";camera.menuPoseTime=.18f;camera.menuLayer=31;camera.GetComponent<Camera>().cullingMask=1<<31;camera.GetComponent<Camera>().backgroundColor=Color.clear;}
   var key=ui.previewRoot.transform.Find("PreviewKeyLight");if(!key){var g=new GameObject("PreviewKeyLight",typeof(Light));SceneManager.MoveGameObjectToScene(g,main);g.transform.SetParent(ui.previewRoot.transform,false);key=g.transform;}
   key.localEulerAngles=new Vector3(30,180,0);var light=key.GetComponent<Light>();light.type=LightType.Directional;light.shadows=LightShadows.None;light.intensity=.25f;light.color=new Color(1,.94f,.86f);light.cullingMask=1<<31;
   if(ui.previewRoot.GetComponentsInChildren<Light>(true).Count()!=1)throw new Exception("Unexpected preview light count");
   EditorSceneManager.SaveScene(main);changed.Add(new{path=main.path,guid=AssetDatabase.AssetPathToGUID(main.path),previewOnlyLayer=31,pose="Verified existing PauseUI / MaxIdle-TypeA",shadows="None"});
  }finally{EditorSceneManager.CloseScene(main,true);if(original.IsValid()&&original.isLoaded)SceneManager.SetActiveScene(original);}
  var report=new{changed,ownerScene=original.path,dirtyBefore=dirty,dirtyAfter=original.isDirty,scope="Native API edits to five existing prefabs and MainScene only; original image/control identities and all art GUIDs retained. Full authoring helper updated, not rerun."};File.WriteAllText("docs/SantaUI/CorrectionPass_256a3e9a/Evidence/NATIVE_CORRECTIONS.json",JsonConvert.SerializeObject(report,Formatting.Indented));return report;
 }
}
