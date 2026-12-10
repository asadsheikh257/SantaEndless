#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
public class D3LevelSystemData
{
    public int IDLevel;
    public bool LevelLocked = true;
    public int LevelRating;
#if UNITY_EDITOR
    [SerializeField, HideInInspector, FormerlySerializedAs("Scene")]
    private UnityEngine.Object editorSceneReference;

    public SceneAsset Scene
    {
        get => editorSceneReference as SceneAsset;
        set => editorSceneReference = value;
    }
#endif
    public string LevelScene;
}
