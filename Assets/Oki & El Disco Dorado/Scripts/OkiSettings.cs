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

    [Header("Main menu")]
    [Tooltip("The itch.io, Instagram and YouTube icons at the bottom right of the main menu. Hidden (default) or Shown. "
        + "Only the icons: the version below them is always shown. Applied live, also during Play. (#OKI-SOCIAL2)")]
    public SocialIconsMode socialIcons = SocialIconsMode.Hidden;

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
