#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// (2026-12-12 #OKI-SETTINGS3) Inspector of OkiSettings (Assets/Resources/OkiSettings.asset), opened by
/// Tools ▸ Oki Y El Disco Dorado Settings. Leo: "Todo CONCENTRADO en Settings, que es lo de F10".
/// Every field as before (DrawDefaultInspector: headers and tooltips; "Restore Defaults" stays on top, drawn in the
/// header by SettingsResetDefaultsHeader), then "QA cheats (Play only)": every button of the F10 panel except Go to
/// scene, same sections, order and labels, as coloured rows. Each row calls OkiCheatPanel.Do / PickSpeed / PickWalk,
/// the same code the F10 buttons call, so the two can never drift. Repaints at ~10 Hz in Play only.
/// </summary>
[CustomEditor(typeof(OkiSettings))]
public class OkiSettingsEditor : Editor
{
    static readonly Color Jade = new Color(0.35f, 0.85f, 0.45f);
    static readonly Color Sky = new Color(0.30f, 0.75f, 0.98f);
    static readonly Color Ember = new Color(0.98f, 0.55f, 0.18f);
    static readonly Color Gold = new Color(0.98f, 0.82f, 0.25f);
    static readonly Color On = new Color(0.25f, 0.95f, 0.40f);

    // The row names ("Cutscenes / Screen" is the longest) fit in this width.
    const float TitleWidth = 116f;

    public override void OnInspectorGUI()
    {
        // Live ON switches and "Last:" line in Play at ~10 Hz; nothing in Edit mode.
        InspectorLiveRepaint.Keep(this);

        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("QA cheats (Play only)", EditorStyles.boldLabel);
        DrawCheats();
    }

    /// <summary>The F10 panel's sections in its order: QA, Speed, Walk, Cutscenes / Screen (Go to scene stays in F10).</summary>
    static void DrawCheats()
    {
        bool ready = Application.isPlaying && OkiCheatPanel.Ready;
        string last = ready ? OkiCheatPanel.LastStatus : "";
        string note = "The same cheats as the cheat panel (the panel also has Go to scene).";
        if (!Application.isPlaying)
            note += "\nEnter Play, then use these.";
        else if (!ready)
            note += "\nCheat Panel is Off (now or when Play started): these need it On.";
        if (!string.IsNullOrEmpty(last))
            note += "\nLast: " + last;
        EditorGUILayout.HelpBox(note, ready ? MessageType.None : MessageType.Info);

        using (new EditorGUI.DisabledScope(!ready))
        {
            using (Row("QA", Jade))
                Do(OkiCheatPanel.Cheat.GiveAllItems, Jade);

            using (Row("Speed", Sky))
            {
                float[] speeds = OkiCheatPanel.SpeedChoices;
                for (int i = 0; i < speeds.Length; i++)
                {
                    bool on = ready && Mathf.Approximately(OkiCheatPanel.CurrentSpeed, speeds[i]);
                    if (Tinted(OkiCheatPanel.SpeedLabel(speeds[i]), on ? On : Sky, true))
                        OkiCheatPanel.PickSpeed(speeds[i]);
                }
            }

            using (Row("Walk", Ember))
            {
                float[] walks = OkiCheatPanel.WalkChoices;
                for (int i = 0; i < walks.Length; i++)
                {
                    bool on = ready && Mathf.Approximately(OkiCheatPanel.CurrentWalk, walks[i]);
                    if (Tinted(OkiCheatPanel.SpeedLabel(walks[i]), on ? On : Ember, false))
                        OkiCheatPanel.PickWalk(walks[i]);
                }
            }

            using (Row("Cutscenes / Screen", Gold))
            {
                Switch(OkiCheatPanel.Cheat.AutoSkipCutscenes, Gold);
                Switch(OkiCheatPanel.Cheat.HideUi, Gold);
            }
        }
    }

    /// <summary>A coloured row: the section name in its colour on the left, the buttons after it.</summary>
    static EditorGUILayout.HorizontalScope Row(string title, Color color)
    {
        var scope = new EditorGUILayout.HorizontalScope();
        Color prev = GUI.contentColor;
        GUI.contentColor = color;
        EditorGUILayout.LabelField(title, GUILayout.Width(TitleWidth));
        GUI.contentColor = prev;
        return scope;
    }

    static GUIStyle s_narrow;

    static bool Tinted(string label, Color color, bool narrow)
    {
        if (narrow && s_narrow == null)
        {
            // Eight speed buttons on one row: 2 px side padding keeps "x0.25" readable (as in the F10 panel).
            GUIStyle b = GUI.skin.button;
            s_narrow = new GUIStyle(b) { padding = new RectOffset(2, 2, b.padding.top, b.padding.bottom) };
        }
        Color was = GUI.backgroundColor;
        GUI.backgroundColor = color;
        // Equal parts per row whatever the text says.
        bool clicked = GUILayout.Button(new GUIContent(label, CheatTip(label)), narrow ? s_narrow : GUI.skin.button,
            GUILayout.Height(22), GUILayout.MinWidth(0f), GUILayout.MaxWidth(10000f));
        GUI.backgroundColor = was;
        return clicked;
    }

    static void Do(OkiCheatPanel.Cheat cheat, Color color)
    {
        using (new EditorGUI.DisabledScope(!OkiCheatPanel.CanDo(cheat)))
        {
            if (Tinted(OkiCheatPanel.Label(cheat), color, false))
                OkiCheatPanel.Do(cheat);
        }
    }

    /// <summary>OFF = the row colour darkened, ON = bright green. The label is the panel's own (it says the state).</summary>
    static void Switch(OkiCheatPanel.Cheat cheat, Color color)
    {
        bool on = OkiCheatPanel.IsOn(cheat);
        using (new EditorGUI.DisabledScope(!OkiCheatPanel.CanDo(cheat)))
        {
            if (Tinted(OkiCheatPanel.Label(cheat), on ? On : Color.Lerp(color, Color.black, 0.45f), false))
                OkiCheatPanel.Do(cheat);
        }
    }

    /// <summary>(2026-12-12 #SETTINGS-TIPS1) The tooltip of a QA cheats button: which F10 button it is.</summary>
    static string CheatTip(string label)
    {
        return "The cheat panel's \"" + label + "\" button: the same code, the same status message (Last:) and the same log. "
            + "Play only.";
    }
}
#endif
