using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using Microsoft.Win32;
using Newtonsoft.Json;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public static class OptionBOwnerAudit
{
    public static object Read()
    {
        var scene = SceneManager.GetActiveScene();
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Unity\UnityEditor\DefaultCompany\Santa Endless Runner");
        var values = key.GetValueNames().Where(name => !name.StartsWith("unity", StringComparison.OrdinalIgnoreCase)).OrderBy(name => name).Select(name => {
            object value = key.GetValue(name);
            return new { name, kind = key.GetValueKind(name).ToString(), value = value is byte[] bytes ? Convert.ToBase64String(bytes) : value.ToString() };
        }).ToArray();
        var encoded = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(values));
        string hash = BitConverter.ToString(SHA256.Create().ComputeHash(encoded)).Replace("-", "").ToLowerInvariant();
        return new { utc=DateTime.UtcNow, scene=scene.path, sceneDirty=scene.isDirty, playing=EditorApplication.isPlaying, paused=EditorApplication.isPaused,
            frame=Time.frameCount, panel=UnityEngine.Object.FindAnyObjectByType<SantaEndless.UI.SantaScreen>()?.CurrentPanel,
            progressKeys=values.Length, rawProgressSha256=hash, product=PlayerSettings.productName,
            memory=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(), reserved=UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong(),
            gcUsed=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(), gcReserved=UnityEngine.Profiling.Profiler.GetMonoHeapSizeLong(),
            assemblyCount=AppDomain.CurrentDomain.GetAssemblies().Length,
            dynamicHelpers=AppDomain.CurrentDomain.GetAssemblies().Count(a=>a.GetName().Name.StartsWith("PipelineRunScript_")) };
    }
}

