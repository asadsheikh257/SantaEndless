using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using SantaEndless.Gifts;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
public static class RHValidation {
 public static string Run(){
  GripClockChecks.Main();int assertions=(int)typeof(GripClockChecks).GetField("checks",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  var root=AssetDatabase.LoadAssetAtPath<GameObject>(RHAuthor.Target);var st=root.GetComponent<GiftStage>();string issue=st.Problem();if(issue!=null)throw new Exception(issue);
  var rp=GraphicsSettings.currentRenderPipeline;var data=new SerializedObject(rp);var renderers=data.FindProperty("m_RendererDataList");var rows=Enumerable.Range(0,renderers.arraySize).Select(i=>AssetDatabase.GetAssetPath(renderers.GetArrayElementAtIndex(i).objectReferenceValue)).ToArray();
  string Asset(UnityEngine.Object o)=>AssetDatabase.GetAssetPath(o);
  var result=new{ledgerAssertions=SantaEndless.Gifts.Tests.GiftChecks.Run(),gripClockAssertions=assertions,timelines=8,st.fittedPalms,doors=st.doors.Length,residents=st.residents.Length,packages=st.packages.Length,allHumanoid=new[]{st.santa}.Concat(st.residents).All(a=>a.Rig.avatar.isValid&&a.Rig.avatar.isHuman),allUniformScale=new[]{st.santa}.Concat(st.residents).All(a=>Mathf.Abs(a.transform.lossyScale.x-a.transform.lossyScale.y)<.0001f&&Mathf.Abs(a.transform.lossyScale.x-a.transform.lossyScale.z)<.0001f),missingScripts=root.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)),cameraCount=root.GetComponentsInChildren<Camera>(true).Length,listenerCount=root.GetComponentsInChildren<AudioListener>(true).Length,sourceUnity=Application.unityVersion,api=SystemInfo.graphicsDeviceType.ToString(),gpu=SystemInfo.graphicsDeviceName,colorSpace=QualitySettings.activeColorSpace.ToString(),quality=QualitySettings.names[QualitySettings.GetQualityLevel()],pipeline=Asset(rp),pipelineGuid=AssetDatabase.AssetPathToGUID(Asset(rp)),projectPipeline=Asset(GraphicsSettings.defaultRenderPipeline),qualityOverride=Asset(QualitySettings.renderPipeline),rendererData=rows,defaultRendererIndex=data.FindProperty("m_DefaultRendererIndex").intValue,buildScenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray()};
  File.WriteAllText(RHReview.D+"VALIDATION.json",JsonConvert.SerializeObject(result,Formatting.Indented));return JsonConvert.SerializeObject(result);
 }
}
