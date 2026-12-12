using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ChangebtwScenes : MonoBehaviour
{

    [Tooltip("Scene loaded when any key is pressed (not in the first second; The Cheat Panel Key and anything while the cheat panel is open never count) or when ChangeScene is called. Exact name as in Build Settings, e.g. Main Menu.")] // Rev-2026-12-02 #OKI-TIPS1
    public string sceneName;

    // Any key skips, but only once and not in the first second: before, a double click or mashing a key queued the
    // same load twice and skipped Ending 01-03 before they faded in. (Rev-2026-12-01 #OKI-AUDIT#M2)
    const float MinSecondsBeforeSkip = 1f;
    bool loading;

    void ChangeScene()
    {
        Load();
    }

    void Update()
    {
        // (2026-12-12 #CHEAT-CLOSE1) The cheat key opens the cheat panel, it does not skip; a key or click on the open panel is the panel's.
        if (Input.anyKeyDown && Time.timeSinceLevelLoad >= MinSecondsBeforeSkip && !OkiCheatPanel.IsOpen && !OkiCheatPanel.CheatKeyDownThisFrame)
        {
            Load();
        }
    }

    void Load()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadSceneAsync(sceneName);
    }
}