from pathlib import Path
p=Path('docs/AnimationPolish/Tools/LiveRosterMotion.generated.cs')
s=p.read_text().replace('13.5f','12.5f').replace('20f,loops=10','18f,loops=10').replace('TextureFormat.RGBA32','TextureFormat.RGB24')
s=s.replace('   foreach(var spec','   Time.captureFramerate=30;using(var stream=File.Create("Temp/Roster.rgb"))\n   foreach(var spec')
a=s.index('await Harness.Frames(3);',s.index('foreach(string view'))
b=s.index('    foreach(var graph in graphs)',a)
s=s[:a]+'''
     int n=Mathf.CeilToInt(clip.length*30);
     for(int phase=0;phase<n;phase++){
       await Awaitable.EndOfFrameAsync();
       var old=RenderTexture.active;
       try{
         camera.Render();RenderTexture.active=rt;
         image.ReadPixels(new Rect(0,0,1440,900),0,0,false);
         var bytes=image.GetRawTextureData();
         stream.Write(bytes,0,bytes.Length);
         captures.Add(new{spec.file,spec.speed,view,phase,frame=Time.frameCount,render=Time.renderedFrameCount,dt=Time.deltaTime,time=Time.time,clipTime=playables[0].GetTime()});
       }finally{RenderTexture.active=old;}
       await Awaitable.NextFrameAsync();
     }
    }
'''+s[b:]
s=s.replace('}finally{foreach(var graph','}finally{Time.captureFramerate=0;foreach(var graph').replace('   System.IO.File.WriteAllText(Dir+"/LIVE_MOTION_SAMPLES','   File.WriteAllText(Harness.Doc+"/Evidence/Videos/Roster.json",JsonConvert.SerializeObject(new{width=1440,height=900,count=captures.Count,rows=captures}));\n   System.IO.File.WriteAllText(Dir+"/LIVE_MOTION_SAMPLES')
s=s.replace('loops=10','loops=2').replace('Live_Ten_Cycles','Polish_Cycles')
Path('Temp/Roster.cs').write_text(s)
