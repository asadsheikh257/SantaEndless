using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static D3ADSTypeReward;
using static D3ItemShop;
using static D3SoundManager;

using UnityEngine.Advertisements;

[CustomEditor(typeof(D3TitleScene))]
public class D3TitleEsceneEditor : Editor
{
    private readonly string[] m_tabs = {
        "Game Config",
        "Level System + Scene Manager",
        "Audio Manager",
        "UI Manager",
        "Shop Manager + In App Purchasing",
        "ADS Manager",
        "Contact"
    };
    private int m_tabsSelected = -1;

    private D3TitleScene TitleScene;
    private D3TitleCharacter TitleSceneTC;
    private D3SoundManager GameS;
    private D3ShopCharacter GameShop;
    private D3HeroController itemTarget;
    private D3ADSManager AdsManager;
    private D3RewardWindow RewardWindow;
    private D3LevelSystem WindowLevelSystem;
    private D3LevelSystemManager LevelSystem;

    private SerializedObject SerializedTitleScene;
    private SerializedObject SerializedADSManager;
    private SerializedObject SerializedLevelSystem;
    private SerializedObject GameSS;
    private SerializedObject GameShopS;

    private Vector2 AdsScrollPos;
    private Vector2 LevelSystenScrollPos;

    private static Texture2D s_Logo;

    private int selectedWindow = 0;
    private readonly string[] uiWindows = {
        "None","Title Window","Settings Window","No Life Window","Shop Window","Hero Window","Reward Window"
    };

    private int SelectedFilter = 0;
    private string shopSearch = string.Empty;
    private bool compactShop;
    private bool compactLevels;
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DShopCompactView compactShopView = new InfiniteRunnerEngine3D.EditorTools.IRE3DShopCompactView();
    private readonly InfiniteRunnerEngine3D.EditorTools.IRE3DLevelReadView compactLevelView = new InfiniteRunnerEngine3D.EditorTools.IRE3DLevelReadView();
    private readonly string[] OptionsFilter = { "All Items", "Virtual Money", "Real Money", "None" };

    private enum ShopFilter { All, VirtualMoney, RealMoney, None }

    private bool MatchesFilter(D3ItemShop item, ShopFilter filter, bool iapEnabled)
    {
        return InfiniteRunnerEngine3D.EditorTools.IRE3DShopCompactView.Matches(item, (int)filter, iapEnabled, shopSearch);
    }

    private void OnEnable()
    {
        DisposeContext();
        EditorApplication.hierarchyChanged -= RefreshEditorContext;
        EditorApplication.hierarchyChanged += RefreshEditorContext;
        if (s_Logo == null) s_Logo = Resources.Load<Texture2D>("Img/D3Icon");

        TitleScene = (D3TitleScene)target;

        if (!TitleScene)
            return;

        TitleSceneTC = null;
        GameS = null;
        GameShop = null;
        AdsManager = null;
        RewardWindow = null;
        WindowLevelSystem = null;
        LevelSystem = null;
        itemTarget = null;

        // TitleCharacter
        var titleChars = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.ResolvedCandidates<D3TitleCharacter>(target);
        if (titleChars.Length == 1)
        {
            TitleSceneTC = titleChars[0];
            SerializedTitleScene = new SerializedObject(TitleSceneTC);

            if (TitleSceneTC?.RewardWindow)
            {
                RewardWindow = TitleSceneTC.RewardWindow.GetComponent<D3RewardWindow>();
                if (!RewardWindow)
                    Debug.LogWarning("<b>ERROR</b> D3RewardWindow Script not found in the scene. Consider re-creating the scene or comparing with demo.");
            }

            if (TitleSceneTC?.HeroController)
            {
                itemTarget = TitleSceneTC.HeroController.GetComponent<D3HeroController>();
                if (!itemTarget)
                    Debug.LogWarning("<b>ERROR</b> D3HeroController is not installed in this scene. Check ADS manager tab of 3DRunnerEditor for more info.");
            }

            if (TitleSceneTC?.LevelSystemManager)
            {
                LevelSystem = TitleSceneTC.LevelSystemManager;
                SerializedLevelSystem = new SerializedObject(LevelSystem);
            }
            if (TitleSceneTC?.WindowLevelSystem)
            {
                WindowLevelSystem = TitleSceneTC.WindowLevelSystem;
            }
        }
        else
        {
            Debug.LogWarning("<b>ERROR</b> D3TitleCharacter not found in scene. Consider re-creating or comparing with demo.");
        }

        // Sound manager
        var sm = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.ResolvedCandidates<D3SoundManager>(target);
        if (sm.Length == 1)
        {
            GameS = sm[0];
            GameSS = new SerializedObject(GameS);
        }
        else
        {
            Debug.LogWarning("<b>ERROR</b> D3SoundManager not found in scene. Consider re-creating or comparing with demo.");
        }

        // Shop
        var shops = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.ResolvedCandidates<D3ShopCharacter>(target);
        if (shops.Length == 1)
        {
            GameShop = shops[0];
            GameShopS = new SerializedObject(GameShop);
        }
        else
        {
            Debug.LogWarning("<b>ERROR</b> D3ShopCharacter not found in scene. Consider re-creating or comparing with demo.");
        }

        // ADS
        AdsManager = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Unique<D3ADSManager>(target);
        if (AdsManager)
        {
            SerializedADSManager = new SerializedObject(AdsManager);
        }
        else
        {
            Debug.LogWarning("<b>ERROR</b> ADS manager not installed in this scene. Check ADS manager tab of 3DRunnerEditor for more info.");
        }

        ValidateSceneWiring();
    }

    private void RefreshEditorContext() { if (target) { OnEnable(); Repaint(); } }
    private void DisposeContext()
    {
        SerializedTitleScene?.Dispose(); SerializedTitleScene = null;
        SerializedADSManager?.Dispose(); SerializedADSManager = null;
        SerializedLevelSystem?.Dispose(); SerializedLevelSystem = null;
        GameSS?.Dispose(); GameSS = null;
        GameShopS?.Dispose(); GameShopS = null;
    }
    private void SyncRelatedContext()
    {
        var levels = TitleSceneTC ? TitleSceneTC.LevelSystemManager : null;
        if (LevelSystem != levels)
        {
            SerializedLevelSystem?.Dispose();
            LevelSystem = levels;
            SerializedLevelSystem = levels ? new SerializedObject(levels) : null;
        }
        WindowLevelSystem = TitleSceneTC ? TitleSceneTC.WindowLevelSystem : null;
        itemTarget = TitleSceneTC && TitleSceneTC.HeroController ? TitleSceneTC.HeroController.GetComponent<D3HeroController>() : null;
        RewardWindow = TitleSceneTC && TitleSceneTC.RewardWindow ? TitleSceneTC.RewardWindow.GetComponent<D3RewardWindow>() : null;
    }
    private void OnDisable() { EditorApplication.hierarchyChanged -= RefreshEditorContext; DisposeContext(); }

    public override void OnInspectorGUI()
    {
        using var ire3dVisual = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginInspector(serializedObject, targets, "Title & Shop Scene", "Menus, shop, monetization and level flow");
        if (InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.DrawManagerContext(target)) OnEnable();
        SyncRelatedContext();
        using var ire3dChanges = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.TrackObjects(
            "Edit Title & Shop Scene", TitleSceneTC, GameS, GameShop, itemTarget, AdsManager, RewardWindow, WindowLevelSystem, LevelSystem);
        EditorGUI.BeginChangeCheck();

        var center = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        if (TitleScene)
        {
            if (!Application.isPlaying)
            {
                TabManager();
            }
            else
            {
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Label("Not available in play mode", center);
                GUILayout.EndVertical();
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label("Title Scene Editor", EditorStyles.miniLabel);
                if (GUILayout.Button("Online Manual", GUILayout.Width(120f), GUILayout.Height(24f)))
                    Application.OpenURL("https://denvzla-estudio.gitbook.io/infinite-runner-engine-3d/");
            }
        }

        if (EditorGUI.EndChangeCheck() && !Application.isPlaying) { }
    }

    private void DeactivateOrAssign(string propertyName, string uiLabel)
    {
        // These references belong to the related character, not the inspected scene marker.
        // Serialize the actual owner so object-picker commands, Undo and prefab overrides persist.
        using var data = new SerializedObject(TitleSceneTC);
        var property = data.FindProperty(propertyName);
        var field = property.objectReferenceValue as GameObject;
        void DrawReference()
        {
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(property, new GUIContent(uiLabel));
            if (EditorGUI.EndChangeCheck() && data.ApplyModifiedProperties())
                InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(TitleSceneTC);
            field = property.objectReferenceValue as GameObject;
        }
        if (field)
        {
            EditorGUILayout.BeginHorizontal("GroupBox");
            DrawReference();
            using (new EditorGUI.DisabledScope(!field || !field.activeSelf))
            {
                if (GUILayout.Button("Deactivate", GUILayout.Width(92f)))
                {
                    Undo.RecordObject(field, "Deactivate UI Window");
                    field.SetActive(false);
                    InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(field);
                }
            }
            EditorGUILayout.EndHorizontal();
            return;
        }

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Space(10f);
        GUILayout.Label("ERROR: window not found, please assign:", EditorStyles.boldLabel);
        DrawReference();
        GUILayout.Space(10f);
        GUILayout.EndVertical();
    }

    private GUIStyle BoldLabel => EditorStyles.boldLabel;

    private void Separator(float space = 6f)
    {
        GUILayout.Space(space);
    }

    private void ValidateSceneWiring()
    {
        if (!TitleSceneTC) Debug.LogWarning("TitleSceneTC (D3TitleCharacter) is null.");
        if (!GameS) Debug.LogWarning("D3SoundManager not found or not assigned.");
        if (!GameShop) Debug.LogWarning("D3ShopCharacter not found or not assigned.");
        if (TitleSceneTC && TitleSceneTC.EnabledLevelSystem)
        {
            if (!TitleSceneTC.LevelSystemManager) Debug.LogWarning("LevelSystemManager not assigned in TitleSceneTC.");
            if (!TitleSceneTC.WindowLevelSystem) Debug.LogWarning("WindowLevelSystem not assigned in TitleSceneTC.");
        }
        if (TitleSceneTC)
        {
            if (!TitleSceneTC.TitleGUI) Debug.LogWarning("TitleGUI not assigned.");
            if (!TitleSceneTC.SettingGUI) Debug.LogWarning("SettingGUI not assigned.");
            if (!TitleSceneTC.NoLifeGUI) Debug.LogWarning("NoLifeGUI not assigned.");
            if (!TitleSceneTC.TextObject) Debug.LogWarning("TextObject (texts container) not assigned.");
            if (!TitleSceneTC.HeroController) Debug.LogWarning("HeroController (Window) not assigned.");
            if (!TitleSceneTC.ShopGui) Debug.LogWarning("ShopGui not assigned.");
            if (!TitleSceneTC.RewardWindow) Debug.LogWarning("RewardWindow not assigned.");
        }
    }

    private void TabManager()
    {
        EditorGUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        m_tabsSelected = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Tabs("TitleScene", m_tabs, m_tabsSelected);
        EditorGUILayout.EndVertical();

        if (m_tabsSelected < 0 || m_tabsSelected >= m_tabs.Length)
            return;

        if (!TitleSceneTC && (m_tabsSelected == 0 || m_tabsSelected == 1 || m_tabsSelected == 3 || m_tabsSelected == 5))
        {
            EditorGUILayout.HelpBox("Select a valid Title Character context above. This section requires its scene references.", MessageType.Info);
            return;
        }

        switch (m_tabs[m_tabsSelected])
        {
            case "Game Config": GameManager(); break;
            case "Level System + Scene Manager": LevelSystemManager(); break;
            case "Audio Manager": SoundManager(); break;
            case "UI Manager": UIManager(); break;
            case "Contact": Contact(); break;
            case "Shop Manager + In App Purchasing": ShopManager(); break;
            case "ADS Manager": ADSManager(); break;
        }
    }

    private void GameManager()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Game Configuration", "Initial resources and the title scene game flow.");
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        EditorGUI.BeginChangeCheck();

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        Separator(5f);
        GUILayout.Label("Level System", BoldLabel);
        Separator(10f);

        EditorGUILayout.TextArea("Life when starting the application for the first time: ", GUI.skin.GetStyle("HelpBox"));
        TitleSceneTC.lifeInitial = EditorGUILayout.IntField("Life for the First Time: ", TitleSceneTC.lifeInitial);

        Separator(10f);
        GUILayout.EndVertical();

        // Layout groups must close on every event, including navigation with no data edits.
        EditorGUI.EndChangeCheck();
        GUILayout.EndVertical();
    }

    private int audioFunctionFilter;
    private void SoundManager()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Audio Manager", "Music, effects and the existing sound catalogue.");
        if (!GameS) { EditorGUILayout.HelpBox("Choose the Sound Manager for this context before editing audio.", MessageType.Info); return; }
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        EditorGUI.BeginChangeCheck();

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        Separator(5f);
        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading("Audio System");
        Separator(10f);

        GameS.bgmSound = EditorGUILayout.ObjectField("Audio Source: ", GameS.bgmSound, typeof(AudioSource), true) as AudioSource;
        Separator();
        GameS.SFXSound = EditorGUILayout.ObjectField("SFX Source: ", GameS.SFXSound, typeof(AudioSource), true) as AudioSource;
        Separator();
        GameS.BGSound = EditorGUILayout.ObjectField("BG Music: ", GameS.BGSound, typeof(AudioClip), true) as AudioClip;
        InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.ClipInfo(GameS.BGSound);
        EditorGUILayout.HelpBox("Music and SFX use separate AudioSources. Sliders are optional volume controls; selecting a clip never plays a manager or changes saved volume.", MessageType.None);
        Separator();
        GameS.musicVolumeSlider = EditorGUILayout.ObjectField("Music Volume Slider: ", GameS.musicVolumeSlider, typeof(Slider), true) as Slider;
        Separator();
        GameS.SFXVolumeSlider = EditorGUILayout.ObjectField("SFX Volume Slider: ", GameS.SFXVolumeSlider, typeof(Slider), true) as Slider;
        Separator();

        GameSS.Update();

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading("Sound List ");
        Separator(10f);

        if (GUILayout.Button("Add New Custom Sound"))
        {
            GameS.sound_List.Add(new SoundGroup());

        }
        if (GameS.sound_List.Count > 1)
        {
            Separator();
            if (GUILayout.Button("Remove Last Custom Sound"))
            {
                GameS.sound_List.RemoveAt(GameS.sound_List.Count - 1);

            }
        }

        Separator();
        EditorGUILayout.TextArea("To play a custom sound you must call: D3SoundManager.instance.PlayingAudioClip(_soundName);", GUI.skin.GetStyle("HelpBox"));
        GUILayout.EndVertical();

        audioFunctionFilter = InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.AudioFilter(audioFunctionFilter);
        InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.AudioMissing(GameS, false);
        if (GameS.sound_List.Count > 0)
        {
            for (int i = 0; i < GameS.sound_List.Count; i++)
            {
                var sg = GameS.sound_List[i];
                if (sg == null) continue;
                if (audioFunctionFilter != 0 && InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.AudioGroup(sg.soundName) != audioFunctionFilter) continue;

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                Separator();

                EditorGUILayout.LabelField(InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.AudioDescription(GameS, i), EditorStyles.wordWrappedLabel);
                if (i == 0)
                {
                    GUILayout.Label("Default Sound: ", BoldLabel);
                    Separator();
                    sg.audioClip = EditorGUILayout.ObjectField("Audio Clip: ", sg.audioClip, typeof(AudioClip), true) as AudioClip;
                    Separator();
                    GUILayout.Label("Sound Name: " + sg.soundName);
                    if (sg.soundName != "Button" && GUILayout.Button("Use default Button sound name")) sg.soundName = "Button";
                }
                else
                {
                    GUILayout.Label("Custom Sound: ", BoldLabel);
                    Separator();
                    sg.audioClip = EditorGUILayout.ObjectField("Audio Clip: ", sg.audioClip, typeof(AudioClip), true) as AudioClip;
                    Separator();
                    sg.soundName = EditorGUILayout.TextField("Sound Name: ", sg.soundName);
                }

                InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.ClipInfo(sg.audioClip);
                GUILayout.EndVertical();
            }
        }

        GameSS.ApplyModifiedProperties();
        GUILayout.EndVertical();

        EditorGUI.EndChangeCheck();
        GUILayout.EndVertical();
    }

    private void UIManager()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("UI Manager", "Choose a window, review its references and activate it explicitly when editing is needed.");
        using (new EditorGUI.DisabledScope(!TitleSceneTC || Application.isPlaying))
            if (GUILayout.Button("Open UI Visual Editor")) InfiniteRunnerEngine3D.EditorTools.IRE3DUIVisualEditorWindow.Open(TitleSceneTC);
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        EditorGUI.BeginChangeCheck();

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        Separator(5f);
        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading("UI Manager");
        Separator(10f);

        selectedWindow = EditorGUILayout.Popup("Select Window to Edit: ", selectedWindow, uiWindows);

        switch (selectedWindow)
        {
            case 0:
                WindowsValidation();
                break;

            case 1: // Title Window
                WindowsValidation();
                if (TitleSceneTC?.TitleGUI && TitleSceneTC?.TextObject)
                {
                    InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton(
                        "Activate Title UI for editing", true, TitleSceneTC.TitleGUI, TitleSceneTC.TextObject);

                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Label("Title Window", BoldLabel);
                    Separator(10f);

                    TitleSceneTC.GameVersionInfo = EditorGUILayout.TextField("Game Version Info: ", TitleSceneTC.GameVersionInfo);
                    Separator();

                    TitleSceneTC.coinText = EditorGUILayout.ObjectField("Coin Text Object: ", TitleSceneTC.coinText, typeof(Text), true) as Text;
                    Separator();

                    TitleSceneTC.LifeText = EditorGUILayout.ObjectField("Life Text Object: ", TitleSceneTC.LifeText, typeof(Text), true) as Text;
                    Separator();

                    TitleSceneTC.GameVersionText = EditorGUILayout.ObjectField("Game Version Text: ", TitleSceneTC.GameVersionText, typeof(Text), true) as Text;
                    Separator();

                    TitleSceneTC.HoverBoardText = EditorGUILayout.ObjectField("HoverBoard Text  Object: ", TitleSceneTC.HoverBoardText, typeof(Text), true) as Text;
                    Separator();

                    TitleSceneTC.BestScoreText = EditorGUILayout.ObjectField("Best Score Text Object: ", TitleSceneTC.BestScoreText, typeof(Text), true) as Text;
                    Separator();

                    TitleSceneTC.BtnPlay = EditorGUILayout.ObjectField("Button Play: ", TitleSceneTC.BtnPlay, typeof(Button), true) as Button;
                    Separator();

                    TitleSceneTC.BtnShop = EditorGUILayout.ObjectField("Button Shop: ", TitleSceneTC.BtnShop, typeof(Button), true) as Button;

                    GUILayout.EndVertical();
                }
                break;

            case 2: // Settings Window
                WindowsValidation();
                if (TitleSceneTC?.SettingGUI)
                {
                    InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Settings UI for editing", true, TitleSceneTC.SettingGUI);
                    if (GameS)
                    {
                        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                        GUILayout.Label("Settings Window", BoldLabel);
                        Separator(10f);

                        GameS.musicVolumeSlider = EditorGUILayout.ObjectField("Music Volumen Slider: ", GameS.musicVolumeSlider, typeof(Slider), true) as Slider;
                        Separator();

                        GameS.SFXVolumeSlider = EditorGUILayout.ObjectField("SFX Volumen Slider: ", GameS.SFXVolumeSlider, typeof(Slider), true) as Slider;

                        Separator();
                        GUILayout.EndVertical();
                    }
                    else
                    {
                        OnEnable();
                    }
                }
                break;

            case 3: // No Life
                WindowsValidation();
                if (TitleSceneTC?.NoLifeGUI)
                {
                    InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate No Life UI for editing", true, TitleSceneTC.NoLifeGUI);
                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Label("No Life Window", BoldLabel);
                    Separator(10f);
                    EditorGUILayout.TextArea("This window contains an example script to add life or hoverboard with ads or purchase.", GUI.skin.GetStyle("HelpBox"));
                    GUILayout.EndVertical();
                }
                break;

            case 4: // Shop
                WindowsValidation();
                if (TitleSceneTC?.ShopGui)
                {
                    InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Shop UI for editing", true, TitleSceneTC.ShopGui);
                    if (GameShop)
                    {
                        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                        GUILayout.Label("Shop Window", BoldLabel);
                        Separator(10f);

                        GameShop.m_ContentHero = EditorGUILayout.ObjectField("Content Hero : ", GameShop.m_ContentHero, typeof(Transform), true) as Transform;
                        Separator();

                        GameShop.m_ContentHoverboard = EditorGUILayout.ObjectField("Content Hoverboard : ", GameShop.m_ContentHoverboard, typeof(Transform), true) as Transform;
                        Separator();

                        GameShop.m_ContentItems = EditorGUILayout.ObjectField("Content Items : ", GameShop.m_ContentItems, typeof(Transform), true) as Transform;
                        Separator();

                        GameShop.m_ContentNonConsumable = EditorGUILayout.ObjectField("Content Non Consumable : ", GameShop.m_ContentNonConsumable, typeof(Transform), true) as Transform;

                        GUILayout.EndVertical();
                    }
                    else
                    {
                        OnEnable();
                    }
                }
                break;

            case 5: // Hero
                WindowsValidation();
                if (TitleSceneTC?.HeroController)
                {
                    InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Hero UI for editing", true, TitleSceneTC.HeroController);
                    if (itemTarget)
                    {
                        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                        GUILayout.Label("Hero Upgrades Editor", BoldLabel);
                        Separator(10f);

                        GUILayout.Label("Basic", BoldLabel);
                        Separator();

                        itemTarget.ShopContoller = EditorGUILayout.ObjectField("Component Shop Contoller: ", itemTarget.ShopContoller, typeof(D3ShopCharacter), true) as D3ShopCharacter;
                        Separator();
                        itemTarget.NamePlayerText = EditorGUILayout.ObjectField("Player Name Text: ", itemTarget.NamePlayerText, typeof(Text), true) as Text;
                        Separator();
                        itemTarget.ImageButtonBuy = EditorGUILayout.ObjectField("Image Button Buy: ", itemTarget.ImageButtonBuy, typeof(Sprite), true) as Sprite;
                        Separator();
                        itemTarget.ImageButtonNoCoin = EditorGUILayout.ObjectField("Image Button No Coin: ", itemTarget.ImageButtonNoCoin, typeof(Sprite), true) as Sprite;
                        Separator();
                        itemTarget.BuyText = EditorGUILayout.TextField("Buy Text: ", itemTarget.BuyText);
                        Separator();
                        itemTarget.NOCoinText = EditorGUILayout.TextField("NO Coin Text: ", itemTarget.NOCoinText);
                        InfiniteRunnerEngine3D.EditorTools.IRE3DConfigurationUI.CompletedText(itemTarget);
                        Separator();
                        itemTarget.MultiplyPriceWhenPurchasing = EditorGUILayout.IntField("Cant Multiply Price When Purchasing :", itemTarget.MultiplyPriceWhenPurchasing);
                        Separator();

                        GUILayout.Label("Upgrades", BoldLabel);
                        Separator();

                        // Sprint
                        GUILayout.Label("Sprint", BoldLabel);
                        Separator();
                        itemTarget.PriceTextSprintTime = EditorGUILayout.ObjectField("Object Text Price: ", itemTarget.PriceTextSprintTime, typeof(Text), true) as Text;
                        Separator();
                        itemTarget.ScrollbarAddTimeSprintTime = EditorGUILayout.ObjectField("Object Slider: ", itemTarget.ScrollbarAddTimeSprintTime, typeof(Slider), true) as Slider;
                        Separator();
                        itemTarget.TextAddTimeSprintTime = EditorGUILayout.ObjectField("Object Text Add Time: ", itemTarget.TextAddTimeSprintTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                        Separator();
                        itemTarget.ButtonSprintTime = EditorGUILayout.ObjectField("Object Button: ", itemTarget.ButtonSprintTime, typeof(Button), true) as Button;
                        Separator();
                        itemTarget.ButtonTextSprintTime = EditorGUILayout.ObjectField("Object Text Button: ", itemTarget.ButtonTextSprintTime, typeof(Text), true) as Text;
                        Separator(10f);

                        // Special
                        GUILayout.Label("Special", BoldLabel);
                        Separator();
                        itemTarget.PriceTextSpecialTime = EditorGUILayout.ObjectField("Object Text Price: ", itemTarget.PriceTextSpecialTime, typeof(Text), true) as Text;
                        Separator();
                        itemTarget.ScrollbarAddTimeSpecialTime = EditorGUILayout.ObjectField("Object Slider: ", itemTarget.ScrollbarAddTimeSpecialTime, typeof(Slider), true) as Slider;
                        Separator();
                        itemTarget.TextAddTimeSpecialTime = EditorGUILayout.ObjectField("Object Text Add Time: ", itemTarget.TextAddTimeSpecialTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                        Separator();
                        itemTarget.ButtonSpecialTime = EditorGUILayout.ObjectField("Object Button: ", itemTarget.ButtonSpecialTime, typeof(Button), true) as Button;
                        Separator();
                        itemTarget.ButtonTextSpecialTime = EditorGUILayout.ObjectField("Object Text Button: ", itemTarget.ButtonTextSpecialTime, typeof(Text), true) as Text;
                        Separator(10f);

                        // Multiply
                        GUILayout.Label("Multiply", BoldLabel);
                        Separator();
                        itemTarget.PriceTextMultiplyTime = EditorGUILayout.ObjectField("Object Text Price: ", itemTarget.PriceTextMultiplyTime, typeof(Text), true) as Text;
                        Separator();
                        itemTarget.ScrollbarAddTimeMultiplyTime = EditorGUILayout.ObjectField("Object Slider: ", itemTarget.ScrollbarAddTimeMultiplyTime, typeof(Slider), true) as Slider;
                        Separator();
                        itemTarget.TextAddTimeMultiplyTime = EditorGUILayout.ObjectField("Object Text Add Time: ", itemTarget.TextAddTimeMultiplyTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                        Separator();
                        itemTarget.ButtonMultiplyTime = EditorGUILayout.ObjectField("Object Button: ", itemTarget.ButtonMultiplyTime, typeof(Button), true) as Button;
                        Separator();
                        itemTarget.ButtonTextMultiplyTime = EditorGUILayout.ObjectField("Object Text Button: ", itemTarget.ButtonTextMultiplyTime, typeof(Text), true) as Text;
                        Separator(10f);

                        // Magnet
                        GUILayout.Label("Magnet", BoldLabel);
                        Separator();
                        itemTarget.PriceTextMagnetTime = EditorGUILayout.ObjectField("Object Text Price: ", itemTarget.PriceTextMagnetTime, typeof(Text), true) as Text;
                        Separator();
                        itemTarget.ScrollbarAddTimeMagnetTime = EditorGUILayout.ObjectField("Object Slider: ", itemTarget.ScrollbarAddTimeMagnetTime, typeof(Slider), true) as Slider;
                        Separator();
                        itemTarget.TextAddTimeMagnetTime = EditorGUILayout.ObjectField("Object Text Add Time: ", itemTarget.TextAddTimeMagnetTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                        Separator();
                        itemTarget.ButtonMagnetTime = EditorGUILayout.ObjectField("Object Button: ", itemTarget.ButtonMagnetTime, typeof(Button), true) as Button;
                        Separator();
                        itemTarget.ButtonTextMagnetTime = EditorGUILayout.ObjectField("Object Text Button: ", itemTarget.ButtonTextMagnetTime, typeof(Text), true) as Text;
                        Separator(10f);

                        // Shield
                        GUILayout.Label("Shield", BoldLabel);
                        Separator();
                        itemTarget.PriceTextShieldTime = EditorGUILayout.ObjectField("Object Text Price: ", itemTarget.PriceTextShieldTime, typeof(Text), true) as Text;
                        Separator();
                        itemTarget.ScrollbarAddTimeShieldTime = EditorGUILayout.ObjectField("Object Slider: ", itemTarget.ScrollbarAddTimeShieldTime, typeof(Slider), true) as Slider;
                        Separator();
                        itemTarget.TextAddTimeShieldTime = EditorGUILayout.ObjectField("Object Text Add Time: ", itemTarget.TextAddTimeShieldTime, typeof(TextMeshProUGUI), true) as TextMeshProUGUI;
                        Separator();
                        itemTarget.ButtonShieldTime = EditorGUILayout.ObjectField("Object Button: ", itemTarget.ButtonShieldTime, typeof(Button), true) as Button;
                        Separator();
                        itemTarget.ButtonTextShieldTime = EditorGUILayout.ObjectField("Object Text Button: ", itemTarget.ButtonTextShieldTime, typeof(Text), true) as Text;

                        GUILayout.EndVertical();
                    }
                    else
                    {
                        OnEnable();
                    }
                }
                break;

            case 6: // Reward
                WindowsValidation();
                if (TitleSceneTC?.RewardWindow)
                {
                    InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ActivationButton("Activate Reward UI for editing", true, TitleSceneTC.RewardWindow);
                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Label("Reward Window", BoldLabel);
                    Separator(10f);

                    if (RewardWindow)
                    {
                        RewardWindow.TextReward = EditorGUILayout.ObjectField("Reward Text: ", RewardWindow.TextReward, typeof(Text), true) as Text;
                        Separator();
                        RewardWindow.ImageReward = EditorGUILayout.ObjectField("Image Reward: ", RewardWindow.ImageReward, typeof(Image), true) as Image;
                    }
                    else
                    {
                        OnEnable();
                    }

                    Separator();
                    GUILayout.EndVertical();
                }
                break;
        }

        GUILayout.EndVertical();

        // Navigation and repaint must keep the same balanced layout as explicit edits.
        EditorGUI.EndChangeCheck();
        GUILayout.EndVertical();
    }

    private void WindowsValidation()
    {
        if (TitleSceneTC == null) return;

        DeactivateOrAssign(nameof(D3TitleCharacter.TitleGUI), "Title Window: ");
        DeactivateOrAssign(nameof(D3TitleCharacter.SettingGUI), "Setting Window: ");
        DeactivateOrAssign(nameof(D3TitleCharacter.NoLifeGUI), "No Life Window: ");
        DeactivateOrAssign(nameof(D3TitleCharacter.TextObject), "Texts Objects: ");
        DeactivateOrAssign(nameof(D3TitleCharacter.HeroController), "Hero Window: ");
        DeactivateOrAssign(nameof(D3TitleCharacter.ShopGui), "Shop Window: ");
        DeactivateOrAssign(nameof(D3TitleCharacter.RewardWindow), "Reward Window: ");
    }

    private void ShopManager()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Shop Manager + In App Purchasing", "Products, platform configuration, templates and shop presentation.");
        EditorGUILayout.HelpBox("IAP disabled: stored real-money product types are preserved, not converted. Product IDs and character/hoverboard positions are existing links. Editing a local real-money price does not change the price in the external store.", MessageType.None);
        EditorGUI.BeginChangeCheck();
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading("Shop Window");
        Separator(10f);

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
#if UNITY_ANDROID
        GUILayout.Label("Current Platform: ANDROID");
#endif
#if UNITY_IOS
        GUILayout.Label("Current Platform: iOS");
#endif
#if UNITY_STANDALONE_OSX
        GUILayout.Label("Current Platform: macOS");
#endif
#if UNITY_STANDALONE_WIN
        GUILayout.Label("Current Platform: Windows");
#endif
        GUILayout.EndVertical();

        Separator(10f);

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        Separator();
        GameShop.EnableInAppPurchasing = GUILayout.Toggle(GameShop.EnableInAppPurchasing, " Enable In App Purchasing");
        EditorGUILayout.TextArea(
            "Before setting up the plugin enable/disabled In-App Purchasing from Unity Services,\r\n" +
            "Go to Unity Menu >> Services >> In-App Purchasing >> Configure",
            GUI.skin.GetStyle("HelpBox"));
        Separator();
        GUILayout.EndVertical();

        if (GameShop.EnableInAppPurchasing)
        {
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.PanelHeading("Revenue Validation");
            EditorGUILayout.TextArea(
                "Receipt validation helps you prevent users from accessing content they have not purchased.\r\n" +
                "To enable it check the Use Receipt Validation checkbox.",
                GUI.skin.GetStyle("HelpBox"));

            EditorGUILayout.TextArea(
                "To setup validation key:\r\n" +
                "a) Unity Menu >> Services >> In-App Purchasing >> Configure > IAP Receipt Validation Obfuscator\r\n" +
                "b) Paste your GooglePlay public key (Google Play Developer Console > Services & APIs).\r\n" +
                "c) Click Obfuscate Google Play Licence Key.",
                GUI.skin.GetStyle("HelpBox"));

            Separator();
            GameShop.useReceiptValidation = GUILayout.Toggle(GameShop.useReceiptValidation, " Enable Receip Validation");
            Separator();
            GameShop.debug = GUILayout.Toggle(GameShop.debug, " Debug");
            GUILayout.EndVertical();

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            GUILayout.Label("Select your platforms:", BoldLabel);

           GameShop.useForGooglePlay = GUILayout.Toggle(GameShop.useForGooglePlay, " Google Play");

            Separator();
            GameShop.useForIos = GUILayout.Toggle(GameShop.useForIos, " iOS");
            Separator();
            GameShop.useForMac = GUILayout.Toggle(GameShop.useForMac, " MacOS");
            Separator();
            GameShop.useForWindows = GUILayout.Toggle(GameShop.useForWindows, " Windows");
            GUILayout.EndVertical();
        }

        // Add item button
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        if (GUILayout.Button("Add Item Shop"))
        {
            GameShop.ListItemShop.Add(new D3ItemShop());

        }
        GUILayout.EndVertical();

        // Filter (only if IAP on)
        if (GameShop.EnableInAppPurchasing)
        {
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            SelectedFilter = EditorGUILayout.Popup("Show Items by: ", SelectedFilter, OptionsFilter);
            GUILayout.EndVertical();
        }

        // Items
        ListOfItems();

        // Templates / Content references
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        Separator();
        GameShop.TempleteListItem = EditorGUILayout.ObjectField("Templete List Item : ", GameShop.TempleteListItem, typeof(D3ListItemShop), true) as D3ListItemShop;
        EditorGUILayout.TextArea("This template is the one used to instantiate the items", GUI.skin.GetStyle("HelpBox"));

        Separator();
        GameShop.TempleteListItemNonConsumable = EditorGUILayout.ObjectField("Templete List Non Consumable: ", GameShop.TempleteListItemNonConsumable, typeof(D3ListItemShop), true) as D3ListItemShop;
        EditorGUILayout.TextArea("This template is the one used to instantiate the items", GUI.skin.GetStyle("HelpBox"));

        Separator();
        GameShop.m_ContentHero = EditorGUILayout.ObjectField("Content Hero : ", GameShop.m_ContentHero, typeof(Transform), true) as Transform;
        Separator();
        GameShop.m_ContentHoverboard = EditorGUILayout.ObjectField("Content Hoverboard : ", GameShop.m_ContentHoverboard, typeof(Transform), true) as Transform;
        Separator();
        GameShop.m_ContentItems = EditorGUILayout.ObjectField("Content Items : ", GameShop.m_ContentItems, typeof(Transform), true) as Transform;
        Separator();
        GameShop.m_ContentNonConsumable = EditorGUILayout.ObjectField("Content Non Consumable : ", GameShop.m_ContentNonConsumable, typeof(Transform), true) as Transform;
        Separator();
        GameShop.PlayerView = EditorGUILayout.ObjectField("Player View : ", GameShop.PlayerView, typeof(GameObject), true) as GameObject;
        Separator();
        GameShop.ScrollbarContentHero = EditorGUILayout.ObjectField("Scrollbar Content Hero : ", GameShop.ScrollbarContentHero, typeof(Scrollbar), true) as Scrollbar;
        Separator();
        GameShop.ScrollbarContentHoverboard = EditorGUILayout.ObjectField("Scrollbar Content Hoverboard: ", GameShop.ScrollbarContentHoverboard, typeof(Scrollbar), true) as Scrollbar;
        Separator();
        GameShop.ScrollbarContentItems = EditorGUILayout.ObjectField("Scrollbar Content Items : ", GameShop.ScrollbarContentItems, typeof(Scrollbar), true) as Scrollbar;
        GUILayout.EndVertical();

        GUILayout.EndVertical();

        if (EditorGUI.EndChangeCheck())
        {
           // Store selection is project configuration, not a side effect of editing a product.

        }
    }

    private void DrawShopItem(D3ItemShop item, int index, bool iapEnabled)
    {
        if (item == null) return;

        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.BeginCard();
        GUILayout.Label($"Item Shop Name: {item.Name}");

        Undo.RecordObject(GameShop, "Edit Shop Item");
        item.Name = EditorGUILayout.TextField("Item Name: ", item.Name);

        if (iapEnabled)
        {
            item.ProductType = (D3ProductType)EditorGUILayout.EnumPopup("Product Item Shop: ", item.ProductType);
        }
        else
        {
            EditorGUILayout.LabelField("Item With In-Game Currency");
            EditorGUILayout.HelpBox("IAP is disabled. The stored product type is preserved: " + item.ProductType + ". Enable IAP to edit real-money products.", MessageType.Info);
        }

        if (item.ProductType == D3ProductType.RealMoneyConsumable || item.ProductType == D3ProductType.VirtualMoney)
            item.TypeItem = (D3ItemShop.TypeItemShop)EditorGUILayout.EnumPopup("Type Item Shop: ", item.TypeItem);

        if (item.ProductType == D3ProductType.RealMoneyNoADS && item.TypeItem != D3ItemShop.TypeItemShop.None)
            EditorGUILayout.HelpBox("This product removes ads. Its stored item category is preserved; no conversion is performed by this inspector.", MessageType.Info);

        if (item.ProductType == D3ProductType.RealMoneyNoADS || item.ProductType == D3ProductType.RealMoneyConsumable)
            item.ProductCode = EditorGUILayout.TextField("Product Code ID: ", item.ProductCode);

        switch (item.TypeItem)
        {
            case D3ItemShop.TypeItemShop.Character:
                item.ID = EditorGUILayout.IntField("Player ID: ", item.ID);
                EditorGUILayout.HelpBox("The ID must match the character list position in Game Manager (scene).", MessageType.Info);
                item.OnlyForCharacterTypeAddPrefab = EditorGUILayout.ObjectField("ADD Character Prefab: ", item.OnlyForCharacterTypeAddPrefab, typeof(D3Controller), true) as D3Controller;
                EditorGUILayout.HelpBox("Drag & drop the created character prefab/gameobject here.", MessageType.None);
                InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ObjectPreview(item.OnlyForCharacterTypeAddPrefab, 132f, Repaint);
                using (new EditorGUI.DisabledScope(item.OnlyForCharacterTypeAddPrefab == null))
                {
                    if (GUILayout.Button("Apply item name to character prefab"))
                    {
                        Undo.RecordObject(item.OnlyForCharacterTypeAddPrefab, "Apply Shop Character Name");
                        item.OnlyForCharacterTypeAddPrefab.Name = item.Name;
                        EditorUtility.SetDirty(item.OnlyForCharacterTypeAddPrefab);
                        PrefabUtility.RecordPrefabInstancePropertyModifications(item.OnlyForCharacterTypeAddPrefab);
                    }
                }
                break;

            case D3ItemShop.TypeItemShop.HoverBoard:
                item.ID = EditorGUILayout.IntField("HoverBike ID: ", item.ID);
                EditorGUILayout.HelpBox("HoverBike list is positional; list index equals purchase ID. See sample characters.", MessageType.Info);
                break;

            case D3ItemShop.TypeItemShop.Life:
            case D3ItemShop.TypeItemShop.HoverboardKeyUse:
                item.Cant = EditorGUILayout.IntField("Reward Value: ", item.Cant);
                break;
        }

        if (item.ProductType == D3ProductType.VirtualMoney)
            item.Price = EditorGUILayout.FloatField("Price (Virtual Coin): ", item.Price);
        else if (item.ProductType == D3ProductType.RealMoneyNoADS || item.ProductType == D3ProductType.RealMoneyConsumable)
            item.Price = EditorGUILayout.FloatField("Price (Real Money): ", item.Price);

        item.Image = EditorGUILayout.ObjectField("Image: ", item.Image, typeof(Sprite), true) as Sprite;
        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ObjectPreview(item.Image, 118f, Repaint);

        Separator(10);

        if (GUILayout.Button("Remove Item"))
        {
            GameShop.ListItemShop.RemoveAt(index);

            GUIUtility.ExitGUI();
        }

        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.EndCard();

    }

    private void ListOfItems()
    {
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        if (GameShop.ListItemShop == null)
        {
            EditorGUILayout.HelpBox("The stored shop list is null. No catalogue is created or repaired by this view.", MessageType.Warning);
            GUILayout.EndVertical();
            return;
        }
        GameShopS.Update();

        if (GameShop.EnableInAppPurchasing)
        {
            string title = SelectedFilter switch
            {
                0 => "List of All Items",
                1 => "List of items With Virtual Money",
                2 => "List of items With Real Money",
                3 => "List of Undefined Items",
                _ => "List of All Items"
            };
            GUILayout.Label(title, BoldLabel);
        }
        else
        {
            GUILayout.Label("List of items With Virtual Money", BoldLabel);
        }

        bool viewChanged = GUI.changed;
        shopSearch = EditorGUILayout.TextField(new GUIContent("Search", "Filter by item name or product identifier."), shopSearch, GUI.skin.FindStyle("SearchTextField") ?? EditorStyles.textField);
        compactShop = EditorGUILayout.Toggle("Compact comparison / single edit", compactShop);
        GUI.changed = viewChanged;

        if (GameShop.EnableInAppPurchasing)
        {
            if (!GameShop.useForGooglePlay && !GameShop.useForIos && !GameShop.useForAmazon && !GameShop.useForMac && !GameShop.useForWindows)
                EditorGUILayout.HelpBox("Select your Platforms: (Google Play, iOS, macOS, Windows)", MessageType.Warning);
        }

        if (GameShop.ListItemShop.Count > 0)
        {
            // A hidden real-money/undefined filter must not exclude virtual products.
            // Keep the user's filter for when IAP is enabled again; only the view changes.
            var filter = GameShop.EnableInAppPurchasing ? (ShopFilter)SelectedFilter : ShopFilter.All;
            bool iapEnabled = GameShop.EnableInAppPurchasing;

            for (int i = 0; i < GameShop.ListItemShop.Count; i++)
            {
                var item = GameShop.ListItemShop[i];
                if (MatchesFilter(item, filter, iapEnabled))
                {
                    if (compactShop) compactShopView.Row(GameShop, item, i);
                    else DrawShopItem(item, i, iapEnabled);
                }
            }

            Separator(10);
            if (GUILayout.Button("Add Item Shop"))
            {
                Undo.RecordObject(GameShop, "Add Item Shop");
                GameShop.ListItemShop.Add(new D3ItemShop());

            }
            Separator(10);
        }

        GameShopS.ApplyModifiedProperties();
        GUILayout.EndVertical();
    }

    private void ADSManager()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("ADS Manager", "Game IDs, placements, banners, rewarded ads and interstitial events.");
#if (UNITY_ANDROID || UNITY_IOS)
        if (!AdsManager)
        {
            var prev = GUI.color; GUI.color = Color.red;
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true)); GUI.color = prev;
            if (GUILayout.Button("Monetization Manager not found, Click to add"))
            {
                var ass = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.CreateResource("Game/MonetizationManager", target);
                ass.name = "Monetization Manager";
                ass.transform.position = Vector3.zero;
                ass.transform.SetParent(TitleScene.gameObject.transform);
                AdsManager = ass.GetComponent<D3ADSManager>();
                OnEnable();
                Debug.Log("Monetization Manager Prefabs Created!");
            }
            GUILayout.EndVertical();
        }

        if (!AdsManager) return;

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        GUILayout.Label("ADS Manager", BoldLabel);

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
#if UNITY_ANDROID
        GUILayout.Label("Current Platform: ANDROID");
#endif
#if UNITY_IOS
        GUILayout.Label("Current Platform: iOS");
#endif
        GUILayout.EndVertical();

        if (AdsManager.EnableUnityADS)
        {

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
#if UNITY_ANDROID
            GUILayout.Label("Unity ANDROID ADS ID: ");
            AdsManager.UNITY_ADSID_ANDROID = GUILayout.TextField(AdsManager.UNITY_ADSID_ANDROID, 25);
#endif
#if UNITY_IOS
            GUILayout.Label("Unity IOS ADS ID: ");
            AdsManager.UNITY_ADSID_IOS = GUILayout.TextField(AdsManager.UNITY_ADSID_IOS, 25);
#endif
            GUILayout.Label("Interstitial ID Name: ");
            AdsManager._AdInterstitiaUnitName = GUILayout.TextField(AdsManager._AdInterstitiaUnitName, 25);

            GUILayout.Label("Video ID Name: ");
            AdsManager._AdVideoUnitName = GUILayout.TextField(AdsManager._AdVideoUnitName, 25);

            GUILayout.Label("Banner ID Name: ");
            AdsManager._AdBannerUnitName = GUILayout.TextField(AdsManager._AdBannerUnitName, 25);
            GUILayout.EndVertical();

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            TitleSceneTC.EnableADSOnScene = GUILayout.Toggle(TitleSceneTC.EnableADSOnScene, " Enable ADS On Scene");
            AdsManager.EnableTESTMODE = GUILayout.Toggle(AdsManager.EnableTESTMODE, " Enable Test Mode");
            if (AdsManager.TitleScene != TitleSceneTC && GUILayout.Button("Link Ads to this title context"))
                AdsManager.TitleScene = TitleSceneTC;
            GUILayout.EndVertical();

            if (TitleSceneTC.EnableADSOnScene)
            {
                AdsScrollPos = EditorGUILayout.BeginScrollView(AdsScrollPos, GUILayout.ExpandWidth(true), GUILayout.Height(600));

                Separator();
                SerializedADSManager.Update();

                // Banner
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                Separator(10);
                GUILayout.Label("Banner ADS");
                Separator(10);
                TitleSceneTC.UseBanner = GUILayout.Toggle(TitleSceneTC.UseBanner, " Use Banner");

                if (TitleSceneTC.UseBanner)
                {
                    DrawSerializedProp(SerializedADSManager, "_bannerPosition");
                    Separator(10);
                    GUILayout.Label("Banner Events");
                    Separator(10);
                    DrawSerializedProp(SerializedADSManager, "ShowCompleteUnityBanner");
                    Separator(10);
                    DrawSerializedProp(SerializedADSManager, "BannerDestroyOrHide");
                    Separator(10);
                }
                GUILayout.EndVertical();

                // Rewarded
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                SerializedTitleScene.Update();
                GUILayout.Label("Rewarded Video ADS");
                TitleSceneTC.EnableRewardedADOnScene = GUILayout.Toggle(TitleSceneTC.EnableRewardedADOnScene, " Use Rewarded AD Buttons");

                if (TitleSceneTC.EnableRewardedADOnScene)
                {
                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Label("Rewarded Window");
                    Separator(10);

                    TitleSceneTC.EnableRewardedWindow = GUILayout.Toggle(TitleSceneTC.EnableRewardedWindow, " Enable Rewarded Window");
                    Separator(10);
                    EditorGUILayout.TextArea("This window is used to show the player the amount of reward obtained.", GUI.skin.GetStyle("HelpBox"));
                    Separator(10);

                    if (TitleSceneTC.EnableRewardedWindow)
                    {
                        TitleSceneTC.RewardWindow = EditorGUILayout.ObjectField("Reward Window: ", TitleSceneTC.RewardWindow, typeof(GameObject), true) as GameObject;
                        if (TitleSceneTC.RewardWindow)
                        {
                            if (RewardWindow)
                            {
                                Separator(10);
                                RewardWindow.TextReward = EditorGUILayout.ObjectField("Reward Text: ", RewardWindow.TextReward, typeof(Text), true) as Text;
                                Separator(10);
                                RewardWindow.ImageReward = EditorGUILayout.ObjectField("Image Reward: ", RewardWindow.ImageReward, typeof(Image), true) as Image;
                            }
                            else
                            {
                                OnEnable();
                            }
                        }
                        Separator(10);
                    }
                    GUILayout.EndVertical();

                    // Buttons
                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                    GUILayout.Label("Rewarded AD Buttons");
                    if (GUILayout.Button("Add Reward button"))
                    {
                        TitleSceneTC.ListRewardedADButtons.Add(new D3ADSTypeReward());

                    }
                    Separator(10);

                    if (TitleSceneTC.ListRewardedADButtons.Count > 0)
                    {
                        for (int i = 0; i < TitleSceneTC.ListRewardedADButtons.Count; i++)
                        {
                            var b = TitleSceneTC.ListRewardedADButtons[i];
                            if (b == null) continue;

                            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                            Separator(10);
                            GUILayout.Label("AD Button ID: " + i);
                            Separator(10);

                            if (b.IdButton != i && GUILayout.Button("Assign reward button index " + i)) b.IdButton = i;
                            Separator(10);
                            b.showAdButton = EditorGUILayout.ObjectField("Ad Button: ", b.showAdButton, typeof(Button), true) as Button;
                            Separator(10);
                            b.TypeReward = (D3TypeReward)EditorGUILayout.EnumPopup("Type Reward: ", b.TypeReward);
                            Separator(10);
                            b.CantReward = EditorGUILayout.IntField("Reward Value: ", b.CantReward);
                            Separator(10);
                            b.ImgReward = EditorGUILayout.ObjectField("Img Reward: ", b.ImgReward, typeof(Sprite), true) as Sprite;
                            Separator(10);

                            if (GUILayout.Button("Remove Reward button"))
                            {
                                TitleSceneTC.ListRewardedADButtons.RemoveAt(i);

                            }

                            Separator(10);
                            GUILayout.EndVertical();
                        }

                        if (GUILayout.Button("Add Reward button"))
                        {
                            TitleSceneTC.ListRewardedADButtons.Add(new D3ADSTypeReward());

                        }
                    }
                    GUILayout.EndVertical();
                    Separator(10);

                    GUILayout.Label("Rewarded Events");
                    Separator(10);
                    DrawSerializedProp(SerializedADSManager, "ShowCompleteUnityRewardedVideo");
                    Separator(10);
                    DrawSerializedProp(SerializedADSManager, "SkippedUnityRewardedVideo");
                    Separator(10);
                }

                GUILayout.EndVertical(); // rewarded group

                // Interstitial
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                GUILayout.Label("Interstitial ADS");
                TitleSceneTC.EnableInterstitialADSOnScene = GUILayout.Toggle(TitleSceneTC.EnableInterstitialADSOnScene, " Use Interstitial ADS");
                Separator(10);
                EditorGUILayout.TextArea("Enable interstitial ads before loading next scene", GUI.skin.GetStyle("HelpBox"));

                if (TitleSceneTC.EnableInterstitialADSOnScene)
                {
                    GUILayout.Label("Interstitial Events");
                    Separator(10);
                    DrawSerializedProp(SerializedADSManager, "ShowCompleteUnityInterstitial");
                    Separator(10);
                    DrawSerializedProp(SerializedADSManager, "SkippedUnityinterstitial");
                    Separator(10);
                }
                GUILayout.EndVertical();

                SerializedADSManager.ApplyModifiedProperties();
                SerializedTitleScene.ApplyModifiedProperties();

                EditorGUILayout.EndScrollView();
            }

            Separator(10);

            // Disable button
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            if (GUILayout.Button("Disable Unity ADS"))
            {
                AdsManager.EnableUnityADS = false;
                TitleSceneTC.EnableInterstitialADSOnScene = false;
                TitleSceneTC.EnableRewardedADOnScene = false;
                TitleSceneTC.UseBanner = false;
                TitleSceneTC.EnableADSOnScene = false;
            }
            GUILayout.EndVertical();

        }
            if (!AdsManager.EnableUnityADS)
            {
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                if (GUILayout.Button("Enable Unity ADS")) AdsManager.EnableUnityADS = true;
                GUILayout.EndVertical();
            }

            GUILayout.EndVertical(); // root group
#else
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        Separator(10f);
        EditorGUILayout.TextArea("ADS Only Available for Android and IOS", GUI.skin.GetStyle("HelpBox"));
        Separator(10f);
        GUILayout.EndVertical();
#endif
    }

    private void LevelSystemManager()
    {
        bool changedView = GUI.changed;
        compactLevels = EditorGUILayout.Toggle("Read-only compact level overview", compactLevels);
        GUI.changed = changedView;
        if (compactLevels)
        {
            compactLevelView.Draw(TitleSceneTC ? TitleSceneTC.LevelSystemManager : null, TitleSceneTC ? TitleSceneTC.WindowLevelSystem : null);
            return;
        }
        if (Application.isPlaying) return;

        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Level System + Scene Manager", "Configure levels without changing or removing scene objects implicitly.");

        EditorGUI.BeginChangeCheck();

        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
        Separator(10f);
        TitleSceneTC.EnabledLevelSystem = GUILayout.Toggle(TitleSceneTC.EnabledLevelSystem, " Enabled Level System");
        Separator(10f);
        GUILayout.EndVertical();

        if (TitleSceneTC.EnabledLevelSystem)
        {
            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            Separator(5f);
            GUILayout.Label("Level Manager", BoldLabel);
            TitleSceneTC.LevelSystemManager = EditorGUILayout.ObjectField("Level System Manager: ", TitleSceneTC.LevelSystemManager, typeof(D3LevelSystemManager), true) as D3LevelSystemManager;
            TitleSceneTC.WindowLevelSystem = EditorGUILayout.ObjectField("Level Window: ", TitleSceneTC.WindowLevelSystem, typeof(D3LevelSystem), true) as D3LevelSystem;
            SyncRelatedContext();
            using var levelChanges = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.TrackObjects("Edit level configuration", LevelSystem, WindowLevelSystem);
            Separator(5f);

            if (WindowLevelSystem)
            {
                TitleSceneTC.WindowLevelSystem.TemplateLevelPrefab = EditorGUILayout.ObjectField("Template Level Prefab: ", TitleSceneTC.WindowLevelSystem.TemplateLevelPrefab, typeof(GameObject), true) as GameObject;
                Separator(5f);
                TitleSceneTC.WindowLevelSystem.RootCanvasLevelsParent = EditorGUILayout.ObjectField("Root Canvas Levels: ", TitleSceneTC.WindowLevelSystem.RootCanvasLevelsParent, typeof(Transform), true) as Transform;
                Separator(5f);
            }
            GUILayout.EndVertical();

            if (!LevelSystem)
            {
                var prev = GUI.color; GUI.color = Color.red;
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true)); GUI.color = prev;
                if (GUILayout.Button("Level Manager not found, Click to add"))
                {
                    var canvas = TitleScene.gameObject.GetComponentInChildren<Canvas>(true);
                    var managerPrefab = Resources.Load<GameObject>("Game/LevelSystemManager");
                    var windowPrefab = Resources.Load<GameObject>("Game/WindowLevelSystem");
                    if (!managerPrefab || !managerPrefab.GetComponent<D3LevelSystemManager>() ||
                        (!WindowLevelSystem && (!canvas || !windowPrefab || !windowPrefab.GetComponent<D3LevelSystem>() || !windowPrefab.GetComponent<RectTransform>())))
                    {
                        Debug.LogWarning("Cannot create level setup: check the LevelSystemManager resource and, when a Level Window is missing, an existing Canvas and WindowLevelSystem resource. No objects were created.", TitleScene);
                        GUIUtility.ExitGUI();
                    }
                    var lm = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.CreateResource("Game/LevelSystemManager", target);
                    lm.name = "Level System Manager";
                    lm.transform.position = Vector3.zero;
                    lm.transform.SetParent(TitleScene.gameObject.transform);
                    TitleSceneTC.LevelSystemManager = lm.GetComponent<D3LevelSystemManager>();
                    TitleSceneTC.LevelSystemManager.EnabledLevelSystem = true;

                    if (!WindowLevelSystem)
                    {
                    var win = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.CreateResource("Game/WindowLevelSystem", target);
                    win.name = "Windows Level System";
                    var rootCanvas = canvas.rootCanvas;
                    win.transform.SetParent(rootCanvas.transform);
                    var rt = win.GetComponent<RectTransform>();
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                    rt.localScale = Vector3.one;
                    TitleSceneTC.WindowLevelSystem = win.GetComponent<D3LevelSystem>();
                    win.gameObject.SetActive(false);
                    }

                    OnEnable();
                    Debug.Log("Level Manager Prefabs Created!");
                }
                GUILayout.EndVertical();
            }

            if (LevelSystem)
            {
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                Separator(5f);
                GUILayout.Label("Level System", BoldLabel);
                EditorGUILayout.TextArea("Edits configure serialized initial levels. Save the scene explicitly to keep them. Player progress is not overwritten by configuration edits. Delete Save Unlocked Levels is a separate, irreversible progress reset.", GUI.skin.GetStyle("HelpBox"));
                Separator(5f);

                SerializedLevelSystem.Update();

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                Separator(5f);
                GUILayout.Label("Save Data Name: ");
                EditorGUILayout.PropertyField(SerializedLevelSystem.FindProperty("LevelDataKey"), GUIContent.none);
                if (SerializedLevelSystem.ApplyModifiedProperties()) InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(LevelSystem);
                Separator(5f);
                GUILayout.EndVertical();

                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                if (GUILayout.Button("Delete Save Unlocked Levels"))
                {
                    TitleSceneTC.LevelSystemManager.ClearMemory();
                    TitleSceneTC.LevelSystemManager.SaveToMemory();
                    Debug.Log("Delete Complete!");
                }
                GUILayout.EndVertical();

                if (WindowLevelSystem && WindowLevelSystem.TemplateLevelPrefab != null)
                {
                    if (GUILayout.Button("Add New Level"))
                    {
                        if (LevelSystem.LevelSystenData == null) LevelSystem.LevelSystenData = new System.Collections.Generic.List<D3LevelSystemData>();
                        LevelSystem.LevelSystenData.Add(new D3LevelSystemData());
                        SerializedLevelSystem.Update();
                        SerializedLevelSystem.ApplyModifiedProperties();

                    }
                }
                else if (WindowLevelSystem)
                {
                    var prev = GUI.color; GUI.color = Color.red;
                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true)); GUI.color = prev;
                    if (GUILayout.Button("Template Level Object not found, Click to add"))
                    {
                        var tpl = Resources.Load("Game/TemplateLevelObject") as GameObject;
                        TitleSceneTC.WindowLevelSystem.TemplateLevelPrefab = tpl;
                        Debug.Log("Template Level Object Assign!");
                    }
                    GUILayout.EndVertical();
                }

                SerializedLevelSystem.ApplyModifiedProperties();

                if (!WindowLevelSystem)
                    EditorGUILayout.HelpBox("Assign Level Window above to configure the template and add levels. Existing level configuration remains editable.", MessageType.Info);

                // Levels list
                GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
                LevelSystenScrollPos = EditorGUILayout.BeginScrollView(LevelSystenScrollPos, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
                for (int i = 0; i < (TitleSceneTC.LevelSystemManager.LevelSystenData?.Count ?? 0); i++)
                {
                    EditorGUI.BeginChangeCheck();
                    GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

                    EditorGUILayout.LabelField("Level: ", (i + 1).ToString());
                    var data = TitleSceneTC.LevelSystemManager.LevelSystenData[i];
                    if (data == null)
                    {
                        EditorGUILayout.HelpBox("This level entry is empty. Assign it through the level manager inspector; it is not initialized automatically.", MessageType.Warning);
                        GUILayout.EndVertical();
                        EditorGUI.EndChangeCheck();
                        continue;
                    }
                    SerializedLevelSystem.Update();
                    var entry = SerializedLevelSystem.FindProperty("LevelSystenData").GetArrayElementAtIndex(i);
                    if (data.IDLevel != i + 1 && GUILayout.Button("Assign expected level ID " + (i + 1))) entry.FindPropertyRelative("IDLevel").intValue = i + 1;
                    EditorGUILayout.PropertyField(entry.FindPropertyRelative("LevelLocked"), new GUIContent("Locked: "));
                    EditorGUILayout.PropertyField(entry.FindPropertyRelative("LevelRating"), new GUIContent("Rating: "));
                    var sceneProperty = entry.FindPropertyRelative("editorSceneReference");
                    EditorGUI.BeginChangeCheck();
                    var selectedScene = EditorGUILayout.ObjectField("Scene: ", sceneProperty.objectReferenceValue, typeof(SceneAsset), false);
                    if (EditorGUI.EndChangeCheck()) sceneProperty.objectReferenceValue = selectedScene;
                    if (sceneProperty.objectReferenceValue)
                        if (GUILayout.Button("Use selected level scene: " + sceneProperty.objectReferenceValue.name)) entry.FindPropertyRelative("LevelScene").stringValue = sceneProperty.objectReferenceValue.name;
                    if (SerializedLevelSystem.ApplyModifiedProperties()) InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(LevelSystem);

                    if (GUILayout.Button("Remove Level", GUILayout.Width(100)))
                    {
                        TitleSceneTC.LevelSystemManager.LevelSystenData.RemoveAt(i);
                        SerializedLevelSystem.ApplyModifiedProperties();

                    }

                    GUILayout.EndVertical();

                    if (EditorGUI.EndChangeCheck())
                    {
                        if (i < TitleSceneTC.LevelSystemManager.LevelSystenData.Count && data.Scene != null)
                            { /* Preserve the stored scene name until explicitly synchronized. */ }

                        // Inspector edits configure serialized defaults, not the player's progress.
                        // The explicit memory action above remains available; ordinary edits never call it.
                        InfiniteRunnerEngine3D.EditorTools.IRE3DEditorSafety.Changed(TitleSceneTC.LevelSystemManager);
                    }
                }
                EditorGUILayout.EndScrollView();
                GUILayout.EndVertical(); // list

                GUILayout.EndVertical(); // Level System wrapper
            }
        }
        else
        {
            // Simple scene load when level system is disabled
            if (TitleSceneTC.LevelSystemManager != null || TitleSceneTC.WindowLevelSystem != null)
            {
                EditorGUILayout.HelpBox(
                    "The level system is disabled, but its scene objects are still present. You can keep them for later or remove them explicitly.",
                    MessageType.Info);
                if (GUILayout.Button("Remove Disabled Level System Objects"))
                {
                    if (TitleSceneTC.LevelSystemManager != null)
                        Undo.DestroyObjectImmediate(TitleSceneTC.LevelSystemManager.gameObject);
                    if (TitleSceneTC.WindowLevelSystem != null)
                        Undo.DestroyObjectImmediate(TitleSceneTC.WindowLevelSystem.gameObject);
                    GUIUtility.ExitGUI();
                }
            }

            GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));
            Separator(10f);
            GUILayout.Label("First Scene To Load: ", BoldLabel);
            Separator(10f);
            TitleSceneTC.Scene = EditorGUILayout.ObjectField("Scene: ", TitleSceneTC.Scene, typeof(SceneAsset), true) as SceneAsset;
            if (TitleSceneTC.Scene != null)
                if (GUILayout.Button("Use selected scene name: " + TitleSceneTC.Scene.name)) TitleSceneTC.GameScene = TitleSceneTC.Scene.name;
            Separator(10f);
            GUILayout.EndVertical();
        }

        if (EditorGUI.EndChangeCheck())
        {
            if (TitleSceneTC.Scene != null)
                { /* Scene name changes require the explicit action above. */ }
        }
    }

    private void Contact()
    {
        using var ire3dPanel = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.Panel("Help & Contact", "Original support information and project links.");
        GUILayout.BeginVertical("GroupBox", GUILayout.ExpandWidth(true));

        EditorGUILayout.TextArea(
            "Thanks For Choosing 3D Infinite Runner Engine. Still in development — if you have problems write to denvzla@gmail.com",
            GUI.skin.GetStyle("HelpBox"));

        EditorGUILayout.TextArea(
            "Do you want a Redesign? We can do it - Includes Reskin - Code change - Port to Android, iOS, PC, etc.\n" +
            "Contact: denvzla@gmail.com or https://denvzlaestudio.com",
            GUI.skin.GetStyle("HelpBox"));

        var style0 = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        Texture promo = InfiniteRunnerEngine3D.EditorTools.IRE3DEditorTheme.ResourceTexture("Img/Promo2");
        GUILayout.Label(promo, style0, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        GUILayout.EndVertical();
    }

    // -----------------------------
    //  Utilities
    // -----------------------------
    private void DrawSerializedProp(SerializedObject so, string name)
    {
        SerializedProperty prop = so.FindProperty(name);
        if (prop != null) EditorGUILayout.PropertyField(prop, true);
    }

}

