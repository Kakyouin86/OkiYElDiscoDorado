#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// (2026-12-12 #OKI-SETTINGS3) Inspector of OkiSettings (Assets/Resources/OkiSettings.asset), opened by
/// Tools ▸ Oki Y El Disco Dorado Settings. Leo: "Todo CONCENTRADO en Settings".
/// Every field with its header and tooltip ("Restore Defaults" stays on top, drawn in the header by
/// SettingsResetDefaultsHeader), then "QA cheats (Play only)": every button of the cheat panel except Go to scene, same
/// sections, order and labels, as coloured rows. Each row calls OkiCheatPanel.Do / PickSpeed / PickWalk / PickLanguage,
/// the same code the panel's buttons call, so the two can never drift. Repaints at ~10 Hz in Play only.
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

        DrawFields(serializedObject);

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("QA cheats (Play only)", EditorStyles.boldLabel);
        DrawCheats();
    }

    /// <summary>Every field as DrawDefaultInspector draws it, without the ones that do nothing now.</summary>
    static void DrawFields(SerializedObject so)
    {
        so.UpdateIfRequiredOrScript();
        var settings = (OkiSettings)so.targetObject;
        SerializedProperty it = so.GetIterator();
        bool enterChildren = true;
        while (it.NextVisible(enterChildren))
        {
            enterChildren = false;
            if (DoesNothingNow(it.propertyPath, settings))
                continue;
            using (new EditorGUI.DisabledScope(it.propertyPath == "m_Script"))
                EditorGUILayout.PropertyField(it, true);
        }
        so.ApplyModifiedProperties();
    }

    /// <summary>(2026-12-24 #SETTINGS-HIDE1) A field that changes nothing with the other options as they are now. Hidden only: its
    /// value stays.</summary>
    static bool DoesNothingNow(string field, OkiSettings s)
    {
        switch (field)
        {
            case nameof(OkiSettings.cheatPanelKey):
                return s.cheatPanel == OkiSettings.OnOff.Off;
            case nameof(OkiSettings.socialIconRow):
                return s.socialIcons == OkiSettings.SocialIconsMode.Hidden;
            case nameof(OkiSettings.menuPressSound):
            case nameof(OkiSettings.menuHoverSound):
            case nameof(OkiSettings.menuSoundsVolume):
            case nameof(OkiSettings.menusWithSounds):
            case nameof(OkiSettings.pauseOpenSound):
            case nameof(OkiSettings.pauseCloseSound):
                return s.menuSounds == OkiSettings.OnOff.Off;
            default:
                return false;
        }
    }

    /// <summary>The panel's sections in its order: QA, Speed, Walk, Cutscenes / Screen, Language (Go to scene stays there).</summary>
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
                    if (Tinted(OkiCheatPanel.SpeedLabel(speeds[i]), on ? On : Sky, true, OkiCheatPanel.SpeedHint))
                        OkiCheatPanel.PickSpeed(speeds[i]);
                }
            }

            using (Row("Walk", Ember))
            {
                float[] walks = OkiCheatPanel.WalkChoices;
                for (int i = 0; i < walks.Length; i++)
                {
                    bool on = ready && Mathf.Approximately(OkiCheatPanel.CurrentWalk, walks[i]);
                    if (Tinted(OkiCheatPanel.SpeedLabel(walks[i]), on ? On : Ember, false, OkiCheatPanel.WalkHint))
                        OkiCheatPanel.PickWalk(walks[i]);
                }
            }

            using (Row("Cutscenes / Screen", Gold))
            {
                Switch(OkiCheatPanel.Cheat.AutoSkipCutscenes, Gold);
                Switch(OkiCheatPanel.Cheat.HideUi, Gold);
            }

            // (2026-12-24 #CHEAT-LANGUAGE1) Outside Play there is no list of languages yet: one grey button instead.
            using (Row("Language", Sky))
            {
                string[] names = ready ? OkiCheatPanel.LanguageNames : new string[0];
                if (names.Length == 0)
                    Tinted("Languages (in Play)", Sky, false, OkiCheatPanel.LanguageHint);
                for (int i = 0; i < names.Length; i++)
                    if (Tinted(names[i], OkiCheatPanel.CurrentLanguage == i ? On : Sky, false, OkiCheatPanel.LanguageHint))
                        OkiCheatPanel.PickLanguage(i);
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

    static bool Tinted(string label, Color color, bool narrow, string explanation)
    {
        if (narrow && s_narrow == null)
        {
            // Eight speed buttons on one row: 2 px side padding keeps "x0.25" readable (as in the panel).
            GUIStyle b = GUI.skin.button;
            s_narrow = new GUIStyle(b) { padding = new RectOffset(2, 2, b.padding.top, b.padding.bottom) };
        }
        Color was = GUI.backgroundColor;
        GUI.backgroundColor = color;
        // Equal parts per row whatever the text says.
        bool clicked = GUILayout.Button(new GUIContent(label, CheatTip(label, explanation)), narrow ? s_narrow : GUI.skin.button,
            GUILayout.Height(22), GUILayout.MinWidth(0f), GUILayout.MaxWidth(10000f));
        GUI.backgroundColor = was;
        return clicked;
    }

    static void Do(OkiCheatPanel.Cheat cheat, Color color)
    {
        using (new EditorGUI.DisabledScope(!OkiCheatPanel.CanDo(cheat)))
        {
            if (Tinted(OkiCheatPanel.Label(cheat), color, false, OkiCheatPanel.Explain(cheat)))
                OkiCheatPanel.Do(cheat);
        }
    }

    /// <summary>OFF = the row colour darkened, ON = bright green. The label is the panel's own (it says the state).</summary>
    static void Switch(OkiCheatPanel.Cheat cheat, Color color)
    {
        bool on = OkiCheatPanel.IsOn(cheat);
        using (new EditorGUI.DisabledScope(!OkiCheatPanel.CanDo(cheat)))
        {
            if (Tinted(OkiCheatPanel.Label(cheat), on ? On : Color.Lerp(color, Color.black, 0.45f), false, OkiCheatPanel.Explain(cheat)))
                OkiCheatPanel.Do(cheat);
        }
    }

    /// <summary>(2026-12-12 #SETTINGS-TIPS1) The tooltip of a QA cheats button: what it does, and that it is the panel's
    /// own button.</summary>
    static string CheatTip(string label, string explanation)
    {
        return explanation + "\nThe cheat panel's \"" + label + "\" button: the same code, the same status message (Last:) and the same log. "
            + "Play only.";
    }
}
#endif
