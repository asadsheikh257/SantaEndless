using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;

public static class OptionBParcelIcon
{
    public const string AssetPath="Assets/SantaUI/Art/Sprites/icons/icon_gift_parcel.png";
    public static string Render(bool update=false)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Editor authoring only.");
        bool exists=File.Exists(AssetPath);
        if(exists&&(!update||!File.Exists("docs/UI/ScrollRedesign/ParcelVisual.json")))
            throw new Exception("Inspect and reuse the existing parcel icon before rendering another.");
        const string source="Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab";
        var stage=AssetDatabase.LoadAssetAtPath<GameObject>(source).GetComponent<GiftStage>();
        var parcel=stage.packages[0]; // actual NorthStarParcel used for the first gift
        var preview=new PreviewRenderUtility();
        var previous=RenderTexture.active;
        RenderTexture rt=null;Texture2D pixels=null;
        try
        {
            var clone=Object.Instantiate(parcel.gameObject);
            clone.name="ParcelIconPreview";preview.AddSingleGO(clone);
            clone.transform.position=Vector3.zero;
            clone.transform.rotation=Quaternion.identity;
            clone.SetActive(true);
            // The shared UI parcel represents every wish. Retain the original
            // wrapped parcel mesh and exclude the first wish's cookie/card token
            // only from this temporary preview.
            foreach(var renderer in clone.GetComponentsInChildren<Renderer>(false))
                if(renderer.name!="NorthStarParcel")renderer.enabled=false;
            var renderers=clone.GetComponentsInChildren<Renderer>(false).Where(r=>r.enabled).ToArray();
            if(renderers.Length==0)throw new Exception("No actual parcel renderers.");
            var bounds=renderers[0].bounds;
            foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);
            var camera=preview.camera;
            camera.transform.position=bounds.center+new Vector3(1.15f,0.9f,-1.65f).normalized*bounds.size.magnitude*3;
            camera.transform.rotation=Quaternion.LookRotation(bounds.center-camera.transform.position,Vector3.up);
            float radius=0;
            for(int i=0;i<8;i++)
            {
                var p=bounds.center+Vector3.Scale(bounds.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));
                var v=camera.transform.InverseTransformPoint(p);
                radius=Mathf.Max(radius,Mathf.Abs(v.x),Mathf.Abs(v.y));
            }
            camera.orthographic=true;camera.orthographicSize=radius*1.12f;camera.aspect=1;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.clear;
            camera.nearClipPlane=.01f;camera.farClipPlane=Mathf.Max(30,bounds.size.magnitude*10);
            preview.lights[0].intensity=1.25f;preview.lights[0].transform.rotation=Quaternion.Euler(45,35,0);
            preview.lights[1].intensity=.7f;preview.lights[1].transform.rotation=Quaternion.Euler(25,220,0);
            preview.ambientColor=new Color(.65f,.65f,.65f);
            rt=new RenderTexture(256,256,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            rt.antiAliasing=1;rt.Create();camera.targetTexture=rt;
            // The isolated preview scene contains only the real package and preview lights.
            camera.Render();
            RenderTexture.active=rt;
            pixels=new Texture2D(256,256,TextureFormat.RGBA32,false);
            pixels.ReadPixels(new Rect(0,0,256,256),0,0);pixels.Apply();
            var colors=pixels.GetPixels32();
            int clear=colors.Count(c=>c.a<10),visible=colors.Count(c=>c.a>240);
            if(clear<5000||visible<5000)throw new Exception("Parcel preview lacks the expected visible model/transparent background: "+clear+"/"+visible);
            File.WriteAllBytes(AssetPath,pixels.EncodeToPNG());
            AssetDatabase.ImportAsset(AssetPath,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(AssetPath);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.sRGBTexture=true;
            importer.maxTextureSize=256;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
            settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(AssetPath);
            if(!sprite)throw new Exception("Parcel sprite did not import.");
            const string atlasPath="Assets/SantaUI/Generated/Atlases/Santa_icons.spriteatlasv2";
            if(!exists)
            {
                var atlas=SpriteAtlasAsset.Load(atlasPath);
                atlas.Add(new Object[]{sprite});SpriteAtlasAsset.Save(atlas,atlasPath);
                AssetDatabase.ImportAsset(atlasPath,ImportAssetOptions.ForceSynchronousImport);
            }
            SpriteAtlasUtility.PackAtlases(new[]{AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath)},EditorUserBuildSettings.activeBuildTarget);
            File.WriteAllText("docs/UI/ScrollRedesign/ParcelVisual.json",JsonConvert.SerializeObject(new{
                path=AssetPath,guid=AssetDatabase.AssetPathToGUID(AssetPath),source,parcel=parcel.name,
                meshes=renderers.Select(r=>new{name=r.name,materials=r.sharedMaterials.Select(m=>AssetDatabase.GetAssetPath(m)).ToArray()}).ToArray(),
                clearPixels=clear,opaquePixels=visible,atlas=atlasPath,atlasGuid=AssetDatabase.AssetPathToGUID(atlasPath),
                method="Native isolated render of the existing package model and its actual materials. One shared transparent sprite."
            },Formatting.Indented));
            return AssetPath;
        }
        finally
        {
            preview.camera.targetTexture=null;
            RenderTexture.active=previous;
            if(rt){rt.Release();Object.DestroyImmediate(rt);}
            if(pixels)Object.DestroyImmediate(pixels);
            preview.Cleanup();
        }
    }
}
