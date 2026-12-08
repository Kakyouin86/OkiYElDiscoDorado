using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// (Rev-2026-12-07 #OKI-VERSION1) The game version at the bottom right of the main menu (Canvas ▸ Social Links ▸
/// Version Label). Always shown: Settings ▸ Social Icons hides only the icons, never this label.
/// The text is written at start from <see cref="Application.version"/> (Player Settings ▸ Version, "2.0" today), so a
/// new version in Player Settings shows here with no scene edit. The text typed in the scene is only what the Editor
/// shows outside Play.
/// </summary>
[RequireComponent(typeof(Text))]
public class MenuVersionLabel : MonoBehaviour
{
    [Tooltip("Written before the version number: \"v\" shows \"v2.0\". Empty = the number alone.")]
    public string prefix = "v";

    private void Awake()
    {
        GetComponent<Text>().text = prefix + Application.version;
    }
}
