using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.InputSystem;
using Unity.Profiling;
using UnityEditor;
using UnityEditorInternal;
using UnityEditor.Profiling;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    static async Task ReadyBenchmark(float speed)
    {
        await ToHome(); SetLevel(0); D3GameData.SaveCoin(500); D3GameData.SaveLife(100); D3GameData.SaveHoveBoard(24);
        UnityEngine.Random.InitState(12345);
        await Tap("play"); await FU.Until(()=>G&&G.Ready&&!SantaFlow.Busy&&Panel=="GameplayHUD",55);
        Game.speedAddEveryDistance=100000000; A.speed=speed; P.speedMove=speed;
        // A historical native revision used the old immediate/tap readiness path.
        // Current native revisions complete the automatic turn through the HUD.
        var manager=P.GetComponent<D3AnimationManager>();
        if(!manager.m_Animator.HasState(0,Animator.StringToHash("SantaRunIntro"))&&!G.gui.AutoRun) G.Command("start");
        await FU.Until(()=>G.gui.AutoRun&&!A.pause,15);
        A.speed=speed; P.speedMove=speed;
        P.ColActivate=false; A.ageless=true; key=Key.None;
        await FU.Until(()=>A.distance>=6&&StateName(Anim)=="Rum"&&!Anim.IsInTransition(0),10);
    }

    static object MemoryCheckpoint(string label)
    {
        long used=Profiler.GetTotalAllocatedMemoryLong(), reserved=Profiler.GetTotalReservedMemoryLong();
        long managed=Profiler.GetMonoUsedSizeLong(), heap=Profiler.GetMonoHeapSizeLong(), gfx=Profiler.GetAllocatedMemoryForGraphicsDriver();
        using var process=System.Diagnostics.Process.GetCurrentProcess();
        var counts=Resources.FindObjectsOfTypeAll<Object>()
            .Where(o=>o).GroupBy(o=>o.GetType().Name).Select(group=>new {type=group.Key,count=group.Count(),bytes=group.Sum(o=>Profiler.GetRuntimeMemorySizeLong(o))})
            .OrderByDescending(row=>row.bytes).ToArray();
        var resources=Resources.FindObjectsOfTypeAll<Object>().Where(o=>o&&(o is Mesh||o is Texture||o is Material||o is AnimationClip||o is AudioClip||o is RuntimeAnimatorController))
            .Select(o=>new{type=o.GetType().Name,persistent=EditorUtility.IsPersistent(o),asset=AssetDatabase.GetAssetPath(o),name=o.name,bytes=Profiler.GetRuntimeMemorySizeLong(o),flags=o.hideFlags.ToString()}).ToArray();
        var categories=resources.GroupBy(o=>new{o.type,o.persistent}).Select(g=>new{g.Key.type,g.Key.persistent,count=g.Count(),bytes=g.Sum(row=>row.bytes)}).OrderByDescending(o=>o.bytes).ToArray();
        var sceneResources=Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include)
            .Where(r=>r&&r.gameObject.scene.IsValid()).ToArray();
        var meshes=new HashSet<Mesh>();var materials=new HashSet<Material>();
        foreach(var r in sceneResources)
        {
            if(r is SkinnedMeshRenderer skin&&skin.sharedMesh)meshes.Add(skin.sharedMesh);
            if(r.TryGetComponent<MeshFilter>(out var filter)&&filter.sharedMesh)meshes.Add(filter.sharedMesh);
            foreach(var material in r.sharedMaterials)if(material)materials.Add(material);
        }
        var clips=new HashSet<AnimationClip>();
        foreach(var animator in Object.FindObjectsByType<Animator>(FindObjectsInactive.Include))
            if(animator.runtimeAnimatorController)foreach(var clip in animator.runtimeAnimatorController.animationClips)if(clip)clips.Add(clip);
        var assemblies=AppDomain.CurrentDomain.GetAssemblies();
        var owners=new (string name,MonoBehaviour owner)[]{("game",D3GameController.instace),("player",D3Controller.instace),("attributes",D3GameAttribute.gameAttribute),("pattern",D3PatternSystem.instance),("gui",D3GUIManager.instance),("item",D3Item.instance),("building",D3Building.instance),("officer",D3EnemyController.instance),("camera",D3CameraFollow.instace),("sound",D3SoundManager.instance)};
        var ownerState=owners.Select(row=>new{row.name,hasManagedWrapper=!ReferenceEquals(row.owner,null),nativeAlive=!!row.owner}).ToArray();
        return new{label,utc=DateTime.UtcNow,used,reserved,managed,heap,gfx,rss=process.WorkingSet64,privateBytes=process.PrivateMemorySize64,pid=process.Id,
            uptimeSeconds=(DateTime.Now-process.StartTime).TotalSeconds,assemblyCount=assemblies.Length,dynamicHelpers=assemblies.Count(a=>a.GetName().Name.StartsWith("PipelineRunScript_")),
            counts,categories,sceneReferenced=new{renderers=sceneResources.Length,meshCount=meshes.Count,meshBytes=meshes.Sum(m=>Profiler.GetRuntimeMemorySizeLong(m)),materialCount=materials.Count,materialBytes=materials.Sum(m=>Profiler.GetRuntimeMemorySizeLong(m)),clipCount=clips.Count,clipBytes=clips.Sum(c=>Profiler.GetRuntimeMemorySizeLong(c))},
            largestNonPersistent=resources.Where(o=>!o.persistent).OrderByDescending(o=>o.bytes).Take(45).Select(o=>new{o.type,o.name,o.bytes,o.flags}),
            ownerState,scenes=UnityEngine.SceneManagement.SceneManager.sceneCount,activeCameras=Camera.allCamerasCount,
            activeListeners=Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled),liveGameOwners=Object.FindObjectsByType<D3GameController>().Length,officers=Object.FindObjectsByType<D3EnemyController>().Length,player=!!P,panel=Panel};
    }

    struct ContactPerfFrame
    {
        public int frame,draws,batches,setPass,triangles,vertices;
        public double elapsed,dt,used,managed,gpu,distance,z,y;
        public long gc,main,render;
    }

    public static Task<string> MatchedProfile()=>Test("MatchedProfile",async()=>{
        await ToHome(); await FU.Resolution(720,1280);
        if(Time.captureFramerate!=0)throw new Exception("Real time requires capture disabled");
        QualitySettings.vSyncCount=1;Application.targetFrameRate=60;ProfilerDriver.enabled=false;
        if(M.shop.selectPlayer!=0)throw new Exception("Fresh Santa fixture required");
        await FU.Frames(120);
        var checkpoints=new List<object>{MemoryCheckpoint("warmHome")};
        FU.Save("Performance/Conditions.json",new{width=Screen.width,height=Screen.height,QualitySettings.vSyncCount,Application.targetFrameRate,Time.captureFramerate,Application.unityVersion,
            gpu=SystemInfo.graphicsDeviceName,api=SystemInfo.graphicsDeviceType.ToString(),quality=QualitySettings.names[QualitySettings.GetQualityLevel()],shadowDistance=QualitySettings.shadowDistance,
            pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline?UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name:"Built-in",seed=12345,startDistance=6,duration=30,
            testFixture="Straight ordinary running at actual physical speed. Pickup/impact gate, Player/Item layer collision isolation and death protection used temporarily in matched profile only. The position-driven floor spawner, actual pooled world/chaser/camera and HUD continue; no render capture, mesh baking, forced collection or native profiler recording in timed windows."});
        int playerLayer=LayerMask.NameToLayer("Player"),itemLayer=LayerMask.NameToLayer("Item");
        if(playerLayer<0||itemLayer<0)throw new Exception("Expected player/item layers");
        bool oldIgnore=Physics.GetIgnoreLayerCollision(playerLayer,itemLayer);
        try{
        Physics.IgnoreLayerCollision(playerLayer,itemLayer,true);
        foreach(float speed in new[]{7f,12.5f,18f})
        {
            await ReadyBenchmark(speed);
            checkpoints.Add(MemoryCheckpoint("run-before-"+KeySpeed(speed)));
            await FU.Frames(40);
            var rows=new List<ContactPerfFrame>(2400);var timings=new FrameTiming[1];
            double begin=Time.realtimeSinceStartupAsDouble;float start=A.distance;
            using(var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame"))
            using(var main=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread"))
            using(var render=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Render Thread"))
            using(var batches=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Batches Count"))
            {
                while(Time.realtimeSinceStartupAsDouble-begin<30)
                {
                    if(!P||!G||A.pause||P.IsHoverboard||P.IsSpecial||P.isSprint||P.timeMagnet>0||StateName(Anim)!="Rum"||Mathf.Abs(P.speedMove-speed)>.02f)
                        throw new Exception("Ordinary profiled world changed at "+speed);
                    FrameTimingManager.CaptureFrameTimings();await FU.Frames(1);
                    rows.Add(new ContactPerfFrame{frame=Time.frameCount,elapsed=Time.realtimeSinceStartupAsDouble-begin,dt=Time.unscaledDeltaTime*1000,distance=A.distance,z=P.transform.position.z,y=P.transform.position.y,
                        draws=UnityStats.drawCalls,batches=batches.Valid?(int)batches.LastValue:-1,setPass=UnityStats.setPassCalls,triangles=UnityStats.triangles,vertices=UnityStats.vertices,
                        gc=gc.Valid?gc.LastValue:-1,main=main.Valid?main.LastValue:-1,render=render.Valid?render.LastValue:-1,gpu=FrameTimingManager.GetLatestTimings(1,timings)>0?timings[0].gpuFrameTime:-1,
                        used=Profiler.GetTotalAllocatedMemoryLong(),managed=Profiler.GetMonoUsedSizeLong()});
                }
            }
            string tag=KeySpeed(speed);
            using(var writer=new StreamWriter(Folder+"Performance/RealTime-"+tag+".csv")){
                writer.WriteLine("frame,elapsed,frame_ms,distance,root_z,root_y,draws,batches,setpass,triangles,vertices,gc_bytes,main_ns,render_ns,gpu_ms,used_bytes,managed_bytes");
                foreach(var r in rows)writer.WriteLine(FormattableString.Invariant($"{r.frame},{r.elapsed:F6},{r.dt:F4},{r.distance:F4},{r.z:F4},{r.y:F5},{r.draws},{r.batches},{r.setPass},{r.triangles},{r.vertices},{r.gc},{r.main},{r.render},{r.gpu:F5},{r.used:F0},{r.managed:F0}"));
            }
            var frames=rows.Select(row=>row.dt).OrderBy(value=>value).ToArray();
            double Percentile(double p)=>frames[(int)(p*(frames.Length-1))];
            FU.Save("Performance/RealTime-"+tag+".json",new{speed,samples=rows.Count,firstDistance=start,end=A.distance,mean=frames.Average(),p50=Percentile(.5),p95=Percentile(.95),p99=Percentile(.99),draws=rows.Average(r=>r.draws),triangles=rows.Average(r=>r.triangles),gcBytes=rows.Average(r=>r.gc),usedMiB=rows.Average(r=>r.used)/1048576,managedMiB=rows.Average(r=>r.managed)/1048576,mainNs=rows.Average(r=>r.main),renderNs=rows.Average(r=>r.render),gpuAvailable=rows.Count(r=>r.gpu>0)});
            checkpoints.Add(MemoryCheckpoint("run-after-"+tag));
            P.ColActivate=true; A.ageless=false; await ToHome();await FU.Frames(120);checkpoints.Add(MemoryCheckpoint("home-after-"+tag));FU.Save("Performance/Checkpoints.json",checkpoints);
        }
        }finally{Physics.IgnoreLayerCollision(playerLayer,itemLayer,oldIgnore);}
        for(int i=1;i<=5;i++){
            await ReadyBenchmark(7);P.ColActivate=true;A.ageless=false;
            await Tap("pause");var old=G;await Tap("retry");await FU.Until(()=>G&&G!=old&&G.Ready&&!SantaFlow.Busy,55);
            await FU.Frames(30);checkpoints.Add(MemoryCheckpoint("retry-"+i));
            await ToHome();await FU.Frames(120);checkpoints.Add(MemoryCheckpoint("home-"+i));FU.Save("Performance/Checkpoints.json",checkpoints);
            Is(!G&&Panel=="HomePanel"&&UnityEngine.SceneManagement.SceneManager.sceneCount==1,"Actual Retry and single-scene Home cycle "+i);
        }
    });

    public static Task<string> AllocationProbe()=>Test("AllocationProbe",async()=>{
        await ReadyBenchmark(18); await FU.Frames(40);
        bool oldEditor=ProfilerDriver.profileEditor, oldAlloc=Profiler.enableAllocationCallstacks, oldEnabled=ProfilerDriver.enabled;
        try{
            ProfilerDriver.enabled=false;ProfilerDriver.profileEditor=false;Profiler.enableAllocationCallstacks=true;ProfilerDriver.ClearAllFrames();
            ProfilerDriver.enabled=true;await FU.Frames(105);ProfilerDriver.enabled=false;
            string destination=Path.GetFullPath("Temp/FootContactQA/CPU.data");ProfilerDriver.SaveProfile(destination);
            var direct=new Dictionary<string,long>();var stacks=new Dictionary<string,object>();var componentTimes=new Dictionary<string,List<double>>();var frames=new List<object>();
            for(int f=ProfilerDriver.firstFrameIndex+1;f<=ProfilerDriver.lastFrameIndex;f++)using(var data=ProfilerDriver.GetRawFrameDataView(f,0)){
                if(!data.valid)continue;var parents=new List<(string name,int remaining)>();
                for(int i=0;i<data.sampleCount;i++){
                    while(parents.Count>0&&parents[parents.Count-1].remaining<=0)parents.RemoveAt(parents.Count-1);
                    string name=data.GetMarkerName(data.GetSampleMarkerId(i));
                    if(name=="GC.Alloc"&&data.GetSampleMetadataCount(i)>0){
                        string path=string.Join("/",parents.Select(row=>row.name));long bytes=data.GetSampleMetadataAsLong(i,0);
                        direct.TryGetValue(path,out var total);direct[path]=total+bytes;
                        if(!stacks.ContainsKey(path)){
                            var addresses=new List<ulong>();data.GetSampleCallstack(i,addresses);var methods=new List<object>();
                            foreach(var address in addresses){object info=data.ResolveMethodInfo(address);methods.Add(info.GetType().GetFields().ToDictionary(field=>field.Name,field=>field.Name.IndexOf("file",StringComparison.OrdinalIgnoreCase)>=0?Path.GetFileName(field.GetValue(info)?.ToString()):field.GetValue(info)?.ToString()));}
                            stacks[path]=new{bytes,addresses=addresses.Select(x=>x.ToString("X")).ToArray(),methods};
                        }
                    }
                    if(name.Contains("D3AnimationManager")||name.Contains("SharedRunningContact")||name.Contains("SantaGameUI")||name.Contains("D3PatternSystem")||name.Contains("D3GameController")){
                        if(!componentTimes.TryGetValue(name,out var times))componentTimes[name]=times=new List<double>();times.Add(data.GetSampleTimeNs(i)/1000000d);
                    }
                    if(parents.Count>0){var parent=parents[parents.Count-1];parents[parents.Count-1]=(parent.name,parent.remaining-1);}parents.Add((name,data.GetSampleChildrenCount(i)));
                }
                frames.Add(new{frame=f,data.frameTimeMs,samples=data.sampleCount});
            }
            FU.Save("Performance/NativeAllocations.json",new{frames,direct=direct.OrderByDescending(p=>p.Value).ToDictionary(p=>p.Key,p=>p.Value),stacks,componentTimes=componentTimes.ToDictionary(p=>p.Key,p=>new{count=p.Value.Count,meanMs=p.Value.Average(),maxMs=p.Value.Max()}),rawBytes=new FileInfo(destination).Length,scope="Native player-loop CPU samples with actual allocation call stacks. Recording is separate from timed profile."});
        }finally{ProfilerDriver.enabled=false;ProfilerDriver.ClearAllFrames();ProfilerDriver.profileEditor=oldEditor;Profiler.enableAllocationCallstacks=oldAlloc;ProfilerDriver.enabled=oldEnabled;P.ColActivate=true;A.ageless=false;await ToHome();}
    });

    public static Task<string> ItemAllocationControl()=>Test("ItemAllocationControl",async()=>{
        await ReadyBenchmark(7);
        var items=G.World.GetComponentsInChildren<D3Item>(true);
        var item=items.First(i=>i&&i.itemActive&&i.gameObject.activeInHierarchy&&i.transform.childCount>0&&
            Enumerable.Range(0,i.transform.childCount).All(n=>i.transform.GetChild(n).gameObject.activeSelf));
        var rotation=Object.FindAnyObjectByType<D3CoinRotation>(FindObjectsInactive.Include);
        var ordinary=items.First(i=>i&&i.TryGetComponent<Collider>(out var collider)&&collider.CompareTag("Item")&&
            i.itemRotate==null&&i.typeItem!=D3Item.TypeItem.Moving_Obstacle);
        var trigger=ordinary.GetComponent<Collider>();
        var callback=(Action<Collider>)Delegate.CreateDelegate(typeof(Action<Collider>),rotation,
            typeof(D3CoinRotation).GetMethod("OnTriggerEnter",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic));
        // Warm the same platform and code paths, then measure only the direct
        // calls. This is a managed-allocation diagnostic, not a frame benchmark.
        item.HideMesh();item.ShowMesh();callback(trigger);
        const int cycles=1024;
        var visibilityMarker=new ProfilerMarker("FootQA.ItemVisibilityControl");
        var tagMarker=new ProfilerMarker("FootQA.ItemTagControl");
        bool oldEditor=ProfilerDriver.profileEditor,oldAlloc=Profiler.enableAllocationCallstacks,oldEnabled=ProfilerDriver.enabled;
        long visibility=0,tags=0;int visibilityEvents=0,tagEvents=0,visibilitySamples=0,tagSamples=0;
        double toggleMs=0,tagMs=0;var exampleStacks=new Dictionary<string,object>();
        try
        {
            ProfilerDriver.enabled=false;ProfilerDriver.profileEditor=false;Profiler.enableAllocationCallstacks=true;ProfilerDriver.ClearAllFrames();
            ProfilerDriver.enabled=true;await FU.Frames(4);
            using(visibilityMarker.Auto())for(int n=0;n<cycles;n++){item.HideMesh();item.ShowMesh();}
            using(tagMarker.Auto())for(int n=0;n<cycles;n++)callback(trigger);
            await FU.Frames(4);ProfilerDriver.enabled=false;
            for(int f=ProfilerDriver.firstFrameIndex;f<=ProfilerDriver.lastFrameIndex;f++)using(var raw=ProfilerDriver.GetRawFrameDataView(f,0))
            {
                if(!raw.valid)continue;
                var parents=new List<(string name,int remaining)>();
                for(int i=0;i<raw.sampleCount;i++)
                {
                    while(parents.Count>0&&parents[parents.Count-1].remaining<=0)parents.RemoveAt(parents.Count-1);
                    string name=raw.GetMarkerName(raw.GetSampleMarkerId(i));
                    if(name=="FootQA.ItemVisibilityControl"){visibilitySamples++;toggleMs+=raw.GetSampleTimeNs(i)/1000000d;}
                    if(name=="FootQA.ItemTagControl"){tagSamples++;tagMs+=raw.GetSampleTimeNs(i)/1000000d;}
                    if(name=="GC.Alloc"&&raw.GetSampleMetadataCount(i)>0)
                    {
                        string control=parents.Any(p=>p.name=="FootQA.ItemVisibilityControl")?"visibility":
                            parents.Any(p=>p.name=="FootQA.ItemTagControl")?"tag":null;
                        if(control!=null)
                        {
                            long bytes=raw.GetSampleMetadataAsLong(i,0);
                            if(control=="visibility"){visibility+=bytes;visibilityEvents++;}else{tags+=bytes;tagEvents++;}
                            if(!exampleStacks.ContainsKey(control))
                            {
                                var addresses=new List<ulong>();raw.GetSampleCallstack(i,addresses);
                                exampleStacks[control]=new{bytes,methods=addresses.Select(a=>{object info=raw.ResolveMethodInfo(a);return info.GetType().GetFields().ToDictionary(field=>field.Name,
                                    field=>field.Name.IndexOf("file",StringComparison.OrdinalIgnoreCase)>=0?Path.GetFileName(field.GetValue(info)?.ToString()):field.GetValue(info)?.ToString());}).ToArray()};
                            }
                        }
                    }
                    if(parents.Count>0){var p=parents[parents.Count-1];parents[parents.Count-1]=(p.name,p.remaining-1);}parents.Add((name,raw.GetSampleChildrenCount(i)));
                }
            }
        }finally{ProfilerDriver.enabled=false;ProfilerDriver.ClearAllFrames();ProfilerDriver.profileEditor=oldEditor;Profiler.enableAllocationCallstacks=oldAlloc;ProfilerDriver.enabled=oldEnabled;}
        if(visibilitySamples!=1||tagSamples!=1)throw new Exception("Expected exactly one native sample for each control");
        bool visible=Enumerable.Range(0,item.transform.childCount).All(n=>item.transform.GetChild(n).gameObject.activeSelf);
        FU.Save("Performance/ItemAllocationControl.json",new{cycles,visibilityBytes=visibility,tagBytes=tags,toggleMs,tagMs,visibilitySamples,tagSamples,visibilityEvents,tagEvents,exampleStacks,
            realPooledItem=item.typeItem.ToString(),children=item.transform.childCount,actualTrigger=ordinary.typeItem.ToString(),finalChildrenVisible=visible,
            method="Actual live pooled item HideMesh/ShowMesh in repeated pairs, and installed D3CoinRotation trigger delegate on a nonmoving Item-tagged collider without a rotation animation. Warmed calls enclosed in distinct native profiler markers; direct GC.Alloc events and addresses resolved from RawFrameDataView. Real pickup and obstacle tests are separate."});
        Is(visible,"Pooled visibility returns to original child activation state");
        P.ColActivate=true;A.ageless=false;await ToHome();
    });
}
