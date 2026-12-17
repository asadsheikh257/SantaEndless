using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class RHPublic {
 public static string Check(){
  var result=new System.Collections.Generic.List<object>();
  foreach(string name in new[]{"CurvedCharacter.shader","CurvedCharacterTransparent.shader"}){
   string path="Assets/SantaGiftStreet/Generated/RHGeneric"+name;AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var shader=AssetDatabase.LoadAssetAtPath<Shader>(path);if(!shader)throw new Exception("Missing shader");var scene=EditorSceneManager.NewPreviewScene();var m=new Material(shader);var target=RenderTexture.GetTemporary(256,256,24);var prev=RenderTexture.active;
   try{foreach(string key in new[]{"_EMISSION","_NORMALMAP","_ALPHATEST_ON"})m.EnableKeyword(key);m.color=new Color(.8f,.3f,.1f,1);var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);Object.DestroyImmediate(cube.GetComponent<Collider>());SceneManager.MoveGameObjectToScene(cube,scene);cube.layer=30;cube.GetComponent<Renderer>().sharedMaterial=m;
    var go=new GameObject("Generic shader validation");SceneManager.MoveGameObjectToScene(go,scene);var camera=go.AddComponent<Camera>();camera.enabled=false;camera.cullingMask=1<<30;camera.targetTexture=target;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.gray;camera.transform.position=new Vector3(2,2,-3);camera.transform.LookAt(Vector3.zero);camera.scene=scene;
    var lightGo=new GameObject("Validation key");SceneManager.MoveGameObjectToScene(lightGo,scene);var light=lightGo.AddComponent<Light>();light.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(45,-20,0);light.cullingMask=1<<30;camera.Render();RenderTexture.active=target;var tex=new Texture2D(256,256,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,256,256),0,0);tex.Apply();int pink=tex.GetPixels32().Count(p=>p.r>240&&p.g<15&&p.b>240);var errors=ShaderUtil.GetShaderMessages(shader).Where(x=>x.severity.ToString()=="Error").Select(x=>x.message).ToArray();Object.DestroyImmediate(tex);result.Add(new{name,shader.isSupported,pink,errors,passes=m.passCount});if(pink>0||errors.Length>0)throw new Exception("Generic shader failed");
   }finally{RenderTexture.active=prev;RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(m);EditorSceneManager.ClosePreviewScene(scene);AssetDatabase.DeleteAsset(path);}
  }
  File.WriteAllText("docs/GiftStreet/RenderingAndHands/PUBLIC_SHADER_VALIDATION.json",JsonConvert.SerializeObject(result,Formatting.Indented));return JsonConvert.SerializeObject(result);
 }
}
