using UnityEditor;
using UnityEngine;

/// <summary>
/// (2026-12-12 #OKI-SETTINGS2) Tools ▸ Oki Y El Disco Dorado Settings: selects the game's settings asset
/// (Assets/Resources/OkiSettings.asset), creating it with the defaults if it is missing.
/// </summary>
public static class OkiSettingsMenu
{
    private const string AssetPath = "Assets/Resources/" + OkiSettings.ResourcesName + ".asset";

    // 60: after the Checkers submenu, before the Create… group, where the game's settings sit in the Tools menu.
    [MenuItem("Tools/Oki Y El Disco Dorado Settings", false, 60)]   // (2026-12-12 #OKI-MENU-Y1) "&" in a menu path is a shortcut mark: the menu showed "Oki  El"
    public static void SelectSettings()
    {
        OkiSettings settings = AssetDatabase.LoadAssetAtPath<OkiSettings>(AssetPath);
        if (settings == null)
        {
            string[] guids = AssetDatabase.FindAssets("t:OkiSettings");
            if (guids != null && guids.Length > 0)
                settings = AssetDatabase.LoadAssetAtPath<OkiSettings>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
        if (settings == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");
            settings = ScriptableObject.CreateInstance<OkiSettings>();
            AssetDatabase.CreateAsset(settings, AssetPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[Oki Y El Disco Dorado Settings] Created " + AssetPath + ".");
        }
        Selection.activeObject = settings;
        EditorGUIUtility.PingObject(settings);
    }
}
