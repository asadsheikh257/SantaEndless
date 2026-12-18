using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;
using Unity.Profiling;
using UnityEditorInternal;
using SantaEndless.UI;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    struct PerfFrame
    {
        public int frame,draws,batches,setpass,triangles,vertices,segment;
        public float ms,speed,controller,distance,z;
        public long gc,main,render,used,mono;
        public double wall,gpu;
        public bool normal,board,magnet;
    }
    static object MemoryPoint(string label)
    {
        long used=Profiler.GetTotalAllocatedMemoryLong(),reserved=Profiler.GetTotalReservedMemoryLong();
        long mono=Profiler.GetMonoUsedSizeLong(),monoHeap=Profiler.GetMonoHeapSizeLong();
        var meshes=Resources.FindObjectsOfTypeAll<Mesh>();var textures=Resources.FindObjectsOfTypeAll<Texture2D>();
        var mats=Resources.FindObjectsOfTypeAll<Material>();var clips=Resources.FindObjectsOfTypeAll<AnimationClip>();
        return new{label,utc=DateTime.UtcNow,used,reserved,mono,monoHeap,
            meshCount=meshes.Length,meshBytes=meshes.Sum(m=>Profiler.GetRuntimeMemorySizeLong(m)),
            textureCount=textures.Length,textureBytes=textures.Sum(t=>Profiler.GetRuntimeMemorySizeLong(t)),
            materialCount=mats.Length,materialBytes=mats.Sum(m=>Profiler.GetRuntimeMemorySizeLong(m)),
            animationCount=clips.Length,animationBytes=clips.Sum(c=>Profiler.GetRuntimeMemorySizeLong(c)),
            bootMesh=meshes.Where(m=>m.name=="SantaRunnerBootSkin").Sum(m=>Profiler.GetRuntimeMemorySizeLong(m)),
            activeCameras=Camera.allCamerasCount,
            activeListeners=Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled),
            scenes=UnityEngine.SceneManagement.SceneManager.sceneCount,
            assemblyCount=AppDomain.CurrentDomain.GetAssemblies().Length};
    }
    public static Task<string> Profile()=>Test("Profile",async()=>{
        await ToHome();await FU.Resolution(720,1280);
        if(Time.captureFramerate!=0)throw new Exception("Real time profiling requires capture disabled");
        Directory.CreateDirectory(Folder+"Performance");
        var checkpoints=new List<object>();
        await FU.Frames(120);checkpoints.Add(MemoryPoint("warmHome"));
        FU.Save("Performance/Conditions.json",new{width=Screen.width,height=Screen.height,
            QualitySettings.vSyncCount,Application.targetFrameRate,Time.captureFramerate,
            gpu=SystemInfo.graphicsDeviceName,api=SystemInfo.graphicsDeviceType.ToString(),
            quality=QualitySettings.names[QualitySettings.GetQualityLevel()],
            pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline?
                UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name:"Built-in",
            scope="Real-time connected Editor only. No capture, diagnostic camera, skin baking or forced GC in sampled windows. Counters include Editor and test driver overhead."});
        foreach(float speed in new[]{7f,12.5f,18f})
        {
            var rows=new List<PerfFrame>(24000);
            int segments=0;double running=0,begin=Time.realtimeSinceStartupAsDouble;int[] collections={GC.CollectionCount(0),GC.CollectionCount(1),GC.CollectionCount(2)};
            using(var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame"))
            using(var main=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread"))
            using(var render=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Render Thread"))
            using(var batches=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Batches Count"))
            {
                var timings=new FrameTiming[1];
                while(running<30&&segments<6)
                {
                    await ToHome();SetLevel(0);D3GameData.SaveHoveBoard(24);D3GameData.SaveLife(100);
                    await ReadyAt(speed,12345+segments*31);StartDriver();segments++;
                    await FU.Frames(35);
                    double previous=Time.realtimeSinceStartupAsDouble;
                    while(P&&G&&G.gui.AutoRun&&!SantaFlow.Busy&&A.life>0&&A.isPlaying&&Panel=="GameplayHUD"&&running<30)
                    {
                        key=Drive();
                        FrameTimingManager.CaptureFrameTimings();await FU.Frames(1);
                        double now=Time.realtimeSinceStartupAsDouble,dt=now-previous;previous=now;
                        bool normal=!A.pause&&!P.isSprint&&!P.IsSpecial&&!P.IsPowerMounting&&
                            Mathf.Abs(A.speed-speed)<.02f&&Mathf.Abs(P.speedMove-speed)<.02f;
                        if(normal)running+=dt;
                        rows.Add(new PerfFrame {frame=Time.frameCount,segment=segments,wall=now-begin,
                            speed=A.speed,controller=P.speedMove,distance=A.distance,z=P.transform.position.z,
                            ms=Time.unscaledDeltaTime*1000,draws=UnityStats.drawCalls,batches=batches.Valid?(int)batches.LastValue:-1,
                            setpass=UnityStats.setPassCalls,triangles=UnityStats.triangles,vertices=UnityStats.vertices,
                            gc=gc.Valid?gc.LastValue:-1,main=main.Valid?main.LastValue:-1,render=render.Valid?render.LastValue:-1,
                            gpu=FrameTimingManager.GetLatestTimings(1,timings)>0?timings[0].gpuFrameTime:-1,
                            used=Profiler.GetTotalAllocatedMemoryLong(),mono=Profiler.GetMonoUsedSizeLong(),
                            normal=normal,board=P.IsHoverboard,magnet=P.timeMagnet>0});
                        if(Time.frameCount%300==0)File.WriteAllText("Temp/SharedRunningQA/ProfileStatus.txt",$"{speed} {running:F1}/30s segment {segments}");
                    }
                    key=Key.None;Log("Profile segment",new{speed,segments,running,life=A.life,Panel});
                }
            }
            string id=KeySpeed(speed);
            using(var writer=new StreamWriter(Folder+"Performance/RealTime-"+id+".csv"))
            {
                writer.WriteLine("frame,segment,wall_s,speed,controller_speed,distance,z,frame_ms,draws,batches,setpass,triangles,vertices,gc_bytes,main_ns,render_ns,gpu_ms,used_bytes,mono_bytes,normal,board,magnet");
                foreach(var r in rows)writer.WriteLine(FormattableString.Invariant($"{r.frame},{r.segment},{r.wall:F6},{r.speed:F3},{r.controller:F3},{r.distance:F4},{r.z:F4},{r.ms:F4},{r.draws},{r.batches},{r.setpass},{r.triangles},{r.vertices},{r.gc},{r.main},{r.render},{r.gpu:F5},{r.used},{r.mono},{r.normal},{r.board},{r.magnet}"));
            }
            var valid=rows.Where(r=>r.normal).ToArray();
            var sorted=valid.Select(r=>(double)r.ms).OrderBy(x=>x).ToArray();
            double Percentile(double p)=>sorted.Length==0?-1:sorted[(int)(p*(sorted.Length-1))];
            FU.Save("Performance/RealTime-"+id+".json",new{speed,running,segments,samples=valid.Length,
                mean=valid.Length==0?-1:valid.Average(r=>r.ms),p50=Percentile(.5),p95=Percentile(.95),p99=Percentile(.99),
                draws=valid.Length==0?-1:valid.Average(r=>r.draws),triangles=valid.Length==0?-1:valid.Average(r=>r.triangles),
                GCBytes=valid.Length==0?-1:valid.Average(r=>r.gc),mainNs=valid.Length==0?-1:valid.Average(r=>r.main),
                renderNs=valid.Length==0?-1:valid.Average(r=>r.render),gpuAvailable=valid.Count(r=>r.gpu>0),
                collections=new[]{GC.CollectionCount(0)-collections[0],GC.CollectionCount(1)-collections[1],GC.CollectionCount(2)-collections[2]},
                boardFrames=valid.Count(r=>r.board),magnetFrames=valid.Count(r=>r.magnet)});
            await ToHome();await FU.Frames(100);checkpoints.Add(MemoryPoint("home-after-"+id));FU.Save("Performance/Checkpoints.json",checkpoints);
        }
        for(int i=1;i<=5;i++)
        {
            await ToHome();SetLevel(0);
            await ReadyAt(7);await FU.Frames(24);
            await Tap("pause");var old=G;await Tap("retry");await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy&&G!=old);
            Is(G.DistanceLevel==1&&A.distance==0&&!G.gui.AutoRun,"Profile real Retry "+i);
            await FU.Frames(30);checkpoints.Add(MemoryPoint("retry-"+i));
            await ToHome();await FU.Frames(90);checkpoints.Add(MemoryPoint("home-"+i));
            FU.Save("Performance/Checkpoints.json",checkpoints);
        }
    });
}
