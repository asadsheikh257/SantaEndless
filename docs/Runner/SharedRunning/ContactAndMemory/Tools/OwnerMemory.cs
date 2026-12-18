using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Profiling;
using Unity.Profiling.Memory;

public static class OwnerNativeMemoryAreas
{
    static readonly BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
    static object Property(object o,string name)=>o.GetType().GetProperty(name,Flags).GetValue(o);
    static Array Entries(object o,string name)
    {
        object entry=Property(o,name);uint count=(uint)entry.GetType().GetMethod("GetNumEntries",Flags).Invoke(entry,null);
        var method=entry.GetType().GetMethods(Flags).Single(m=>m.Name=="GetEntries");
        var element=method.GetParameters()[2].ParameterType.GetElementType().GetElementType();
        object[] args={0u,count,Array.CreateInstance(element,(int)count)};method.Invoke(entry,args);return (Array)args[2];
    }
    static void Save(object data){var path="docs/Runner/SharedRunning/ContactAndMemory/OwnerLongSession/Performance/NativeMemoryAreas.json";Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,Newtonsoft.Json.JsonConvert.SerializeObject(data,Newtonsoft.Json.Formatting.Indented));}
    public static async Task<string> Capture()
    {
        if(Application.dataPath.Replace('\\','/')!="D:/Projects/SheruKiAseiTesi/Assets")throw new Exception("Owner project only"); if(UnityEditor.EditorApplication.isPlaying && UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>()?.CurrentPanel!="FailPanel")throw new Exception("Owner run must have finished");
        string label="OwnerLongSession";
        string file=Path.Combine("D:/Projects/SheruKiAseiTesi/Temp/FootContactQA/Private",label+".snap");
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        long used=Profiler.GetTotalAllocatedMemoryLong(),reserved=Profiler.GetTotalReservedMemoryLong(),managed=Profiler.GetMonoUsedSizeLong(),heap=Profiler.GetMonoHeapSizeLong(),gfx=Profiler.GetAllocatedMemoryForGraphicsDriver();
        if(File.Exists(file))throw new Exception("Native snapshot already exists. Use a distinct evidence label.");
        var done=new TaskCompletionSource<bool>();
        MemoryProfiler.TakeSnapshot(file,(path,ok)=>done.TrySetResult(ok),CaptureFlags.NativeObjects|CaptureFlags.NativeAllocations|CaptureFlags.NativeAllocationSites);
        if(!await done.Task)throw new Exception("Actual native memory snapshot failed.");
        var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditorInternal.Profiling.Memory.Experimental.MemorySnapshotFileReader")).First(t=>t!=null);
        var reader=Activator.CreateInstance(type,Flags,null,new object[]{file},null);object snapshot=null;
        try{
            var snapshotType=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.Profiling.Memory.Experimental.PackedMemorySnapshot")).First(t=>t!=null);
            snapshot=Activator.CreateInstance(snapshotType,Flags,null,new[]{reader},null);
            var roots=Property(snapshot,"nativeRootReferences");
            var ids=Entries(roots,"id").Cast<long>().ToArray();var areas=Entries(roots,"areaName").Cast<string>().ToArray();var names=Entries(roots,"objectName").Cast<string>().ToArray();var bytes=Entries(roots,"accumulatedSize").Cast<ulong>().ToArray();
            var rows=Enumerable.Range(0,ids.Length).Select(i=>new{id=ids[i],area=areas[i],name=names[i],bytes=bytes[i]}).OrderByDescending(x=>x.bytes).ToArray();
            var regions=Property(snapshot,"nativeMemoryRegions");var regionNames=Entries(regions,"memoryRegionName").Cast<string>().ToArray();var regionSizes=Entries(regions,"addressSize").Cast<ulong>().ToArray();var parents=Entries(regions,"parentIndex").Cast<int>().ToArray();
            Save(new{label,utc=File.GetLastWriteTimeUtc(file),rawSnapshotBytes=new FileInfo(file).Length,used,reserved,managed,heap,gfx,records=rows.Length,rootBytes=rows.Sum(x=>(long)x.bytes),
                areas=rows.GroupBy(x=>x.area).Select(g=>new{area=g.Key,bytes=g.Sum(x=>(long)x.bytes),count=g.Count()}).OrderByDescending(x=>x.bytes),
                groups=rows.GroupBy(x=>new{x.area,x.name}).Select(g=>new{g.Key.area,g.Key.name,bytes=g.Sum(x=>(long)x.bytes),count=g.Count()}).OrderByDescending(x=>x.bytes).Take(180),
                regions=Enumerable.Range(0,regionNames.Length).Select(i=>new{name=regionNames[i],size=regionSizes[i],parent=parents[i]}),scope="Native read-only snapshot of the owner Editor after the existing run finished; scene differs from matched Home snapshots. Raw snapshot remains private.",scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path,panel=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>()?.CurrentPanel,profilerEnabled=UnityEditorInternal.ProfilerDriver.enabled,profileFrameCount=UnityEditorInternal.ProfilerDriver.lastFrameIndex-UnityEditorInternal.ProfilerDriver.firstFrameIndex,assemblyCount=AppDomain.CurrentDomain.GetAssemblies().Length});
            return rows.Length+" native root references read from the real snapshot";
        }finally{if(snapshot is IDisposable d)d.Dispose();else if(reader is IDisposable r)r.Dispose();}
    }
}
