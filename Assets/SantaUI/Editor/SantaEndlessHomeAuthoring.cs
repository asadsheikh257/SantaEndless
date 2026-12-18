using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SantaEndless.UI;

namespace SantaEndless.Editor
{
    // Run in the owner's native Editor. The runtime also hides the old button
    // so older saved scenes do not expose mode selection before this is applied.
    public static class SantaEndlessHomeAuthoring
    {
        const string HomeScene="Assets/SantaUI/Scenes/MainScene.unity";
        [MenuItem("Santa/Gameplay/Save Endless-only Home")]
        public static void SaveEndlessOnlyHome()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play Mode first.");
            var scene=SceneManager.GetActiveScene();
            if(scene.path!=HomeScene)
                throw new InvalidOperationException("Open the existing MainScene first; do not create a replacement.");
            SantaMainUI main=null;
            foreach(var root in scene.GetRootGameObjects())
            {
                main=root.GetComponentInChildren<SantaMainUI>(true);
                if(main) break;
            }
            if(!main) throw new InvalidOperationException("MainScene has no SantaMainUI.");
            var home=main.Panel("HomePanel");
            if(!home) throw new InvalidOperationException("No saved HomePanel.");
            int removed=0;
            foreach(var action in home.GetComponentsInChildren<SantaAction>(true))
            {
                if(action.action!="modes" && action.action!="selectMode") continue;
                if(!action.gameObject.activeSelf) continue;
                Undo.RecordObject(action.gameObject,"Hide obsolete mode button");
                action.gameObject.SetActive(false);
                PrefabUtility.RecordPrefabInstancePropertyModifications(action.gameObject);
                removed++;
            }
            if(removed>0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Save failed.");
            }
            Debug.Log("[Santa] Endless-only Home saved; disabled obsolete controls: "+removed);
        }
    }
}
