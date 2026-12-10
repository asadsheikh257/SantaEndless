using System.Linq;using UnityEngine.SceneManagement;using UnityEditor;
return Enumerable.Range(0,SceneManager.sceneCount).Select(i=>{var s=SceneManager.GetSceneAt(i);return new{s.name,s.path,s.isDirty,s.isLoaded,active=s==SceneManager.GetActiveScene(),roots=s.isLoaded?s.GetRootGameObjects().Select(g=>g.name).ToArray():new string[0]};}).ToArray();
