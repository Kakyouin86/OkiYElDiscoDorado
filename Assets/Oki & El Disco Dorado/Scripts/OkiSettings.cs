using UnityEngine;

/// <summary>
/// (Rev-2026-12-07 #OKI-SETTINGS1) The game's own settings, edited in the Inspector: <c>Assets/Resources/OkiSettings.asset</c>.
/// Every option is an enum. "Restore Defaults" at the top of the Inspector (SettingsResetDefaultsHeader) puts back the
/// values written here. While the asset does not exist, the defaults below are used.
/// Read live: a change made in the Inspector during Play shows at once.
/// </summary>
public class OkiSettings : ScriptableObject
{
    public const string ResourcesName = "OkiSettings";

    /// <summary>The social icons of the main menu (itch.io, Instagram, YouTube).</summary>
    public enum SocialIconsMode
    {
        [Tooltip("The icons are not shown.")]
        Hidden = 0,
        [Tooltip("The icons are shown above the version.")]
        Shown = 1,
    }

    /// <summary>An option that is on or off. (2026-12-12 #OKI-SETTINGS2)</summary>
    public enum OnOff
    {
        Off = 0,
        On = 1,
    }

    // (2026-12-12 #OKI-SETTINGS2) Leo: "Settings, Cheats y logos, todo parejo": the cheat panel's switch and the opening's skip
    // live here (were a constant in OkiCheatPanel and a field on each opening scene). Values kept.
    [Header("Cheat panel (every build, release too)")]
    [Tooltip("The Cheat Panel Key (F2 by default) opens the cheat panel in EVERY build, release too (a demo build): Give all items, game / walk speed, "
        + "auto-skip cutscenes, hide UI, language, go to scene. Off = no cheat panel (nothing opens, every cheat back to normal). The Cheat Panel Key again, Esc or a click "
        + "outside the panel closes it.")]
    public OnOff cheatPanel = OnOff.On;

    // (2026-12-12 #CHEAT-KEY1) Leo, 2026-12-12: "en Settings CAMBIAR ese F10 por F1... que me permita poner el que se me cante. Por defecto ahora F1.... TODOS los juegos."
    // (2026-12-14 #CHEAT-KEY2), Leo, 2026-12-14: "El f1 colisiona con Chrome... deberiamos poner alguna tecla que no joda con los browsers" / "Dale, F2 para TODOS los juegos. TODOS!!!" F1 opens the browser's help in a web build; F2 does nothing in Chrome, Firefox, Edge or Safari.
    [Tooltip("The key that opens and closes the cheat panel (default F2). Any key; pick one the game does not use. "
        + "While the panel is open, Esc or a click outside it also closes it. This key never counts as a game press "
        + "(Press Start, skipping a logo or a screen)." + " Live in Play.")]
    public KeyCode cheatPanelKey = KeyCode.F2;

    // (2026-12-25 #TOUCH1) Leo: the web build on a phone, "para poder controlarlo con los dedos".
    [Header("Touch (phone and tablet)")]
    [Tooltip("On (default) = on a phone or tablet the game has buttons for walk, use, talk and look (a finger has no right click) and "
        + "one for the pause, and the tutorial speaks of fingers. With a mouse nothing changes: it starts with the first finger on the "
        + "screen. Off = only what a finger does as a left click. The button that skips a video is always there, on a computer too. The buttons and the lines: Assets/Resources/Oki Touch Controls. Live in Play.")]
    public OnOff touchControls = OnOff.On;
    [Tooltip("(2026-12-26 #AUTO-PAUSE1) On (default) = on a phone or tablet the game pauses by itself when its page is hidden: a "
        + "call, another app or tab, a locked screen. The pause is open when the player comes back. A click outside the game does not "
        + "pause it. Off = the game goes on as soon as the page is seen again. Computers do not use it. Live in Play.")]
    public OnOff pauseWhenHidden = OnOff.On;

    [Header("Studio opening")]
    // (2026-12-12 #OKI-SKIP-OFF1) Leo: "Por defecto dijimos que NO se puede skippear". Was On.
    [Tooltip("The Los Manny Calavera opening (00 - Opening 01 / 01 - Opening 02, one of the two at random). Off (default) = it always "
        + "plays to the end. On = a key, mouse click or joystick button skips it, with the short fade to black (the Cheat Panel Key "
        + "never does). Applied live, also during Play.")]
    public OnOff openingSkip = OnOff.Off;

    [Header("Main menu")]
    [Tooltip("The social icons at the bottom right of the main menu. Hidden or Shown (default). "
        + "Which ones, their order and their links: the list below. Applied live, in Play and outside Play.")]
    public SocialIconsMode socialIcons = SocialIconsMode.Shown;   // (2026-12-16 #SOCIAL-ON2) Leo: "Oki show"

    // (2026-12-16 #SOCIAL-ROW1) Leo: "sacas totalmente cosas rigidas de codigo y pasa todo a settings. Todos los proyectos, con todos los iconos".
    [Tooltip("The icons from left to right: shown or hidden, the page each one opens, and arrows to change the order. They sit "
        + "together at the right, with no gap. An icon with no link is not shown. Only while the option above shows them. "
        + "Live, in Play and outside Play.")]
    public SocialIconsSettings socialIconRow = new SocialIconsSettings(
        new SocialIconEntry(SocialIcon.Itch, "https://osakastudios.itch.io/"),
        new SocialIconEntry(SocialIcon.Instagram, "https://www.instagram.com/leomonge1986/"),
        new SocialIconEntry(SocialIcon.YouTube, "https://www.youtube.com/@leomonge2626"),
        new SocialIconEntry(SocialIcon.Facebook),
        new SocialIconEntry(SocialIcon.Twitter),
        new SocialIconEntry(SocialIcon.Steam));

    // (2026-12-28 #MENU-PRESS-SOUND1) The menus of Adventure Creator were silent; only the main menu had sounds, set on its buttons.
    [Tooltip("On (default) = the pause, Options, save and load sound when a button is pressed or the mouse goes over it (not a finger), "
        + "with the four sounds below, and a pressed button blinks. Off = silent and with no blink, as before. The main menu has its own sounds. Live in Play.")]
    public OnOff menuSounds = OnOff.On;
    [Tooltip("Played when a button is pressed: the one of the main menu. Empty = none.")]
    public AudioClip menuPressSound;
    [Tooltip("Played when the mouse goes over a button: the one of the main menu. Empty = none.")]
    public AudioClip menuHoverSound;
    [Tooltip("Volume of the four, 0 to 1, times the player's SFX volume.")]
    [Range(0f, 1f)] public float menuSoundsVolume = 1f;
    [Tooltip("The menus that sound, by their name in Adventure Creator's Menu Manager.")]
    public string[] menusWithSounds = { "InGame", "Pause", "Options", "Save", "Load", "Profiles", "Cargar Partida", "Cargar Partida Guardada" };
    // (2026-12-28 #PAUSE-SOUND1)
    [Tooltip("Played when the pause opens, at the volume of the other menu sounds. Empty = silent. Live in Play.")]
    public AudioClip pauseOpenSound;
    [Tooltip("Played when the pause closes with its key (the button Resume has its own sound). Empty = silent. Live in Play.")]
    public AudioClip pauseCloseSound;

    // (2026-12-30 #RESUME-CD1) Leo: "la cuenta regresiva después de la pausa VA EN TODOS LOS JUEGOS. Solo que el float queda en 0."
    [Header("Pause")]
    [Tooltip("Seconds counted down, with decimals, after the pause is closed. The game stays frozen until it reaches zero. 0 = no countdown.")]
    [Range(0f, 5f)] public float resumeCountdown = 0f;

    /// <summary>The black fade screens while you edit. (2026-12-24 #EDIT-BLACK1)</summary>
    public enum BlackScreensMode
    {
        [Tooltip("Not drawn while you edit; a click goes through them.")]
        Hidden = 0,
        [Tooltip("Drawn over everything, as in the scene.")]
        Shown = 1,
    }

    [Header("Editor")]
    [Tooltip("The black fade screens (Fade Screen, in the openings, the main menu and the story screens) while you edit. Hidden "
        + "(default) = they do not cover the Scene view nor the Game view, and a click goes through them. Shown = drawn over "
        + "everything. In Play and in builds they are always there, and nothing in the scenes changes.")]
    public BlackScreensMode editModeBlackScreens = BlackScreensMode.Hidden;

#if UNITY_EDITOR
    /// <summary>Raised after any change in the Inspector of this asset (editor only).</summary>
    public static event System.Action EditorSettingsChanged;

    private void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () => EditorSettingsChanged?.Invoke();
    }
#endif

    /// <summary>The row of icons while it is shown; null = hidden.</summary>
    public static SocialIconsSettings SocialRow
    {
        get { return Current.socialIcons == SocialIconsMode.Shown ? Current.socialIconRow : null; }
    }

    /// <summary>The cheat panel is allowed (no asset: on).</summary>
    public static bool CheatPanelOn { get { return Current == null || Current.cheatPanel == OnOff.On; } }

    /// <summary>The key that opens / closes the cheat panel (no asset: F2).</summary>
    public static KeyCode CheatPanelKey { get { return Current != null ? Current.cheatPanelKey : KeyCode.F2; } }

    /// <summary>The buttons and lines for fingers (no asset: on).</summary>
    public static bool TouchControlsOn { get { return Current == null || Current.touchControls == OnOff.On; } }

    /// <summary>The pause opens by itself when the web page is hidden, on a phone or tablet (no asset: on).</summary>
    public static bool PauseWhenHiddenOn { get { return Current == null || Current.pauseWhenHidden == OnOff.On; } }

    /// <summary>A key, click or joystick button skips the studio opening (no asset: off, #OKI-SKIP-OFF1).</summary>
    public static bool OpeningSkips { get { return Current != null && Current.openingSkip == OnOff.On; } }

    /// <summary>(2026-12-30 #RESUME-CD1) Seconds counted down after the pause is closed (no asset: 0 = no countdown).</summary>
    public static float ResumeCountdown { get { return Current != null ? Current.resumeCountdown : 0f; } }

    private static OkiSettings loaded;
    private static OkiSettings defaults;
    private static bool triedLoad;

    /// <summary>The asset in Resources, or a default instance (the values above) when there is none.</summary>
    public static OkiSettings Current
    {
        get
        {
            if (!triedLoad || (loaded == null && Application.isEditor))
            {
                loaded = Resources.Load<OkiSettings>(ResourcesName);
                triedLoad = true;
            }
            if (loaded != null) return loaded;
            if (defaults == null)
            {
                defaults = CreateInstance<OkiSettings>();
                defaults.hideFlags = HideFlags.HideAndDontSave;
            }
            return defaults;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        triedLoad = false;
        loaded = null;
    }
}
