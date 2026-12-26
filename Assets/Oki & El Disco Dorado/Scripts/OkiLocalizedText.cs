using UnityEngine;
using UnityEngine.UI;

// English version of a Unity UI Text that Adventure Creator does not manage (intro, ending and credits screens,
// main menu buttons). Shows `english` when the game language (AC Options) is not the original one (0 = Spanish),
// and the text written in the scene otherwise. Follows language changes made in the Options menu.
// (Rev-2026-12-01 #OKI-EN1, see Docs/Revision-Oki-Audit-2026-12-01.md)
[RequireComponent(typeof(Text))]
public class OkiLocalizedText : MonoBehaviour
{
    [Tooltip("English text shown when the game language (Options ▸ Language) is not Spanish. Empty = keeps the Spanish text written in this Text.")] // Rev-2026-12-02 #OKI-TIPS1
    [TextArea(2, 12)]
    public string english;

    Text text;
    string original;

    void Awake()
    {
        text = GetComponent<Text>();
        original = text.text;
    }

    void OnEnable()
    {
        AC.EventManager.OnChangeLanguage += OnChangeLanguage;
        Apply(AC.Options.GetLanguage());
    }

    // Again here: in the first scene with Adventure Creator the options are not loaded yet when OnEnable runs, and it
    // answered Spanish. An English player saw the main menu in Spanish from the second launch on. (2026-12-25 #MENU-LANG1)
    void Start()
    {
        Apply(AC.Options.GetLanguage());
    }

    void OnDisable()
    {
        AC.EventManager.OnChangeLanguage -= OnChangeLanguage;
    }

    void OnChangeLanguage(int language)
    {
        Apply(language);
    }

    void Apply(int language)
    {
        if (text == null) return;
        text.text = (language > 0 && !string.IsNullOrEmpty(english)) ? english : original;
    }
}
