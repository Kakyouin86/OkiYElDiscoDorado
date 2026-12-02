#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// (Rev-2026-11-10 #REV-T3, Leo: "una sola fuente") The GUIStyles the shared tool windows draw with,
/// built once and reused. Four windows used to allocate a new GUIStyle on every OnGUI (managed garbage
/// on each repaint); SortingLayerCheckerWindow had its own cache (#NC8-9). Lazy: EditorStyles is not
/// ready during domain load, so nothing is built in a static initializer.
/// Shared with the sister project (byte-identical twin, Tools/tools-twin-check.sh).
/// </summary>
public static class SharedToolsStyles
{
    static GUIStyle s_sectionHeader;
    static GUIStyle s_dropZoneHint;
    static GUIStyle s_dropZoneBox;
    static GUIStyle s_header12;
    static GUIStyle s_countMini;
    static GUIStyle s_previewLabel;

    /// <summary>Bold section header on a dark strip (MissingScriptsCleanerWindow).</summary>
    public static GUIStyle SectionHeader =>
        s_sectionHeader ??= new GUIStyle(EditorStyles.boldLabel) { padding = new RectOffset(8, 0, 3, 0) };

    /// <summary>Centered grey hint inside a drop zone (MissingScriptsCleanerWindow).</summary>
    public static GUIStyle DropZoneHint =>
        s_dropZoneHint ??= new GUIStyle(EditorStyles.centeredGreyMiniLabel) { fontSize = 12 };

    /// <summary>Italic help-box drop zone (AssetRenamerWindow).</summary>
    public static GUIStyle DropZoneBox =>
        s_dropZoneBox ??= new GUIStyle(EditorStyles.helpBox)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 11,
            fontStyle = FontStyle.Italic,
            normal = { textColor = new Color(0.7f, 0.7f, 0.7f) }
        };

    /// <summary>Bold 12 px header with a thin rule under it (ColoredBitmapFontBakerWindow).</summary>
    public static GUIStyle Header12 =>
        s_header12 ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 12, padding = new RectOffset(2, 0, 0, 0) };

    /// <summary>Right-aligned mini count; the colour is set per call on the one cached instance.</summary>
    public static GUIStyle CountMini(Color color)
    {
        s_countMini ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
        s_countMini.normal.textColor = color;
        return s_countMini;
    }

    /// <summary>Plain label with a per-call colour and bold flag (HierarchyColorPickerWindow preview).</summary>
    public static GUIStyle PreviewLabel(Color color, bool bold)
    {
        s_previewLabel ??= new GUIStyle(EditorStyles.label);
        s_previewLabel.normal.textColor = color;
        s_previewLabel.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        return s_previewLabel;
    }
}
#endif
