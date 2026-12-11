using UnityEngine;using UnityEditor;using UnityEngine.SceneManagement;
return new{scene=SceneManager.GetActiveScene().name,EditorApplication.isPlaying,EditorApplication.isPaused,savedLives=D3GameData.LoadLife(),title=D3TitleCharacter.instance?D3TitleCharacter.instance.NoLifeGUI.activeInHierarchy:false,game=!!D3Controller.instace};
