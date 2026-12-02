using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string startScene;
    public string loadScene;
    public string creditsScene;

    void Start()
    {
        // First launch only: English unless the computer is in Spanish. The player can change it later in the
        // in-game Options (Adventure Creator's language menu). (Rev-2026-12-01 #OKI-EN1)
        if (!PlayerPrefs.HasKey("OkiLanguageChosen"))
        {
            PlayerPrefs.SetInt("OkiLanguageChosen", 1);
            PlayerPrefs.Save();
            if (AC.KickStarter.speechManager != null && AC.KickStarter.speechManager.languages.Count > 1
                && Application.systemLanguage != SystemLanguage.Spanish)
            {
                AC.Options.SetLanguage(1);
            }
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        // Quit does nothing inside a browser: hide every button wired to QuitGame. (Rev-2026-12-01 #OKI-AUDIT#L1)
        foreach (var button in FindObjectsOfType<UnityEngine.UI.Button>(true))
        {
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            {
                if (button.onClick.GetPersistentMethodName(i) == nameof(QuitGame))
                {
                    button.gameObject.SetActive(false);
                }
            }
        }
#endif
    }

    void Update()
    {
        Cursor.visible = true;
    }

    public void StartGame()
    {
        // No PlayerPrefs.DeleteAll() here: on WebGL Adventure Creator keeps the saves in PlayerPrefs (it wiped them),
        // and on desktop it reset volume, language and resolution. A new game is already a fresh state. (Rev-2026-12-01 #OKI-AUDIT#C1)
        SceneManager.LoadScene(startScene);
    }

    public void LoadGame()
    {
        SceneManager.LoadScene(loadScene);
    }

    public void Credits()
    {
        SceneManager.LoadScene(creditsScene);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quitting Game");
    }
}
