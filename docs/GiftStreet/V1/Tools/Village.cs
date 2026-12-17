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
using Unity.Cinemachine;
using UnityEditor.Animations;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

public static class Village
{
 const string Root="Assets/SantaGiftStreet/", Source=Root+"Private/", Gen=Root+"Generated/";
 const string Street=Root+"Resources/GiftStreet/Street.prefab";
 const string City="Assets/RequiredAssets/Environment City/";
 const string Art=Root+"Art/";
 static GiftStage stage;
 static Material holiday, palette,shadow,gold,flurry,bloom;
 static Shader lit;
 static Vector3 V(float x,float y=0,float z=0)=>new Vector3(x,y,z);
 static T Asset<T>(string p) where T:Object => AssetDatabase.LoadAssetAtPath<T>(p) ?? throw new Exception("Missing "+p);
 static T Save<T>(T a,string path) where T:Object
 {
    var prev=AssetDatabase.LoadAssetAtPath<T>(Gen+path);
    if(!prev){AssetDatabase.CreateAsset(a,Gen+path);return a;}
    EditorUtility.CopySerialized(a,prev);AssetDatabase.SaveAssetIfDirty(prev);Object.DestroyImmediate(a);
    return prev;
 }
 static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
 static Dictionary<string,Material> mats=new Dictionary<string,Material>();
 static Material M(string name,string hex,Texture tex=null,float glow=0,bool radial=false)
 {
   if(mats.TryGetValue(name,out var exist))return exist;
   var m=new Material(radial?Asset<Shader>(Root+"Glow.shader"):lit){name="GS "+name,color=C(hex),enableInstancing=!radial};
   if(!radial){m.SetFloat("_Glow",glow);if(tex)m.mainTexture=tex;}
   return mats[name]=Save(m,"GS "+name+".mat");
 }
 static Transform At(Transform parent, string name, Vector3 p=default,float yaw=0)
 {
    var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=p;t.localRotation=Quaternion.Euler(0,yaw,0);return t;
 }
 static Transform Shape(Transform root,string name,Vector3 p,Vector3 size,Material mat,PrimitiveType kind=PrimitiveType.Cube)
 {
    var go=GameObject.CreatePrimitive(kind);go.name=name;var t=go.transform;
    Object.DestroyImmediate(go.GetComponent<Collider>());var r=go.GetComponent<Renderer>();r.sharedMaterial=mat;
    t.SetParent(root,false);t.localPosition=p;t.localScale=size;return t;
 }
 static Transform Ball(Transform r,string name,Vector3 p,Vector3 size,Material m)=>Shape(r,name,p,size,m,PrimitiveType.Sphere);
 static Transform AssetModel(Transform root,string asset,Vector3 pos,float scale=1,float yaw=180,bool kit=false)
 {
    var file=(kit?Art:Source)+asset+".fbx";
    var go=Object.Instantiate(Asset<GameObject>(file),root,false);go.name=asset;
    go.transform.localPosition=pos;go.transform.localRotation=Quaternion.Euler(0,yaw,0)*go.transform.localRotation;
    go.transform.localScale*=scale;
    foreach(var r in go.GetComponentsInChildren<Renderer>())r.sharedMaterials=r.sharedMaterials.Select(m=>kit?palette:m&&m.name.Contains("glow")?M("Holiday bulbs","FFFFFF",holiday.mainTexture,.65f):holiday).ToArray();
    return go.transform;
 }
 static Transform Contact(Transform root, float x,float z,float w,float depth)
 {
    var t=Shape(root,"Contact",V(x,.012f,z),V(w,depth,1),shadow,PrimitiveType.Quad);
    t.localEulerAngles=V(90);return t;
 }
 static void Materials()
 {
    const string local="Assets/Runner/Shaders/SantaSurface.cginc";
    string shaderPath=Gen+"GS Portrait.shader";
    if(File.Exists(local)){
      File.WriteAllText(shaderPath,File.ReadAllText(Root+"Winter.shader").Replace("GiftStreet/Winter","GiftStreet/LocalPortrait")
        .Replace("// GIFT_LOCAL_INCLUDE","#include \""+local+"\""));
      AssetDatabase.ImportAsset(shaderPath,ImportAssetOptions.ForceSynchronousImport);
    }
    lit=Asset<Shader>(Root+"Winter.shader");
    holiday=M("Kay","FFFFFF",Asset<Texture2D>(Source+"holiday_bits_texture.png"));
    palette=M("NorthStar","FFFFFF",Asset<Texture2D>(Art+"GiftSwatches.png"));
    gold=M("Light","FFD05D",null,.65f);shadow=M("Shadow","0B1345BA",null,0,true);
    bloom=M("Halo","FFB44666",null,0,true);flurry=M("Snowflakes","FFFFFFE3",null,0,true);
 }
 static void CityBlock(Transform root)
 {
    // Survey of Mesh 9. Keep the recessed shop and the two flanking brownstones.
    var city=Asset<GameObject>(City+"Animation/new york city.prefab");
    var filter=city.GetComponentsInChildren<MeshFilter>(true).Single(f=>f.sharedMesh&&f.sharedMesh.name.EndsWith(")_9"));
    var src=filter.sharedMesh;var vertices=src.vertices.Select(p=>filter.transform.TransformPoint(p)).ToArray();
    var idx=src.triangles;var uv=src.uv;
    var points=new List<Vector3>();var uvs=new List<Vector2>();var map=new Dictionary<int,int>();var indices=new List<int>();
    for(int i=0;i<idx.Length;i+=3){
      Vector3 c=(vertices[idx[i]]+vertices[idx[i+1]]+vertices[idx[i+2]])/3f;
      if(c.x< -197.79f || c.x> -71.26f || c.z<377.7f || c.z>408f || c.y < -25.14f)continue;
      for(int j=i;j<i+3;j++){
       int id=idx[j]; if(!map.TryGetValue(id,out int k)){
        map[id]=k=points.Count;Vector3 v=vertices[id];
        points.Add((v-V(-188.5f,-25.11f,379.49f))*.61f+V(0,0,2.66f));uvs.Add(uv[id]);}
       indices.Add(k);}
    }
    if(indices.Count<36)throw new Exception("Block survey changed");
    var mesh=new Mesh{name="GS East block"};mesh.SetVertices(points);mesh.SetUVs(0,uvs);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();
    var block=At(root,"East block",Vector3.zero);block.gameObject.AddComponent<MeshFilter>().sharedMesh=Save(mesh,"East block.asset");
    block.gameObject.AddComponent<MeshRenderer>().sharedMaterial=M("Sandstone","D2DCFF",Asset<Texture2D>(City+"Mesh2/Materials/updated/NewYorkAtlas1.jpg"));
    foreach(int end in new[]{-1,1}){var bg=Object.Instantiate(block,root,false);bg.localPosition=V(77.1f*end);}
    var road=M("Frost","889ED0",Asset<Texture2D>("Assets/Art/Themes/SantaSnow/Textures/RoadAndPavement/Road(1)_Snow.png"));
    road.mainTextureScale=new Vector2(16,2);EditorUtility.SetDirty(road);AssetDatabase.SaveAssetIfDirty(road);
    Shape(root,"Packed road",V(33,-.117f,-10),V(210,.12f,16),road);
    Shape(root,"Pavement",V(33,-.07f,-.37f),V(210,.14f,8.7f),M("Ice","C8DEFC"));
    Shape(root,"Snow bank",V(33,.027f,-4.58f),V(210,.14f,.4f),M("Snow","F3FAFF"));
    for(int j=-14;j<105;j+=2)
      Shape(root,"Paver joint",V(j,.001f,-2.17f),V(.012f,.002f,4.4f),M("Grout","AFBDD9"));
 }
 static ParticleSystem Effect(Transform p,Vector3 pos,bool continuous,bool big=false)
 {
    var g=At(p,continuous?"Snow":"Sparks",pos);var ps=g.gameObject.AddComponent<ParticleSystem>();
    var main=ps.main;main.loop=continuous;main.playOnAwake=continuous;main.prewarm=continuous;main.useUnscaledTime=true;
    main.duration=continuous?5:1.35f;main.startSpeed=continuous?0:big?3.2f:.86f;main.startSize=new ParticleSystem.MinMaxCurve(continuous?.018f:.048f,continuous?.072f:.144f);
    main.startColor=continuous?Color.white:C("FFDA58");main.startLifetime=continuous?4.8f:1.45f;
    main.gravityModifier=continuous?.05f:.085f;main.simulationSpace=ParticleSystemSimulationSpace.World;
    var shape=ps.shape;shape.shapeType=continuous?ParticleSystemShapeType.Box:ParticleSystemShapeType.Sphere;
    shape.radius=big?1.9f:.54f;if(continuous)shape.scale=V(10,1,6);
    var em=ps.emission;em.rateOverTime=continuous?53:0;
    if(!continuous) em.SetBursts(new[]{new ParticleSystem.Burst(0,(short)(big?180:28))});
    var sz=ps.sizeOverLifetime;sz.enabled=true;sz.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));
    ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=flurry;return ps;
 }

 static AnimationClip Clip(string file,string suffix="")=>AssetDatabase.LoadAllAssetsAtPath(file+".fbx")
   .OfType<AnimationClip>().First(c=>!c.name.StartsWith("__")&&c.name.EndsWith(suffix,StringComparison.Ordinal));
 static AnimationClip Motion(AnimationClip src,string name,string role)
 {
    var c=Object.Instantiate(src);c.name="GS "+role+name;
    var settings=AnimationUtility.GetAnimationClipSettings(c);
    settings.loopTime=name=="Walk"||name=="Idle";AnimationUtility.SetAnimationClipSettings(c,settings);
    void Curve(string key,params float[] v){
       var keys=v.Select((a,i)=>new Keyframe(c.length*i/(v.Length-1),a)).ToArray();
       AnimationUtility.SetEditorCurve(c,EditorCurveBinding.FloatCurve("",typeof(Animator),key),new AnimationCurve(keys));
    }
    switch(name){
     case "Step": break;
     case "Back":
       foreach(var bind in AnimationUtility.GetCurveBindings(c)){
          var curve=AnimationUtility.GetEditorCurve(c,bind);
          curve.keys=curve.keys.Reverse().Select(k=>new Keyframe(c.length-k.time,k.value,-k.outTangent,-k.inTangent)).ToArray();
          AnimationUtility.SetEditorCurve(c,bind,curve);}
       break;
     case "Knock":
       Curve("Right Arm Front-Back",.15f,.57f,.54f,.42f,0);
       Curve("Right Forearm Stretch",-.12f,-.54f,-.39f,-.52f,-.14f);
       Curve("Spine Front-Back",0,.11f,.08f,0);
       foreach(var finger in new[]{"Index","Middle","Ring","Little"})
        for(int j=1;j<=3;j++)Curve("RightHand."+finger+"."+j+" Stretched",.1f,-.89f,-.87f,.09f);
       break;
     case "Give":case "Receive":
       Curve("Chest Front-Back",0,.13f,.17f,.1f);
       Curve("Left Shoulder Front-Back",0,.18f,.13f);
       Curve("Right Shoulder Front-Back",0,.18f,.13f);
       Curve("Head Nod Down-Up",0,-.19f,0);break;
     case "Delight":
       Curve("Chest Front-Back",0,-.23f,.12f,-.14f,.04f);
       Curve("Head Tilt Left-Right",0,.27f,-.15f,.11f,0);
       Curve("Right Shoulder Down-Up",0,.4f,-.1f,.2f,0);
       Curve("Left Shoulder Down-Up",0,.4f,-.1f,.2f,0);break;
     case "Nod":Curve("Head Nod Down-Up",0,-.56f,.11f,-.42f,0);Curve("Chest Front-Back",0,.17f,0,.13f,0);break;
     case "Surprise":Curve("Chest Front-Back",0,-.31f,-.23f,0,.06f);Curve("Head Nod Down-Up",0,.44f,.24f,-.23f,0);break;
     case "Happy":Curve("Spine Left-Right",0,.25f,-.22f,.18f,0);Curve("Head Tilt Left-Right",0,-.28f,.25f,-.23f,0);break;
     case "ThankYou":Curve("Spine Front-Back",0,.34f,.2f,0);Curve("Head Nod Down-Up",0,-.46f,-.27f,0);break;
     case "Wave":
       Curve("Right Arm Down-Up",-.4f,.23f,.25f,.28f,.18f,-.44f);
       Curve("Right Arm Front-Back",0,.17f,.16f,.2f,.16f,.03f);
       Curve("Right Arm Twist In-Out",0,.68f,.75f,.64f,.59f,0);
       Curve("Right Forearm Stretch",0,-.44f,-.36f,-.53f,-.34f,0);
       Curve("Right Hand In-Out",0,.43f,-.53f,.47f,-.47f,.42f,-.31f,0);
       Curve("Chest Twist Left-Right",0,-.14f,0);break;
    }
    return Save(c,c.name+".anim");
 }
 static AnimatorController Controller(bool santa)
 {
    string role=santa?"Santa":"Neighbour";var file=Gen+role+".controller";
    string source=Source+"UAL1_Standard";
    var idle=santa?Clip("Assets/SantaUI/Animation/Happy Idle"):Clip(source,"|Idle_Loop");
    var walk=santa?Clip("Assets/SantaUI/Animation/Walking"):Clip(source,"|Walk_Loop");
    var motions=new Dictionary<string,AnimationClip>();
    foreach(string name in (santa?"Idle Walk Knock Give Wave":"Idle Step Receive Delight Nod Surprise Happy ThankYou Back").Split(' '))
       motions.Add(name,Motion(name=="Walk"||name=="Step"||name=="Back"?walk:idle,name,role));
    var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(file);
    if(!ctrl)ctrl=GiftControllerBuilder.Create(file,santa,motions);
    foreach(var node in ctrl.layers[0].stateMachine.states){
       var s=node.state;s.iKOnFeet=true;s.motion=motions[s.name];s.speed=s.name=="Walk"?stage.walkSpeed*walk.length/stage.stride:s.name=="Step"?1.24f:s.name=="Back"?1.15f:1;
       EditorUtility.SetDirty(s);
    }
    EditorUtility.SetDirty(ctrl);AssetDatabase.SaveAssetIfDirty(ctrl);return ctrl;
 }
 static GiftActor Father(Transform root,AnimatorController ctrl)
 {
    var prefab=Asset<GameObject>("Assets/Runner/Characters/Santa/Player(1).prefab");
    var t=At(root,"Santa");var visual=Object.Instantiate(prefab.transform.Find("SantaVisual"),t,false);visual.name="SantaVisual";
    foreach(var r in visual.GetComponentsInChildren<Renderer>(true))
        if(!(r is SkinnedMeshRenderer))Object.DestroyImmediate(r);
    foreach(var f in visual.GetComponentsInChildren<MeshFilter>(true))Object.DestroyImmediate(f);
    foreach(var comp in visual.GetComponentsInChildren<Component>(true).Reverse())
        if(!(comp is Transform||comp is Renderer||comp is MeshFilter))Object.DestroyImmediate(comp);
    var rig=t.gameObject.AddComponent<Animator>();rig.avatar=prefab.GetComponent<Animator>().avatar;rig.applyRootMotion=false;rig.runtimeAnimatorController=ctrl;
    var skin=visual.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(x=>x.name=="santa");
    foreach(var extra in visual.GetComponentsInChildren<SkinnedMeshRenderer>(true))if(extra!=skin)Object.DestroyImmediate(extra);
    var slots=skin.sharedMaterials;
    for(int i=0;i<slots.Length;i++){
       var original=slots[i];var m=new Material(Asset<Shader>(Gen+"GS Portrait.shader")){name="GS "+original.name,mainTexture=original.mainTexture};
       m.SetTexture("_SantaFolds",Resources.Load<Texture2D>("SantaFolds"));m.SetFloat("_Part",i+1);
       if(original.HasProperty("_BumpMap"))m.SetTexture("_BumpMap",original.GetTexture("_BumpMap"));
       if(original.HasProperty("_BumpScale"))m.SetFloat("_BumpScale",original.GetFloat("_BumpScale"));
       slots[i]=Save(m,m.name+".mat");
    }
    skin.sharedMaterials=slots;
    var actor=t.gameObject.AddComponent<GiftActor>();
    actor.carry=At(t,"Carry",V(-.075f,.803f,.223f));actor.wristRotation=.45f;
    stage.waveHand=At(t,"Goodbye",V(.22f,1.14f,.18f),8);
    var chest=rig.GetBoneTransform(HumanBodyBones.Chest);
    stage.sack=At(t,"Sack socket",V(-.055f,.54f,-.205f));
    stage.sack.localEulerAngles=V(-5,0,9);stage.sack.SetParent(chest,true);
    AssetModel(stage.sack,"NorthStarSack",Vector3.zero,.702f,0,true);
    var strap=Shape(stage.sack,"Leather strap",V(.01f,.407f,.153f),V(.052f,.028f,.326f),M("Leather","59322D"));
    strap.localEulerAngles=V(-19,0,0);
    Contact(t,0,0,1.17f,.74f);
    t.localScale=Vector3.one*1.38f;
    return actor;
 }
 static string[] coats={"076268","714196","244474","B44140","665283","11616E","2C6652","BE5D20"};
 static string[] trim={"F9B53C","F4CFE1","F6E1B9","FEA337","EF7161","D4E69A","F3CE68","5A263D"};
 static float[] sizes={1.00f,.944f,1.045f,1.02f,.963f,1.034f,.99f,.973f};
 static GiftActor Neighbour(Transform root,int index,AnimatorController ctrl)
 {
    bool female=index%2==1;string gender=female?"Female":"Male";
    var t=Object.Instantiate(Asset<GameObject>(Source+"Superhero_"+gender+"_FullBody.fbx"),root,false).transform;
    t.name="Neighbour "+(index+1);t.localPosition=Vector3.zero;t.localRotation=Quaternion.identity;
    var rig=t.GetComponent<Animator>();var head=rig.GetBoneTransform(HumanBodyBones.Head);
    var coat=M("Coat"+index,coats[index]);var scarf=M("Knit"+index,trim[index]);
    string tex=female?(index==1||index==5?"Light_BaseColor":"Dark_BaseColor"):index==2||index==6?"Dark":"Ligh";
    Texture2D Map(string a)=>Asset<Texture2D>(Source+"T_"+a+".png");
    var skin=M(gender+tex,"FFFFFF",Map("Superhero_"+gender+"_"+tex));
    var hair=M("Hair"+index,new[]{"85462F","FFF2D1","373047","312731","B6B7C2","DE996C","463041","622F21"}[index],Map("Hair_"+(female?"2":"1")+"_BaseColor"));
    foreach(var r in t.GetComponentsInChildren<SkinnedMeshRenderer>()){
       if(r.name=="Eyes"){r.sharedMaterial=M("Iris","FFFFFF",Map("Eye_Brown"));continue;}
       if(r.name=="Eyebrows"){r.sharedMaterial=hair;continue;}
       string path=Gen+gender+" Winter.asset";
       Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
       if(index<2 || !mesh){
          mesh=Object.Instantiate(r.sharedMesh);mesh.name=gender+" Winter";
          var bake=new Mesh();r.BakeMesh(bake);var rest=bake.vertices.Select(v=>t.InverseTransformPoint(r.transform.TransformPoint(v))).ToArray();Object.DestroyImmediate(bake);
          var tr=mesh.triangles;var vs=mesh.vertices;var ns=mesh.normals;
          var groups=Enumerable.Range(0,6).Select(i=>new List<int>()).ToArray();
          int Zone(Vector3 p){
             float x=Abs(p.x),y=p.y;
             if(x<.134f && y>(female?1.499f:1.539f))return 0;
             if(x>(female?.63f:.69f))return 5;
             if(x>(female?.56f:.62f))return 4;
             if(y<.229f)return 3;
             if(y<.825f)return 2;
             if(y<.885f||y>1.51f||Abs(y-1.196f)<.031f)return 4;
             return 1;
          }
          for(int i=0;i<tr.Length;i+=3){
             int k=Zone((rest[tr[i]]+rest[tr[i+1]]+rest[tr[i+2]])/3);
             for(int j=0;j<3;j++)groups[k].Add(tr[i+j]);}
          for(int i=0;i<vs.Length;i++){
             var p=rest[i];int zone=Zone(p);
             float pad=zone==0||p.y<.024f?0:zone==5?.003f:zone==3?.013f:zone==2?.021f:.028f;
             vs[i]+=ns[i]*pad;
          }
          mesh.vertices=vs;mesh.uv2=rest.Select(v=>new Vector2(v.x,v.y)).ToArray();mesh.subMeshCount=6;for(int j=0;j<6;j++)mesh.SetTriangles(groups[j],j);
          mesh.RecalculateBounds();mesh=Save(mesh,gender+" Winter.asset");
       }
       var jumper=M("Sweater"+index,coats[index]);jumper.SetFloat("_Part",female?-2:-1);jumper.SetColor("_Trim",C(trim[index]));EditorUtility.SetDirty(jumper);AssetDatabase.SaveAssetIfDirty(jumper);
       r.sharedMesh=mesh;r.sharedMaterials=new[]{skin,jumper,jumper,jumper,jumper,jumper};
    }
    void Hair(string name){
      var h=AssetModel(t,"Hair_"+name,Vector3.zero);
      foreach(var r in h.GetComponentsInChildren<Renderer>())r.sharedMaterial=hair;
      h.SetParent(head,true);}
    Hair(new[]{"SimpleParted","Buns","Buzzed","Long","SimpleParted","BuzzedFemale","Buzzed","Buns"}[index]);
    if(index==0||index==4)Hair("Beard");
    var neck=rig.GetBoneTransform(HumanBodyBones.Neck);
    Ball(t,"Collar",V(0,female?1.49f:1.523f,.013f),V(.305f,.098f,.266f),scarf).SetParent(neck,true);
    var a=t.gameObject.AddComponent<GiftActor>();a.wristRotation=.45f;
    var cap=At(t,"Pom hat",V(0,female?1.751f:1.794f,.013f));
    Ball(cap,"Wool",Vector3.zero,V(.209f,.195f,.229f),coat);
    Ball(cap,"Rib",V(0,-.04f),V(.223f,.073f,.246f),scarf);
    Ball(cap,"Pom",V(0,.102f),Vector3.one*.073f,scarf);
    cap.SetParent(head,true);cap.gameObject.SetActive(index==2||index==5||index==6);
    if(index<2)a.alternate=cap.gameObject;
    a.carry=At(t,"Carry",V(0,1.149f,.291f),180);
    Contact(t,0,0,1.32f,.78f);
    rig.applyRootMotion=false;rig.runtimeAnimatorController=ctrl;
    t.localScale=Vector3.one*sizes[index];t.gameObject.SetActive(false);
    return a;
 }

 static GiftParcel PresentModel(Transform root,int i)
 {
    var t=At(root,((Present)i).ToString());
    var obj=AssetModel(t,new[]{"NorthStarParcel","present_B_green","present_A_blue","present_D_white","present_C_red","present_E_yellow"}[i],Vector3.zero,1,180,i==0);
    var r=obj.GetComponentInChildren<Renderer>();
    float w=new[]{.338f,.312f,.358f,.338f,.372f,.391f}[i], h=new[]{.308f,.393f,.267f,.314f,.249f,.226f}[i];
    var size=r.bounds.size;
    obj.localScale=Vector3.Scale(obj.localScale,V(w/size.x,h/size.y,.26f/size.z));obj.position-=r.bounds.center-t.position;
    Shape(t,"Gift card",V(w*.48f,.027f,-.028f),V(.014f,.117f,.177f),M("Card","FFF1CA")).localEulerAngles=V(15);
    var tag=At(t,"Wish",V(w*.52f,.022f,-.02f));
    if(i==0)AssetModel(tag,"cookie",V(.017f),.183f,0).localEulerAngles=V(0,0,-90);
    if(i==1)for(int j=-1;j<=1;j++)Ball(tag,"Bear",V(0,Abs(j)*.03f,j*.035f),Vector3.one*(j==0?.078f:.039f),M("Bear","C47837"));
    if(i==3)AssetModel(tag,"football",Vector3.zero,.164f);
    if(i==4)AssetModel(tag,"train_locomotive",V(0,-.044f),.156f);
    if(i==2||i==5){
       for(int j=-1;j<=1;j+=2)Ball(tag,"Wheel",V(0,-.018f,j*.046f),V(.021f,.046f,.046f),M("Tyre","152534"));
       Shape(tag,"Frame",V(0,.004f),V(.022f,i==2?.042f:.013f,.125f),M("Wish","E43824"));
       Shape(tag,"Handle",V(0,.025f,i==5?.048f:0),V(.018f,i==2?.025f:.062f,i==2?.065f:.012f),M("Wish","E43824"));
    }
    var p=t.gameObject.AddComponent<GiftParcel>();
    p.santaLeft=At(t,"Left Santa",V(-w*.48f,-h*.28f,-.084f),30);
    p.santaRight=At(t,"Right Santa",V(w*.48f,-h*.28f,-.084f),-30);
    p.residentLeft=At(t,"Left guest",V(w*.48f,-h*.22f,.088f),206);
    p.residentRight=At(t,"Right guest",V(-w*.48f,-h*.22f,.088f),154);
    t.gameObject.SetActive(false);return p;
 }
 static GameObject Shot(Transform parent,string name,Vector3 pos,Vector3 target,float fov)
 {
    var t=At(parent,name,pos);t.LookAt(parent.TransformPoint(target));
    t.gameObject.SetActive(false);var cam=t.gameObject.AddComponent<CinemachineCamera>();cam.Lens.FieldOfView=fov;
    cam.Lens.NearClipPlane=.035f;cam.Lens.FarClipPlane=116;return t.gameObject;
 }
 static float[] street={0,7.14f,14.8f,22.31f,29.55f,36.17f,43.43f,50.82f,58.12f,65.31f};
 static float[] setback={0,.22f,-.08f,.12f,-.16f,.19f,.08f,-.12f,.21f,.11f};
 static GiftDoor Porch(Transform root,int i)
 {
    string family=new[]{"THE PATELS","THE OKAFORS","THE CHENS","THE RIVERAS","THE KHANS","THE BELL FAMILY","THE AHMEDS","THE SILVAS","THE PARKS","THE MORENOS"}[i];
    var t=At(root,family,V(street[i],0,setback[i]));
    var d=t.gameObject.AddComponent<GiftDoor>();d.index=i;d.family=family;
    d.reaction=new[]{0,2,3,1,4,3,0,4,2,1}[i];d.resident=i%8;
    var house=At(t,"Winter vestibule");
    var body=M("Front"+i,new[]{"783540","2C6174","AF5941","536077","407372","70465D","356490","96503B","40556D","7A3D40"}[i]);
    var snow=M("Snow","F3FAFF");var wood=M("Wood","422439");
    var light=M("Honey","FFA84D",null,.34f);
    var festive=At(t,"Lights and garlands");d.festive=festive.gameObject;
    for(int sign=-1;sign<=1;sign+=2){
      Shape(house,"Return",V(.75f*sign,1.34f,1.24f),V(.13f,2.68f,2.45f),M("Flame","D48044"));
      Shape(house,"Bay",V(1.89f*sign,1.34f,1.96f),V(2.36f,2.68f,3.85f),body);
      Shape(house,"Stone base",V(1.9f*sign,.24f,0),V(2.41f,.48f,.19f),wood);
      var window=At(house,"Window",V(1.77f*sign,1.457f,-.014f));
      Shape(window,"Surround",Vector3.zero,V(1.45f,1.63f,.17f),wood);
      Shape(window,"Pane",V(0,0,-.1f),V(1.27f,1.46f,.06f),light);
      Shape(window,"Vertical",V(0,0,-.15f),V(.065f,1.49f,.058f),wood);
      Shape(window,"Transom",V(0,.13f,-.15f),V(1.36f,.063f,.057f),wood);
      Shape(window,"Ledge",V(0,-.8f,-.093f),V(1.61f,.105f,.31f),snow);
      Shape(window,"Corona",V(0,0,-.23f),V(2.2f,2.12f,1),bloom,PrimitiveType.Quad);
      AssetModel(festive,"wreath",V(1.76f*sign,1.55f,-.21f),.59f);
    }
    Shape(house,"Lintel",V(0,2.522f,.68f),V(1.62f,.336f,1.35f),body);
    Shape(house,"Interior",V(0,1.32f,1.98f),V(1.52f,2.65f,.085f),M("Hall","EC9E50"));
    Shape(house,"Interior panel",V(0,1.44f,1.91f),V(1.23f,1.87f,.034f),M("Hall light","FFCD85",null,.14f));
    Shape(house,"Carpet",V(0,.004f,.53f),V(1.28f,.008f,2.3f),M("Mat","8F2633"));
    Shape(house,"Canopy",V(0,2.69f,1.56f),V(6.43f,.18f,4.03f),wood);
    Shape(house,"Snow drift",V(0,2.82f,1.58f),V(6.49f,.15f,4.19f),snow);
    var frame=AssetModel(house,"WinterEntrance",Vector3.zero,1,180,true);
    var leaf=frame.GetComponentsInChildren<Renderer>().Single(r=>r.name=="WinterLeaf").transform;
    d.hinge=At(t,"Hinge",leaf.position-t.position);leaf.SetParent(d.hinge,true);
    frame.GetComponentsInChildren<Renderer>().Single(r=>r.name=="WinterLights").transform.SetParent(festive,true);
    for(int k=-10;k<=10;k++)
      Shape(festive,"Bulb",V(.295f*k,2.56f+.068f*Cos(k*.99f),-.423f),Vector3.one*.077f,k%3==0?M("Ruby","FF4656",null,.42f):gold);
    AssetModel(house,"mistletoe_A",V(.02f,2.64f,-.22f),.55f);
    AssetModel(house,"lantern_decorated",V(-2.82f,0,-.37f),.73f);
    Shape(house,"Lamplight",V(-2.82f,2.48f,-.64f),V(1.98f,1.98f,1),bloom,PrimitiveType.Quad);
    if(i%2==0)AssetModel(house,"christmas_tree_withoutLights",V(2.88f,0,-.16f),.55f);
    else AssetModel(house,i%4==1?"snowman_A":"snowman_B",V(2.88f,0,-.108f),.61f);
    AssetModel(festive,i%2==0?"bell_decorated":"candycane_small",V(-.92f,2.31f,-.23f),.42f);
    AssetModel(house,"snowball_pile",V(-2.47f,0,-.37f),.411f);
    d.sparkles=Effect(t,V(0,1.64f,-.3f),false);
    d.faceDoor=At(t,"Stand",V(0,0,-.531f));
    d.knockWrist=At(t,"Knuckles",V(.36f,1.38f,-.149f),180);
    d.behindDoor=At(t,"Inside",V(.054f,0,1.558f),180);
    d.greet=At(t,"Greet",V(-.025f,0,.244f),180);
    d.exchange=At(t,"Exchange",V(.004f,1.169f+(sizes[d.resident]-1)*.65f,-.133f));
    var path=At(t,"Pavement route");var list=new List<Transform>();
    float px=i==0?-6.44f:street[i-1]-street[i];
    if(i>0){list.Add(At(path,"Exit",V(px,0,setback[i-1]-setback[i]-.531f)));
       list.Add(At(path,"Turn",V(px+.37f,0,-1.34f)));list.Add(At(path,"Curve",V(px+1.085f,0,-1.856f)));}
    list.Add(At(path,"Walk",V(px+1.67f,0,-2.016f)));
    list.Add(At(path,"Approach",V(-1.143f,0,-2.013f)));
    list.Add(At(path,"Corner",V(-.517f,0,-1.777f)));
    list.Add(At(path,"Turn in",V(-.143f,0,-1.23f)));
    list.Add(d.faceDoor);d.path=list.ToArray();
    d.views=new[]{
      Shot(t,"Walk",V(1.8f,1.59f,-3.4f),V(0,.96f,-.44f),53),
      Shot(t,"Knock",V(1.494f,1.503f,-1.943f),V(0,1.25f,-.32f),56),
      Shot(t,"Exchange",V(2.056f,1.372f,-1.869f),V(.02f,1.06f,-.145f),56),
      Shot(t,"Thanks",V(.962f,1.56f,-1.87f),V(-.057f,1.32f,.135f),51),
      Shot(t,"Departure",V(.76f,1.63f,-4.35f),V(0,1.33f,0),59)};
    return d;
 }

 static string Build(int count)
 {
    if(EditorApplication.isPlayingOrWillChangePlaymode||Resources.Load<GiftPermit>(GiftPermit.Key)?.approved==true)
      throw new Exception("Author in Edit Mode with new reservations disabled");
    var previous=SceneManager.GetActiveScene();
    var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
    SceneManager.SetActiveScene(scene);
    try{
       foreach(var folder in new[]{"Generated","Resources","Resources/GiftStreet"}){
         string path=Root+folder;int j=path.LastIndexOf('/');
         if(!AssetDatabase.IsValidFolder(path))AssetDatabase.CreateFolder(path.Substring(0,j),path.Substring(j+1));}
       AssetDatabase.Refresh();
       var root=At(null,"Street");stage=root.gameObject.AddComponent<GiftStage>();stage.walkSpeed=1.48f;stage.stride=1.564f;
       Materials();
       var cam=At(root,"Street lens",V(2,1.3f,-3));
       stage.output=cam.gameObject.AddComponent<Camera>();stage.output.clearFlags=CameraClearFlags.SolidColor;
       stage.output.backgroundColor=C("738FD8");stage.output.nearClipPlane=.035f;stage.output.farClipPlane=116;
       stage.listener=cam.gameObject.AddComponent<AudioListener>();var brain=cam.gameObject.AddComponent<CinemachineBrain>();
       brain.DefaultBlend=new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut,.265f);brain.IgnoreTimeScale=true;
       AudioSource Sound(string n){var s=At(root,n).gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.spatialBlend=0;return s;}
       stage.effects=Sound("Street effects");stage.doorAudio=Sound("Three knocks");
       stage.knock=Asset<AudioClip>("Assets/RequiredAssets/237937__jankooiker__knock-on-door.wav");
       stage.contacts=V(.0649f,.2694f,.5039f);
       stage.footfall=Asset<AudioClip>(Root+"Footfall.wav");stage.doorSound=Asset<AudioClip>(Root+"Sounds/BrassLatch.wav");
       stage.bells=Asset<AudioClip>(Root+"Sounds/PorchGlow.wav");stage.flourish=Asset<AudioClip>(Root+"Sounds/StreetFinale.wav");
       stage.snowfall=Effect(root,V(0,4.8f),true).transform;
       CityBlock(root);
       var actors=At(root,"Cast");stage.santa=Father(actors,Controller(true));
       var neighbours=Controller(false);stage.residents=Enumerable.Range(0,count==1?1:8).Select(i=>Neighbour(actors,i,neighbours)).ToArray();
       var parcels=At(root,"Gifts");stage.packages=Enumerable.Range(0,count==1?1:6).Select(i=>PresentModel(parcels,i)).ToArray();
       var streetRoot=At(root,"Addresses");stage.doors=Enumerable.Range(0,count).Select(i=>Porch(streetRoot,i)).ToArray();
       var square=At(root,"Community tree",V(street[count-1]+4.92f,0,-1.1f));
       stage.winterTree=AssetModel(square,"christmas_tree_withoutLights",Vector3.zero,1.60f).gameObject;
       var lights=At(square,"Tree lighting");stage.treeLighting=lights.gameObject;
       AssetModel(lights,"christmas_tree_decorated",Vector3.zero,1.71f);
       stage.finaleBurst=Effect(lights,V(0,5,-1.42f),false,true);
       for(int j=0;j<38;j++){
          float radius=2.34f*(1-j/43f);
          Ball(lights,"Light",V(radius*Sin(j),1.44f+.145f*j,radius*Cos(j)),Vector3.one*.162f,gold);}
       stage.panorama=Shot(root,"Street panorama",V(street[count-1]-6,3.2f,-10.4f),V(street[count-1]+2,3,-1),51);
       foreach(var r in root.GetComponentsInChildren<Renderer>(true)){
          r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;}
       if(count>1&&stage.Problem()!=null)throw new Exception(stage.Problem());
       string target=count==1?Gen+"Pilot.prefab":Street;
       var saved=PrefabUtility.SaveAsPrefabAsset(root.gameObject,target);
       if(!saved)throw new Exception(target);
       return target+" / "+saved.GetComponentsInChildren<Transform>(true).Length+" transforms";
    }finally{
       mats.Clear();stage=null;holiday=palette=gold=flurry=shadow=bloom=null;lit=null;
       SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);
    }
 }
 public static string Pilot()=>Build(1);
 public static string Ten()=>Build(10);
}
