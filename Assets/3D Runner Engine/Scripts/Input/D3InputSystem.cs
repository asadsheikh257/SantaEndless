using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public static class D3InputSystem
{
    private const string ActionsResourcePath = "Input/InfiniteRunnerControls";

    private static InputActionAsset actions;
    private static InputAction gameplayLeft;
    private static InputAction gameplayRight;
    private static InputAction gameplayJump;
    private static InputAction gameplaySlide;
    private static InputAction gameplayStartRun;
    private static InputAction gameplayPause;
    private static InputAction pointerPress;
    private static InputAction pointerPosition;
    private static InputAction menuAnyInput;

    public static bool PausePressedThisFrame => IsReady && gameplayPause.WasPressedThisFrame();
    public static bool PointerPressedThisFrame => IsReady && pointerPress.WasPressedThisFrame();
    public static bool PointerReleasedThisFrame => IsReady && pointerPress.WasReleasedThisFrame();
    public static bool PointerIsPressed => IsReady && pointerPress.IsPressed();
    public static Vector2 PointerPosition => IsReady ? pointerPosition.ReadValue<Vector2>() : Vector2.zero;
    public static bool MenuInputPressedThisFrame => IsReady && menuAnyInput.WasPressedThisFrame();
    public static bool LeftPressedThisFrame => IsReady && gameplayLeft.WasPressedThisFrame();
    public static bool RightPressedThisFrame => IsReady && gameplayRight.WasPressedThisFrame();
    public static bool JumpPressedThisFrame => IsReady && gameplayJump.WasPressedThisFrame();
    public static bool SlidePressedThisFrame => IsReady && gameplaySlide.WasPressedThisFrame();
    public static bool StartRunIsPressed => IsReady && gameplayStartRun.IsPressed();

    private static bool IsReady
    {
        get
        {
            EnsureInitialized();
            return actions != null;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeBeforeSceneLoad()
    {
        EnsureInitialized();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void EnsureInitialized()
    {
        if (actions != null)
            return;

        actions = Resources.Load<InputActionAsset>(ActionsResourcePath);
        if (actions == null)
        {
            Debug.LogError("Infinite Runner Engine 3D could not load its Input Actions asset at Resources/" + ActionsResourcePath + ".");
            return;
        }

        gameplayLeft = RequireAction("Gameplay/Left");
        gameplayRight = RequireAction("Gameplay/Right");
        gameplayJump = RequireAction("Gameplay/Jump");
        gameplaySlide = RequireAction("Gameplay/Slide");
        gameplayStartRun = RequireAction("Gameplay/StartRun");
        gameplayPause = RequireAction("Gameplay/Pause");
        pointerPress = RequireAction("Gameplay/PointerPress");
        pointerPosition = RequireAction("Gameplay/PointerPosition");
        menuAnyInput = RequireAction("Menus/AnyInput");
        actions.Enable();
    }

    private static InputAction RequireAction(string path)
    {
        InputAction action = actions.FindAction(path, true);
        return action;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureInitialized();
        if (actions == null)
            return;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (EventSystem eventSystem in root.GetComponentsInChildren<EventSystem>(true))
                ConfigureEventSystem(eventSystem);
        }
    }

    private static void ConfigureEventSystem(EventSystem eventSystem)
    {
        InputSystemUIInputModule inputSystemModule = eventSystem.GetComponent<InputSystemUIInputModule>();
        StandaloneInputModule legacyModule = eventSystem.GetComponent<StandaloneInputModule>();
        float repeatDelay = legacyModule != null ? legacyModule.repeatDelay : 0.5f;
        float repeatRate = legacyModule != null && legacyModule.inputActionsPerSecond > 0f
            ? 1f / legacyModule.inputActionsPerSecond
            : 0.1f;

        if (legacyModule != null)
        {
            legacyModule.enabled = false;
            UnityEngine.Object.Destroy(legacyModule);
        }

        if (inputSystemModule == null)
            inputSystemModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();

        inputSystemModule.actionsAsset = actions;
        inputSystemModule.point = InputActionReference.Create(actions.FindAction("UI/Point", true));
        inputSystemModule.leftClick = InputActionReference.Create(actions.FindAction("UI/Click", true));
        inputSystemModule.rightClick = InputActionReference.Create(actions.FindAction("UI/RightClick", true));
        inputSystemModule.middleClick = InputActionReference.Create(actions.FindAction("UI/MiddleClick", true));
        inputSystemModule.scrollWheel = InputActionReference.Create(actions.FindAction("UI/ScrollWheel", true));
        inputSystemModule.move = InputActionReference.Create(actions.FindAction("UI/Navigate", true));
        inputSystemModule.submit = InputActionReference.Create(actions.FindAction("UI/Submit", true));
        inputSystemModule.cancel = InputActionReference.Create(actions.FindAction("UI/Cancel", true));
        inputSystemModule.moveRepeatDelay = repeatDelay;
        inputSystemModule.moveRepeatRate = repeatRate;
    }

    public static void ConfigureGameplayKeys(D3GUIManager gui)
    {
        if (!IsReady || gui == null)
            return;
        OverrideConfiguredKey(gameplayLeft, gui.KeyCodeLeft);
        OverrideConfiguredKey(gameplayRight, gui.KeyCodeRight);
        OverrideConfiguredKey(gameplayJump, gui.KeyCodeUP);
        OverrideConfiguredKey(gameplaySlide, gui.KeyCodeDown);
        OverrideConfiguredKey(gameplayStartRun, gui.KeyCodeContinueRun);
    }

    private static void OverrideConfiguredKey(InputAction action, KeyCode keyCode)
    {
        string path = TryConvertKey(keyCode, out Key key) ? "<Keyboard>/" + KeyControlName(key) : string.Empty;
        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (action.bindings[i].name == "ConfiguredKeyboard")
                action.ApplyBindingOverride(i, path);
        }
    }

    private static string KeyControlName(Key key)
    {
        string name = key.ToString();
        return name.Length == 0 ? name : char.ToLowerInvariant(name[0]) + name.Substring(1);
    }

    public static bool AnyKeyPressedThisFrame()
    {
        return (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
               LeftPressedThisFrame || RightPressedThisFrame ||
               JumpPressedThisFrame || SlidePressedThisFrame;
    }

    private static bool TryConvertKey(KeyCode keyCode, out Key key)
    {
        string name = keyCode.ToString();
        if (name.StartsWith("Alpha", StringComparison.Ordinal))
            name = "Digit" + name.Substring(5);
        else if (name.StartsWith("Keypad", StringComparison.Ordinal))
            name = "Numpad" + name.Substring(6);

        switch (keyCode)
        {
            case KeyCode.Return: name = "Enter"; break;
            case KeyCode.LeftControl: name = "LeftCtrl"; break;
            case KeyCode.RightControl: name = "RightCtrl"; break;
            case KeyCode.LeftCommand: name = "LeftMeta"; break;
            case KeyCode.RightCommand: name = "RightMeta"; break;
            case KeyCode.BackQuote: name = "Backquote"; break;
            case KeyCode.KeypadEnter: name = "NumpadEnter"; break;
            case KeyCode.KeypadPeriod: name = "NumpadPeriod"; break;
            case KeyCode.KeypadDivide: name = "NumpadDivide"; break;
            case KeyCode.KeypadMultiply: name = "NumpadMultiply"; break;
            case KeyCode.KeypadMinus: name = "NumpadMinus"; break;
            case KeyCode.KeypadPlus: name = "NumpadPlus"; break;
            case KeyCode.None:
                key = Key.None;
                return false;
        }
        return Enum.TryParse(name, true, out key) && key != Key.None;
    }
}
