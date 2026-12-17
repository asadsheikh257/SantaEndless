using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
if(EditorApplication.isPlaying)throw new System.Exception("Stop first");
string p="Assets/SantaGiftStreet/";
AssetDatabase.Refresh();
var list=new System.Collections.Generic.List<string>();
foreach(string asset in Directory.GetFiles(p+"Private").Select(x=>x.Replace('\\','/')).Concat(new[]{p+"Art/GiftSwatches.png"})){
 if(asset.EndsWith(".meta"))continue;
 var im=AssetImporter.GetAtPath(asset);
 if(im is ModelImporter m&&(asset.Contains("FullBody")||asset.Contains("UAL1"))){
 m.animationType=ModelImporterAnimationType.Human;m.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
 m.importCameras=false;m.importLights=false;m.SaveAndReimport();
 }else if(im is TextureImporter t){
 if(asset.Contains("Swatches")||asset.Contains("holiday_bits")){
 t.textureCompression=TextureImporterCompression.Uncompressed;t.filterMode=FilterMode.Point;t.sRGBTexture=true;t.wrapMode=TextureWrapMode.Clamp;t.mipmapEnabled=false;t.streamingMipmaps=false;}
 else t.maxTextureSize=asset.Contains("Eye")?128:512;
 t.SaveAndReimport();}
}
foreach(string asset in Directory.GetFiles(p,"*.fbx",SearchOption.AllDirectories).Select(x=>x.Replace('\\','/')).Concat(new[]{"Assets/Runner/Characters/Santa/Player(1).prefab","Assets/SantaUI/Animation/Walking.fbx","Assets/SantaUI/Animation/Happy Idle.fbx"})){
var g=AssetDatabase.LoadAssetAtPath<GameObject>(asset);if(!g){list.Add("missing "+asset);continue;}
var anim=g.GetComponent<Animator>();list.Add(g.name+" "+(anim&&anim.avatar?anim.avatar.isHuman.ToString():"-")+" "+g.transform.localScale.ToString("F3"));
foreach(var r in g.GetComponentsInChildren<Renderer>(true).Take(8))list.Add(" "+r.name+" "+r.bounds.ToString("F3")+" "+string.Join(",",r.sharedMaterials.Select(x=>x?x.name:"nil"))+" "+r.transform.position.ToString("F3"));
foreach(var c in AssetDatabase.LoadAllAssetsAtPath(asset).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview")))list.Add("  clip "+c.name+" "+c.humanMotion+" "+c.length+" "+c.averageSpeed);
}
File.WriteAllLines("Temp/GiftModels.txt",list);
return list.Count;
