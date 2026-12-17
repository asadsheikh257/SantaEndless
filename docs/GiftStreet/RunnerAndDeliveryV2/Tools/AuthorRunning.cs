using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System;
using System.Linq;
using SantaEndlessRunner;
using Object=UnityEngine.Object;
public static class FUAuthorRunning {
 const string Folder="Assets/Runner/Characters/Santa/Athletic";
 static float Cyclic(float phase,float[] values){float p=Mathf.Repeat(phase,1)*values.Length;int i=Mathf.FloorToInt(p);return Mathf.Lerp(values[i],values[(i+1)%values.Length],Mathf.SmoothStep(0,1,p-i));}
 static AnimationCurve Curve(Func<float,float> f,float duration){var keys=Enumerable.Range(0,121).Select(i=>new Keyframe(i*duration/120,f(i/120f))).ToArray();var c=new AnimationCurve(keys){preWrapMode=WrapMode.Loop,postWrapMode=WrapMode.Loop};for(int i=0;i<c.length;i++)c.SmoothTangents(i,0);return c;}
 static void Set(AnimationClip c,string name,Func<float,float> f){AnimationUtility.SetEditorCurve(c,EditorCurveBinding.FloatCurve("",typeof(Animator),name),Curve(f,.6333334f));}
 static AnimationClip Clip(AnimationClip source,int index){
  var c=Object.Instantiate(source);c.name=new[]{"Santa_EasyRun_7","Santa_CruiseRun_12p5","Santa_FastRun_18"}[index];float effort=index*.5f;
  // Authored symmetric athletic key poses, sampled into native humanoid muscle curves.
  foreach(bool left in new[]{true,false}){
   string side=left?"Left":"Right";float offset=left?0:.5f;
   Func<float,float> leg=p=>Cyclic(p+offset,new[]{.32f,.18f,-.05f,-.21f,.03f,.55f,.72f,.59f})*(1+.16f*effort);
   Set(c,side+" Upper Leg Front-Back",leg);
   Set(c,side+" Upper Leg In-Out",p=>-.035f);
   Set(c,side+" Upper Leg Twist In-Out",p=>.01f);
   Set(c,side+" Lower Leg Stretch",p=>Cyclic(p+offset,new[]{.92f,.99f,.88f,.58f,-.20f-.18f*effort,-.48f-.15f*effort,.15f,.73f}));
   Set(c,side+" Lower Leg Twist In-Out",p=>0);
   Set(c,side+" Foot Up-Down",p=>Cyclic(p+offset,new[]{.08f,.04f,.02f,-.14f,-.18f,.12f,.25f,.15f}));
   Set(c,side+" Foot Twist In-Out",p=>0);
   Set(c,side+" Toes Up-Down",p=>.12f*Mathf.Max(0,1-Mathf.Abs((Mathf.Repeat(p+offset+.5f,1)-.5f)-.44f)/.055f));
   Set(c,side+" Arm Front-Back",p=>.12f-(leg(p)-.25f)*(1.0f+.10f*effort));
   Set(c,side+" Arm Down-Up",p=>-.55f+.04f*Mathf.Cos((p+offset)*2*Mathf.PI));
   Set(c,side+" Arm Twist In-Out",p=>-.08f);
   Set(c,side+" Forearm Stretch",p=>-.18f-.03f*effort+.035f*Mathf.Sin((p+offset)*2*Mathf.PI));
   Set(c,side+" Forearm Twist In-Out",p=>.10f);
   Set(c,side+" Shoulder Down-Up",p=>-.10f);
   Set(c,side+" Shoulder Front-Back",p=>.025f*Mathf.Sin((p+offset)*2*Mathf.PI));
   Set(c,side+" Hand Down-Up",p=>0);Set(c,side+" Hand In-Out",p=>0);
   foreach(string finger in new[]{"Index","Middle","Ring","Little"})for(int joint=1;joint<=3;joint++)Set(c,side+"Hand."+finger+"."+joint+" Stretched",p=>-.25f);
  }
  Set(c,"Spine Front-Back",p=>.07f+.03f*effort+.01f*Mathf.Cos(p*4*Mathf.PI));Set(c,"Spine Left-Right",p=>.025f*Mathf.Sin(p*2*Mathf.PI));Set(c,"Spine Twist Left-Right",p=>(.035f+.025f*effort)*Mathf.Sin(p*2*Mathf.PI));
  Set(c,"Chest Front-Back",p=>.025f);Set(c,"UpperChest Front-Back",p=>0);Set(c,"Chest Left-Right",p=>-.012f*Mathf.Sin(p*2*Mathf.PI));Set(c,"UpperChest Left-Right",p=>0);Set(c,"Chest Twist Left-Right",p=>-.018f*Mathf.Sin(p*2*Mathf.PI));Set(c,"UpperChest Twist Left-Right",p=>0);
  Set(c,"Head Nod Down-Up",p=>-.04f-.02f*effort);Set(c,"Head Tilt Left-Right",p=>0);Set(c,"Head Turn Left-Right",p=>0);
  Set(c,"RootT.x",p=>0);Set(c,"RootT.z",p=>0);Set(c,"RootT.y",p=>(.94f-.025f*effort)+(.014f+.008f*effort)*(1+Mathf.Cos(p*4*Mathf.PI)));
  float lean=Mathf.Lerp(6,13,effort)*Mathf.Deg2Rad/2;Set(c,"RootQ.x",p=>Mathf.Sin(lean));Set(c,"RootQ.y",p=>0);Set(c,"RootQ.z",p=>0);Set(c,"RootQ.w",p=>Mathf.Cos(lean));
  // Humanoid foot IK consumes these body-relative effectors as well as muscles.
  // Preserve their orientation frames; author longer swings and higher heel recovery.
  foreach(string side in new[]{"LeftFoot","RightFoot"}){
   var z=AnimationUtility.GetEditorCurve(source,EditorCurveBinding.FloatCurve("",typeof(Animator),side+"T.z"));
   var y=AnimationUtility.GetEditorCurve(source,EditorCurveBinding.FloatCurve("",typeof(Animator),side+"T.y"));
   Set(c,side+"T.z",p=>-.15f+(z.Evaluate(p*source.length)+.15f)*(1+.14f*effort));
   Set(c,side+"T.y",p=>y.Evaluate(p*source.length)+.025f*effort+Mathf.Max(0,y.Evaluate(p*source.length)+.76f)*.22f*effort+(.045f+.055f*effort)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.075f,.12f,Mathf.Abs(Mathf.Repeat(p-(side=="LeftFoot"?.33f:.83f)+.5f,1)-.5f))));
  }
  var settings=AnimationUtility.GetAnimationClipSettings(c);settings.loopTime=true;settings.loopBlend=true;settings.loopBlendPositionXZ=true;settings.loopBlendOrientation=true;settings.keepOriginalOrientation=false;AnimationUtility.SetAnimationClipSettings(c,settings);c.EnsureQuaternionContinuity();
  string path=Folder+"/"+c.name+".anim";var previous=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);if(previous){EditorUtility.CopySerialized(c,previous);Object.DestroyImmediate(c);EditorUtility.SetDirty(previous);AssetDatabase.SaveAssetIfDirty(previous);return previous;}AssetDatabase.CreateAsset(c,path);return c;
 }
 public static string Run(){
  if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Edit mode required");if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Runner/Characters/Santa","Athletic");
  var source=AssetDatabase.LoadAllAssetsAtPath("Assets/SantaUI/Animation/Running.fbx").OfType<AnimationClip>().Single(x=>!x.name.StartsWith("__preview__"));var clips=Enumerable.Range(0,3).Select(i=>Clip(source,i)).ToArray();
  string path=Folder+"/SantaAthletic.controller";if(!AssetDatabase.LoadAssetAtPath<AnimatorController>(path)&&!AssetDatabase.CopyAsset("Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller",path))throw new Exception("Controller copy failed");var ac=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);if(!ac.parameters.Any(p=>p.name=="SantaRunSpeed"))ac.AddParameter("SantaRunSpeed",AnimatorControllerParameterType.Float);
  var run=ac.layers[0].stateMachine.states.Single(s=>s.state.name=="Rum").state;run.iKOnFeet=true;EditorUtility.SetDirty(run);var magnet=(BlendTree)run.motion;var children=magnet.children;var tree=children[0].motion as BlendTree;if(!tree||tree.name!="Santa Athletic Speeds"){tree=new BlendTree{name="Santa Athletic Speeds",blendType=BlendTreeType.Simple1D,blendParameter="SantaRunSpeed",useAutomaticThresholds=false};AssetDatabase.AddObjectToAsset(tree,ac);}tree.children=Enumerable.Range(0,3).Select(i=>new ChildMotion{motion=clips[i],threshold=new[]{7f,12.5f,18f}[i],timeScale=new[]{1.58333349f,1.53809524f,1.47777778f}[i]}).ToArray();children[0].motion=tree;magnet.children=children;EditorUtility.SetDirty(tree);EditorUtility.SetDirty(magnet);EditorUtility.SetDirty(ac);AssetDatabase.SaveAssets();
  var prefab="Assets/Runner/Characters/Santa/Player(1).prefab";var go=PrefabUtility.LoadPrefabContents(prefab);try{var manager=go.GetComponent<D3AnimationManager>();manager.m_Animator.runtimeAnimatorController=ac;if(!go.GetComponent<SantaAthleticRun>())go.AddComponent<SantaAthleticRun>();PrefabUtility.SaveAsPrefabAsset(go,prefab);}finally{PrefabUtility.UnloadPrefabContents(go);}return "Three original phase-aligned native runs and Santa-only controller saved; magnet/equipment/state timing preserved";
 }
}
