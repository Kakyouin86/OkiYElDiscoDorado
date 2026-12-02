using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

// Tools ▸ Oki ▸ Add English: gathers every game text with Adventure Creator (Speech Manager ▸ Gather text),
// adds the "English" language if missing and fills every line from Localization/English.json
// ({"es": [...], "en": [...]}, matched by the exact Spanish text). Lines without a translation keep the Spanish
// text and are listed in Localization/Untranslated.txt. Safe to run again after editing texts.
// (Rev-2026-12-01 #OKI-EN1)
public static class OkiEnglishTool
{
    const string Language = "English";
    const string JsonPath = "Assets/Oki & El Disco Dorado/Localization/English.json";
    const string ReportPath = "Assets/Oki & El Disco Dorado/Localization/Untranslated.txt";

    [System.Serializable]
    class Table
    {
        public List<string> es = new List<string>();
        public List<string> en = new List<string>();
    }

    static string Norm(string s)
    {
        return (s ?? string.Empty).Replace("\r\n", "\n").Trim();
    }

    [MenuItem("Tools/Oki/Add English (gather text + translate)")]
    static void AddEnglish()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Oki", "Stop Play mode first.", "OK");
            return;
        }

        var references = AC.AdvGame.GetReferences();
        var speechManager = references != null ? references.speechManager : null;
        if (speechManager == null)
        {
            EditorUtility.DisplayDialog("Oki", "No Speech Manager is assigned in the AC Game Editor.", "OK");
            return;
        }

        var json = AssetDatabase.LoadAssetAtPath<TextAsset>(JsonPath);
        if (json == null)
        {
            EditorUtility.DisplayDialog("Oki", "Missing " + JsonPath, "OK");
            return;
        }
        var table = JsonUtility.FromJson<Table>(json.text);
        var map = new Dictionary<string, string>();
        for (int i = 0; i < table.es.Count && i < table.en.Count; i++)
        {
            map[Norm(table.es[i])] = table.en[i];
        }

        // 1) Gather every game text (AC shows its own confirmation dialog and may ask to save open scenes).
        speechManager.PopulateList();

        // 2) Add the language once (AC's own private CreateLanguage keeps every list in sync).
        if (!speechManager.languages.Contains(Language))
        {
            var create = typeof(AC.SpeechManager).GetMethod("CreateLanguage", BindingFlags.Instance | BindingFlags.NonPublic);
            create.Invoke(speechManager, new object[] { Language });
        }
        int index = speechManager.languages.IndexOf(Language);

        // 3) Fill the translations.
        int done = 0;
        var missing = new StringBuilder();
        foreach (var line in speechManager.lines)
        {
            while (line.translationText.Count < speechManager.languages.Count - 1)
            {
                line.translationText.Add(line.text);
            }
            string english;
            if (map.TryGetValue(Norm(line.text), out english) && !string.IsNullOrEmpty(english))
            {
                line.translationText[index - 1] = english;
                done++;
            }
            else
            {
                missing.AppendLine(line.lineID + "\t" + line.textType + "\t" + line.text.Replace("\r", "").Replace("\n", "\\n"));
            }
        }

        File.WriteAllText(ReportPath, missing.ToString(), new UTF8Encoding(false));
        EditorUtility.SetDirty(speechManager);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(ReportPath);

        int total = speechManager.lines.Count;
        Debug.Log("[Oki English] " + done + " of " + total + " lines translated. Untranslated list: " + ReportPath);
        EditorUtility.DisplayDialog("Oki", done + " of " + total + " lines translated to English.\n\nUntranslated lines (if any) are listed in\n" + ReportPath, "OK");
    }
}
