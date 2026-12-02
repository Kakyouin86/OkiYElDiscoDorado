/*
 *  OkiCheatPanel.cs  (runtime, Rev-2026-12-02 #OKI-CHEATS1, Docs/Revision-Oki-Audit-2026-12-01.md section 16)
 *
 *  Leo, 2026-12-02: "Me gustaria agregar los cheats con f10 como Noir! para acelerar el asunto, incluido acelerar el
 *  gameplay, walk. Igualito bah, con lo que se pueda poner." Same panel and look as the other games' F10 panels: top-left,
 *  solid dark background, bold centered yellow titles, buttons share the row, ON switches green with white bold text, no
 *  scroll bar, the scene list in its own box to the right. What Oki can use: Give all items, game Speed, Walk speed,
 *  Auto-skip cutscenes, Hide UI, Go to scene.
 *
 *  F10 opens / closes it in every build, release too (a demo build). CheatPanelEnabled below = false turns it off for a
 *  build without cheats. Nothing to place in a scene: it spawns itself once (DontDestroyOnLoad) after the first scene loads.
 *
 *  While it is open:
 *    - AC's Input, Interaction and Movement systems are off, so a click on the panel does not also click a hotspot or
 *      walk Oki; the EventSystem input module is off too (the Unity UI menus). Each one goes back to what it was, and
 *      only if it is still off, when the panel closes.
 *    - The mouse pointer is forced visible after AC's own Update (AC may hide the hardware cursor).
 *  AC keeps its system flags in the save data: Hide UI is lifted while a save is written.
 */

using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public class OkiCheatPanel : MonoBehaviour
{
    /// <summary>False = no F10 panel in this build (nothing opens, every cheat back to normal).</summary>
    public const bool CheatPanelEnabled = true;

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

    public static bool Allowed { get { return CheatPanelEnabled; } }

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
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        if (instance != null || !Allowed)
            return;
        GameObject go = new GameObject("Oki Cheat Panel (F10)");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<OkiCheatPanel>();
        // AC writes its Menu / Cursor system flags into every save: Hide UI is lifted while a save is written.
        AC.EventManager.OnBeforeSaving += OnBeforeSaving;
        AC.EventManager.OnFinishSaving += OnFinishSaving;
        AC.EventManager.OnFailSaving += OnFailSaving;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SetOpen(false);
            SetHideUi(false);
            instance = null;
            AC.EventManager.OnBeforeSaving -= OnBeforeSaving;
            AC.EventManager.OnFinishSaving -= OnFinishSaving;
            AC.EventManager.OnFailSaving -= OnFailSaving;
            acSaving = false;
        }
        if (windowBackground != null)
            Destroy(windowBackground);
        for (int i = 0; i < _onTextures.Count; i++)
            if (_onTextures[i] != null)
                Destroy(_onTextures[i]);
    }

    private void Update()
    {
        if (!Allowed)
        {
            if (open) SetOpen(false);
            if (speed != 1f) SetSpeed(1f);
            if (hideUi) SetHideUi(false);
            if (walkFactor != 1f) SetWalk(1f);
            autoSkip = false;
            return;
        }

        KeepSpeed();
        KeepWalk();
        AutoSkip();

        if (Input.GetKeyDown(KeyCode.F10))
            SetOpen(!open);

        if (open)
        {
            MuteInputModules();   // a scene change brings a new EventSystem
            MuteAc();             // an ActionList may have turned a system back on
        }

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
        if (value)
        {
            status = "";
            MuteInputModules();
            MuteAc();
            Log("Panel open (F10).");
        }
        else
        {
            RestoreInputModules();
            RestoreAc();
            if (wasOpen)
                Log("Panel closed (game input back).");
        }
    }

    private static void MuteInputModules()
    {
        EventSystem es = EventSystem.current;
        if (es == null)
            return;
        BaseInputModule module = es.GetComponent<BaseInputModule>();
        if (module != null && module.enabled)
        {
            module.enabled = false;
            mutedModules.Add(module);
        }
    }

    private static void RestoreInputModules()
    {
        for (int i = 0; i < mutedModules.Count; i++)
            if (mutedModules[i] != null)
                mutedModules[i].enabled = true;
        mutedModules.Clear();
    }

    private static void MuteAc()
    {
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
        if (!(bool)InteractionIsOff.GetValue(handler)) { interactionWasOff = false; handler.SetInteractionSystem(false); }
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

    private void OnGUI()
    {
        if (!open)
            return;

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
        DrawPanelBox("CHEATS  (F10 closes)", DrawWindow);
        if (showScenes)
        {
            GUILayout.Space(8f);
            DrawPanelBox("GO TO SCENE", DrawScenesWindow);
        }
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        GUI.matrix = prev;
        GUI.color = prevColor;
        GUI.contentColor = prevContent;
        GUI.backgroundColor = prevBackground;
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
        GUILayout.BeginVertical(GUILayout.Width(WindowWidth));
        GUILayout.BeginVertical(_boxStyle, GUILayout.Width(WindowWidth));
        GUILayout.Label(title, _titleStyle);
        firstHeader = true;   // no extra space between the title and the first section
        body();
        GUILayout.EndVertical();
        GUILayout.FlexibleSpace();
        GUILayout.EndVertical();
    }

    private void DrawWindow()
    {
        float inner = WindowWidth - WindowStyle().padding.horizontal - 8f;
        GUILayout.BeginVertical(GUILayout.Width(inner));

        Header("QA");
        if (Button("Give all items"))
            Say(GiveAllItems());

        Header("Speed");
        GUILayout.BeginHorizontal();
        _narrowButtons = true;   // eight buttons: 2 px side padding keeps "x0.25" on one line
        for (int i = 0; i < Speeds.Length; i++)
        {
            float s = Speeds[i];
            string label = "x" + s.ToString("0.##", CultureInfo.InvariantCulture);
            if (Button(label, Mathf.Approximately(speed, s)))
            {
                SetSpeed(s);
                Say("Game speed " + label + ".");
            }
        }
        _narrowButtons = false;
        GUILayout.EndHorizontal();

        Header("Walk");
        GUILayout.BeginHorizontal();
        for (int i = 0; i < WalkSpeeds.Length; i++)
        {
            float w = WalkSpeeds[i];
            string label = "x" + w.ToString("0.##", CultureInfo.InvariantCulture);
            if (Button(label, Mathf.Approximately(walkFactor, w)))
            {
                SetWalk(w);
                Say("Walk speed " + label + (w == 1f ? " (normal)." : " (Oki's walk and run; x1 = normal)."));
            }
        }
        GUILayout.EndHorizontal();

        Header("Cutscenes / Screen");
        GUILayout.BeginHorizontal();
        if (Button(autoSkip ? "Auto-skip cutscenes: ON" : "Auto-skip cutscenes: off", autoSkip))
        {
            autoSkip = !autoSkip;
            Say(autoSkip
                ? "Auto-skip ON: skippable cutscenes are skipped at once (choices and dialogues stay). This Play only."
                : "Auto-skip cutscenes off.");
        }
        if (Button(hideUi ? "UI: HIDDEN" : "UI: shown", hideUi))
        {
            SetHideUi(!hideUi);
            Say(hideUi
                ? "UI hidden. Close the panel with F10 for a clean shot. Do not save meanwhile."
                : "UI back.");
        }
        GUILayout.EndHorizontal();

        Header("Go to scene");
        if (Button(showScenes ? "Hide the list" : "Show the list  (opens on the right)"))
            toggleScenes = true;

        // Zero height while there is no message (same control count either way).
        bool noStatus = string.IsNullOrEmpty(status);
        GUILayout.Space(noStatus ? 0f : 4f);
        if (noStatus)
            GUILayout.Label(GUIContent.none, EmptyStatusStyle(), GUILayout.Height(0f));
        else
            // Wrapped and as wide as the panel: a long message must not widen the panel after a click.
            GUILayout.Label(status, StatusStyle(), GUILayout.Width(inner));

        GUILayout.EndVertical();
    }

    private void DrawScenesWindow()
    {
        float inner = WindowWidth - WindowStyle().padding.horizontal - 8f;
        GUILayout.BeginVertical(GUILayout.Width(inner));
        string[] names = SceneNames();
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
        GUILayout.EndVertical();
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
        bool clicked = GUILayout.Button(label, Narrowed(_onStyle), GUILayout.MinWidth(0f), GUILayout.MaxWidth(EqualSplit));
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
        return GUILayout.Button(label, Narrowed(buttonStyle), GUILayout.MinWidth(0f), GUILayout.MaxWidth(EqualSplit));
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
        GUILayout.Label(label.ToUpperInvariant(), headerStyle);
    }

    private void Say(string message)
    {
        status = message;
        Log(message);
    }

    private static void Log(string message)
    {
        Debug.Log("[Cheats] " + message);
        GameDiagnostics.Event("Cheats", message);
    }

    // ── QA ──────────────────────────────────────────────────────────────────────────────

    /// <summary>Every item of the Inventory Manager that Oki does not carry yet, one of each, through AC's own Add.</summary>
    private static string GiveAllItems()
    {
        if (AC.KickStarter.inventoryManager == null || AC.KickStarter.runtimeInventory == null)
            return "No AC inventory here.";
        int added = 0;
        foreach (AC.InvItem item in AC.KickStarter.inventoryManager.items)
        {
            if (item == null || AC.KickStarter.runtimeInventory.IsCarryingItem(item.id))
                continue;
            AC.KickStarter.runtimeInventory.Add(item.id, 1);
            added++;
        }
        return added > 0 ? "Gave " + added + " item(s)." : "Oki already carries every item.";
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
        if (speed != 1f && Time.timeScale == 1f)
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
        if (p == null)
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
        if (acSaving)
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

    // The save file carries StateHandler.menuIsOff / cursorIsOff: a save made with Hide UI on would come back with no
    // menus and no cursor. From OnBeforeSaving until the save is written or fails, the two systems are put back.
    private static bool acSaving;
    private static void OnBeforeSaving(int saveID)
    {
        if (!uiAcHidden) return;
        acSaving = true;
        RestoreAcUi();
    }
    private static void OnFinishSaving(AC.SaveFile saveFile) { acSaving = false; }
    private static void OnFailSaving(int saveID) { acSaving = false; }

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

    /// <summary>Through AC's SceneChanger (same as the "Scene: Switch" Action), so AC keeps its own state right; plain
    /// SceneManager only when AC is not there. Items and variables stay as they are now (a QA jump, not the route).
    /// The panel closes after the jump, so the scene can be played at once.</summary>
    private void GoToScene(int buildIndex, string sceneName)
    {
        if (AC.KickStarter.sceneChanger != null)
        {
            OpenAcSystemsForJump();
            bool same = buildIndex == AC.SceneChanger.CurrentSceneIndex;
            bool ok = AC.KickStarter.sceneChanger.ChangeScene(buildIndex, true, same);
            Say(ok ? "Loading " + sceneName + "." : "AC refused to change scene now (" + sceneName + ").");
            if (ok)
                SetOpen(false);
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(buildIndex);
            Say("Loading " + sceneName + " (no AC SceneChanger).");
        }
    }
}
