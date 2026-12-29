/*
 *  OkiCheatPanel.cs  (runtime, Rev-2026-12-02 #OKI-CHEATS1, Docs/Revision-Oki-Audit-2026-12-01.md section 16)
 *
 *  Leo, 2026-12-02: cheats to speed testing up, game speed and walk included, "con lo que se pueda poner."
 *  Same panel and look as the other games' F2 panels: top-left,
 *  solid dark background, bold centered yellow titles, buttons share the row, ON switches green with white bold text, no
 *  scroll bar, the scene list in its own box to the right. What Oki can use: Give all items, game Speed, Walk speed,
 *  Auto-skip cutscenes, Hide UI, Language, Go to scene.
 *
 *  The Cheat Panel Key (F2 by default) opens / closes it in every build, release too (a demo build). OkiSettings > Cheat Panel = Off turns it off for a
 *  build without cheats. Nothing to place in a scene: it spawns itself once (DontDestroyOnLoad) after the first scene loads.
 *
 *  While it is open:
 *    - AC's Input, Interaction and Movement systems are off, so a click on the panel does not also click a hotspot or
 *      walk Oki; the Unity UI menus read from a mouse and keys that do nothing (NoInput). Each one goes back to what it
 *      was, and only if it is still off, once the click or key that closed the panel is up (ReturnGameInput).
 *    - Anything in the game that reads Input by itself asks BlocksGameInput first.
 *    - The mouse pointer is forced visible after AC's own Update (AC may hide the hardware cursor).
 *  AC keeps its system flags, the game speed and Oki's walking speed in the save data: what the panel changed is put back
 *  to normal while a save is written (OnBeforeSaving).
 *
 *  (2026-12-12 #OKI-SETTINGS3) Every button except Go to scene is also in Tools ▸ Oki Y El Disco Dorado Settings
 *  ("QA cheats (Play only)"): both call the shared Do / PickSpeed / PickWalk below DrawWindow.
 */

using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public class OkiCheatPanel : MonoBehaviour
{

    private const float VirtualHeight = 720f;     // laid out for 720p, scaled to the screen
    private const float WindowWidth = 380f;
    private const float ButtonHeight = 30f;
    private const int HiddenDisplay = 7;          // overlay canvases moved here draw nowhere (same trick as Trailer Tools)
    private const float UiScanInterval = 0.5f;

    private static OkiCheatPanel instance;
    private static bool open;
    private static float speed = 1f;
    private static readonly float[] Speeds = { 0.25f, 0.5f, 1f, 2f, 3f, 4f, 5f, 6f };   // one row, as in the other panels
    private static bool hideUi;
    private static bool autoSkip;
    // Oki's walk / run speed only (Speed above is Time.timeScale, this is not).
    private static readonly float[] WalkSpeeds = { 1f, 1.5f, 2f, 3f };
    private static float walkFactor = 1f;

    // What the panel switched off, so closing it puts back only that.
    private static readonly List<BaseInputModule> mutedModules = new List<BaseInputModule>();
    private static bool acMuted, inputWasOff, interactionWasOff, movementWasOff;

    // What Hide UI switched off.
    private static bool uiAcHidden, menusWereOff, cursorWasOff;
    private static readonly Dictionary<Canvas, int> movedCanvases = new Dictionary<Canvas, int>();

    // AC 1.74 has no public getters for these StateHandler flags (protected fields).
    private static readonly FieldInfo InputIsOff = Flag("inputIsOff");
    private static readonly FieldInfo InteractionIsOff = Flag("interactionIsOff");
    private static readonly FieldInfo MovementIsOff = Flag("movementIsOff");
    private static readonly FieldInfo MenuIsOff = Flag("menuIsOff");
    private static readonly FieldInfo CursorIsOff = Flag("cursorIsOff");

    private Rect window = new Rect(16f, 16f, WindowWidth, 10f);
    private bool showScenes, toggleScenes;
    // Not serialized: after a recompile in Play the copies came back without their textures (blank panel).
    [System.NonSerialized] private GUIStyle windowStyle, headerStyle, buttonStyle;
    [System.NonSerialized] private bool firstHeader;
    [System.NonSerialized] private Texture2D windowBackground;
    private string status = "";
    private string[] sceneNames;
    private float nextUiScan;

    public static bool IsOpen { get { return open; } }

    // (2026-12-24 #CHEAT-CLOSE2) A click outside that closed the panel also pressed the button under it: Unity can deliver
    // that click to OnGUI before the menus read the mouse. So the menus and the controls stay off until the click or key
    // that closed the panel is let go. Every script that reads Input by itself asks BlocksGameInput.
    private static bool returning;
    private static int closedFrame = -10;
    public static bool BlocksGameInput { get { return open || returning; } }

    /// <summary>(2026-12-12 #CHEAT-KEY1) The key that opens / closes the panel (OkiSettings > Cheat Panel Key, F2 by default).</summary>
    public static KeyCode CheatKey { get { return OkiSettings.CheatPanelKey; } }

    /// <summary>The key's name for the panel's texts ("F2").</summary>
    public static string CheatKeyName { get { return CheatKey.ToString(); } }

    /// <summary>The cheat key went down this frame: never a game press (opening skip, scene skip).</summary>
    public static bool CheatKeyDownThisFrame { get { return Input.GetKeyDown(CheatKey); } }

    public static bool Allowed { get { return OkiSettings.CheatPanelOn; } }   // (#OKI-SETTINGS2) Cheat Panel in OkiSettings

    private static FieldInfo Flag(string name)
    {
        return typeof(AC.StateHandler).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
        open = false;
        speed = 1f;
        hideUi = false;
        autoSkip = false;
        walkFactor = 1f;
        mutedModules.Clear();
        acMuted = false;
        uiAcHidden = false;
        movedCanvases.Clear();
        walkBase.Clear();
        acSaving = false;
        returning = false;
        closedFrame = -10;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        if (instance != null || !Allowed)
            return;
        GameObject go = new GameObject("Oki Cheat Panel");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<OkiCheatPanel>();
        // AC writes its system flags and speeds into every save: what the panel changed is lifted while a save is written.
        AC.EventManager.OnBeforeSaving += OnBeforeSaving;
        AC.EventManager.OnFinishSaving += OnFinishSaving;
        AC.EventManager.OnFailSaving += OnFailSaving;
        AC.EventManager.OnFinishLoading += HealOldSave;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SetOpen(false);
            ReturnGameInput(true);
            SetHideUi(false);
            instance = null;
            AC.EventManager.OnBeforeSaving -= OnBeforeSaving;
            AC.EventManager.OnFinishSaving -= OnFinishSaving;
            AC.EventManager.OnFailSaving -= OnFailSaving;
            AC.EventManager.OnFinishLoading -= HealOldSave;
            acSaving = false;
        }
        if (windowBackground != null)
            Destroy(windowBackground);
        if (_hintBackground != null)
            Destroy(_hintBackground);
        for (int i = 0; i < _onTextures.Count; i++)
            if (_onTextures[i] != null)
                Destroy(_onTextures[i]);
    }

    private void Update()
    {
        if (!Allowed)
        {
            if (open) SetOpen(false);
            ReturnGameInput(false);
            if (speed != 1f) SetSpeed(1f);
            if (hideUi) SetHideUi(false);
            if (walkFactor != 1f) SetWalk(1f);
            autoSkip = false;
            return;
        }

        KeepSpeed();
        KeepWalk();
        AutoSkip();

        if (Input.GetKeyDown(CheatKey))   // (#CHEAT-KEY1) Cheat Panel Key in OkiSettings (F2 by default)
            SetOpen(!open);

        if (open)
        {
            MuteInputModules();   // a scene change brings a new EventSystem
            MuteAc();             // an ActionList may have turned a system back on
        }
        else
            ReturnGameInput(false);

        if (hideUi)
        {
            HideAcUi();           // re-applied every frame, like Trailer Tools
            if (Time.unscaledTime >= nextUiScan)
            {
                nextUiScan = Time.unscaledTime + UiScanInterval;
                HideCanvases();
            }
        }
    }

    private void LateUpdate()
    {
        GameOpenPanel.Keep(ref _drawer, this, open, _draw ?? (_draw = DrawPanel));
        // After AC's Update, which may hide the hardware cursor: the panel needs the pointer.
        if (open)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else if (hideUi)
            Cursor.visible = false;   // AC's Cursor system is off, so nothing else hides the pointer for the clean shot
    }

    private void SetOpen(bool value)
    {
        bool wasOpen = open;
        open = value;
        returning = !value;       // (#CHEAT-CLOSE2) ReturnGameInput ends it
        if (value)
        {
            status = "";
            _statusTemplate = ""; // (#CHEAT-LANG1)
            MuteInputModules();
            MuteAc();
            Log("Panel open (" + CheatKeyName + ").");
        }
        else if (wasOpen)
        {
            closedFrame = Time.frameCount;
            Log("Panel closed (game input back).");
        }
    }

    // (2026-12-24 #CHEAT-CLICK1) A click on the panel also clicked the screen behind. Switching the module off was not
    // enough: the EventSystem keeps its current module and goes on calling Process. It now reads from a mouse and keys that
    // do nothing, so nothing behind the panel is clicked, and what was selected stays selected.
    private sealed class NoInput : BaseInput
    {
        public override bool mousePresent { get { return false; } }
        public override bool GetMouseButtonDown(int button) { return false; }
        public override bool GetMouseButtonUp(int button) { return false; }
        public override bool GetMouseButton(int button) { return false; }
        public override Vector2 mouseScrollDelta { get { return Vector2.zero; } }
        public override int touchCount { get { return 0; } }
        public override float GetAxisRaw(string axisName) { return 0f; }
        public override bool GetButtonDown(string buttonName) { return false; }
    }

    // (2026-12-26 #CHEAT-ESC1) The Esc that closed the panel also opened or closed AC's pause: AC reads its menu keys in its Menu
    // system, which stays on behind the panel (switching it off would hide the menus). Its buttons answer "no" meanwhile.
    private static readonly AC.PlayerInput.InputButtonDelegate NoButton = button => false;

    private static void MuteInputModules()
    {
        AC.PlayerInput input = AC.KickStarter.playerInput;   // each scene has its own
        if (input != null && input.InputGetButtonDownDelegate == null)
            input.InputGetButtonDownDelegate = NoButton;

        EventSystem es = EventSystem.current;
        if (es == null)
            return;
        BaseInputModule module = es.GetComponent<BaseInputModule>();
        if (module == null || module.inputOverride is NoInput)
            return;
        NoInput none = es.GetComponent<NoInput>();
        module.inputOverride = none != null ? none : es.gameObject.AddComponent<NoInput>();
        if (!mutedModules.Contains(module))
            mutedModules.Add(module);
    }

    private static void RestoreInputModules()
    {
        AC.PlayerInput input = AC.KickStarter.playerInput;
        if (input != null && input.InputGetButtonDownDelegate == NoButton)
            input.InputGetButtonDownDelegate = null;

        for (int i = 0; i < mutedModules.Count; i++)
            if (mutedModules[i] != null)
                mutedModules[i].inputOverride = null;
        mutedModules.Clear();
    }

    /// <summary>(2026-12-24 #CHEAT-CLOSE2) The menus and AC listen again once the click or key that closed the panel is up.</summary>
    private static void ReturnGameInput(bool now)
    {
        if (!returning)
            return;
        if (!now && (Time.frameCount - closedFrame <= 1 || Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2)
            || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2)
            || Input.GetKey(KeyCode.Escape) || Input.GetKey(CheatKey)))
            return;
        returning = false;
        RestoreInputModules();
        RestoreAc();
    }

    private static void MuteAc()
    {
        if (AcSaving)
            return;   // (#CHEAT-SAVE1) a save is being written: the flags stay as the game has them; muted again right after it
        AC.StateHandler handler = AC.KickStarter.stateHandler;
        if (handler == null || InputIsOff == null || InteractionIsOff == null || MovementIsOff == null)
            return;
        if (!acMuted)
        {
            inputWasOff = (bool)InputIsOff.GetValue(handler);
            interactionWasOff = (bool)InteractionIsOff.GetValue(handler);
            movementWasOff = (bool)MovementIsOff.GetValue(handler);
            acMuted = true;
        }
        // A system found ON was turned on meanwhile (an ActionList: "Engine: Manage systems"): it must come back ON when
        // the panel closes, so the "was off" record follows it before it is muted again.
        if (!(bool)InputIsOff.GetValue(handler)) { inputWasOff = false; handler.SetInputSystem(false); }
        if (!(bool)InteractionIsOff.GetValue(handler))
        {
            interactionWasOff = false;
            // (2026-12-24 #CHEAT-SCENE1) After playing, AC's StateHandler is still there in scenes with no hotspots (openings,
            // endings), and SetInteractionSystem(false) gave a NullReferenceException there: only the flag is needed.
            if (AC.KickStarter.playerInteraction != null) handler.SetInteractionSystem(false);
            else InteractionIsOff.SetValue(handler, true);
        }
        if (!(bool)MovementIsOff.GetValue(handler)) { movementWasOff = false; handler.SetMovementSystem(false); }
    }

    private static void RestoreAc()
    {
        if (!acMuted)
            return;
        acMuted = false;
        AC.StateHandler handler = AC.KickStarter.stateHandler;
        if (handler == null)
            return;
        if (!inputWasOff && (bool)InputIsOff.GetValue(handler)) handler.SetInputSystem(true);
        if (!interactionWasOff && (bool)InteractionIsOff.GetValue(handler)) handler.SetInteractionSystem(true);
        if (!movementWasOff && (bool)MovementIsOff.GetValue(handler)) handler.SetMovementSystem(true);
    }

    // ── GUI ─────────────────────────────────────────────────────────────────────────────

    private GUIStyle WindowStyle()
    {
        if (windowStyle != null)
            return windowStyle;
        windowBackground = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
        windowBackground.SetPixel(0, 0, new Color(0.08f, 0.08f, 0.1f, 1f));
        windowBackground.Apply();
        windowStyle = new GUIStyle(GUI.skin.window);
        windowStyle.normal.background = windowBackground;
        windowStyle.onNormal.background = windowBackground;
        // The skin's high-DPI copies win over .background; without this the see-through texture still drew.
#if UNITY_EDITOR
        // scaledBackgrounds exists only in the Editor (the high-DPI copies of the Editor skin), not in a player build.
        windowStyle.normal.scaledBackgrounds = new Texture2D[0];
        windowStyle.onNormal.scaledBackgrounds = new Texture2D[0];
#endif
        windowStyle.border = new RectOffset(0, 0, 0, 0);
        windowStyle.normal.textColor = Color.white;
        windowStyle.onNormal.textColor = Color.white;
        return windowStyle;
    }

    // (Rev-2026-12-11 #CHEAT-CLOSE1) Leo: "aparte de F10, que sea también Esc o click afuera". The boxes drawn in the
    // last Repaint (the panel, the scene list...), in the panel area's coordinates: a mouse press outside all of them,
    // or Esc, closes the panel. The game ignores that same press (BlocksGameInput, #CHEAT-CLOSE2).
    readonly List<Rect> _panelRects = new List<Rect>();

    string CloseRequest()
    {
        Event e = Event.current;
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
        {
            e.Use();
            return "Esc";
        }
        if (e.type == EventType.MouseDown && _panelRects.Count > 0)
        {
            Vector2 mouse = e.mousePosition - window.position;   // the boxes were measured inside the panel's area
            for (int i = 0; i < _panelRects.Count; i++)
                if (_panelRects[i].Contains(mouse))
                    return null;
            e.Use();
            return "a click outside the panel";
        }
        return null;
    }

    void CloseFromOutside(string how)
    {
        SetOpen(false);
        Debug.Log("[Cheats] Panel closed with " + how + ".");
    }

    // (2026-12-28 #GUI-OPEN1) Drawn by a component that is on only while the panel is open: closed, it costs nothing.
    private GameOpenPanel _drawer;
    private System.Action _draw;   // kept: made again on every frame, it was garbage

    private void DrawPanel()
    {
        if (!open)
            return;
        s_lang = AC.Options.GetLanguage(); // (#CHEAT-LANG1) read every pass: a language change shows on the next frame

        float scale = Mathf.Max(0.5f, Screen.height / VirtualHeight);   // always the same size on screen
        Matrix4x4 prev = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        // Above AC's camera fade (OnGUI at depth -1000): lower depth draws later, on top. The fade also leaves GUI.color
        // at its alpha, so the panel would draw see-through during a fade: full white here, the previous colours after.
        GUI.depth = -1002;
        Color prevColor = GUI.color, prevContent = GUI.contentColor, prevBackground = GUI.backgroundColor;
        GUI.color = Color.white;
        GUI.contentColor = Color.white;
        GUI.backgroundColor = Color.white;
        if (Event.current.type == EventType.Repaint)
            _panelRects.Clear(); // (#CHEAT-CLOSE1) DrawPanelBox fills it again

        // The scene list opens and closes between frames, never inside one window's events.
        if (toggleScenes && Event.current.type == EventType.Layout)
        {
            toggleScenes = false;
            showScenes = !showScenes;
        }

        // Plain layout groups, not GUILayout.Window: IMGUI windows do not follow GUI.depth against another script's
        // OnGUI, so a fade drawn with OnGUI would cover the panel. Dark box, title, no scroll bar, as tall as the content.
        GUILayout.BeginArea(new Rect(window.x, window.y, WindowWidth * 2f + 8f, VirtualHeight - window.y));
        GUILayout.BeginHorizontal();
        DrawPanelBox(string.Format(T("Cheats  ({0} / Esc / click outside)"), CheatKeyName), DrawWindow);
        if (showScenes)
        {
            GUILayout.Space(8f);
            DrawPanelBox(T("Go to scene"), DrawScenesWindow);
        }
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        // After the boxes: their buttons take their own clicks first. (2026-12-26 #CHEAT-CLOSE3) And after the area: inside it Unity
        // hides the clicks that fall beyond its edge, so on the right part of the screen a click did not close the panel.
        string closeBy = CloseRequest();
        DrawHintBox(scale); // (#CHEAT-HINT1) the hovered button's explanation, by the mouse
        GUI.matrix = prev;
        GUI.color = prevColor;
        GUI.contentColor = prevContent;
        GUI.backgroundColor = prevBackground;
        if (closeBy != null)
            CloseFromOutside(closeBy);
    }

    // One panel box: the window look (dark background, no frame) with its title on top.
    [System.NonSerialized] GUIStyle _boxStyle;
    [System.NonSerialized] GUIStyle _titleStyle;

    private void DrawPanelBox(string title, System.Action body)
    {
        if (_boxStyle == null)
        {
            GUIStyle w = WindowStyle();
            _boxStyle = new GUIStyle(w) { padding = new RectOffset(w.padding.left, w.padding.right, 6, w.padding.bottom) };
            _boxStyle.normal.textColor = Color.white;
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                font = w.font,
                fontSize = w.fontSize,
                fontStyle = w.fontStyle,
            };
            _titleStyle.normal.textColor = Color.white;
        }
        // As tall as its content: the spare height of the panel area goes to a FlexibleSpace under the box.
        GUILayout.BeginVertical(GUILayout.Width(BoxWidth(title))); // (#CHEAT-SCROLL1) wider by the bar when it shows
        bool scroll = BeginBoxScroll(title); // (#CHEAT-SCROLL1) a bar only when the box is taller than the screen
        GUILayout.BeginVertical(_boxStyle, GUILayout.Width(WindowWidth));
        GUILayout.Label(title, _titleStyle);
        firstHeader = true;   // no extra space between the title and the first section
        body();
        GUILayout.EndVertical();
        EndBoxScroll(title, scroll);
        if (Event.current.type == EventType.Repaint)
            _panelRects.Add(GUILayoutUtility.GetLastRect()); // (#CHEAT-CLOSE1) the box, for "click outside"
        GUILayout.FlexibleSpace();
        GUILayout.EndVertical();
    }

    // (2026-12-12 #CHEAT-SCROLL1) Leo: "No se puede ver el resto... tendrias qe poner scrollers o algo." A box that is
    // taller than the screen (a long language, a small Game view) gets a vertical scroll bar: mouse wheel over the box,
    // or drag the bar. A box that fits looks exactly as before, with no bar. Each box (by title) keeps its own place.
    const float ScrollBarRoom = 18f;
    readonly Dictionary<string, float> _boxHeights = new Dictionary<string, float>();
    readonly Dictionary<string, bool> _boxScrolls = new Dictionary<string, bool>();
    readonly Dictionary<string, Vector2> _boxScrollPositions = new Dictionary<string, Vector2>();

    /// <summary>(#CHEAT-SCROLL1) The height there is for a box, from its top to the bottom of the screen.</summary>
    float BoxRoomHeight()
    {
        float scale = Mathf.Max(0.5f, Screen.height / VirtualHeight);
        return Mathf.Max(80f, Mathf.Min(Screen.height / scale, VirtualHeight) - window.y - 4f);
    }

    /// <summary>(#CHEAT-SCROLL1) The box's width: wider by the bar when its last measured height does not fit. Decided on
    /// the Layout pass, so every event of one frame sees the same layout.</summary>
    float BoxWidth(string key)
    {
        if (Event.current.type == EventType.Layout)
        {
            float measured;
            _boxHeights.TryGetValue(key, out measured);
            _boxScrolls[key] = measured > BoxRoomHeight() + 0.5f;
        }
        bool scroll;
        _boxScrolls.TryGetValue(key, out scroll);
        return scroll ? WindowWidth + ScrollBarRoom : WindowWidth;
    }

    /// <summary>(#CHEAT-SCROLL1) Opens the scroll view around the box when BoxWidth decided it does not fit.</summary>
    bool BeginBoxScroll(string key)
    {
        bool scroll;
        _boxScrolls.TryGetValue(key, out scroll);
        if (!scroll)
            return false;
        Vector2 position;
        _boxScrollPositions.TryGetValue(key, out position);
        _boxScrollPositions[key] = GUILayout.BeginScrollView(position, false, false, GUIStyle.none, GUI.skin.verticalScrollbar,
            GUIStyle.none, GUILayout.Width(WindowWidth + ScrollBarRoom), GUILayout.Height(BoxRoomHeight()));
        return true;
    }

    /// <summary>(#CHEAT-SCROLL1) Measures the box just drawn (its whole height, also inside a scroll view) and closes the
    /// scroll view if one was opened.</summary>
    void EndBoxScroll(string key, bool scroll)
    {
        if (Event.current.type == EventType.Repaint)
            _boxHeights[key] = GUILayoutUtility.GetLastRect().height;
        if (scroll)
            GUILayout.EndScrollView();
    }

    private void DrawWindow()
    {
        float inner = WindowWidth - WindowStyle().padding.horizontal - 8f;
        GUILayout.BeginVertical(GUILayout.Width(inner));

        // (2026-12-12 #OKI-SETTINGS3) Every button below calls the shared Do / PickSpeed / PickWalk (end of this file),
        // the same calls as the "QA cheats" rows of Tools ▸ Oki Y El Disco Dorado Settings. Labels come from Label().
        Header("QA");
        _nextTip = Explain(Cheat.GiveAllItems); // (#CHEAT-HINT1)
        if (Button(T(Label(Cheat.GiveAllItems)))) // (#CHEAT-LANG1) Label() stays English for the Settings Inspector
            Do(Cheat.GiveAllItems);

        Header("Speed");
        GUILayout.BeginHorizontal();
        _narrowButtons = true;   // eight buttons: 2 px side padding keeps "x0.25" on one line
        Color prevBg = GUI.backgroundColor;
        _rowTip = SpeedTip; // (#CHEAT-HINT1)
        for (int i = 0; i < Speeds.Length; i++)
        {
            float s = Speeds[i];
            GUI.backgroundColor = Mathf.Approximately(speed, s) ? Selected : prevBg;   // (2026-12-12 #CHEAT-LOOK2) as in the other games
            if (Button(SpeedLabel(s), Mathf.Approximately(speed, s)))
                PickSpeed(s);
        }
        GUI.backgroundColor = prevBg;
        _narrowButtons = false;
        _rowTip = null;
        GUILayout.EndHorizontal();

        Header("Walk");
        GUILayout.BeginHorizontal();
        _rowTip = WalkTip; // (#CHEAT-HINT1)
        for (int i = 0; i < WalkSpeeds.Length; i++)
        {
            float w = WalkSpeeds[i];
            if (Button(SpeedLabel(w), Mathf.Approximately(walkFactor, w)))
                PickWalk(w);
        }
        _rowTip = null;
        GUILayout.EndHorizontal();

        Header("Cutscenes / Screen");
        GUILayout.BeginHorizontal();
        _nextTip = Explain(Cheat.AutoSkipCutscenes); // (#CHEAT-HINT1)
        if (Button(T(Label(Cheat.AutoSkipCutscenes)), IsOn(Cheat.AutoSkipCutscenes)))
            Do(Cheat.AutoSkipCutscenes);
        Color prevUiBg = GUI.backgroundColor;
        bool uiHidden = IsOn(Cheat.HideUi);
        GUI.backgroundColor = uiHidden ? Selected : prevUiBg;   // (2026-12-12 #CHEAT-LOOK2) as in the other games
        _nextTip = Explain(Cheat.HideUi); // (#CHEAT-HINT1)
        if (Button(T(Label(Cheat.HideUi)), uiHidden))
            Do(Cheat.HideUi);
        GUI.backgroundColor = prevUiBg;
        GUILayout.EndHorizontal();

        DrawLanguageRow();

        Header("Go to scene");
        _nextTip = ListTip; // (#CHEAT-HINT1)
        if (Button(T(showScenes ? "Hide the list" : "Show the list  (opens on the right)")))
            toggleScenes = true;

        // Zero height while there is no message (same control count either way).
        bool noStatus = string.IsNullOrEmpty(status);
        GUILayout.Space(noStatus ? 0f : 4f);
        if (noStatus)
            GUILayout.Label(GUIContent.none, EmptyStatusStyle(), GUILayout.Height(0f));
        else
            // Wrapped and as wide as the panel: a long message must not widen the panel after a click.
            GUILayout.Label(StatusText(), StatusStyle(), GUILayout.Width(inner)); // (#CHEAT-LANG1) in the game's language

        GUILayout.EndVertical();
    }

    // ── shared with Tools ▸ Oki Y El Disco Dorado Settings (2026-12-12 #OKI-SETTINGS3) ─────────────────────────────
    // Leo: "Todo CONCENTRADO en Settings, que es lo de F10". The OkiSettings Inspector (OkiSettingsEditor) draws every
    // button of this panel except Go to scene, as its "QA cheats (Play only)" rows. The panel's buttons and those rows both
    // call these, so a cheat does, says and logs exactly the same from either place, and the two can never drift.

    public enum Cheat
    {
        GiveAllItems,                   // QA
        AutoSkipCutscenes, HideUi,      // Cutscenes / Screen
    }

    /// <summary>The panel exists (Play) and Cheat Panel is On in OkiSettings: the cheats can run.</summary>
    public static bool Ready { get { return instance != null && Allowed; } }

    /// <summary>The last cheat message (the panel's status line).</summary>
    public static string LastStatus { get { return instance != null ? instance.status : ""; } }

    public static float CurrentSpeed { get { return speed; } }

    public static float[] SpeedChoices { get { return (float[])Speeds.Clone(); } }

    public static float CurrentWalk { get { return walkFactor; } }

    public static float[] WalkChoices { get { return (float[])WalkSpeeds.Clone(); } }

    /// <summary>"x0.25", "x1", "x1.5": the label of a Speed or Walk button.</summary>
    public static string SpeedLabel(float value)
    {
        return "x" + value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    /// <summary>The button text, as the panel shows it now (a switch says its state).</summary>
    public static string Label(Cheat cheat)
    {
        switch (cheat)
        {
            case Cheat.GiveAllItems: return "Give all items";
            case Cheat.AutoSkipCutscenes: return IsOn(cheat) ? "Auto-skip cutscenes: On" : "Auto-skip cutscenes: Off";
            case Cheat.HideUi: return IsOn(cheat) ? "UI: hidden" : "UI: shown";
            default: return cheat.ToString();
        }
    }

    public static bool IsOn(Cheat cheat)
    {
        if (instance == null)
            return false;
        switch (cheat)
        {
            case Cheat.AutoSkipCutscenes: return autoSkip;
            case Cheat.HideUi: return hideUi;
            default: return false;
        }
    }

    public static bool CanDo(Cheat cheat)
    {
        return Ready;
    }

    public static void Do(Cheat cheat)
    {
        OkiCheatPanel p = instance;
        if (p == null || !CanDo(cheat))
            return;
        switch (cheat)
        {
            case Cheat.GiveAllItems:
                int added = GiveAllItems(); // (#CHEAT-LANG1) a count now, the message is said here (same texts)
                if (added < 0) p.Say("No AC inventory here.");
                else if (added > 0) p.Say("Gave {0} item(s).", added);
                else p.Say("Oki already carries every item.");
                break;
            case Cheat.AutoSkipCutscenes:
                autoSkip = !autoSkip;
                p.Say(autoSkip
                    ? "Auto-skip On: skippable cutscenes are skipped at once (choices and dialogues stay). This Play only."
                    : "Auto-skip cutscenes off.");
                break;
            case Cheat.HideUi:
                p.SetHideUi(!hideUi);
                p.Say(hideUi
                    ? "UI hidden. Close the panel with {0} for a clean shot."
                    : "UI back.", CheatKeyName);
                break;
        }
    }

    /// <summary>Speed row: game speed (Time.timeScale through AC).</summary>
    public static void PickSpeed(float value)
    {
        OkiCheatPanel p = instance;
        if (p == null || !Ready)
            return;
        SetSpeed(value);
        p.Say("Game speed {0}.", SpeedLabel(value));
    }

    /// <summary>Walk row: Oki's walk and run speed only.</summary>
    public static void PickWalk(float value)
    {
        OkiCheatPanel p = instance;
        if (p == null || !Ready)
            return;
        SetWalk(value);
        p.Say(value == 1f ? "Walk speed {0} (normal)." : "Walk speed {0} (Oki's walk and run; x1 = normal).", SpeedLabel(value));
    }

    // (2026-12-24 #CHEAT-LANGUAGE1) One button per language of the Speech Manager, the one in use in the same teal as the
    // chosen speed.
    private void DrawLanguageRow()
    {
        string[] names = LanguageNames;
        if (names.Length < 2)
            return;
        Header("Language");
        GUILayout.BeginHorizontal();
        Color prevBg = GUI.backgroundColor;
        _rowTip = LanguageTip;
        for (int i = 0; i < names.Length; i++)
        {
            bool now = CurrentLanguage == i;
            GUI.backgroundColor = now ? Selected : prevBg;
            if (Button(names[i], now))
                PickLanguage(i);
        }
        GUI.backgroundColor = prevBg;
        _rowTip = null;
        GUILayout.EndHorizontal();
    }

    /// <summary>The languages of the Speech Manager, in its order (their names are not translated).</summary>
    public static string[] LanguageNames
    {
        get
        {
            if (AC.KickStarter.runtimeLanguages == null)
                return new string[0];
            return AC.KickStarter.runtimeLanguages.Languages.ToArray();
        }
    }

    public static int CurrentLanguage { get { return AC.Options.GetLanguage(); } }

    /// <summary>Language row: the whole game's language, now, the same call as the Options menu.</summary>
    public static void PickLanguage(int index)
    {
        OkiCheatPanel p = instance;
        if (p == null || !Ready || index < 0 || index >= LanguageNames.Length)
            return;
        AC.Options.SetLanguage(index);
        p.Say("Language: {0}.", LanguageNames[index]);
    }

    private void DrawScenesWindow()
    {
        float inner = WindowWidth - WindowStyle().padding.horizontal - 8f;
        GUILayout.BeginVertical(GUILayout.Width(inner));
        string[] names = SceneNames();
        _rowTip = SceneTip; // (#CHEAT-HINT1)
        for (int i = 0; i < names.Length; i += 2)
        {
            GUILayout.BeginHorizontal();
            for (int j = i; j < i + 2 && j < names.Length; j++)
            {
                if (Button(names[j]))
                    GoToScene(j, names[j]);
            }
            GUILayout.EndHorizontal();
        }
        _rowTip = null;
        GUILayout.EndVertical();
    }

    // ── (2026-12-12 #CHEAT-HINT1) What a button does, in a small box next to the mouse ────────────────────────────
    // Leo, 2026-12-12: "Al hacer hover sobre el PANEL deberia aparecer algo de eso? o no?" ... "Sí, en los 6".
    // Every button carries its explanation as a GUIContent tooltip. After the panel's boxes, OnGUI reads the hovered one
    // (GUI.tooltip, Repaint only) and draws it in a box by the mouse, outside the layout: the panel itself keeps its size
    // and nothing moves. What each button does is unchanged.
    [System.NonSerialized] string _nextTip;   // the next Button's explanation (that Button takes it)
    [System.NonSerialized] string _rowTip;    // every Button of a row (speeds, the scene list) until cleared
    [System.NonSerialized] GUIStyle _hintStyle;
    [System.NonSerialized] Texture2D _hintBackground;

    string TakeTip()
    {
        string t = _nextTip ?? _rowTip ?? "";
        _nextTip = null;
        return T(t); // (#CHEAT-LANG1) the hover hint in the game's language
    }

    void DrawHintBox(float scale)
    {
        if (Event.current.type != EventType.Repaint)
            return;
        string tip = GUI.tooltip;
        if (string.IsNullOrEmpty(tip))
            return;
        if (_hintStyle == null)
        {
            _hintBackground = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            _hintBackground.SetPixel(0, 0, new Color(0.17f, 0.18f, 0.23f, 0.97f));
            _hintBackground.Apply();
            _hintStyle = new GUIStyle(GUI.skin.label)
            {
                wordWrap = true,
                fontSize = 12,
                alignment = TextAnchor.UpperLeft,
                padding = new RectOffset(8, 8, 6, 6),
                margin = new RectOffset(0, 0, 0, 0),
            };
            _hintStyle.normal.background = _hintBackground;
            _hintStyle.normal.textColor = new Color(1f, 0.93f, 0.62f); // soft yellow, like the section headers
        }
        const float width = 260f;
        float height = _hintStyle.CalcHeight(new GUIContent(tip), width);
        float screenW = Screen.width / scale, screenH = Screen.height / scale;
        Vector2 mouse = Event.current.mousePosition;
        float x = Mathf.Clamp(mouse.x + 16f, 4f, Mathf.Max(4f, screenW - width - 4f));
        float y = mouse.y + 20f;
        if (y + height > screenH - 4f)
            y = Mathf.Max(4f, mouse.y - height - 8f);
        GUI.Label(new Rect(x, y, width, height), tip, _hintStyle);
    }

    private const string SpeedTip = "Game speed: x1 = normal, lower = slow motion, higher = fast forward.";
    private const string WalkTip = "Oki's walking and running speed only (the game speed above is apart).";
    private const string ListTip = "Opens or closes the list of scenes on the right; a click on a scene loads it.";
    private const string SceneTip = "Loads this scene now.";
    private const string LanguageTip = "Changes the language of the whole game now, as in Options.";

    /// <summary>The hover texts of the rows, for the Settings Inspector.</summary>
    public static string SpeedHint { get { return SpeedTip; } }
    public static string WalkHint { get { return WalkTip; } }
    public static string LanguageHint { get { return LanguageTip; } }

    /// <summary>(#CHEAT-HINT1) What a cheat does, in one or two short lines (the panel's hover box).</summary>
    public static string Explain(Cheat cheat)
    {
        switch (cheat)
        {
            case Cheat.GiveAllItems: return "Gives Oki one of every item he does not carry yet.";
            case Cheat.AutoSkipCutscenes: return "On: skippable cutscenes are skipped at once (dialogues and choices stay). This Play only.";
            case Cheat.HideUi: return "Hides the game's UI for clean shots. Click again to show it.";
        }
        return "";
    }

    [System.NonSerialized] GUIStyle _statusStyle;

    GUIStyle StatusStyle()
    {
        if (_statusStyle == null)
            _statusStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
        return _statusStyle;
    }

    // The blank status line has the status label's side margins: GUILayout lines a column up on the smallest side
    // margin among its rows, so a margin-less blank row made every button grow after the first click.
    [System.NonSerialized] GUIStyle _emptyStatusStyle;

    GUIStyle EmptyStatusStyle()
    {
        if (_emptyStatusStyle == null)
        {
            RectOffset m = StatusStyle().margin;
            _emptyStatusStyle = new GUIStyle(GUIStyle.none) { margin = new RectOffset(m.left, m.right, 0, 0) };
        }
        return _emptyStatusStyle;
    }

    // A switch that is ON is the same button, recoloured bright green, with white bold text (same in every game).
    [System.NonSerialized] GUIStyle _onStyle;
    [System.NonSerialized] readonly List<Texture2D> _onTextures = new List<Texture2D>();
    static readonly Color OnGreen = new Color(0.22f, 0.72f, 0.32f, 1f);
    // (2026-12-12 #CHEAT-LOOK2) The tint of the chosen speed and of "UI: HIDDEN": the same teal as the other games' panels.
    static readonly Color Selected = new Color(0.3f, 0.75f, 0.8f);

    // Every button has min 0 and the same max, so GUILayout splits a row into equal parts whatever the text says.
    private const float EqualSplit = 10000f;

    private bool Button(string label, bool on)
    {
        if (!on)
            return Button(label);
        if (_onStyle == null)
        {
            // The skin's own button picture recoloured green (a tint cannot brighten the dark grey skin button).
            GUIStyle skin = GUI.skin.button;
            _onStyle = new GUIStyle(skin)
            {
                fontSize = 12,
                clipping = TextClipping.Clip,
                fontStyle = FontStyle.Bold,
            };
            FitButton(_onStyle);
            SetGreen(_onStyle.normal, skin.normal);
            SetGreen(_onStyle.hover, skin.hover);
            SetGreen(_onStyle.active, skin.active);
            SetGreen(_onStyle.focused, skin.normal);
        }
        Color was = GUI.backgroundColor;
        GUI.backgroundColor = Color.white;   // a tint would darken the green
        bool clicked = GUILayout.Button(new GUIContent(label, TakeTip()), Narrowed(_onStyle), GUILayout.MinWidth(0f), GUILayout.MaxWidth(EqualSplit));
        GUI.backgroundColor = was;
        return clicked;
    }

    void SetGreen(GUIStyleState to, GUIStyleState from)
    {
        to.background = Green(from.background);
#if UNITY_EDITOR // Editor-only property, see the window style
        Texture2D[] scaled = from.scaledBackgrounds;
        var greens = new Texture2D[scaled != null ? scaled.Length : 0];
        for (int i = 0; i < greens.Length; i++)
            greens[i] = Green(scaled[i]);
        to.scaledBackgrounds = greens;
#endif
        to.textColor = Color.white;
    }

    /// <summary>A green copy of a skin texture: same alpha (shape), brightness mapped onto OnGreen.</summary>
    Texture2D Green(Texture2D src)
    {
        if (src == null)
            return null;
        RenderTexture rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32);
        RenderTexture prev = RenderTexture.active;
        Graphics.Blit(src, rt);
        RenderTexture.active = rt;
        var tex = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = src.filterMode,
            wrapMode = TextureWrapMode.Clamp,
        };
        tex.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        Color[] px = tex.GetPixels();
        float max = 0.0001f;
        for (int i = 0; i < px.Length; i++)
            if (px[i].a > 0.5f && px[i].grayscale > max)
                max = px[i].grayscale;
        for (int i = 0; i < px.Length; i++)
        {
            float k = Mathf.Clamp01(px[i].grayscale / max);   // keeps the bevel: lighter edge, darker body
            px[i] = new Color(OnGreen.r * (0.55f + 0.45f * k), OnGreen.g * (0.55f + 0.45f * k),
                OnGreen.b * (0.55f + 0.45f * k), px[i].a);
        }
        tex.SetPixels(px);
        tex.Apply();
        _onTextures.Add(tex);
        return tex;
    }

    // The speed row has eight buttons: they use 2 px side padding so "x0.25" stays on one line.
    [System.NonSerialized] bool _narrowButtons;
    [System.NonSerialized] readonly Dictionary<GUIStyle, GUIStyle> _narrowStyles = new Dictionary<GUIStyle, GUIStyle>();
    GUIStyle Narrowed(GUIStyle s)
    {
        if (!_narrowButtons) return s;
        GUIStyle n;
        if (!_narrowStyles.TryGetValue(s, out n))
        {
            n = new GUIStyle(s) { padding = new RectOffset(2, 2, s.padding.top, s.padding.bottom) };
            _narrowStyles[s] = n;
        }
        return n;
    }

    private bool Button(string label)
    {
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 12, clipping = TextClipping.Clip };
            FitButton(buttonStyle);
        }
        // Min 0 / max EqualSplit: the buttons of a row get equal parts; a long label wraps onto a second line.
        return GUILayout.Button(new GUIContent(label, TakeTip()), Narrowed(buttonStyle), GUILayout.MinWidth(0f), GUILayout.MaxWidth(EqualSplit));
    }

    // A label that does not fit goes on two lines instead of being cut; a one-line button is ButtonHeight tall.
    private void FitButton(GUIStyle s)
    {
        s.wordWrap = true;
        s.fixedHeight = 0f;
        s.stretchHeight = true;
        RectOffset p = s.padding;
        float text = s.CalcHeight(new GUIContent("Ag"), 1000f) - p.vertical;
        int pad = Mathf.Max(2, Mathf.RoundToInt((ButtonHeight - text) * 0.5f));
        s.padding = new RectOffset(p.left, p.right, pad, pad);
    }

    private void Header(string label)
    {
        if (headerStyle == null)
        {
            headerStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 17 };
            headerStyle.normal.textColor = new Color(1f, 0.82f, 0.3f);
        }
        if (!firstHeader) GUILayout.Space(8);
        firstHeader = false;
        GUILayout.Label(T(label), headerStyle); // (#CHEAT-LANG1)
    }

    /// <summary>The status line. (#CHEAT-LANG1) <paramref name="template"/> is the English text with {0}...; the log and
    /// LastStatus (the Settings Inspector) keep the English, the panel shows it in the game's language (StatusText).</summary>
    private void Say(string template, params object[] args)
    {
        _statusTemplate = template;
        _statusArgs = args;
        status = args.Length > 0 ? string.Format(template, args) : template;
        Log(status);
    }

    [System.NonSerialized] string _statusTemplate = "";
    [System.NonSerialized] object[] _statusArgs = new object[0];

    string StatusText()
    {
        if (string.IsNullOrEmpty(_statusTemplate))
            return status;
        return _statusArgs != null && _statusArgs.Length > 0 ? string.Format(T(_statusTemplate), _statusArgs) : T(_statusTemplate);
    }

    // ── (2026-12-12 #CHEAT-LANG1) The panel in the game's language, live ─────────────────────────────────────────
    // Leo, 2026-12-12: "PODREMOS poner las traducciones en los cheats? ... EN tiempo real, si cambio el idioma, cambia
    // todo", then "hace todo". OnGUI reads AC's text language (Options ▸ Language) every pass, so a change shows on the
    // next frame. Every text the panel shows goes through T() at the draw site; Label(), Explain(), LastStatus and the
    // log stay English (the Settings Inspector and the Console). Scene names, key names and speeds are not translated.
    // Table: English text -> one entry per AC language, in the Speech Manager's order: [0] Español (the original
    // language), [1] English. A missing or empty entry shows the English.
    static int s_lang;

    static string T(string english)
    {
        if (string.IsNullOrEmpty(english))
            return english;
        string[] t;
        if (s_lang >= 0 && Translations.TryGetValue(english, out t) && s_lang < t.Length && !string.IsNullOrEmpty(t[s_lang]))
            return t[s_lang];
        return english;
    }

    static readonly Dictionary<string, string[]> Translations = new Dictionary<string, string[]>
    {
        // Titles and section headers (headers are drawn in capitals)
        { "Cheats  ({0} / Esc / click outside)", new[] { "Trucos  ({0} / Esc / clic afuera)" } },
        { "QA", new[] { "QA" } },
        { "Speed", new[] { "Velocidad" } },
        { "Walk", new[] { "Caminar" } },
        { "Cutscenes / Screen", new[] { "Cinemáticas / Pantalla" } },
        { "Language", new[] { "Idioma" } },
        { "Go to scene", new[] { "Ir a escena" } },
        // Buttons
        { "Give all items", new[] { "Dar todos los objetos" } },
        { "Auto-skip cutscenes: On", new[] { "Saltar cinemáticas: Sí" } },
        { "Auto-skip cutscenes: Off", new[] { "Saltar cinemáticas: no" } },
        { "UI: hidden", new[] { "Interfaz: oculta" } },
        { "UI: shown", new[] { "Interfaz: visible" } },
        { "Hide the list", new[] { "Ocultar la lista" } },
        { "Show the list  (opens on the right)", new[] { "Mostrar la lista  (se abre a la derecha)" } },
        // Hover hints
        { SpeedTip, new[] { "Velocidad del juego: x1 = normal, menos = cámara lenta, más = rápido." } },
        { WalkTip, new[] { "Solo la velocidad al caminar y correr de Oki (la del juego, arriba, es aparte)." } },
        { ListTip, new[] { "Abre o cierra la lista de escenas a la derecha; un clic en una escena la carga." } },
        { SceneTip, new[] { "Carga esta escena ahora." } },
        { LanguageTip, new[] { "Cambia el idioma de todo el juego ahora, igual que en Opciones." } },
        { "Gives Oki one of every item he does not carry yet.", new[] { "Le da a Oki uno de cada objeto que todavía no tiene." } },
        { "On: skippable cutscenes are skipped at once (dialogues and choices stay). This Play only.",
            new[] { "Sí: las cinemáticas que se pueden saltar se saltan al instante (diálogos y elecciones quedan). Solo en este Play." } },
        { "Hides the game's UI for clean shots. Click again to show it.",
            new[] { "Oculta la interfaz del juego para capturas limpias. Otro clic la muestra." } },
        // Status line
        { "No AC inventory here.", new[] { "No hay inventario de AC acá." } },
        { "Gave {0} item(s).", new[] { "Se dieron {0} objeto(s)." } },
        { "Oki already carries every item.", new[] { "Oki ya tiene todos los objetos." } },
        { "Auto-skip On: skippable cutscenes are skipped at once (choices and dialogues stay). This Play only.",
            new[] { "Saltar cinemáticas Sí: las que se pueden saltar se saltan al instante (elecciones y diálogos quedan). Solo en este Play." } },
        { "Auto-skip cutscenes off.", new[] { "Saltar cinemáticas: no." } },
        { "UI hidden. Close the panel with {0} for a clean shot.",
            new[] { "Interfaz oculta. Cerrar el panel con {0} para una captura limpia." } },
        { "UI back.", new[] { "Interfaz visible de nuevo." } },
        { "Game speed {0}.", new[] { "Velocidad del juego {0}." } },
        { "Walk speed {0} (normal).", new[] { "Velocidad al caminar {0} (normal)." } },
        { "Walk speed {0} (Oki's walk and run; x1 = normal).", new[] { "Velocidad al caminar {0} (caminar y correr de Oki; x1 = normal)." } },
        { "Language: {0}.", new[] { "Idioma: {0}." } },
        { "Loading {0}.", new[] { "Cargando {0}." } },
        { "AC refused to change scene now ({0}).", new[] { "AC no permitió cambiar de escena ahora ({0})." } },
        { "Loading {0} (no AC SceneChanger).", new[] { "Cargando {0} (sin SceneChanger de AC)." } },
    };

    private static void Log(string message)
    {
        Debug.Log("[Cheats] " + message);
        GameDiagnostics.Event("Cheats", message);
    }

    // ── QA ──────────────────────────────────────────────────────────────────────────────

    /// <summary>Every item of the Inventory Manager that Oki does not carry yet, one of each, through AC's own Add.
    /// Returns how many were added; -1 = no AC inventory here.</summary>
    private static int GiveAllItems()
    {
        if (AC.KickStarter.inventoryManager == null || AC.KickStarter.runtimeInventory == null)
            return -1;
        int added = 0;
        foreach (AC.InvItem item in AC.KickStarter.inventoryManager.items)
        {
            if (item == null || AC.KickStarter.runtimeInventory.IsCarryingItem(item.id))
                continue;
            AC.KickStarter.runtimeInventory.Add(item.id, 1);
            added++;
        }
        return added;
    }

    // ── Speed ───────────────────────────────────────────────────────────────────────────

    /// <summary>Through AC's PlayerInput.SetTimeScale, so AC's pause / unpause puts back this speed and never un-pauses.</summary>
    private static void SetSpeed(float value)
    {
        speed = value;
        if (AC.KickStarter.playerInput != null)
            AC.KickStarter.playerInput.SetTimeScale(value);
        else if (Time.timeScale > 0f)
            Time.timeScale = value;
    }

    /// <summary>Something set time back to exactly 1 (a scene change, an ActionList): put the picked speed back.</summary>
    private static void KeepSpeed()
    {
        if (speed != 1f && Time.timeScale == 1f && !AcSaving)
            SetSpeed(speed);
    }

    // ── Walk ────────────────────────────────────────────────────────────────────────────

    // Each player's own walk / run scale, from when it was first seen: x = walk, y = run, z = factor applied now.
    private static readonly Dictionary<AC.Player, Vector3> walkBase = new Dictionary<AC.Player, Vector3>();

    private static void SetWalk(float value)
    {
        walkFactor = value;
        KeepWalk();
    }

    /// <summary>The player's walk / run scale = its own value × the picked factor. Re-checked every frame: a scene
    /// change can bring a new player object, which gets the factor too.</summary>
    private static void KeepWalk()
    {
        AC.Player p = AC.KickStarter.player;
        if (p == null || AcSaving)
            return;
        Vector3 b;
        if (!walkBase.TryGetValue(p, out b))
        {
            if (walkFactor == 1f)
                return;   // never touched: nothing to do at x1
            b = new Vector3(p.walkSpeedScale, p.runSpeedScale, 1f);
        }
        if (b.z == walkFactor)
            return;
        p.walkSpeedScale = b.x * walkFactor;
        p.runSpeedScale = b.y * walkFactor;
        walkBase[p] = new Vector3(b.x, b.y, walkFactor);
    }

    /// <summary>(2026-12-24 #CHEAT-SAVE2) Oki's own walk / run speed while a save is written: AC saves both.</summary>
    private static void PlainWalk()
    {
        AC.Player p = AC.KickStarter.player;
        Vector3 b;
        if (p == null || !walkBase.TryGetValue(p, out b))
            return;
        p.walkSpeedScale = b.x;
        p.runSpeedScale = b.y;
        walkBase[p] = new Vector3(b.x, b.y, 1f);
    }

    /// <summary>(2026-12-24 #CHEAT-SAVE2) A load wrote Oki's walk / run speed again: what it brought is his own speed now. A
    /// save made with a Walk cheat on before that fix brings the prefab's speed times that cheat: taken back to the prefab's.</summary>
    private static void HealWalk()
    {
        walkBase.Clear();
        AC.Player p = AC.KickStarter.player;
        AC.Player prefab = AC.KickStarter.settingsManager != null ? AC.KickStarter.settingsManager.GetDefaultPlayer(false) : null;
        if (p == null || prefab == null)
            return;
        for (int i = 0; i < WalkSpeeds.Length; i++)
        {
            float w = WalkSpeeds[i];
            if (w != 1f && Mathf.Approximately(p.walkSpeedScale, prefab.walkSpeedScale * w)
                && Mathf.Approximately(p.runSpeedScale, prefab.runSpeedScale * w))
            {
                p.walkSpeedScale = prefab.walkSpeedScale;
                p.runSpeedScale = prefab.runSpeedScale;
                Log("This save was made with Walk " + SpeedLabel(w) + ": Oki walks at his own speed again.");
                break;
            }
        }
    }

    // ── Auto-skip ───────────────────────────────────────────────────────────────────────

    /// <summary>A skippable cutscene is skipped the frame it is seen, as AC's own skip does it; choices and dialogues
    /// that are not skippable stay.</summary>
    private static void AutoSkip()
    {
        if (!autoSkip)
            return;
        AC.StateHandler state = AC.KickStarter.stateHandler;
        AC.ActionListManager lists = AC.KickStarter.actionListManager;
        if (state == null || lists == null)
            return;
        if (state.gameState == AC.GameState.Cutscene && lists.IsInSkippableCutscene())
        {
            lists.EndCutscene();
            Log("Auto-skip: cutscene skipped.");
        }
    }

    // ── Hide UI ─────────────────────────────────────────────────────────────────────────

    private void SetHideUi(bool value)
    {
        hideUi = value;
        if (value)
        {
            nextUiScan = 0f;
            HideAcUi();
            HideCanvases();
        }
        else
        {
            RestoreAcUi();
            RestoreCanvases();
        }
    }

    /// <summary>AC draws its menus and its cursor itself: switch its Menu and Cursor systems off (the "Engine: Manage
    /// systems" switch), same as Trailer Tools.</summary>
    private static void HideAcUi()
    {
        if (AcSaving)
            return;   // a save is being written: the flags stay as the game has them; hidden again on the next frame
        AC.StateHandler handler = AC.KickStarter.stateHandler;
        if (handler == null || MenuIsOff == null || CursorIsOff == null)
            return;
        if (!uiAcHidden)
        {
            menusWereOff = (bool)MenuIsOff.GetValue(handler);
            cursorWasOff = (bool)CursorIsOff.GetValue(handler);
            uiAcHidden = true;
        }
        // Same rule as MuteAc: turned on meanwhile = meant to be on after Show UI.
        if (!(bool)MenuIsOff.GetValue(handler)) { menusWereOff = false; handler.SetMenuSystem(false); }
        if (!(bool)CursorIsOff.GetValue(handler)) { cursorWasOff = false; handler.SetCursorSystem(false); }
    }

    // The save file carries StateHandler's flags (menus, cursor, input, interaction, movement), PlayerInput.timeScale and the
    // player's walk / run speed: a save made with Hide UI on would come back with no menus and no cursor. From OnBeforeSaving
    // until the save is written or fails, everything is as the game has it.
    // (2026-12-24 #CHEAT-SAVE1) The same for Input / Interaction / Movement, off while the panel is open and in the frames after
    // it closes: that save came back with no hotspots and no walking. The menus behind the panel stay deaf meanwhile (NoInput).
    // AC can give up on a save without telling anyone, so after SavingLimit seconds the panel stops waiting.
    private const float SavingLimit = 5f;
    private static bool acSaving;
    private static float acSavingSince;
    private static bool AcSaving { get { return acSaving && Time.realtimeSinceStartup - acSavingSince < SavingLimit; } }
    private static void OnBeforeSaving(int saveID)
    {
        acSaving = true;   // always: the panel can be opened between this and the moment AC reads the flags
        acSavingSince = Time.realtimeSinceStartup;
        RestoreAc();
        RestoreAcUi();
        PlainWalk();
        if (AC.KickStarter.playerInput != null)
            AC.KickStarter.playerInput.timeScale = 1f;   // (2026-12-24 #CHEAT-SAVE2) the F2 speed went into the save
    }
    private static void OnFinishSaving(AC.SaveFile saveFile) { SavingEnded(); }
    private static void OnFailSaving(int saveID) { SavingEnded(); }
    private static void SavingEnded()
    {
        acSaving = false;
        KeepOwnSpeed();
        KeepWalk();
    }

    /// <summary>(2026-12-24 #CHEAT-SAVE2) AC keeps the speed picked here, not the one a save brought: a save made at x2 ran at x2
    /// with the panel saying x1. It also heals the saves made before (nothing else in this game changes the speed).</summary>
    private static void KeepOwnSpeed()
    {
        if (AC.KickStarter.playerInput == null || AC.KickStarter.playerInput.timeScale == speed)
            return;
        AC.KickStarter.playerInput.timeScale = speed;
        if (Time.timeScale > 0f)
            Time.timeScale = speed;
    }

    /// <summary>(2026-12-24 #CHEAT-SAVE1) A save made with the panel open before that fix has Input, Interaction and Movement off,
    /// and nothing in the game turns them on again. The game never switches AC's systems off by itself, so after a load they
    /// come back on.</summary>
    private static void HealOldSave()
    {
        KeepOwnSpeed();
        HealWalk();
        AC.StateHandler handler = AC.KickStarter.stateHandler;
        if (handler == null || InputIsOff == null || InteractionIsOff == null || MovementIsOff == null)
            return;
        // With the panel open the flags are the panel's: what the save brought is in the "was off" record.
        bool interactionOff = acMuted ? interactionWasOff : (bool)InteractionIsOff.GetValue(handler);
        bool movementOff = acMuted ? movementWasOff : (bool)MovementIsOff.GetValue(handler);
        if (!interactionOff || !movementOff)
            return;
        if (acMuted)
            inputWasOff = interactionWasOff = movementWasOff = false;   // on when the panel closes
        else
        {
            handler.SetInputSystem(true);
            handler.SetInteractionSystem(true);
            handler.SetMovementSystem(true);
        }
        Log("This save was made with the cheat panel open: hotspots and walking are on again.");
    }

    private static void RestoreAcUi()
    {
        if (!uiAcHidden)
            return;
        uiAcHidden = false;
        AC.StateHandler handler = AC.KickStarter.stateHandler;
        if (handler == null)
            return;
        if (!menusWereOff && (bool)MenuIsOff.GetValue(handler)) handler.SetMenuSystem(true);
        if (!cursorWasOff && (bool)CursorIsOff.GetValue(handler)) handler.SetCursorSystem(true);
    }

    /// <summary>Every root screen-space overlay canvas (Oki's Unity UI menus and subtitles too): moved to a display
    /// nothing draws, and put back exactly by RestoreCanvases.</summary>
    private static void HideCanvases()
    {
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas c = canvases[i];
            if (c == null || !c.isRootCanvas || c.renderMode != RenderMode.ScreenSpaceOverlay)
                continue;
            if (c.targetDisplay != HiddenDisplay && !movedCanvases.ContainsKey(c))
            {
                movedCanvases[c] = c.targetDisplay;
                c.targetDisplay = HiddenDisplay;
            }
        }
    }

    private static void RestoreCanvases()
    {
        foreach (KeyValuePair<Canvas, int> kv in movedCanvases)
            if (kv.Key != null && kv.Key.targetDisplay == HiddenDisplay)
                kv.Key.targetDisplay = kv.Value;
        movedCanvases.Clear();
    }

    // ── Scenes ──────────────────────────────────────────────────────────────────────────

    private string[] SceneNames()
    {
        if (sceneNames != null)
            return sceneNames;
        int count = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        sceneNames = new string[count];
        for (int i = 0; i < count; i++)
            sceneNames[i] = System.IO.Path.GetFileNameWithoutExtension(
                UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i));
        return sceneNames;
    }

    /// <summary>A jump can leave a scene in the middle of a cutscene, and AC's system switches are global (they survive
    /// the scene change). Before the jump every system goes ON with AC's own "Engine: Manage systems" Action, the state a
    /// scene gets on the route. What the open panel holds off and what Hide UI holds off is switched off again at once
    /// and comes back ON when the panel closes / Hide UI is turned off.</summary>
    private static void OpenAcSystemsForJump()
    {
        if (AC.KickStarter.stateHandler == null)
            return;
        AC.ActionSystemLock unlock = AC.ActionSystemLock.CreateNew(
            AC.LockType.Enabled, AC.LockType.Enabled, AC.LockType.Enabled, AC.LockType.Enabled, AC.LockType.Enabled,
            AC.LockType.Enabled, AC.LockType.Enabled, AC.LockType.Enabled, AC.LockType.Enabled, AC.LockType.NoChange,
            AC.LockType.Enabled);
        unlock.Run();
        Object.Destroy(unlock);
        if (acMuted)
            MuteAc();      // found ON now: recorded as "was on", so closing the panel puts them back ON
        if (uiAcHidden)
            HideAcUi();    // same for Hide UI's Menus / Cursor
    }

    /// <summary>(2026-12-26 #CHEAT-PAUSE1) A jump made from the pause left the new scene with the pause open, no time and no sound. AC
    /// starts them again when it sees the pause end, and a new scene never sees that: done here.</summary>
    private static void LeavePause()
    {
        if (AC.KickStarter.playerMenus == null || !AC.KickStarter.playerMenus.ArePauseMenusOn())
            return;
        AC.PlayerMenus.ForceOffAllMenus(true);
        AudioListener.pause = false;
        Time.timeScale = speed;
    }

    /// <summary>Through AC's SceneChanger (same as the "Scene: Switch" Action), so AC keeps its own state right; plain
    /// SceneManager only when AC is not there. Items and variables stay as they are now (a QA jump, not the route).
    /// The panel closes after the jump, so the scene can be played at once.</summary>
    private void GoToScene(int buildIndex, string sceneName)
    {
        if (AC.KickStarter.sceneChanger != null)
        {
            OpenAcSystemsForJump();
            LeavePause();
            bool same = buildIndex == AC.SceneChanger.CurrentSceneIndex;
            bool ok = AC.KickStarter.sceneChanger.ChangeScene(buildIndex, true, same);
            Say(ok ? "Loading {0}." : "AC refused to change scene now ({0}).", sceneName);
            if (ok)
                SetOpen(false);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(buildIndex);
            Say("Loading {0} (no AC SceneChanger).", sceneName);
        }
    }
}
