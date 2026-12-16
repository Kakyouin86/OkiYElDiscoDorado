using System;
using System.IO;
using UnityEngine;

/// <summary>
/// (2026-12-16 #OKI-SAVES1) The save files were called "Oki &amp; El Disco Dorado_0.save" inside a folder
/// "Oki &amp; El Disco Dorado"; now both say "Oki Y El Disco Dorado" (Adventure Creator ▸ Settings ▸ Save Filename, and
/// the Product Name). So nobody loses a game: the first time this version starts, before Adventure Creator looks for
/// saves, the old ones are COPIED with the new name. The old ones stay where they are, and a save that already has the
/// new name is never overwritten. In a web build the saves are PlayerPrefs keys: the same is done with them.
/// </summary>
static class OkiSaveNames
{
    const string OldName = "Oki & El Disco Dorado";
    const string NewName = "Oki Y El Disco Dorado";
    const string DoneKey = "OkiSaveNamesCopied";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CopyOldSaves()
    {
        if (PlayerPrefs.GetInt(DoneKey, 0) == 1) return;
        try
        {
#if !UNITY_WEBGL || UNITY_EDITOR
            CopyFiles(Application.persistentDataPath);
            CopyFiles(Path.Combine(Path.GetDirectoryName(Application.persistentDataPath), OldName));
#endif
            CopyKeys();
            PlayerPrefs.SetInt(DoneKey, 1);
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogWarning("[OkiSaveNames] The saves with the old name could not be copied: " + e.Message);
        }
    }

    static void CopyFiles(string folder)
    {
        if (!Directory.Exists(folder)) return;
        foreach (string file in Directory.GetFiles(folder, OldName + "_*"))
        {
            string target = Path.Combine(Application.persistentDataPath, NewName + Path.GetFileName(file).Substring(OldName.Length));
            if (!File.Exists(target)) File.Copy(file, target);
        }
    }

    // The names Adventure Creator gives them: "<name>_<save>", with "_timestamp" and "_screenshot"; the options are
    // "AC_<name with _ for spaces>_<profile>".
    static void CopyKeys()
    {
        for (int i = 0; i < AC.SaveSystem.MAX_SAVES; i++)
        {
            CopyKey(OldName + "_" + i, NewName + "_" + i);
            CopyKey(OldName + "_" + i + "_timestamp", NewName + "_" + i + "_timestamp");
            CopyKey(OldName + "_" + i + "_screenshot", NewName + "_" + i + "_screenshot");
        }
        CopyKey("AC_" + OldName.Replace(" ", "_") + "_0", "AC_" + NewName.Replace(" ", "_") + "_0");
    }

    static void CopyKey(string from, string to)
    {
        if (PlayerPrefs.HasKey(from) && !PlayerPrefs.HasKey(to)) PlayerPrefs.SetString(to, PlayerPrefs.GetString(from));
    }
}
