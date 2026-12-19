using System;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SantaEndless.UI;
using UnityEngine;
using Object = UnityEngine.Object;

// A short native smoke check using an isolated profile.
public static class RecoveryEditorSmoke
{
    const string Folder = "docs/Build/PackageRecovery/";
    static SantaMainUI Main => Object.FindAnyObjectByType<SantaMainUI>();
    static SantaGameUI Game => Object.FindAnyObjectByType<SantaGameUI>();
    static D3GameAttribute Run => D3GameAttribute.gameAttribute;

    static async Task Frames(int count)
    {
        for (int i = 0; i < count; i++) await Awaitable.NextFrameAsync();
    }

    static async Task Wait(Func<bool> ready, double timeout = 60)
    {
        double end = Time.realtimeSinceStartupAsDouble + timeout;
        while (!ready())
        {
            if (Time.realtimeSinceStartupAsDouble > end) throw new TimeoutException("Production smoke timed out.");
            await Frames(1);
        }
    }

    static async Task Shot(string name)
    {
        Canvas.ForceUpdateCanvases();
        await Frames(3);
        await Awaitable.EndOfFrameAsync();
        var image = ScreenCapture.CaptureScreenshotAsTexture();
        try { File.WriteAllBytes(Folder + name + ".png", image.EncodeToPNG()); }
        finally { Object.Destroy(image); }
    }

    public static async Task<object> RunChecks()
    {
        if (!Application.isPlaying || !File.Exists("Temp/PackageRecoveryQA/OwnerProfile.active"))
            throw new InvalidOperationException("Isolated Play Mode profile required.");
        await Wait(() => Main && Main.Ready && !SantaFlow.Busy && Main.CurrentPanel == "HomePanel");
        await Shot("EditorHome");
        Main.Command("play");
        await Wait(() => Game && Game.Ready && !SantaFlow.Busy && Game.CurrentPanel == "GameplayHUD");
        await Wait(() => Run && Run.isPlaying && !Run.pause && Game.gui.AutoRun && D3Controller.instace.ColActivate);
        float start = Run.distance;
        await Wait(() => Run.distance > start + 5 || Run.life <= 0, 8);
        if (Run.life <= 0 || Run.distance <= start)
            throw new Exception("Production run did not advance.");
        float distance = Run.distance;
        await Shot("EditorRunning");
        Game.Command("pause");
        await Wait(() => Game.CurrentPanel == "PausePanel" && Run.pause);
        float paused = Run.distance;
        await Frames(15);
        if (Mathf.Abs(Run.distance - paused) > .01f)
            throw new Exception("Paused run accrued distance.");
        Game.Command("resume");
        await Wait(() => Game.CurrentPanel == "GameplayHUD" && !Run.pause && Run.distance > paused + 1);
        string character = D3Controller.instace.Name;
        string route = Game.Route;
        Game.Command("home");
        await Wait(() => Main && Main.Ready && !SantaFlow.Busy && Main.CurrentPanel == "HomePanel");
        var result = new
        {
            coldHome = true, productionPlay = true, runningDistance = distance, pauseFrozen = true,
            resumed = true, returnedHome = true, character, route, sceneCount = UnityEngine.SceneManagement.SceneManager.sceneCount,
            frame = Time.frameCount, utc = DateTime.UtcNow
        };
        File.WriteAllText(Folder + "EditorSmoke.json", JsonConvert.SerializeObject(result, Formatting.Indented));
        return result;
    }
}
