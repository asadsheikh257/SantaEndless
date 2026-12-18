using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FootQASetup
{
    public const string Product = "Santa Foot Contact QA 20261218";
    public const string Company = "SantaEndless Isolated Editor QA";
    public static object Prepare()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !Application.dataPath.Contains("/SantaFootContactQA/Assets"))
            throw new InvalidOperationException("Private QA Editor required");
        PlayerSettings.companyName = Company;
        PlayerSettings.productName = Product;
        EditorSceneManager.OpenScene("Assets/SantaUI/Scenes/LoadingScene.unity", OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Temp/FootContactQA");
        File.WriteAllText("AgentQA/IsolatedProfile.active", Product);
        return new { settingsCompany=PlayerSettings.companyName, settingsProduct=PlayerSettings.productName, runtimeCompany=Application.companyName, runtimeProduct=Application.productName, scene=EditorSceneManager.GetActiveScene().path, Application.unityVersion, pid=System.Diagnostics.Process.GetCurrentProcess().Id };
    }
    public static object ResetProfile()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || PlayerSettings.companyName != Company || PlayerSettings.productName != Product || Application.companyName != Company || Application.productName != Product)
            throw new InvalidOperationException("Isolated prefs required");
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        return new { reset=true, product=Application.productName };
    }
    public static object Close()
    {
        if (!Application.dataPath.Contains("/SantaFootContactQA/Assets") || EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Private stopped Editor required");
        EditorApplication.delayCall += () => EditorApplication.Exit(0);
        return new { closing=true };
    }
}
