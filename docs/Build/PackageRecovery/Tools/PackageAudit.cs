using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;

public static class RecoveryPackageAudit
{
    const string Folder = "docs/Build/PackageRecovery/";
    static readonly Dictionary<string, string> Candidates = new Dictionary<string, string>
    {
        { "com.unity.ai.assistant", @"Unity\.AI\.Assistant|Unity\.AI\.Toolkit" },
        { "com.unity.ai.inference", @"Unity\.InferenceEngine|Unity\.Sentis|ModelAsset|ModelLoader|WorkerFactory" },
        { "com.unity.ai.navigation", @"Unity\.AI\.Navigation|NavMeshAgent|NavMeshSurface|NavMeshLink|NavMeshObstacle" },
        { "com.unity.cinemachine", @"Cinemachine" },
        { "com.unity.collab-proxy", @"Unity\.Collab|Unity\.PlasticSCM" },
        { "com.unity.ide.rider", @"JetBrains|Rider" },
        { "com.unity.learn.iet-framework", @"Unity\.Tutorials|TutorialContainer|TutorialPage" },
        { "com.unity.microsoft.gdk", @"Microsoft\.GDK|Microsoft\.Xbox|UnityEngine\.GameCore|XGameRuntime|GamingServices" },
        { "com.unity.microsoft.gdk.tools", @"Microsoft\.GDK|Microsoft\.Xbox|UnityEngine\.GameCore|XGameRuntime|GamingServices" },
        { "com.unity.multiplayer.center", @"Unity\.Multiplayer|Unity\.Netcode" },
        { "com.unity.timeline", @"UnityEngine\.Timeline|Unity\.Timeline|PlayableDirector|TimelineAsset" },
        { "com.unity.visualscripting", @"Unity\.VisualScripting|ScriptMachine|StateMachine\b|GraphReference|FlowMachine|GetOrAddComponent" }
    };

    public static object Inspect()
    {
        var packages = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();
        var assets = AssetDatabase.GetAllAssetPaths().Where(path => path.StartsWith("Assets/", StringComparison.Ordinal)).ToArray();
        var sources = assets.Where(path => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) ||
            path.EndsWith(".asmdef", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".asmref", StringComparison.OrdinalIgnoreCase))
            .Where(File.Exists).ToDictionary(path => path, File.ReadAllLines);
        var nativeAssets = assets.Where(path => new[] { ".unity", ".prefab", ".asset", ".controller", ".overrideController",
            ".mat", ".playable", ".shadergraph", ".vfx" }.Contains(Path.GetExtension(path).ToLowerInvariant())).ToArray();
        var dependencies = AssetDatabase.GetDependencies(nativeAssets, true);
        var packageReferences = dependencies.Where(path => path.StartsWith("Packages/", StringComparison.Ordinal)).Distinct().ToArray();
        var evidence = Candidates.Select(candidate =>
        {
            var pattern = new Regex(candidate.Value);
            var hits = sources.SelectMany(source => source.Value.Select((line, index) => new { line, index })
                .Where(value => pattern.IsMatch(value.line)).Select(value => new
                {
                    path = source.Key, line = value.index + 1, text = value.line.Trim()
                })).ToArray();
            string prefix = "Packages/" + candidate.Key + "/";
            var references = packageReferences.Where(path => path.StartsWith(prefix, StringComparison.Ordinal)).ToArray();
            var dependents = packages.Where(package => package.dependencies.Any(dep => dep.name == candidate.Key))
                .Select(package => package.name).OrderBy(name => name).ToArray();
            return new
            {
                package = candidate.Key,
                version = packages.FirstOrDefault(package => package.name == candidate.Key)?.version,
                sourceHits = hits, assetReferences = references, dependents
            };
        }).ToArray();
        File.WriteAllText(Folder + "PackageUsageAudit.json", JsonConvert.SerializeObject(new
        {
            sourceFiles = sources.Count, nativeAssets = nativeAssets.Length, evidence, utc = DateTime.UtcNow
        }, Formatting.Indented));
        File.WriteAllText(Folder + "PackagesBeforeCleanup.json", JsonConvert.SerializeObject(packages
            .OrderBy(package => package.name).Select(package => new
            {
                package.name, package.version, package.isDirectDependency, dependencies = package.dependencies.Select(dep => dep.name).ToArray()
            }).ToArray(), Formatting.Indented));
        return new
        {
            sources = sources.Count, assets = nativeAssets.Length,
            candidates = evidence.Select(row => new
            {
                row.package, sources = row.sourceHits.Length, references = row.assetReferences.Length, row.dependents
            }).ToArray()
        };
    }

    public static object VerifyCleanup()
    {
        var packages = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();
        var before = Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(Folder + "PackagesBeforeCleanup.json"));
        var afterNames = packages.Select(package => package.name).ToHashSet();
        string[] expected = Candidates.Keys.Where(name => name != "com.unity.cinemachine").ToArray();
        var stillInstalled = expected.Where(afterNames.Contains).ToArray();
        if (stillInstalled.Length != 0) throw new InvalidOperationException("Still installed: " + string.Join(", ", stillInstalled));
        foreach (string retained in new[] { "com.unity.ads", "com.unity.purchasing", "com.unity.cinemachine",
            "com.unity.pipeline", "com.unity.nuget.newtonsoft-json", "com.unity.nuget.mono-cecil",
            "com.unity.render-pipelines.universal", "com.unity.ugui", "com.unity.inputsystem" })
            if (!afterNames.Contains(retained)) throw new InvalidOperationException("Required package missing: " + retained);
        var removed = before.Where(row => !afterNames.Contains((string)row["name"]))
            .Select(row => new { name = (string)row["name"], version = (string)row["version"], direct = (bool)row["isDirectDependency"] }).ToArray();
        var changedVersions = before.Where(row => afterNames.Contains((string)row["name"]))
            .Where(row => packages.First(package => package.name == (string)row["name"]).version != (string)row["version"])
            .Select(row => new { name = (string)row["name"], before = (string)row["version"],
                after = packages.First(package => package.name == (string)row["name"]).version }).ToArray();
        File.WriteAllText(Folder + "PackagesAfterCleanup.json", JsonConvert.SerializeObject(packages
            .OrderBy(package => package.name).Select(package => new
            {
                package.name, package.version, package.isDirectDependency, dependencies = package.dependencies.Select(dep => dep.name).ToArray()
            }).ToArray(), Formatting.Indented));
        var result = new { before = before.Count, after = packages.Length, removedDirect = removed.Count(row => row.direct),
            removedTransitive = removed.Count(row => !row.direct), removed, changedVersions, utc = DateTime.UtcNow };
        File.WriteAllText(Folder + "PackageCleanup.json", JsonConvert.SerializeObject(result, Formatting.Indented));
        return result;
    }
}
