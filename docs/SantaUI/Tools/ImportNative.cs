using UnityEditor; using UnityEngine; using System.Linq;
SantaEndless.UI.Editor.SantaUIAtlasAuthoring.Import("D:/Projects/Santa_UI_Atlas_Package");
return new { atlases=AssetDatabase.FindAssets("t:SpriteAtlas").Select(AssetDatabase.GUIDToAssetPath).ToArray(), playing=EditorApplication.isPlaying };
