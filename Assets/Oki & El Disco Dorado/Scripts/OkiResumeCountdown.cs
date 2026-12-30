using AC;
using UnityEngine;

/// <summary>
/// (2026-12-30 #RESUME-CD1) The count after the pause. Leo: "la cuenta regresiva después de la pausa VA EN TODOS LOS JUEGOS. Solo que
/// el float queda en 0." OkiSettings > Pause > Resume Countdown: 0 (default) = none, and nothing here runs.
/// <para>Above 0: when the menu "Pause" closes to go back to the game (its button Continuar, its key, the finger button), the game
/// stays frozen and a big number counts down in the middle of the screen. At zero the game goes on.</para>
/// <para>How: Adventure Creator has its own switch for a pause without a menu (StateHandler.EnforcePauseMode). It is turned on in
/// the same frame in which the menu is gone, before Adventure Creator looks at its state, so it never sees the pause end: time, sound
/// and input stay as in the pause. At zero the switch is turned off and Adventure Creator resumes by itself, as always.</para>
/// <para>No count when another menu takes the place of the pause (Options, save, load), when the game leaves to the main menu, when a
/// save is loaded or the scene changes; any of those during the count ends it. The pause key during the count opens the pause again
/// (Adventure Creator does it), and so do the finger button and a hidden page (OkiTouchControls).</para>
/// No file of Adventure Creator is changed. It creates itself at the start and sleeps (no Update, no OnGUI) until a pause closes.
/// </summary>
[AddComponentMenu("")]
[DefaultExecutionOrder(-400)]   // its LateUpdate before Adventure Creator's, which is where the game would go on
public class OkiResumeCountdown : MonoBehaviour
{
    private const string PauseMenu = "Pause";
    private const float LongestFrame = 0.1f;   // seconds: a slow frame does not eat the count
    private const float NumberSize = 0.22f;    // of the short side of the screen

    private static OkiResumeCountdown instance;

    private bool closing;      // the pause is going away and no other menu took its place yet
    private bool holding;      // the switch of Adventure Creator is on because of this
    private bool toGameplay;   // under the pause Oki can be controlled (not a cutscene)
    private float left;        // seconds left; above 0 = counting
    private GUIStyle style;

    /// <summary>The number is on the screen and the game waits for it.</summary>
    public static bool Counting { get { return instance != null && instance.left > 0f; } }

    /// <summary>... and at zero Oki can be controlled: the finger buttons are shown during the count.</summary>
    public static bool CountingToGameplay { get { return Counting && instance.toGameplay; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (instance != null)
            return;
        GameObject go = new GameObject("OkiResumeCountdown");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<OkiResumeCountdown>();
    }

    private void Awake()
    {
        EventManager.OnMenuTurnOff += Closed;
        EventManager.OnMenuTurnOn += Opened;
        EventManager.OnBeforeChangeScene += SceneChanges;
        EventManager.OnBeforeLoading += SaveLoads;
        EventManager.OnRestartGame += Leaves;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += SceneLoaded;
        enabled = false;   // asleep until a pause closes with the setting above 0
    }

    private void OnDestroy()
    {
        EventManager.OnMenuTurnOff -= Closed;
        EventManager.OnMenuTurnOn -= Opened;
        EventManager.OnBeforeChangeScene -= SceneChanges;
        EventManager.OnBeforeLoading -= SaveLoads;
        EventManager.OnRestartGame -= Leaves;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= SceneLoaded;
        Stop(true);
    }

    /// <summary>This scene has Adventure Creator's engine: without it, asking for the game's state fails.</summary>
    private static bool HasEngine
    {
        get
        {
            return KickStarter.stateHandler != null && KickStarter.playerMenus != null && KickStarter.sceneChanger != null
                && KickStarter.playerInteraction != null && KickStarter.actionListManager != null && KickStarter.playerInput != null;
        }
    }

    // ── What the menus say ────────────────────────────────────────────────────────────────────

    private void Closed(Menu menu, bool instant)
    {
        if (!(OkiSettings.ResumeCountdown > 0f) || menu == null || menu.title != PauseMenu || left > 0f)
            return;
        if (!HasEngine || KickStarter.sceneChanger.IsLoading())   // closed by a change of scene
            return;
        closing = true;   // it may still fade out, or Options may come in its place: Watch decides
        enabled = true;
    }

    private void Opened(Menu menu, bool instant)
    {
        if (enabled && menu != null && menu.IsBlocking())
            Stop(false);   // that menu holds the pause now: Options in the place of the pause, or the pause opened again during the count
    }

    private void SceneChanges(string nextSceneName) { Stop(true); }
    private void SaveLoads(SaveFile saveFile) { Stop(true); }
    private void Leaves() { Stop(true); }
    private void SceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode) { Stop(true); }

    // ── The count ─────────────────────────────────────────────────────────────────────────────

    private void Update()
    {
        Watch();
        if (!(left > 0f))
            return;
        if (!HasEngine || KickStarter.sceneChanger.IsLoading())
        {
            Stop(true);
            return;
        }
        if (OkiCheatPanel.BlocksGameInput)   // the cheat panel is open over the number: the count waits for it
            return;
        left -= Mathf.Min(Time.unscaledDeltaTime, LongestFrame);
        if (!(left > 0f))
            Stop(false);   // Adventure Creator sees it in its LateUpdate of this same frame and resumes: time, sound, menus
    }

    private void LateUpdate()
    {
        Watch();
    }

    /// <summary>The pause closed: once it is gone and nothing else pauses, the count starts. Asked before each Update and LateUpdate of
    /// Adventure Creator, so the game does not go on for a frame in between.</summary>
    private void Watch()
    {
        if (!closing)
        {
            if (!(left > 0f))
                enabled = false;
            return;
        }
        if (!HasEngine || KickStarter.sceneChanger.IsLoading())
        {
            Stop(true);
            return;
        }
        if (KickStarter.playerMenus.ArePauseMenusOn())   // still fading out
            return;
        closing = false;
        StateHandler handler = KickStarter.stateHandler;
        float seconds = OkiSettings.ResumeCountdown;
        if (!(seconds > 0f) || handler.EnforcePauseMode)
        {
            Stop(false);
            return;
        }
        toGameplay = handler.IsInGameplay();   // asked before the switch: what there is under the pause
        handler.EnforcePauseMode = true;
        holding = true;
        left = seconds;
        style = null;
    }

    /// <summary>Ends the count, or the wait for it. unfreeze = the game leaves this scene: Adventure Creator may not look at its
    /// state again before the next one, so time and sound are put back here, as it does itself when a pause ends.</summary>
    private void Stop(bool unfreeze)
    {
        closing = false;
        left = 0f;
        enabled = false;
        if (!holding)
            return;
        holding = false;
        if (KickStarter.stateHandler != null)
            KickStarter.stateHandler.EnforcePauseMode = false;
        if (unfreeze && Time.timeScale <= 0f)
        {
            AudioListener.pause = false;
            Time.timeScale = KickStarter.playerInput != null ? KickStarter.playerInput.timeScale : 1f;
        }
    }

    // ── The number ────────────────────────────────────────────────────────────────────────────

    /// <summary>The font of the pause's own buttons; none found = Unity's.</summary>
    private static Font NumberFont()
    {
        Menu pause = PlayerMenus.GetMenuWithName(PauseMenu);
        if (pause != null)
            foreach (MenuElement element in pause.elements)
                if (element != null && element.font != null)
                    return element.font;
        return null;
    }

    private void OnGUI()
    {
        GUI.depth = -3;   // over the finger buttons (-2), under the cheat panel
        if (!(left > 0f) || Event.current.type != EventType.Repaint)
            return;
        if (style == null)
            style = new GUIStyle { alignment = TextAnchor.MiddleCenter, font = NumberFont(), richText = false, wordWrap = false };
        style.fontSize = Mathf.Max(8, Mathf.RoundToInt(Mathf.Min(Screen.width, Screen.height) * NumberSize));
        // One decimal, rounded up: it never says 0.0 while the game still waits.
        string number = (Mathf.Ceil(left * 10f) / 10f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        float edge = Mathf.Max(1f, style.fontSize * 0.04f);
        style.normal.textColor = Color.black;
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                GUI.Label(new Rect(x * edge, y * edge, Screen.width, Screen.height), number, style);
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(0f, 0f, Screen.width, Screen.height), number, style);
    }
}
