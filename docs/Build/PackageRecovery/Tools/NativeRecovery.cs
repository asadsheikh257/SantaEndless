using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Explicit Editor verification and temporary test-build setup. No startup hook.
public static class NativeRecovery
{
    const string Report = "docs/Build/PackageRecovery/";
    const string Backup = "SourceArt/PackageRecovery_20261219/Before/";
    const string RegistryPrefix = @"Software\Unity\UnityEditor\";

    static string RegistryPath => RegistryPrefix + PlayerSettings.companyName + @"\" + PlayerSettings.productName;

    static JArray Progress()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RegistryPath);
        return key == null ? new JArray() : JArray.FromObject(key.GetValueNames()
            .Where(name => !name.StartsWith("unity", StringComparison.OrdinalIgnoreCase))
            .OrderBy(name => name).Select(name =>
            {
                object value = key.GetValue(name);
                return new
                {
                    name, kind = key.GetValueKind(name).ToString(),
                    value = value is byte[] bytes ? Convert.ToBase64String(bytes) : value.ToString()
                };
            }));
    }

    static string Hash(JToken value)
    {
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(value.ToString(Formatting.None));
        return BitConverter.ToString(SHA256.Create().ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
    }

    static void Write(string path, object value) =>
        File.WriteAllText(path, JsonConvert.SerializeObject(value, Formatting.Indented));

    static object Settings() => new
    {
        editor = Application.unityVersion,
        product = PlayerSettings.productName,
        company = PlayerSettings.companyName,
        identifier = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android),
        version = PlayerSettings.bundleVersion,
        versionCode = PlayerSettings.Android.bundleVersionCode,
        backend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android).ToString(),
        architectures = PlayerSettings.Android.targetArchitectures.ToString(),
        minSdk = PlayerSettings.Android.minSdkVersion.ToString(),
        targetSdk = PlayerSettings.Android.targetSdkVersion.ToString(),
        customKeystore = PlayerSettings.Android.useCustomKeystore,
        EditorUserBuildSettings.buildAppBundle,
        EditorUserBuildSettings.exportAsGoogleAndroidProject,
        EditorUserBuildSettings.development,
        EditorUserBuildSettings.allowDebugging,
        EditorUserBuildSettings.connectProfiler,
        target = EditorUserBuildSettings.activeBuildTarget.ToString(),
        profile = AssetDatabase.GetAssetPath(UnityEditor.Build.Profile.BuildProfile.GetActiveBuildProfile()),
        sceneSetup = EditorSceneManager.GetSceneManagerSetup().Select(scene => new
            { scene.path, scene.isLoaded, scene.isActive }).ToArray(),
        sceneDirty = Enumerable.Range(0, SceneManager.sceneCount).Any(index => SceneManager.GetSceneAt(index).isDirty),
        scenes = EditorBuildSettings.scenes.Select(scene => new { scene.path, scene.enabled }).ToArray(),
        renderPipeline = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline
            ? AssetDatabase.GetAssetPath(UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline) : "",
        qualityPipeline = QualitySettings.renderPipeline ? AssetDatabase.GetAssetPath(QualitySettings.renderPipeline) : "",
        quality = QualitySettings.GetQualityLevel()
    };

    public static object Snapshot()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(Backup + "NativeSettings.json"))
            throw new InvalidOperationException("Stopped Editor and fresh backup required.");
        var settings = Settings();
        var progress = Progress();
        Write(Backup + "NativeSettings.json", settings);
        Write(Backup + "Progress.json", progress);
        Write(Backup + "RegistryPath.json", RegistryPath);
        Write(Report + "NativeSettingsBefore.json", settings);
        var result = new { progressKeys = progress.Count, progressSha256 = Hash(progress), editor = Application.unityVersion };
        Write(Report + "ProgressBefore.json", result);
        return result;
    }

    public static object ConfigureTestApk()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Stop Play Mode before a build.");
        var before = JObject.Parse(File.ReadAllText(Backup + "NativeSettings.json"));
        string original = (string)before["identifier"];
        string testId = original + ".test";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, testId);
        PlayerSettings.Android.useCustomKeystore = false;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        var result = new
        {
            identifier = testId, development = true, debugSigning = !PlayerSettings.Android.useCustomKeystore,
            appBundle = EditorUserBuildSettings.buildAppBundle,
            exportProject = EditorUserBuildSettings.exportAsGoogleAndroidProject,
            backend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android).ToString(),
            architectures = PlayerSettings.Android.targetArchitectures.ToString()
        };
        Write(Report + "TestApkSettings.json", result);
        return result;
    }

    public static object InstallKotlinAlignment()
    {
        const string path = "Assets/Plugins/Android/mainTemplate.gradle";
        const string dependency = "    implementation platform('org.jetbrains.kotlin:kotlin-bom:1.8.22')";
        if (EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer)
            throw new InvalidOperationException("An idle Edit Mode project is required.");
        if (!AssetDatabase.IsValidFolder("Assets/Plugins")) AssetDatabase.CreateFolder("Assets", "Plugins");
        if (!AssetDatabase.IsValidFolder("Assets/Plugins/Android")) AssetDatabase.CreateFolder("Assets/Plugins", "Android");
        string installed = Path.Combine(EditorApplication.applicationContentsPath,
            "PlaybackEngines/AndroidPlayer/Tools/GradleTemplates/mainTemplate.gradle");
        bool existed = File.Exists(path);
        string template = File.ReadAllText(existed ? path : installed);
        if (!template.Contains("org.jetbrains.kotlin:kotlin-bom:"))
        {
            const string marker = "dependencies {";
            if (template.IndexOf(marker, StringComparison.Ordinal) != template.LastIndexOf(marker, StringComparison.Ordinal) ||
                !template.Contains(marker) || !template.Contains("**DEPS**"))
                throw new InvalidOperationException("Unexpected Gradle template. Inspect before changing it.");
            if (existed) File.Copy(path, Backup + "Existing-mainTemplate.gradle", false);
            template = template.Replace(marker, marker + "\n" +
                "    // Align the legacy jdk7/jdk8 artifacts with the resolved Kotlin standard library.\n" + dependency);
            File.WriteAllText(path, template);
        }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var result = new
        {
            path, guid = AssetDatabase.AssetPathToGUID(path), reusedExistingTemplate = existed,
            dependency = "org.jetbrains.kotlin:kotlin-bom:1.8.22",
            sourceTemplate = installed, substitutionsRetained = template.Contains("**DEPS**") && template.Contains("**APPLY_PLUGINS**")
        };
        Write(Report + "KotlinAlignment.json", result);
        return result;
    }

    public static object RestoreAndVerify()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Stopped Editor required.");
        var before = JObject.Parse(File.ReadAllText(Backup + "NativeSettings.json"));
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, (string)before["identifier"]);
        PlayerSettings.Android.useCustomKeystore = (bool)before["customKeystore"];
        EditorUserBuildSettings.buildAppBundle = (bool)before["buildAppBundle"];
        EditorUserBuildSettings.exportAsGoogleAndroidProject = (bool)before["exportAsGoogleAndroidProject"];
        EditorUserBuildSettings.development = (bool)before["development"];
        EditorUserBuildSettings.allowDebugging = (bool)before["allowDebugging"];
        EditorUserBuildSettings.connectProfiler = (bool)before["connectProfiler"];
        var after = JToken.FromObject(Settings());
        var originalProgress = JArray.Parse(File.ReadAllText(Backup + "Progress.json"));
        var currentProgress = Progress();
        bool settingsEqual = JToken.DeepEquals(before, after);
        bool progressEqual = RegistryPath == JsonConvert.DeserializeObject<string>(File.ReadAllText(Backup + "RegistryPath.json")) &&
            JToken.DeepEquals(originalProgress, currentProgress);
        var result = new
        {
            settingsEqual, progressEqual, progressKeys = currentProgress.Count,
            progressSha256 = Hash(currentProgress), playing = EditorApplication.isPlaying,
            utc = DateTime.UtcNow
        };
        Write(Report + "NativeSettingsAfter.json", after);
        Write(Report + "Restoration.json", result);
        if (!settingsEqual || !progressEqual)
            throw new InvalidOperationException("Owner settings or progress differ. Inspect restoration report.");
        return result;
    }

    public static object CompareSerializedPlayerSettings()
    {
        var current = Unsupported.GetSerializedAssetInterfaceSingleton("PlayerSettings");
        var detached = UnityEditorInternal.InternalEditorUtility.LoadSerializedFileAndForget(
            Backup + "ProjectSettings/ProjectSettings.asset");
        try
        {
            if (detached.Length != 1 || detached[0].GetType() != current.GetType() || detached[0] == current)
                throw new InvalidOperationException("Expected a detached original PlayerSettings object.");
            var before = JToken.Parse(EditorJsonUtility.ToJson(detached[0]));
            var after = JToken.Parse(EditorJsonUtility.ToJson(current));
            var differences = new System.Collections.Generic.List<object>();
            void Diff(string path, JToken a, JToken b)
            {
                if (JToken.DeepEquals(a, b)) return;
                if (a is JObject left && b is JObject right)
                {
                    foreach (string key in left.Properties().Select(property => property.Name)
                        .Union(right.Properties().Select(property => property.Name)))
                        Diff(path + "/" + key, left[key], right[key]);
                }
                else differences.Add(new { path, before = a, after = b });
            }
            Diff("", before, after);
            Write(Backup + "PlayerSettingsDifferences.json", differences);
            return new { count = differences.Count, paths = JArray.FromObject(differences).Select(row => (string)row["path"]).ToArray() };
        }
        finally
        {
            foreach (var value in detached) if (value && value != current) UnityEngine.Object.DestroyImmediate(value);
        }
    }

    public static object SaveVerifiedOriginalPlayerSettings()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer)
            throw new InvalidOperationException("Stopped, idle Editor required.");
        var current = Unsupported.GetSerializedAssetInterfaceSingleton("PlayerSettings");
        var detached = UnityEditorInternal.InternalEditorUtility.LoadSerializedFileAndForget(
            Backup + "ProjectSettings/ProjectSettings.asset");
        try
        {
            if (detached.Length != 1 || detached[0].GetType() != current.GetType() || detached[0] == current ||
                !JToken.DeepEquals(JToken.Parse(EditorJsonUtility.ToJson(detached[0])),
                    JToken.Parse(EditorJsonUtility.ToJson(current))))
                throw new InvalidOperationException("Complete PlayerSettings must match the original before saving it.");
            const string path = "ProjectSettings/ProjectSettings.asset";
            UnityEditorInternal.InternalEditorUtility.SaveToSerializedFileAndForget(detached, path, false);
            string OriginalHash(string file) => BitConverter.ToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file)))
                .Replace("-", "").ToLowerInvariant();
            string beforeHash = OriginalHash(Backup + path);
            string afterHash = OriginalHash(path);
            var result = new { completeSerializedSettingsEqual = true, byteIdentical = beforeHash == afterHash, beforeHash, afterHash };
            Write(Report + "PlayerSettingsRestoration.json", result);
            return result;
        }
        finally
        {
            foreach (var value in detached) if (value && value != current) UnityEngine.Object.DestroyImmediate(value);
        }
    }

}
