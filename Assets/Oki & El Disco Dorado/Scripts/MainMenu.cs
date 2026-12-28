using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Tooltip("Scene the New Game button (StartGame) loads. Exact name as in Build Settings.")] // Rev-2026-12-02 #OKI-TIPS1
    public string startScene;
    [Tooltip("Scene the Load Game button (LoadGame) loads. Exact name as in Build Settings.")] // Rev-2026-12-02 #OKI-TIPS1
    public string loadScene;
    [Tooltip("Scene the Credits button (Credits) loads. Exact name as in Build Settings.")] // Rev-2026-12-02 #OKI-TIPS1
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
        // (2026-12-28 #MENU-PRESS1, #MENU-BLINK1) A button that goes to another scene, or closes the game, blinks while its sound lasts, and
        // then it goes. After the lines above, which read what each button does.
        AudioClip clip = OkiSettings.Current.menuPressSound;
        foreach (var button in FindObjectsOfType<UnityEngine.UI.Button>(true))
            if (button.onClick.GetPersistentEventCount() > 0 && button.onClick.GetPersistentTarget(0) == this)
                GameButtonPress.Hold(button, clip != null ? clip.length : 0f, nameof(StartGame), nameof(LoadGame), nameof(Credits), nameof(QuitGame));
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
