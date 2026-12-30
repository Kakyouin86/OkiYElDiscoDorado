using System.Reflection;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
using UnityEngine.LowLevel;
using UnityEngine.Video;
#endif
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// (2026-12-25 #TOUCH1) Oki with a finger, for a phone or tablet that plays the web build. What a finger lacks is the right click
/// (it changes the action and examines the inventory), the keyboard (the pause) and a pointer that is already on a thing before the
/// click. This gives the game all three:
/// <para>- Four buttons at the left, with the game's own pointer drawings: walk, hand, mouth, eye. The chosen one is lit. A menu
/// button at the bottom right opens the pause.</para>
/// <para>- With the eye chosen, a tap on something in the inventory examines it. Touching the top edge opens the inventory; that
/// touch picks nothing.</para>
/// <para>- The game gets the tap one frame after the finger's place, so it acts on what is under the finger and not on what was
/// under the last one. With an action or an object in hand, a tap just beside a thing counts as on it (Finger Reach).</para>
/// <para>- The lines of the tutorial that say "click" or "mouse" say what a finger does (Lines).</para>
/// <para>- (2026-12-26 #AUTO-PAUSE1) On a phone or tablet the pause opens by itself when the web page is hidden.</para>
/// <para>- (2026-12-28 #MOVIE-SKIP1) A video shows the skip button for a moment, on a computer too. The mouse, or a touch,
/// brings it back. Only the button skips (and Enter or Space, as always).</para>
/// <para>- (2026-12-30 #RESUME-CD1) During the count after the pause (OkiResumeCountdown, off by default) the buttons are seen, in
/// their places; only the pause button answers.</para>
/// With a mouse nothing else here does anything: a finger has to touch the screen first. Settings > Touch Controls turns it off.
/// The buttons, their places, colours and the lines are in Assets/Resources/Oki Touch Controls (prefab); it is made once, by itself.
/// No file of Adventure Creator is changed: it asks PlayerInput's own delegates for the mouse.
/// </summary>
[DefaultExecutionOrder(-500)]   // before Adventure Creator reads the mouse
public class OkiTouchControls : MonoBehaviour
{
    public const string ResourcesName = "Oki Touch Controls";
    private const int Walk = -1;
    private const float FadeSeconds = 0.12f;
    private const float Slide = 0.04f;   // a finger that moved less than this part of the screen's height stands still

    /// <summary>One action button.</summary>
    [System.Serializable]
    public class ActionButton
    {
        [Tooltip("The part of the screen that a finger touches.")]
        public RectTransform area;
        [Tooltip("The plate behind the drawing: it takes the Chosen colour while this action is the chosen one.")]
        public Image plate;
        [Tooltip("The ID of the action in Adventure Creator > Cursor (0 = Usar/Agarrar, 1 = Hablar, 2 = Mirar). -1 = walk.")]
        public int cursorID = Walk;
    }

    /// <summary>A line of the game that is said in another way when it is played with fingers.</summary>
    [System.Serializable]
    public class TouchLine
    {
        [Tooltip("The line's ID in Adventure Creator > Speech.")]
        public int lineID;
        [Tooltip("What the line says in Spanish on a phone or tablet.")]
        [TextArea(1, 4)] public string spanish;
        [Tooltip("What the line says in English on a phone or tablet.")]
        [TextArea(1, 4)] public string english;
    }

    [Tooltip("All the buttons. Seen in Play only while Oki can be controlled.")]
    public CanvasGroup buttons;
    [Tooltip("The action buttons.")]
    public ActionButton[] actions;
    [Tooltip("The button that opens the pause (there is no keyboard on a phone).")]
    public RectTransform menuButton;
    [Tooltip("The button that skips a video. Seen for a moment when a video starts and when the mouse moves or a finger "
        + "touches the screen. With a keyboard, Enter or Space skip it too.")]
    public RectTransform skipButton;
    [Tooltip("The ID of Mirar in Adventure Creator > Cursor: with it chosen, a tap on something in the inventory examines it.")]
    public int examineCursorID = 2;
    [Tooltip("The plate of an action that is not chosen.")]
    public Color plateColor = new Color(0.8f, 0.78f, 0.92f, 0.5f);
    [Tooltip("The plate of the chosen action.")]
    public Color chosenColor = new Color(1f, 0.8f, 0.2f, 0.95f);
    [Tooltip("With an action or an object in hand, a tap this close to a thing counts as on it. In parts of the screen's height: "
        + "0.045 = 17 pixels of a 375 high phone. 0 = only right on it.")]
    [Range(0f, 0.12f)] public float fingerReach = 0.045f;
    [Tooltip("What the lines about clicks say when the game is played with fingers. The same lines with a mouse do not change.")]
    public TouchLine[] lines;

    private static readonly Vector3[] corners = new Vector3[4];
    private static OkiTouchControls instance;
    private static readonly MethodInfo SetDisplayText = typeof(AC.Speech).GetMethod("set_displayText", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    private Graphic[] pieces;     // everything drawn in the game, back to front
    private Graphic[] skipPieces; // the skip button, during a video
    private float shown;          // 0 hidden, 1 seen
    private float skipShown;
    private bool fingerSeen;
    private int readFrame = -1;
    private int chosen = Walk;    // the action of the lit button
    private bool finger;          // the press now on the screen is a finger's
    private bool swallowed;       // ... and it is not for the game: a button, or the touch that opens the inventory
    private bool waiting;         // ... and the game gets it next frame, once it knows what is under it
    private bool down, held;
    private int forgotten = -1;   // (#AUTO-PAUSE1) the finger from before the page was hidden
    private Vector2 pointer;      // where the game's mouse is
    private Vector2 start;        // where the finger came down
    private Vector2 lastMouse;

    /// <summary>The game is played with fingers: it runs on a phone or tablet, or a finger has touched the screen.</summary>
    public static bool InUse
    {
        get { return instance != null && OkiSettings.TouchControlsOn && (instance.fingerSeen || Application.isMobilePlatform); }
    }

    /// <summary>(#AUTO-PAUSE1) A phone or tablet, not a computer with a touch screen. An iPad says it is a Mac, but no Mac has
    /// fingers on its screen.</summary>
    private static bool OnPhoneOrTablet
    {
        get { return Application.isMobilePlatform || (instance != null && instance.fingerSeen && SystemInfo.operatingSystem.Contains("Mac")); }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        OkiTouchControls prefab = Resources.Load<OkiTouchControls>(ResourcesName);
        if (instance != null || prefab == null)
            return;
        instance = Instantiate(prefab);
        instance.name = ResourcesName;
        DontDestroyOnLoad(instance.gameObject);
    }

    private void Awake()
    {
        skipPieces = skipButton.GetComponentsInChildren<Graphic>(true);
        pieces = System.Array.FindAll(buttons.GetComponentsInChildren<Graphic>(true), piece => !piece.transform.IsChildOf(skipButton));
        buttons.alpha = 0f;   // the canvas gives the places only, OnGUI draws
        AC.EventManager.OnStartSpeech_Alt += SayItForFingers;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += FindHoverSounds;
        FindHoverSounds(default, default);
    }

    private void OnDestroy()
    {
        AC.EventManager.OnStartSpeech_Alt -= SayItForFingers;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= FindHoverSounds;
    }

    // (2026-12-28 #FINGER-HOVER1) The main menu's buttons play "Audio On Hover" from their Event Trigger (Pointer Enter). A finger that
    // slides or taps enters them again and again: with fingers those sources are silent. The click sound stays.
    private readonly System.Collections.Generic.List<AudioSource> hoverSounds = new System.Collections.Generic.List<AudioSource>();

    private void FindHoverSounds(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        hoverSounds.Clear();
        foreach (UnityEngine.EventSystems.EventTrigger button in FindObjectsOfType<UnityEngine.EventSystems.EventTrigger>(true))
            foreach (UnityEngine.EventSystems.EventTrigger.Entry entry in button.triggers)
                for (int i = 0; entry.eventID == UnityEngine.EventSystems.EventTriggerType.PointerEnter && i < entry.callback.GetPersistentEventCount(); i++)
                {
                    AudioSource sound = entry.callback.GetPersistentTarget(i) as AudioSource;
                    if (sound != null)
                        hoverSounds.Add(sound);
                }
    }

    private void QuietHover()
    {
        for (int i = 0; i < hoverSounds.Count; i++)
            if (hoverSounds[i] != null && hoverSounds[i].mute != GameFingerHover.Quiet)
                hoverSounds[i].mute = GameFingerHover.Quiet;
    }

    private void Update()
    {
        if (Input.touchCount > 0)   // also with Touch Controls off: InUse asks for both
            fingerSeen = true;

        // Each scene has its own PlayerInput. With a mouse the delegates give what Unity gives.
        AC.PlayerInput input = InUse ? AC.KickStarter.playerInput : null;
        if (input != null && input.InputGetMouseButtonDownDelegate == null)
        {
            input.InputMousePositionDelegate = MousePosition;
            input.InputGetMouseButtonDownDelegate = MouseButtonDown;
            input.InputGetMouseButtonDelegate = MouseButton;
        }
        QuietHover();
        PlaceButtons();
        Read();
        WatchSkip();
        KeepChosen();
        ShowButtons();
    }

    // (2026-12-28 #TOUCH-UPRIGHT1) A phone held upright: the picture is a strip in the middle and the four actions were drawn over it.
    // There they go in one row on the black below, with the menu button at the end.
    private RectTransform[] row;
    private Vector2[] rowPlaces;
    private Vector3 placedFor;   // the screen and the canvas scale, which follows the screen one frame later
    private bool placedForFingers;

    private void PlaceButtons()
    {
        RectTransform canvas = (RectTransform)menuButton.GetComponentInParent<Canvas>().rootCanvas.transform;
        float unit = canvas.lossyScale.x;
        var screen = new Vector3(Screen.width, Screen.height, unit);
        if ((screen.Equals(placedFor) && placedForFingers == InUse) || unit <= 0f)
            return;
        placedFor = screen;
        placedForFingers = InUse;
        if (row == null)
        {
            row = new RectTransform[actions.Length + 2];
            for (int i = 0; i < actions.Length; i++)
                row[i] = actions[i].area;
            row[actions.Length] = menuButton;
            row[actions.Length + 1] = skipButton;   // at the menu button's place, only during a video
            rowPlaces = System.Array.ConvertAll(row, area => area.anchoredPosition);
        }
        float width = screen.x / unit, height = screen.y / unit;
        bool upright = height > width;
        const float margin = 0.02f;   // of the width, between the buttons
        float size = width * (1f - margin * (actions.Length + 2)) / (actions.Length + 1);
        float middle = (height - width * 9f / 16f) * 0.25f;   // of the black below
        for (int i = 0; i < row.Length; i++)
        {
            float scale = upright ? size / row[i].rect.width : 1f;
            if (row[i] == skipButton && !InUse)
                scale *= SkipSizeOnComputer;
            row[i].localScale = new Vector3(scale, scale, 1f);
            int place = Mathf.Min(i, actions.Length);
            row[i].anchoredPosition = !upright ? rowPlaces[i]
                : new Vector2(place == actions.Length ? -width * margin : width * margin + place * (size + width * margin), middle - size * 0.5f);
        }
    }

    /// <summary>Adventure Creator forgets the action while its pointer is on the inventory and after a pause: with a mouse the right
    /// click chooses it again. Here the lit button is the one that counts. After an object in hand, walk, as with a mouse.</summary>
    private void KeepChosen()
    {
        if (!InUse || !Playing)
            return;
        if (AC.InvInstance.IsValid(AC.KickStarter.runtimeInventory.SelectedInstance))
            chosen = Walk;
        else if (!OnInventory(pointer) && AC.KickStarter.playerCursor.GetSelectedCursorID() != chosen)
        {
            if (finger)
                Choose(chosen);
            else
                chosen = AC.KickStarter.playerCursor.GetSelectedCursorID();   // a mouse chooses with its right click: the light follows
        }
    }

    private static void Choose(int cursorID)
    {
        if (cursorID == Walk)
        {
            AC.KickStarter.runtimeInventory.SetNull();
            AC.KickStarter.playerCursor.ResetSelectedCursor();
        }
        else
            AC.KickStarter.playerCursor.SetCursorFromID(cursorID);   // lets go of the object in hand too
    }

    /// <summary>The point (screen pixels) is on the inventory's place at the top, open or not.</summary>
    private static bool OnInventory(Vector2 point)
    {
        AC.Menu inventory = AC.PlayerMenus.GetMenuWithName("Inventory");
        return inventory != null && inventory.GetRect().Contains(new Vector2(point.x, Screen.height - point.y));
    }

    // ── The finger as the game's mouse ────────────────────────────────────────────────────────

    /// <summary>Once a frame, before Adventure Creator: what the finger does and what the game gets of it.</summary>
    private void Read()
    {
        if (readFrame == Time.frameCount)
            return;
        readFrame = Time.frameCount;
        down = false;
        held = false;
        if (!InUse)
        {
            finger = swallowed = waiting = false;
            return;
        }

        if (ForgottenIsDown())
        {
            finger = swallowed = true;
            waiting = false;
        }
        else if (Input.GetMouseButtonDown(0))   // Unity gives the first finger as the left button too
        {
            finger = Input.touchCount > 0;
            swallowed = waiting = false;
            if (finger)
                FingerDown(Input.mousePosition);
        }
        else if (waiting)
        {
            waiting = false;
            if (!ExamineInventory())
                down = held = true;
        }
        else if (finger && Input.GetMouseButton(0))
            held = !swallowed;
        else if (Input.touchCount == 0 && (Vector2)Input.mousePosition != lastMouse)
            finger = false;   // a screen that has a mouse too, and it moved

        lastMouse = Input.mousePosition;
        // (2026-12-30 #REVIEW-PHONE1) Once it slides, it slides until it lifts: asked again every picture, a finger that came back
        // near where it landed stopped moving the pointer, and a volume knob could not be left close to where it was taken.
        if (finger && held && !down && (lastMouse - start).sqrMagnitude > Slide * Slide * Screen.height * Screen.height)
            sliding = true;
        if (!finger || (held && !down && sliding))
            pointer = lastMouse;   // a mouse, or a finger that slides
    }

    /// <summary>(#AUTO-PAUSE1) The finger from before the page was hidden is still there: Unity presses the left button again for it.
    /// Once it lifts, or any finger comes down, everything is as always.</summary>
    private bool ForgottenIsDown()
    {
        if (forgotten < 0)
            return false;
        bool still = false;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began)
            {
                still = false;
                break;
            }
            still |= touch.fingerId == forgotten && (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary);
        }
        if (!still)
            forgotten = -1;
        return still;
    }

    private bool sliding;   // this finger moved away from where it landed

    private void FingerDown(Vector2 point)
    {
        start = point;
        sliding = false;
        if (PressButton(point))
        {
            swallowed = true;   // the game's pointer stays where it was
            return;
        }
        pointer = point;
        if (Playing && OnInventory(point))
        {
            swallowed = !AC.PlayerMenus.GetMenuWithName("Inventory").IsOn();   // it opens now; the next tap picks
            if (swallowed)
                return;
        }
        else if (Playing)
            pointer = ToNearThing(point);
        waiting = true;
    }

    /// <summary>With an action or an object in hand: the nearest thing within Finger Reach of the finger, or the same point.</summary>
    private Vector2 ToNearThing(Vector2 point)
    {
        AC.PlayerCursor cursor = AC.KickStarter.playerCursor;
        Camera view = AC.KickStarter.CameraMain;
        if (fingerReach <= 0f || cursor.IsInWalkMode() || view == null || !view.orthographic)
            return point;
        int layer = LayerMask.GetMask(AC.KickStarter.settingsManager.hotspotLayer);
        Vector2 at = view.ScreenToWorldPoint(point);
        if (Physics2D.OverlapPoint(at, layer) != null)
            return point;
        float reach = fingerReach * Mathf.Min(Screen.width, Screen.height) * view.orthographicSize * 2f / Mathf.Max(1f, view.pixelHeight);
        float best = float.MaxValue;
        Vector2 found = point;
        foreach (Collider2D thing in Physics2D.OverlapCircleAll(at, reach, layer))
        {
            Vector2 edge = thing.ClosestPoint(at);
            Vector2 inside = edge + (edge - at).normalized * reach * 0.1f;   // a little past its edge
            float distance = (edge - at).sqrMagnitude;
            if (distance >= best || !thing.OverlapPoint(inside))
                continue;
            best = distance;
            found = view.WorldToScreenPoint(inside);
        }
        return found;
    }

    /// <summary>The eye is chosen and the tap is on something in the inventory: examine it (the right click of the mouse).</summary>
    private bool ExamineInventory()
    {
        if (!Playing || chosen != examineCursorID || !OnInventory(pointer))
            return false;
        AC.InvInstance thing = AC.KickStarter.runtimeInventory.HoverInstance;
        if (!AC.InvInstance.IsValid(thing) || AC.InvInstance.IsValid(AC.KickStarter.runtimeInventory.SelectedInstance))
            return false;
        swallowed = true;
        thing.Examine();
        return true;
    }

    private Vector2 MousePosition(bool cursorIsLocked)
    {
        Read();
        return InUse ? pointer : (Vector2)Input.mousePosition;
    }

    private bool MouseButtonDown(int button)
    {
        Read();
        return InUse && finger ? button == 0 && down : Input.GetMouseButtonDown(button);
    }

    private bool MouseButton(int button)
    {
        Read();
        return InUse && finger ? button == 0 && held : Input.GetMouseButton(button);
    }

    // ── The buttons ───────────────────────────────────────────────────────────────────────────

    /// <summary>Oki can be controlled, in a scene with things to touch (the main menu has an Oki too, off the screen).</summary>
    private static bool Playing
    {
        get
        {
            // (2026-12-26 #TOUCH-ENDINGS1) The endings have no Adventure Creator engine: asking it for its state there fails, every frame.
            AC.StateHandler handler = AC.KickStarter.stateHandler;
            return handler != null && HasEngine && handler.IsInGameplay() && handler.Hotspots.Count > 0 && AC.KickStarter.player != null
                && AC.KickStarter.playerCursor != null && AC.KickStarter.runtimeInventory != null && !OkiCheatPanel.BlocksGameInput;
        }
    }

    /// <summary>(2026-12-30 #RESUME-CD1) The count after the pause runs and at zero Oki can be controlled. The buttons are hidden
    /// while the game is paused; the count is the exception, "sino no saben dónde apretar" (Leo). Only the pause button answers:
    /// it opens the pause again. Never true with Settings > Resume Countdown at 0.</summary>
    private static bool CountingToPlay
    {
        get
        {
            AC.StateHandler handler = AC.KickStarter.stateHandler;
            return OkiResumeCountdown.CountingToGameplay && handler != null && HasEngine && handler.Hotspots.Count > 0 && AC.KickStarter.player != null
                && AC.KickStarter.playerCursor != null && AC.KickStarter.runtimeInventory != null;
        }
    }

    /// <summary>This scene has Adventure Creator's engine (the openings and the endings do not).</summary>
    private static bool HasEngine
    {
        get { return AC.KickStarter.playerInteraction != null && AC.KickStarter.actionListManager != null && AC.KickStarter.playerInput != null; }
    }

    /// <summary>A video that can be skipped is on the screen (Adventure Creator > Engine: Play movie clip).</summary>
    private static bool VideoPlaying
    {
        get { return AC.KickStarter.playerInput != null && !string.IsNullOrEmpty(AC.KickStarter.playerInput.skipMovieKey) && !OkiCheatPanel.BlocksGameInput; }
    }

    // (2026-12-28 #MOVIE-SKIP1) On a computer only Enter and Space skipped a video, and nothing said so. The button is seen for a moment
    // when the video starts, and again when the mouse moves or a finger touches the screen. A click elsewhere does nothing: the video is
    // not lost by accident.
    private const float SkipSizeOnComputer = 0.6f;   // of its size for a finger
    private const float SkipSecondsMouse = 1f, SkipSecondsFinger = 3f;   // seen after the last move, or touch
    // (2026-12-29 #MOVIE-SKIP2) On a phone the first moment of a video is slow, and the button jumped in at once, a flash on black: it
    // waits for the video and comes in slowly. A slow frame counts as a short one.
    private const float SkipWaitPhone = 0.6f, SkipFadePhone = 0.35f, LongestFrame = 1f / 30f;
    private float videoSeconds;  // since the video started
    private bool videoWasPlaying;
    private bool overSkip;       // the mouse is on the button
    private float skipSeconds;   // what is left of it
    private Vector2 skipMouse;

    private bool SkipIsSeen { get { return VideoPlaying && skipSeconds > 0f && (!OnPhoneOrTablet || videoSeconds >= SkipWaitPhone); } }

    private void WatchSkip()
    {
        bool playing = VideoPlaying;
        bool starts = playing && !videoWasPlaying;
        videoWasPlaying = playing;
        videoSeconds = starts ? 0f : videoSeconds + Mathf.Min(Time.unscaledDeltaTime, LongestFrame);
        overSkip = false;
        if (!playing)
        {
            skipSeconds = 0f;
            return;
        }
        Vector2 mouse = Input.mousePosition;
        bool touch = Input.touchCount > 0;
        bool moved = (mouse - skipMouse).sqrMagnitude > 4f;   // pixels: more than a table that shakes
        if (moved || starts)
            skipMouse = mouse;
        // (2026-12-30 #REVIEW-PHONE1) With Touch Controls off a finger is the mouse: its tap on the button skips. It did nothing.
        overSkip = !(InUse && (touch || finger)) && RectTransformUtility.RectangleContainsScreenPoint(skipButton, mouse, null);
        if (overSkip && SkipIsSeen && Input.GetMouseButtonDown(0))
        {
            SkipVideo();
            return;
        }
        skipSeconds -= OnPhoneOrTablet ? Mathf.Min(Time.unscaledDeltaTime, LongestFrame) : Time.unscaledDeltaTime;
        if (touch || (starts && InUse))
            skipSeconds = SkipSecondsFinger + (OnPhoneOrTablet ? Mathf.Max(0f, SkipWaitPhone - videoSeconds) : 0f);
        else if (starts || moved || (overSkip && skipSeconds > 0f))
            skipSeconds = Mathf.Max(skipSeconds, SkipSecondsMouse);
        skipPieces[0].color = overSkip ? chosenColor : plateColor;
    }

    private static void SkipVideo()
    {
        AC.KickStarter.playerInput.skipMovieKey = string.Empty;   // what Adventure Creator does when the key is pressed
    }

    private void ShowButtons()
    {
        bool show = InUse && (Playing || CountingToPlay);   // (2026-12-30 #RESUME-CD1) seen during the count too
        shown = Mathf.MoveTowards(shown, show ? 1f : 0f, Time.unscaledDeltaTime / FadeSeconds);
        float skipStep = OnPhoneOrTablet ? Mathf.Min(Time.unscaledDeltaTime, LongestFrame) / SkipFadePhone : Time.unscaledDeltaTime / FadeSeconds;
        skipShown = Mathf.MoveTowards(skipShown, SkipIsSeen ? 1f : 0f, skipStep);
        if (!show)
            return;
        bool carrying = AC.InvInstance.IsValid(AC.KickStarter.runtimeInventory.SelectedInstance);
        for (int i = 0; i < actions.Length; i++)
            actions[i].plate.color = !carrying && actions[i].cursorID == chosen ? chosenColor : plateColor;
    }

    /// <summary>Draws the canvas's pieces where they are. Adventure Creator paints the black bars at the sides of a long phone in
    /// OnGUI, over any canvas, and that is where the buttons go: they have to be painted after them.</summary>
    private void OnGUI()
    {
        GUI.depth = -2;   // after all of Adventure Creator. Needs useGUILayout on: without it Unity ignores the depth
        if (Event.current.type != EventType.Repaint)
            return;
        Draw(pieces, shown);
        Draw(skipPieces, skipShown);
        // The game hides its pointer during a video: with a mouse it is seen together with the button.
        if (SkipIsSeen && Input.touchCount == 0 && !(InUse && finger) && AC.KickStarter.cursorManager != null && AC.KickStarter.cursorManager.pointerIcon.texture != null)
            AC.KickStarter.cursorManager.pointerIcon.Draw(Input.mousePosition);
    }

    private static void Draw(Graphic[] pieces, float shown)
    {
        for (int i = 0; shown > 0f && i < pieces.Length; i++)
        {
            pieces[i].rectTransform.GetWorldCorners(corners);   // of an overlay canvas: pixels of the screen
            Rect place = new Rect(corners[0].x, Screen.height - corners[2].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y);
            Color color = pieces[i].color;
            color.a *= shown;
            RawImage drawing = pieces[i] as RawImage;
            if (drawing != null)
            {
                GUI.color = color;
                GUI.DrawTextureWithTexCoords(place, drawing.texture, drawing.uvRect);
                GUI.color = Color.white;
            }
            else
                GUI.DrawTexture(place, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, place.height * 0.2f);
        }
    }

    /// <summary>The finger came down on one of the buttons: does what it does.</summary>
    private bool PressButton(Vector2 point)
    {
        if (SkipIsSeen && RectTransformUtility.RectangleContainsScreenPoint(skipButton, point, null))
        {
            SkipVideo();
            return true;
        }
        // (2026-12-30 #RESUME-CD1) During the count the buttons are seen and the game is frozen: the pause button opens the pause
        // again, and no other touch gets to the game.
        if (CountingToPlay)
        {
            if (shown > 0f && RectTransformUtility.RectangleContainsScreenPoint(menuButton, point, null))
                OpenPause();
            return true;
        }
        if (!Playing || shown <= 0f)
            return false;
        if (RectTransformUtility.RectangleContainsScreenPoint(menuButton, point, null))
        {
            OpenPause();
            return true;
        }
        for (int i = 0; i < actions.Length; i++)
        {
            if (!RectTransformUtility.RectangleContainsScreenPoint(actions[i].area, point, null))
                continue;
            chosen = actions[i].cursorID;
            Choose(chosen);
            return true;
        }
        return false;
    }

    private static void OpenPause()
    {
        AC.Menu pause = AC.PlayerMenus.GetMenuWithName("Pause");
        if (pause != null)
            pause.TurnOn();   // nothing while the game has it locked: the main menu, the credits, the videos
    }

    // ── The page hidden (2026-12-26 #AUTO-PAUSE1) ─────────────────────────────────────────────

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern int GamePageWasHidden();

    /// <summary>Asks at the very start of each frame, in every scene: the first frame after coming back is worth up to a third of a
    /// second of game, counted before any Update. A hide during an opening or a menu is thrown away there.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void WatchPage()
    {
        PlayerLoopSystem loop = PlayerLoop.GetCurrentPlayerLoop();
        var steps = new System.Collections.Generic.List<PlayerLoopSystem>(loop.subSystemList);
        steps.Insert(0, new PlayerLoopSystem { type = typeof(OkiTouchControls), updateDelegate = AskPage });
        loop.subSystemList = steps.ToArray();
        PlayerLoop.SetPlayerLoop(loop);
    }

    private static void AskPage()
    {
        if (GamePageWasHidden() == 0 || instance == null)
            return;
        instance.ForgetFinger();
        GoOnWithMovie();
        AC.StateHandler handler = AC.KickStarter.stateHandler;
        if (!OnPhoneOrTablet || !OkiSettings.PauseWhenHiddenOn || handler == null || !HasEngine
            || AC.KickStarter.sceneChanger.IsLoading() || (handler.gameState == AC.GameState.Paused && !OkiResumeCountdown.Counting))
            return;   // (2026-12-30 #RESUME-CD1) hidden during the count after the pause: the pause opens again, as from the game
        OpenPause();
        if (handler.gameState != AC.GameState.Paused)
            return;
        // Adventure Creator does these two at the end of the frame; its own Resume puts both back.
        AudioListener.pause = true;
        Time.timeScale = 0f;
        GameDiagnostics.Event("Pause", "The page was hidden", instance);
    }

    /// <summary>(2026-12-26 #MOVIE-HIDDEN1) A phone stops the video of a hidden page. Adventure Creator took that for its end and
    /// went to the next scene: a call in the middle of a movie skipped it. A movie that did end is left alone.</summary>
    private static void GoOnWithMovie()
    {
        if (!HasEngine || string.IsNullOrEmpty(AC.KickStarter.playerInput.skipMovieKey))
            return;
        VideoPlayer movie = FindObjectOfType<VideoPlayer>();
        if (movie != null && movie.isPrepared && !movie.isPlaying && movie.time > 0.0 && movie.time < movie.length - 0.2)
            movie.Play();
    }

    /// <summary>The finger that was down counts again only when it touches again: the browser may never say that it lifted.</summary>
    private void ForgetFinger()
    {
        forgotten = Input.touchCount > 0 ? Input.GetTouch(0).fingerId : -1;
        swallowed = finger;
        waiting = down = held = false;
    }
#endif

    // ── The lines ─────────────────────────────────────────────────────────────────────────────

    private void SayItForFingers(AC.Speech speech)
    {
        if (!InUse || speech == null || SetDisplayText == null)
            return;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].lineID != speech.log.lineID)
                continue;
            string text = AC.Options.GetLanguage() > 0 ? lines[i].english : lines[i].spanish;
            if (string.IsNullOrEmpty(text))
                return;
            speech.log.fullText = text;
            speech.log.textWithRichTextTags = text;
            SetDisplayText.Invoke(speech, new object[] { text });
            return;
        }
    }
}
