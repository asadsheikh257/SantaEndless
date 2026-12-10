using System;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine.SceneManagement;
if(EditorApplication.isPlaying)throw new Exception("Edit mode required");int changed=0;
foreach(string path in EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path)){var existing=SceneManager.GetSceneByPath(path);bool added=!existing.IsValid()||!existing.isLoaded;var scene=added?EditorSceneManager.OpenScene(path,OpenSceneMode.Additive):existing;
try{bool dirty=false;foreach(var canvas in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Canvas>(true)).Where(c=>c.isRootCanvas)){var safe=canvas.transform.Find("TopReservedContent90");if(!safe)continue;var fade=canvas.transform.Find("PanelFade");if(fade&&safe.GetSiblingIndex()>fade.GetSiblingIndex()){safe.SetSiblingIndex(fade.GetSiblingIndex());dirty=true;changed++;}}
if(dirty){EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}}
finally{if(added)EditorSceneManager.CloseScene(scene,true);}}
return new{correctedOverlayOrders=changed,reason="The existing full-screen fade must remain above the foreground content group."};
