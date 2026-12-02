using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ChangebtwScenes : MonoBehaviour
{

    [Tooltip("Scene loaded when any key is pressed (not in the first second) or when ChangeScene is called. Exact name as in Build Settings, e.g. Main Menu.")] // Rev-2026-12-02 #OKI-TIPS1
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
        if (Input.anyKeyDown && Time.timeSinceLevelLoad >= MinSecondsBeforeSkip)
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