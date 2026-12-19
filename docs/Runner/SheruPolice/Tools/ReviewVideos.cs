using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Video;
using Object=UnityEngine.Object;

// Native playback verification of the final encoded evidence, including
// frame count and a same-frame RGB/orientation comparison.
public static class SheruVideoReview
{
    const string Folder="docs/Runner/SheruPolice/Evidence/";
    static async Task Until(Func<bool> condition,double timeout)
    {
        double end=Time.realtimeSinceStartupAsDouble+timeout;
        while(!condition())
        {
            if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException("Native video playback timed out.");
            await Awaitable.NextFrameAsync();
        }
    }
    static Texture2D Read(Texture source)
    {
        var rt=RenderTexture.GetTemporary(source.width,source.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
        var previous=RenderTexture.active;
        try
        {
            Graphics.Blit(source,rt);
            RenderTexture.active=rt;
            var result=new Texture2D(source.width,source.height,TextureFormat.RGB24,false);
            result.ReadPixels(new Rect(0,0,source.width,source.height),0,0);
            result.Apply();
            return result;
        }
        finally{RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);}
    }
    static object Compare(string name,Texture2D decoded)
    {
        var native=new Texture2D(2,2,TextureFormat.RGB24,false);
        try
        {
            native.LoadImage(File.ReadAllBytes(Folder+name+"-NativeFrame30.png"));
            if(native.width!=decoded.width||native.height!=decoded.height)throw new Exception("Native/decoded frame dimensions differ.");
            var a=native.GetPixels32();var b=decoded.GetPixels32();
            double direct=0,flip=0,dr=0,dg=0,db=0;
            int w=native.width,h=native.height;
            for(int y=0;y<h;y+=4)for(int x=0;x<w;x+=4)
            {
                int i=y*w+x;var p=a[i];var q=b[i];var inverted=b[(h-1-y)*w+x];
                direct+=Math.Abs(p.r-q.r)+Math.Abs(p.g-q.g)+Math.Abs(p.b-q.b);
                flip+=Math.Abs(p.r-inverted.r)+Math.Abs(p.g-inverted.g)+Math.Abs(p.b-inverted.b);
                dr+=q.r-p.r;dg+=q.g-p.g;db+=q.b-p.b;
            }
            int samples=((w+3)/4)*((h+3)/4);
            return new {meanAbsoluteRGB=direct/(samples*3),verticalFlipError=flip/(samples*3),
                meanBiasR=dr/samples,meanBiasG=dg/samples,meanBiasB=db/samples,samples};
        }
        finally{Object.Destroy(native);}
    }
    public static async Task<object> Run()
    {
        if(!Application.isPlaying||!File.Exists("Temp/SheruPoliceQA/OwnerProfile.active"))
            throw new Exception("Use the isolated Editor profile.");
        var results=new List<object>();
        foreach(string name in new[]{"Sheru_Approach_And_Escape","Sheru_Real_Gameplay"})
        {
            var record=JObject.Parse(File.ReadAllText(Folder+name+".json"));
            int expected=(int)record["count"];
            var go=new GameObject("Sheru recorded evidence review");
            var player=go.AddComponent<VideoPlayer>();
            player.playOnAwake=false;player.isLooping=false;player.waitForFirstFrame=true;
            player.renderMode=VideoRenderMode.APIOnly;player.audioOutputMode=VideoAudioOutputMode.None;
            player.skipOnDrop=false;player.sendFrameReadyEvents=true;
            player.source=VideoSource.Url;player.url=Path.GetFullPath(Folder+name+".mp4");
            var frames=new HashSet<long>();
            var sampled=new List<long>();
            var moments=new HashSet<long>{0,15,30,75,150,210,300,360,390,expected-2};
            if(expected>500){moments.Add(480);moments.Add(600);}
            bool done=false;
            string error=null;
            object comparison=null;
            player.errorReceived+=(sender,message)=>error=message;
            player.loopPointReached+=sender=>done=true;
            player.frameReady+=(sender,frame)=>
            {
                frames.Add(frame);
                if(!moments.Contains(frame)||sampled.Contains(frame)||!sender.texture)return;
                var texture=Read(sender.texture);
                try
                {
                    File.WriteAllBytes(Folder+name+"-Decoded-"+frame+".jpg",texture.EncodeToJPG(92));
                    sampled.Add(frame);
                    if(frame==30)comparison=Compare(name,texture);
                }
                finally{Object.Destroy(texture);}
            };
            try
            {
                player.Prepare();
                await Until(()=>player.isPrepared||error!=null,20);
                if(error!=null)throw new Exception(error);
                if((int)player.frameCount!=expected||player.width!=(uint)record["width"]||player.height!=(uint)record["height"])
                    throw new Exception("Encoded file metadata does not match the captured frames.");
                player.Play();
                await Until(()=>done||error!=null,90);
                if(error!=null)throw new Exception(error);
                string hash=BitConverter.ToString(SHA256.Create().ComputeHash(File.ReadAllBytes(player.url))).Replace("-","").ToLowerInvariant();
                var result=new {name,expected,frameCount=player.frameCount,player.width,player.height,player.frameRate,
                    duration=player.length,distinctFrameCallbacks=frames.Count,first=frames.Min(),last=frames.Max(),
                    sampled,comparison,sha256=hash,playbackEnded=done};
                results.Add(result);
                File.WriteAllText(Folder+name+"-Decoded.json",JsonConvert.SerializeObject(result,Formatting.Indented));
                if(comparison==null)throw new Exception("Decoded same-frame comparison was unavailable.");
            }
            finally{player.Stop();Object.Destroy(go);}
        }
        File.WriteAllText(Folder+"VideoReview.json",JsonConvert.SerializeObject(results,Formatting.Indented));
        return results;
    }
}
