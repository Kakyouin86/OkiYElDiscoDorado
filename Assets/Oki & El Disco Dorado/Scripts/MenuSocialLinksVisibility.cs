using UnityEngine;

/// <summary>
/// (Rev-2026-12-07 #OKI-SOCIAL2) On the main menu's "Social Links" group: shows or hides the social icons (every child
/// with a <see cref="MenuSocialLink"/>) as OkiSettings ▸ Social Icons says. Only the icons: the Version Label in the same
/// group is never touched. Checked every frame, so a change in the Inspector during Play shows at once.
/// The icons stay active in the scene so the Editor shows the layout; this hides them before the first frame.
/// </summary>
[DisallowMultipleComponent]
public class MenuSocialLinksVisibility : MonoBehaviour
{
    private MenuSocialLink[] _icons;

    private void Awake()
    {
        _icons = GetComponentsInChildren<MenuSocialLink>(true);
        if (_icons.Length == 0)
            Debug.LogWarning("[MenuSocialLinksVisibility] No MenuSocialLink under '" + name + "': nothing to show or hide.", this);
        Apply();
    }

    private void LateUpdate() => Apply();

    private void Apply()
    {
        bool show = OkiSettings.Current.socialIcons == OkiSettings.SocialIconsMode.Shown;
        foreach (MenuSocialLink icon in _icons)
            if (icon != null && icon.gameObject.activeSelf != show)
                icon.gameObject.SetActive(show);
    }
}
