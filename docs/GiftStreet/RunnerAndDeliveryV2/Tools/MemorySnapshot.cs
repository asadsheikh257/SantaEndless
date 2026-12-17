using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Profiling;
using Unity.Profiling.Memory;
using Newtonsoft.Json;
public static class FUMemorySnapshot {
 const string Private="D:/Projects/SantaEndless_Backups/FullUpdate_29e7fb9_20261217/";
 static readonly BindingFlags F=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
 static object Prop(object o,string name)=>o.GetType().GetProperty(name,F).GetValue(o);
 static Array Read(object o,string name){object entry=Prop(o,name);uint n=(uint)entry.GetType().GetMethod("GetNumEntries",F).Invoke(entry,null);var method=entry.GetType().GetMethods(F).Single(m=>m.Name=="GetEntries");var element=method.GetParameters()[2].ParameterType.GetElementType().GetElementType();object[] args={0u,n,Array.CreateInstance(element,(int)n)};method.Invoke(entry,args);return (Array)args[2];}
 public static async Task<string> Run(){
  FU.Safe();await FU.Home();await FU.Frames(120);bool copy=File.Exists("COPY_MANIFEST.json");string label=copy?"CityCopyFresh":"HomePostCycles";string path=Private+label+".snap";bool existing=File.Exists(path);long used=Profiler.GetTotalAllocatedMemoryLong(),reserved=Profiler.GetTotalReservedMemoryLong(),managed=Profiler.GetMonoUsedSizeLong();if(!existing){var done=new TaskCompletionSource<bool>();MemoryProfiler.TakeSnapshot(path,(p,ok)=>done.TrySetResult(ok),CaptureFlags.ManagedObjects|CaptureFlags.NativeObjects|CaptureFlags.NativeAllocations|CaptureFlags.NativeAllocationSites);if(!await done.Task)throw new Exception("Native snapshot failed");}
  var asm=typeof(UnityEditor.Editor).Assembly;var rt=asm.GetType("UnityEditorInternal.Profiling.Memory.Experimental.MemorySnapshotFileReader");if(rt==null)rt=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditorInternal.Profiling.Memory.Experimental.MemorySnapshotFileReader")).First(t=>t!=null);var reader=Activator.CreateInstance(rt,F,null,new object[]{path},null);object snapshot=null;
  try{var st=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.Profiling.Memory.Experimental.PackedMemorySnapshot")).First(t=>t!=null);snapshot=Activator.CreateInstance(st,F,null,new[]{reader},null);var roots=Prop(snapshot,"nativeRootReferences");var ids=Read(roots,"id").Cast<long>().ToArray();var areas=Read(roots,"areaName").Cast<string>().ToArray();var names=Read(roots,"objectName").Cast<string>().ToArray();var bytes=Read(roots,"accumulatedSize").Cast<ulong>().ToArray();
   var rows=Enumerable.Range(0,ids.Length).Select(i=>new{id=ids[i],area=areas[i],name=names[i],bytes=bytes[i]}).OrderByDescending(x=>x.bytes).ToArray();var regions=Prop(snapshot,"nativeMemoryRegions");var regionNames=Read(regions,"memoryRegionName").Cast<string>().ToArray();var regionSizes=Read(regions,"addressSize").Cast<ulong>().ToArray();var parents=Read(regions,"parentIndex").Cast<int>().ToArray();
   FU.Save("Performance/NATIVE_MEMORY_AREAS"+(copy?"_CITY_FRESH":"")+".json",new{label,used,reserved,managed,counterTiming=existing?"Readback, after preserved snapshot":"Immediately before capture",snapshotUtc=File.GetLastWriteTimeUtc(path),privateSnapshot=path,bytes=new FileInfo(path).Length,method=(copy?"Fresh disposable Editor after matched-target route/street checks and inventory":"Owner Editor after ten mixed street cycles")+"; excluded from timed tests. Only aggregate area/object labels published; heap and raw snapshot remain private.",areas=rows.GroupBy(x=>x.area).Select(g=>new{area=g.Key,bytes=g.Sum(x=>(long)x.bytes),count=g.Count()}).OrderByDescending(x=>x.bytes),largest=rows.Take(100),regions=Enumerable.Range(0,regionNames.Length).Select(i=>new{name=regionNames[i],size=regionSizes[i],parent=parents[i]})});return rows.Length+" native root ownership records aggregated";
  }finally{if(snapshot is IDisposable disposable)disposable.Dispose();else if(reader is IDisposable d)d.Dispose();}
 }
}
