using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using SantaEndless.UI;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;
public static class FUAuthorNative {
 const string Root="Assets/SantaGiftStreet/";
 static SantaUIAssets art;
 static RectTransform Region(GameObject g,float x0,float y0,float x1,float y1){var r=(RectTransform)g.transform;r.anchorMin=new Vector2(x0,y0);r.anchorMax=new Vector2(x1,y1);r.offsetMin=Vector2.one*3;r.offsetMax=-Vector2.one*3;return r;}
 static TMP_Text Text(Transform p,string name,string value,float x0,float y0,float x1,float y1,int size,bool body=false){var g=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));g.transform.SetParent(p,false);Region(g,x0,y0,x1,y1);var t=g.GetComponent<TextMeshProUGUI>();t.text=value;t.font=body?art.bodyFont:art.displayFont;t.fontSharedMaterial=body?art.bodyCream:art.displayCream;t.fontSizeMax=t.fontSize=size;t.fontSizeMin=body?17:21;t.enableAutoSizing=true;t.alignment=TextAlignmentOptions.Center;t.raycastTarget=false;t.textWrappingMode=TextWrappingModes.Normal;t.overflowMode=TextOverflowModes.Overflow;return t;}
 static Button Button(Transform p,string name,string caption,string action,int arg,float x0,float y0,float x1,float y1,bool primary=false){var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaUI/Prefabs/Controls/"+(primary?"Primary":"Secondary")+"Button.prefab"),p);g.name=name;Region(g,x0,y0,x1,y1);g.transform.Find("Icon").gameObject.SetActive(false);var t=g.GetComponentInChildren<TMP_Text>(true);t.text=caption;Region(t.gameObject,.04f,.1f,.96f,.9f);t.fontSizeMax=t.fontSize=32;t.fontSizeMin=18;t.enableAutoSizing=true;var a=g.GetComponent<SantaAction>();a.action=action;a.argument=arg;return g.GetComponent<Button>();}
 static void Home(){
  var scene=EditorSceneManager.OpenScene("Assets/SantaUI/Scenes/MainScene.unity",OpenSceneMode.Additive);
  try{
   art=AssetDatabase.LoadAssetAtPath<SantaUIAssets>("Assets/SantaUI/Generated/SantaUIAssets.asset");var ui=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<SantaMainUI>(true)).Single();var h=ui.GetComponent<GiftHome>();var home=ui.Panel("HomePanel");var old=home.transform.Find("GiftStreet");if(old)Object.DestroyImmediate(old.gameObject);
   var tile=Button(home.transform,"GiftStreet","GIFT STREET","giftStreet",0,.02f,.46f,.23f,.59f);tile.GetComponentInChildren<TMP_Text>(true).fontSizeMax=21;Region(tile.GetComponentInChildren<TMP_Text>(true).gameObject,.03f,.32f,.97f,.68f);var icon=tile.transform.Find("Icon").GetComponent<Image>();icon.gameObject.SetActive(true);icon.sprite=art.Find("icon_shop_bag");icon.preserveAspect=true;icon.raycastTarget=false;Region(icon.gameObject,.04f,.68f,.56f,.98f);h.homeDelivered=Text(tile.transform,"GiftDelivered","0 / 10 LIT",.03f,.01f,.97f,.32f,18);h.homeDelivered.fontSizeMin=15;var badge=new GameObject("ReadyBadge",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));badge.transform.SetParent(tile.transform,false);Region(badge,.55f,.73f,1.02f,.99f);var badgeImage=badge.GetComponent<Image>();badgeImage.sprite=art.Find("wallet_pill");badgeImage.type=Image.Type.Sliced;badgeImage.raycastTarget=false;h.homeBadge=Text(badge.transform,"GiftBadge","0 READY",0,0,1,1,17);h.homeBadge.fontSizeMin=13;
   var existing=ui.Panel("GiftProgressPanel");if(existing)Object.DestroyImmediate(existing.gameObject);
   var g=new GameObject("GiftProgressPanel",typeof(RectTransform),typeof(SantaPanel));g.transform.SetParent(home.transform.parent,false);Region(g,0,0,1,1);((RectTransform)g.transform).offsetMin=((RectTransform)g.transform).offsetMax=Vector2.zero;var p=g.GetComponent<SantaPanel>();p.id=g.name;
   void Draw(string sprite,float x0,float y0,float x1,float y1){var o=new GameObject(sprite,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));o.transform.SetParent(g.transform,false);Region(o,x0,y0,x1,y1);var i=o.GetComponent<Image>();i.sprite=art.Find(sprite);i.type=Image.Type.Sliced;i.pixelsPerUnitMultiplier=2;i.raycastTarget=false;}
   Draw("panel_base",.025f,.02f,.975f,.99f);Draw("title_banner",.04f,.82f,.96f,.98f);
   Text(g.transform,"Heading","SANTA'S GIFT STREET",.08f,.875f,.92f,.96f,43);Text(g.transform,"Subtitle","Save wishes. Light every home.",.10f,.83f,.90f,.875f,23,true);
   h.streetButtons=new[]{Button(g.transform,"FirstNeighborhood","GIFT STREET","giftNeighborhood",0,.07f,.73f,.48f,.81f),Button(g.transform,"SecondNeighborhood","LANTERN LANE","giftNeighborhood",1,.52f,.73f,.93f,.81f)};
   Text(g.transform,"StreetTitle","SANTA'S GIFT STREET",.08f,.645f,.92f,.715f,35);Text(g.transform,"StreetStatus","0 / 10 HOMES LIT",.09f,.54f,.91f,.63f,30);Text(g.transform,"StreetSavings","FREE CHOCOLATES after your first eligible run.",.10f,.435f,.90f,.53f,28,true);Text(g.transform,"StreetRule","Endless / No Chaser: 25% of new run coins\nautomatically saves and buys the next wish.\nGifts wait here until you send Santa.",.10f,.215f,.90f,.37f,24,true);
   var track=new GameObject("SavingsTrack",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));track.transform.SetParent(g.transform,false);Region(track,.13f,.395f,.87f,.425f);var trackImage=track.GetComponent<Image>();trackImage.sprite=art.Find("progress_track");trackImage.type=Image.Type.Sliced;trackImage.raycastTarget=false;
   var area=new GameObject("SavingsFillArea",typeof(RectTransform));area.transform.SetParent(track.transform,false);Region(area,0,0,1,1);var fill=new GameObject("SavingsFill",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image),typeof(SantaSlicedFill));fill.transform.SetParent(area.transform,false);Region(fill,0,0,1,1);var fillImage=fill.GetComponent<Image>();fillImage.sprite=art.Find("progress_fill");fillImage.type=Image.Type.Sliced;fillImage.raycastTarget=false;h.savingsFill=fill.GetComponent<SantaSlicedFill>();h.savingsFill.image=fillImage;h.savingsFill.SetFraction(0);
   h.send=Button(g.transform,"SendSanta","SEND SANTA","sendGifts",0,.13f,.11f,.87f,.215f,true);h.send.GetComponentInChildren<TMP_Text>(true).name="SendCaption";Button(g.transform,"Later","LATER","laterGifts",0,.25f,.025f,.75f,.105f);
   p.values=p.GetComponentsInChildren<TMP_Text>(true);h.progressPanel=p;ui.panels=ui.panels.Where(x=>x&&x.id!="GiftProgressPanel").Concat(new[]{p}).ToArray();g.SetActive(false);EditorUtility.SetDirty(h);EditorUtility.SetDirty(ui);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Main save failed");
  }finally{EditorSceneManager.CloseScene(scene,true);art=null;}
 }
 static void Contacts(GiftStage st){
  st.knockSupportShift=new Vector3(.075f,0,-.045f);st.santa.elbowPole=new Vector3(.6f,-.25f,.15f);st.santa.elbowWeight=1;st.santa.clearance=new Vector3(.22f,.079f,.027f);
  foreach(var p in st.packages){float z=p.body.min.z-.005f;var l=p.santaLeft.localPosition;var r=p.santaRight.localPosition;p.santaLeft.localPosition=new Vector3(l.x,l.y,z);p.santaRight.localPosition=new Vector3(r.x,r.y,z);float x=p.body.extents.x+.025f;var rl=p.residentLeft.localPosition;var rr=p.residentRight.localPosition;p.residentLeft.localPosition=new Vector3(x,rl.y,p.body.max.z+.005f);p.residentRight.localPosition=new Vector3(-x,rr.y,p.body.max.z+.005f);}
  foreach(var r in st.residents){r.carry.localRotation=Quaternion.Euler(0,180,0);r.carry.localPosition=new Vector3(r.carry.localPosition.x,r.carry.localPosition.y,.54f);r.elbowPole=new Vector3(.46f,-.27f,.16f);r.elbowWeight=1;r.clearance=new Vector3(.18f,.079f,.027f);}
  foreach(var actor in new[]{st.santa}.Concat(st.residents)){
    Transform Free(bool left){string name=left?"Free left palm":"Free right palm";var t=actor.transform.Find(name);if(!t){t=new GameObject(name).transform;t.SetParent(actor.transform,false);}float width=actor==st.santa?.35f:.32f;t.localPosition=new Vector3(left?-width:width,.80f,actor==st.santa?.075f:.18f);t.localRotation=Quaternion.LookRotation(Vector3.down,left?Vector3.right:Vector3.left);return t;}
   actor.restLeft=Free(true);actor.restRight=Free(false);
  }
  for(int i=0;i<st.doors.Length;i++)st.doors[i].houseId=WishList.HouseId(st.streetId,i);
 }
 static void City(){
  const string independent=Root+"Private/IndependentCity/NewYorkAtlas1.jpg";
  if(!AssetDatabase.LoadAssetAtPath<Texture2D>(independent))throw new Exception("Restore the verified private independent inputs first. This rebuild never extracts from the imported city.");
  foreach(string guid in AssetDatabase.FindAssets("t:Material",new[]{Root+"Generated"})){var m=AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));if(AssetDatabase.GetAssetPath(m.mainTexture).StartsWith("Assets/RequiredAssets/Environment City/",StringComparison.Ordinal))throw new Exception("Unresolved city dependency: "+m.name);}
 }
 static void ReceiverMotions(){
  var rows=new System.Collections.Generic.List<object>();
  foreach(string guid in AssetDatabase.FindAssets("t:AnimationClip",new[]{Root+"Generated"})){
   string path=AssetDatabase.GUIDToAssetPath(guid);var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);if(!clip||!clip.name.StartsWith("GS Neighbour",StringComparison.Ordinal))continue;
   foreach(string side in new[]{"Left","Right"}){var binding=EditorCurveBinding.FloatCurve("",typeof(Animator),side+" Shoulder Front-Back");var before=AnimationUtility.GetEditorCurve(clip,binding);rows.Add(new{path,guid,property=binding.propertyName,before=before?.keys.Select(k=>new{time=k.time,value=k.value}),after=0f});AnimationUtility.SetEditorCurve(clip,binding,AnimationCurve.Constant(0,clip.length,0));}
   EditorUtility.SetDirty(clip);AssetDatabase.SaveAssetIfDirty(clip);
  }
  const string report="docs/GiftStreet/RunnerAndDeliveryV2/RECEIVER_MOTION_FIT.json";if(!File.Exists(report))File.WriteAllText(report,Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));if(rows.Count!=18)throw new Exception("Expected nine existing receiver clips; preserve their GUIDs and other curves");
 }
 static void First(){var p=Root+"Resources/GiftStreet/Street.prefab";if(!AssetDatabase.LoadAssetAtPath<GameObject>(p)&&!AssetDatabase.CopyAsset(Root+"Private/IndependentCity/BaseStreet.prefab",p))throw new Exception("Restore the independent base street from the private archive");var go=PrefabUtility.LoadPrefabContents(p);try{var st=go.GetComponent<GiftStage>();st.streetId=WishList.FirstStreet;Contacts(st);var problem=st.Problem();if(problem!=null)throw new Exception(problem);PrefabUtility.SaveAsPrefabAsset(go,p);}finally{PrefabUtility.UnloadPrefabContents(go);}}
 static void Second(){
  string dest=Root+"Resources/GiftStreet/LanternLane.prefab";if(!AssetDatabase.LoadAssetAtPath<GameObject>(dest)&&!AssetDatabase.CopyAsset(Root+"Resources/GiftStreet/Street.prefab",dest))throw new Exception("Second stage copy failed");
  var go=PrefabUtility.LoadPrefabContents(dest);try{
   var st=go.GetComponent<GiftStage>();st.streetId=WishList.SecondStreet;go.name="Lantern Lane";string[] names={"THE WILSONS","THE MEHTAS","THE ACOSTAS","THE LEE FAMILY","THE ADEYEMIS","THE NGUYENS","THE HASSANS","THE COOPERS","THE SANTOS FAMILY","THE IVANOVS"};
   for(int i=0;i<10;i++){var d=st.doors[i];d.transform.SetPositionAndRotation(i<5?new Vector3(i*7.3f,0,0):new Vector3(40,0,8+(i-5)*7.3f),Quaternion.Euler(0,i<5?0:-90,0));d.family=names[i];d.name=names[i];d.resident=(i*3+2)%8;d.reaction=(i*2+1)%5;d.houseId=WishList.HouseId(st.streetId,i);}
   var fitted=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Resources/GiftStreet/Street.prefab").GetComponent<GiftStage>();
   foreach(var d in st.doors){int resident=d.resident;var reference=fitted.doors[resident];var previousGift=fitted.packages[(int)WishList.At(0,resident)];var nextGift=st.packages[(int)WishList.At(1,d.index)];float palm=reference.exchange.localPosition.y+previousGift.residentLeft.localPosition.y;var pos=d.exchange.localPosition;pos.y=palm-nextGift.residentLeft.localPosition.y;d.exchange.localPosition=pos;}
   for(int i=0;i<10;i++){var d=st.doors[i];if(i>0){var prev=st.doors[i-1];var local=d.transform.InverseTransformPoint(prev.faceDoor.position);d.path[0].position=prev.faceDoor.position;d.path[1].position=prev.faceDoor.position+prev.transform.rotation*new Vector3(.6f,0,-1.2f);d.path[2].position=d.transform.TransformPoint(new Vector3(local.x+1.1f,0,-1.86f));d.path[3].position=d.transform.TransformPoint(new Vector3(local.x+1.7f,0,-2.016f));d.path[4].position=d.transform.TransformPoint(new Vector3(-1.143f,0,-2.013f));if(i==5){d.path[2].position=new Vector3(35,0,-2.2f);d.path[3].position=new Vector3(42,0,-2.2f);d.path[4].position=new Vector3(42,0,6.5f);}}}
   foreach(string n in new[]{"Packed road","Pavement","Snow bank"}){var original=go.transform.Find(n);var existing=go.transform.Find("Lane "+n);if(existing)Object.DestroyImmediate(existing.gameObject);var t=Object.Instantiate(original,go.transform);t.name="Lane "+n;t.localRotation=Quaternion.Euler(0,-90,0);t.localPosition=new Vector3(n=="Packed road"?49:n=="Pavement"?40.37f:44.58f,original.localPosition.y,22);var s=t.localScale;s.x=64;t.localScale=s;}
   var square=go.transform.Find("Lantern square");if(square)Object.DestroyImmediate(square.gameObject);square=new GameObject("Lantern square").transform;square.SetParent(go.transform,false);
   var paving=Object.Instantiate(go.transform.Find("Pavement"),square);paving.name="Snowy square";paving.localPosition=new Vector3(37,-.07f,0);paving.localScale=new Vector3(19,.14f,18);
   var lantern=st.doors[0].GetComponentsInChildren<Transform>(true).First(t=>t.name=="lantern_decorated");for(int i=0;i<8;i++){var l=Object.Instantiate(lantern,square);l.name="Square lantern "+(i+1);float a=i*Mathf.PI/4;l.position=new Vector3(36+7*Mathf.Cos(a),0,-2+6*Mathf.Sin(a));l.localRotation=Quaternion.Euler(0,180,0);}
   var tree=go.transform.Find("Community tree");tree.position=new Vector3(47,0,43);var twin=tree.Find("Twin evergreen");if(twin)Object.DestroyImmediate(twin.gameObject);var t2=Object.Instantiate(st.winterTree.transform,tree);t2.name="Twin evergreen";t2.localPosition=new Vector3(-3.5f,0,1.2f);t2.localScale*=.67f;
   // The new lane looks from its road, clear of the foreground porch roofs.
   // Retreat along that view instead of moving sideways past the tree pair.
   var panoramaStart=new Vector3(58,5,25.17f);
   st.panorama.transform.SetPositionAndRotation(panoramaStart,Quaternion.LookRotation(new Vector3(45.5f,3.2f,43.5f)-panoramaStart));
   st.finaleDolly=new Vector3(.6f,.31f,-.88f);
   // The source road image is an atlas with black gutters. Tile its stone strip along
   // the new lane, keeping U inside the real road island; preserve all source bytes.
   var laneRoad=go.transform.Find("Lane Packed road");
   string roadMatPath=Root+"Generated/GS Lane Frost.mat",roadMeshPath=Root+"Generated/Lane road UV.asset";
   var roadMat=AssetDatabase.LoadAssetAtPath<Material>(roadMatPath);
   if(!roadMat){roadMat=new Material(laneRoad.GetComponent<MeshRenderer>().sharedMaterial);AssetDatabase.CreateAsset(roadMat,roadMatPath);}
   roadMat.mainTextureScale=Vector2.one;roadMat.mainTextureOffset=Vector2.zero;EditorUtility.SetDirty(roadMat);AssetDatabase.SaveAssetIfDirty(roadMat);laneRoad.GetComponent<MeshRenderer>().sharedMaterial=roadMat;
   var roadMesh=AssetDatabase.LoadAssetAtPath<Mesh>(roadMeshPath);
   if(!roadMesh){roadMesh=Object.Instantiate(laneRoad.GetComponent<MeshFilter>().sharedMesh);roadMesh.name="Lane road UV";AssetDatabase.CreateAsset(roadMesh,roadMeshPath);}
   roadMesh.uv=roadMesh.vertices.Select(v=>new Vector2(.16f+.68f*(v.z+.5f),(v.x+.5f)*64f/12f)).ToArray();EditorUtility.SetDirty(roadMesh);AssetDatabase.SaveAssetIfDirty(roadMesh);laneRoad.GetComponent<MeshFilter>().sharedMesh=roadMesh;
   // Keep the complete baked geometry, but outside the new corner's actor/camera corridor.
   // The original placement occluded house 5 with the rotated block and house 6 with the straight block.
   var blocks=go.transform.Cast<Transform>().Where(x=>x.name.StartsWith("East block")).ToArray();if(blocks.Length>=3){blocks[0].SetPositionAndRotation(new Vector3(-40,0,0),Quaternion.identity);blocks[1].SetPositionAndRotation(new Vector3(34,0,28),Quaternion.Euler(0,-90,0));blocks[2].SetPositionAndRotation(new Vector3(34,0,77.1f),Quaternion.Euler(0,-90,0));}
   Contacts(st);var why=st.Problem();if(why!=null)throw new Exception("Lantern Lane: "+why);PrefabUtility.SaveAsPrefabAsset(go,dest);
  }finally{PrefabUtility.UnloadPrefabContents(go);}
 }
 public static string RebuildSecond(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit Mode required");City();Second();AssetDatabase.SaveAssets();return "Rebuilt only Lantern Lane with complete backing blocks clear of the corner; first street, game camera and saved UI unchanged";}
 public static string Run(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Save native assets in Edit Mode");City();ReceiverMotions();First();Second();Home();var permit=AssetDatabase.LoadAssetAtPath<GiftPermit>(Root+"Resources/GiftStreet/Permit.asset");permit.streets=new[]{WishList.FirstStreet,WishList.SecondStreet};permit.approved=true;EditorUtility.SetDirty(permit);AssetDatabase.SaveAssetIfDirty(permit);AssetDatabase.SaveAssets();return "Saved Home/manual progress UI, two independent ten-house stages and independent atlas";}
 public static string CaptureIndependentInputs(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit required");string target=Root+"Private/IndependentCity/BaseStreet.prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(target))throw new Exception("Independent seed already exists; preserve it");if(!AssetDatabase.CopyAsset(Root+"Resources/GiftStreet/Street.prefab",target))throw new Exception("Independent input capture failed");return "Independent fitted base street saved with a new GUID";}
}
