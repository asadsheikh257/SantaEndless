using System;using System.IO;using System.Linq;using UnityEngine;using UnityEditor;using UnityEngine.U2D;
if(EditorApplication.isPlaying)throw new Exception("Stop for native atlas preview capture");Directory.CreateDirectory("docs/SantaUI/Evidence/AtlasPreviews");
var rows=new System.Collections.Generic.List<object>();
foreach(var path in AssetDatabase.FindAssets("t:SpriteAtlas",new[]{"Assets/SantaUI"}).Select(AssetDatabase.GUIDToAssetPath)){
 var atlas=AssetDatabase.LoadAssetAtPath<SpriteAtlas>(path);var sprites=new Sprite[atlas.spriteCount];atlas.GetSprites(sprites);var texture=sprites.First(s=>s).texture;var rt=RenderTexture.GetTemporary(texture.width,texture.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default);var old=RenderTexture.active;var read=new Texture2D(texture.width,texture.height,TextureFormat.RGBA32,false);
 try{Graphics.Blit(texture,rt);RenderTexture.active=rt;read.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);read.Apply();string target="docs/SantaUI/Evidence/AtlasPreviews/"+atlas.name+".png";File.WriteAllBytes(target,read.EncodeToPNG());rows.Add(new{path,atlas.spriteCount,texture.width,texture.height,target,scope="Actual packed native SpriteAtlas page GPU readback; documentation only, not an imported runtime proof page"});}
 finally{RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);UnityEngine.Object.DestroyImmediate(read);foreach(var sprite in sprites)if(sprite)UnityEngine.Object.DestroyImmediate(sprite);}
}
File.WriteAllText("docs/SantaUI/Evidence/NATIVE_PACK_PREVIEWS.json",Newtonsoft.Json.JsonConvert.SerializeObject(rows,Newtonsoft.Json.Formatting.Indented));return new{pages=rows.Count};
