using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using SantaEndless.UI;
using SantaEndless.Gifts;
public static class FUFinalContract {
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();await FU.Frames(120);
  var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();var loaders=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/SantaUI"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.EndsWith("LoadingPanel.prefab")).ToArray();
  var issues=new System.Collections.Generic.List<string>();var assets=new[]{"Assets/SantaUI/Scenes/LoadingScene.unity","Assets/SantaUI/Scenes/MainScene.unity","Assets/SantaUI/Scenes/GameScene.unity"};
  foreach(var path in new[]{"Assets/Runner/Characters/Santa/Player(1).prefab","Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab","Assets/SantaGiftStreet/Resources/GiftStreet/LanternLane.prefab"}.Concat(AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/SantaUI/Resources/Routes"}).Select(AssetDatabase.GUIDToAssetPath))){var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(!prefab){issues.Add("Missing "+path);continue;}int n=prefab.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));if(n>0)issues.Add(path+" missing scripts "+n);var stage=prefab.GetComponent<GiftStage>();if(stage&&stage.Problem()!=null)issues.Add(path+" "+stage.Problem());}
  foreach(var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())if(root.GetComponentsInChildren<Transform>(true).Any(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0))issues.Add("Live Home missing script "+root.name);
  var home=UnityEngine.Object.FindAnyObjectByType<SantaMainUI>();if(home.CurrentPanel!="HomePanel"||SantaFlow.Busy||home.GetComponent<GiftHome>().Showing)issues.Add("Home state");if(UnityEngine.SceneManagement.SceneManager.sceneCount!=1)issues.Add("Scene count");if(loaders.Length!=2||scenes.Length!=3||assets.Any(p=>!scenes.Contains(p)))issues.Add("Production scenes/loaders");
  foreach(var r in UnityEngine.Object.FindObjectsByType<Renderer>())foreach(var m in r.sharedMaterials)if(m&&(!m.shader||!m.shader.isSupported||m.shader.name=="Hidden/InternalErrorShader"))issues.Add("Unsupported live material "+m.name);
  var stageAsset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab").GetComponent<GiftStage>();var wave=stageAsset.knock;var samples=new float[wave.samples*wave.channels];bool readable=wave.GetData(samples,0);if(readable){Directory.CreateDirectory("Temp/FullUpdate");using(var stream=File.Create("Temp/FullUpdate/OriginalKnock.f32")){byte[] bytes=new byte[samples.Length*4];Buffer.BlockCopy(samples,0,bytes,0,bytes.Length);stream.Write(bytes,0,bytes.Length);}}
  FU.Save("FINAL_NATIVE_CONTRACT.json",new{issues,scenes,loaders,sceneCount=UnityEngine.SceneManagement.SceneManager.sceneCount,panel=home.CurrentPanel,cameras=Camera.allCameras.Select(c=>new{c.name,target=c.targetTexture?c.targetTexture.name:null}),listeners=UnityEngine.Object.FindObjectsByType<AudioListener>().Count(c=>c.isActiveAndEnabled),stages=UnityEngine.Object.FindObjectsByType<GiftStage>(FindObjectsInactive.Include).Length,knock=new{path=AssetDatabase.GetAssetPath(wave),wave.frequency,wave.channels,wave.samples,wave.length,readable,contacts=new[]{stageAsset.contacts.x,stageAsset.contacts.y,stageAsset.contacts.z}},captureClock=Time.captureFramerate,quality=QualitySettings.names[QualitySettings.GetQualityLevel()],pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline?AssetDatabase.GetAssetPath(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline):null});
  await FU.Shot("After/FinalHome.png");if(issues.Count>0)throw new Exception(string.Join(";",issues));return "Native production scene, loader, saved stage binding, missing-script and Home render contracts checked";
 }
}
