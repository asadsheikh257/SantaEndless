using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SantaEndless.UI
{
    // A transition-local ledger. Pooled owners must be restored by identity, not searched for.
    internal sealed class SantaOwnerState
    {
        D3GUIManager gui = D3GUIManager.instance;
        D3GameController game = D3GameController.instace;
        D3GameAttribute attributes = D3GameAttribute.gameAttribute;
        D3PatternSystem patterns = D3PatternSystem.instance;
        D3Controller player = D3Controller.instace;
        D3CameraFollow camera = D3CameraFollow.instace;
        D3SoundManager sound = D3SoundManager.instance;
        D3EnemyController enemy = D3EnemyController.instance;
        D3Item item = D3Item.instance;
        D3Building building = D3Building.instance;
        D3WorldCurver curver = D3WorldCurver.WorldCurver;
        D3PanelBestScore best = D3PanelBestScore.instance;
        D3ShopCharacter shop = D3ShopCharacter.instace;
        D3TitleCharacter title = D3TitleCharacter.instance;
        D3LevelSystemManager levels = D3LevelSystemManager.Instance;
        EventSystem events = EventSystem.current;
        InputActionAsset actions;
        string inputOverrides;
        int level;
        bool levelEnabled;
        Vector4 curvature = Shader.GetGlobalVector("_Curvature");
        float curveDistance = Shader.GetGlobalFloat("_Distance");
        readonly List<AudioSource> playingAudio = new List<AudioSource>();

        internal SantaOwnerState(Scene source)
        {
            if (levels) { level = levels.CurrentLevel; levelEnabled = levels.EnabledLevelSystem; }
            actions = Resources.Load<InputActionAsset>("Input/InfiniteRunnerControls");
            if (actions) inputOverrides = actions.SaveBindingOverridesAsJson();
            foreach (var root in source.GetRootGameObjects())
                foreach (var audio in root.GetComponentsInChildren<AudioSource>(true))
                    if (audio.isPlaying) playingAudio.Add(audio);
        }

        internal void PauseAudio() { foreach (var audio in playingAudio) if (audio) audio.Pause(); }

        internal void Restore()
        {
            D3GUIManager.instance = gui ? gui : null;
            D3GameController.instace = game ? game : null;
            D3GameAttribute.gameAttribute = attributes ? attributes : null;
            D3PatternSystem.instance = patterns ? patterns : null;
            D3Controller.instace = player ? player : null;
            D3CameraFollow.instace = camera ? camera : null;
            D3SoundManager.instance = sound ? sound : null;
            D3EnemyController.instance = enemy ? enemy : null;
            D3Item.instance = item ? item : null;
            D3Building.instance = building ? building : null;
            D3WorldCurver.WorldCurver = curver ? curver : null;
            D3PanelBestScore.instance = best ? best : null;
            D3ShopCharacter.instace = shop ? shop : null;
            D3TitleCharacter.instance = title ? title : null;
            D3LevelSystemManager.RestoreTransitionOwner(levels ? levels : null);
            if (levels) { levels.CurrentLevel = level; levels.EnabledLevelSystem = levelEnabled; }
            if (actions && inputOverrides != null) actions.LoadBindingOverridesFromJson(inputOverrides);
            Shader.SetGlobalVector("_Curvature", curvature);
            Shader.SetGlobalFloat("_Distance", curveDistance);
            foreach (var audio in playingAudio) if (audio) audio.UnPause();
        }

        // EventSystem.OnEnable registers the source again after overlap suspension.
        // Selecting it while disabled logs an "unknown EventSystem" error in uGUI.
        internal void RestoreInputOwner()
        {
            if (events && events.isActiveAndEnabled) EventSystem.current = events;
        }

        internal void Release()
        {
            gui = null; game = null; attributes = null; patterns = null; player = null;
            camera = null; sound = null; enemy = null; item = null; building = null;
            curver = null; best = null; shop = null; title = null; levels = null;
            events = null; actions = null; inputOverrides = null; playingAudio.Clear();
        }
    }
}
