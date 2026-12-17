using UnityEngine;
using UnityEngine.Profiling;
using UnityEditor;
using SantaEndless.UI;
using SantaEndless.Gifts;
using System;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using Object=UnityEngine.Object;
public static class FURuntimeInventory {
 static void Snapshot(string phase){
  var all=Resources.FindObjectsOfTypeAll<Object>();var components=Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).Where(c=>c&&c.gameObject.scene.IsValid()).ToArray();var groups=components.GroupBy(c=>c.GetType().FullName).Select(g=>new{type=g.Key,total=g.Count(),active=g.Count(c=>c.isActiveAndEnabled)}).OrderByDescending(g=>g.total).ToArray();var pools=components.Where(c=>c is D3PatternSystem||c is D3Building).Select(c=>new{owner=c.GetType().FullName,name=c.name,fields=c.GetType().GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Where(f=>!f.IsStatic&&typeof(IList).IsAssignableFrom(f.FieldType)).Select(f=>new{field=f.Name,count=(f.GetValue(c)as IList)?.Count})}).ToArray();
  var types=new[]{typeof(D3GameController),typeof(D3Controller),typeof(D3GameAttribute),typeof(D3GUIManager),typeof(D3PatternSystem),typeof(D3Building),typeof(D3EnemyController)};var statics=types.SelectMany(t=>t.GetFields(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static).Where(f=>typeof(Object).IsAssignableFrom(f.FieldType)).Select(f=>{var value=f.GetValue(null)as Object;return new{owner=t.FullName,field=f.Name,managedReference=!ReferenceEquals(value,null),nativeAlive=(bool)value,nativeName=value?value.name:null};})).ToArray();
  FU.Save("Performance/RuntimeInventory-"+phase+".json",new{phase,frame=Time.frameCount,used=Profiler.GetTotalAllocatedMemoryLong(),reserved=Profiler.GetTotalReservedMemoryLong(),managed=Profiler.GetMonoUsedSizeLong(),assemblies=AppDomain.CurrentDomain.GetAssemblies().Length,scenes=UnityEngine.SceneManagement.SceneManager.sceneCount,groups,pools,statics,roots=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Select(g=>new{g.name,g.activeSelf}),cameras=Camera.allCameras.Select(c=>new{c.name,c.enabled,target=c.targetTexture?c.targetTexture.name:"backbuffer"}),listeners=Object.FindObjectsByType<AudioListener>().Count(c=>c.isActiveAndEnabled),stages=Object.FindObjectsByType<GiftStage>(FindObjectsInactive.Include).Length,resources=all.Where(o=>o is Texture||o is Mesh||o is Material||o is AnimationClip||o is UnityEngine.InputSystem.InputActionReference).GroupBy(o=>o.GetType().Name).Select(g=>new{type=g.Key,count=g.Count(),bytes=g.Sum(Profiler.GetRuntimeMemorySizeLong)}),materialInstances=all.OfType<Material>().Where(m=>!AssetDatabase.Contains(m)).GroupBy(m=>m.name).Select(g=>new{g.Key,count=g.Count(),bytes=g.Sum(m=>Profiler.GetRuntimeMemorySizeLong(m))})});
 }
 public static async Task<string> Run(){FU.Safe();await FU.Home();await FU.Resolution(720,1280);await FU.Frames(120);Snapshot("FreshHome");await FU.Enter(18);await FU.Frames(90);Snapshot("Runner18");await FU.Home();await FU.Frames(120);Snapshot("AfterRunner");foreach(int i in new[]{0,1}){FUProfile.Full(i);var h=FU.Find<GiftHome>();h.Open();h.Dispatch();await FU.Until(()=>FU.Find<GiftStage>()&&!h.loadingCover.activeSelf);await FU.Frames(30);Snapshot("InsideStreet"+i);h.Later();await FU.Frames(120);Snapshot("AfterStreet"+i);}return "Fresh-Editor native resources, pool fields, static ownership and transient material groups exported";}
}
