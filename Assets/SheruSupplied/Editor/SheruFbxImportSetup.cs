#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SheruSuppliedModel.Editor
{
    // Explicit setup only: importing this file does not change the game's player or scenes.
    public static class SheruFbxImportSetup
    {
        public const string ModelPath = "Assets/SheruSupplied/Models/Sheru_Mobile_Rigged.fbx";
        public const string TexturePath = "Assets/SheruSupplied/Textures/Sheru_Optimized_Albedo_4K.jpg";
        private const string MaterialPath = "Assets/SheruSupplied/Materials/Sheru_Albedo.mat";
        private const string VisualPrefabPath = "Assets/SheruSupplied/Prefabs/Sheru_Visual.prefab";

        private static readonly string[] BoneNames =
        {
            "Hips", "Spine", "Chest", "UpperChest", "Neck", "Head",
            "LeftShoulder", "LeftUpperArm", "LeftLowerArm", "LeftHand",
            "RightShoulder", "RightUpperArm", "RightLowerArm", "RightHand",
            "LeftUpperLeg", "LeftLowerLeg", "LeftFoot", "LeftToes",
            "RightUpperLeg", "RightLowerLeg", "RightFoot", "RightToes"
        };

        [MenuItem("Tools/Sheru/Configure supplied mobile model")]
        public static void ConfigureAssets()
        {
            AssetDatabase.Refresh();
            GameObject imported = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            ModelImporter importer = AssetImporter.GetAtPath(ModelPath) as ModelImporter;
            if (imported == null || importer == null)
                throw new InvalidOperationException("Copy the package's Assets/SheruSupplied folder into this project first.");

            Transform[] transforms = imported.GetComponentsInChildren<Transform>(true);
            var available = new HashSet<string>(transforms.Select(t => t.name));
            var human = new List<HumanBone>();
            foreach (string boneName in BoneNames)
            {
                string humanName = HumanTrait.BoneName.FirstOrDefault(n => n.Replace(" ", "") == boneName);
                if (!available.Contains(boneName) || humanName == null)
                    throw new InvalidOperationException("Humanoid mapping needs inspection: " + boneName);
                human.Add(new HumanBone
                {
                    boneName = boneName,
                    humanName = humanName,
                    limit = new HumanLimit { useDefaultValues = true }
                });
            }

            var skeleton = transforms.Select(t => new SkeletonBone
            {
                name = t.name,
                position = t.localPosition,
                rotation = t.localRotation,
                scale = t.localScale
            }).ToArray();

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.humanDescription = new HumanDescription
            {
                human = human.ToArray(), skeleton = skeleton,
                upperArmTwist = 0.5f, lowerArmTwist = 0.5f,
                upperLegTwist = 0.5f, lowerLegTwist = 0.5f,
                armStretch = 0.05f, legStretch = 0.05f, feetSpacing = 0f,
                hasTranslationDoF = false
            };
            importer.importAnimation = false; // Retarget the existing runner clips.
            importer.optimizeGameObjects = false; // Equipment requires accessible bones.
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.isReadable = false;
            importer.globalScale = 1f;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.importNormals = ModelImporterNormals.Import;
            importer.SaveAndReimport();

            Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Avatar>().FirstOrDefault();
            if (avatar == null || !avatar.isValid || !avatar.isHuman)
                throw new InvalidOperationException("Unity did not accept a Humanoid Avatar. Inspect its mapping/T-pose; do not report integration complete or rebuild the character geometry.");

            TextureImporter textureImporter = AssetImporter.GetAtPath(TexturePath) as TextureImporter;
            if (textureImporter == null)
                throw new InvalidOperationException("The supplied embedded-atlas texture is missing: " + TexturePath);
            textureImporter.textureType = TextureImporterType.Default;
            textureImporter.sRGBTexture = true;
            textureImporter.alphaSource = TextureImporterAlphaSource.None;
            textureImporter.mipmapEnabled = true;
            textureImporter.maxTextureSize = 4096;
            textureImporter.textureCompression = TextureImporterCompression.Compressed;
            TextureImporterPlatformSettings android = textureImporter.GetPlatformTextureSettings("Android");
            android.name = "Android";
            android.overridden = true;
            android.maxTextureSize = 4096;
            android.format = TextureImporterFormat.ETC2_RGB4;
            android.compressionQuality = 75;
            textureImporter.SetPlatformTextureSettings(android);
            textureImporter.SaveAndReimport();

            EnsureFolder("Assets/SheruSupplied/Materials");
            EnsureFolder("Assets/SheruSupplied/Prefabs");
            Shader shader = Shader.Find("Sheru/Curved Albedo Double Sided") ?? Shader.Find("DenvzlaEstudio/Curved/CurvedSurface");
            bool curved = shader != null;
            if (!curved) shader = Shader.Find("Standard");
            if (shader == null) throw new InvalidOperationException("No compatible Built-in preview shader found.");
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            material.shader = shader;
            material.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            material.SetColor("_Color", Color.white);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.15f);
            EditorUtility.SetDirty(material);

            var previewScene = EditorSceneManager.NewPreviewScene();
            try
            {
                imported = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(imported, previewScene);
                instance.name = "Sheru_Visual";
                foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>(true))
                    renderer.sharedMaterial = material;
                Animator animator = instance.GetComponent<Animator>();
                if (animator != null) animator.applyRootMotion = false;
                PrefabUtility.SaveAsPrefabAsset(instance, VisualPrefabPath);
            }
            finally { EditorSceneManager.ClosePreviewScene(previewScene); }
            AssetDatabase.SaveAssets();
            Debug.Log("Sheru model import configured. Avatar valid/human: " + avatar.isValid + "/" + avatar.isHuman +
                      ". Visual prefab: " + VisualPrefabPath + ". Curved shader: " + curved +
                      ". The existing game's functional player root still needs replacement/wiring; follow CODEX_REPLACE_PLAYER.md.");
            if (!curved) Debug.LogWarning("Standard was used for standalone preview. Restore the project's curved-compatible material before game acceptance.");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
#endif
