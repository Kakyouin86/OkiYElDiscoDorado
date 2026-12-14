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

    // (2026-12-12 #OKI-SETTINGS2) Leo: "Settings, Cheats y logos, todo parejo": the F10 switch and the opening's skip
    // live here (were a constant in OkiCheatPanel and a field on each opening scene). Values kept.
    [Header("Cheat panel (every build, release too)")]
    [Tooltip("The Cheat Panel Key (F2 by default) opens the cheat panel in EVERY build, release too (a demo build): Give all items, game / walk speed, "
        + "auto-skip cutscenes, hide UI, go to scene. Off = no cheat panel (nothing opens, every cheat back to normal). The Cheat Panel Key again, Esc or a click "
        + "outside the panel closes it.")]
    public OnOff cheatPanel = OnOff.On;

    // (2026-12-12 #CHEAT-KEY1) Leo, 2026-12-12: "en Settings CAMBIAR ese F10 por F1... que me permita poner el que se me cante. Por defecto ahora F1.... TODOS los juegos."
    // (2026-12-14 #CHEAT-KEY2), Leo, 2026-12-14: "El f1 colisiona con Chrome... deberiamos poner alguna tecla que no joda con los browsers" / "Dale, F2 para TODOS los juegos. TODOS!!!" F1 opens the browser's help in a web build; F2 does nothing in Chrome, Firefox, Edge or Safari.
    [Tooltip("The key that opens and closes the cheat panel (default F2). Any key; pick one the game does not use. "
        + "While the panel is open, Esc or a click outside it also closes it. This key never counts as a game press "
        + "(Press Start, skipping a logo or a screen)." + " Live in Play.")]
    public KeyCode cheatPanelKey = KeyCode.F2;

    [Header("Studio opening")]
    // (2026-12-12 #OKI-SKIP-OFF1) Leo: "Por defecto dijimos que NO se puede skippear". Was On.
    [Tooltip("The Los Manny Calavera opening (00 - Opening 01 / 01 - Opening 02, one of the two at random). Off (default) = it always "
        + "plays to the end. On = a key, mouse click or joystick button skips it, with the short fade to black (the Cheat Panel Key "
        + "never does). Applied live, also during Play.")]
    public OnOff openingSkip = OnOff.Off;

    [Header("Main menu")]
    [Tooltip("The itch.io, Instagram and YouTube icons at the bottom right of the main menu. Hidden (default) or Shown. "
        + "Only the icons: the version below them is always shown. Applied live, also during Play. (#OKI-SOCIAL2)")]
    public SocialIconsMode socialIcons = SocialIconsMode.Hidden;

    /// <summary>The F10 cheat panel is allowed (no asset: on).</summary>
    public static bool CheatPanelOn { get { return Current == null || Current.cheatPanel == OnOff.On; } }

    /// <summary>The key that opens / closes the cheat panel (no asset: F1).</summary>
    public static KeyCode CheatPanelKey { get { return Current != null ? Current.cheatPanelKey : KeyCode.F2; } }

    /// <summary>A key, click or joystick button skips the studio opening (no asset: off, #OKI-SKIP-OFF1).</summary>
    public static bool OpeningSkips { get { return Current != null && Current.openingSkip == OnOff.On; } }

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
