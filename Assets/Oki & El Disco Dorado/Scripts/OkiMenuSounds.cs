using System.Collections;
using AC;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// (2026-12-28 #MENU-PRESS-SOUND1) The menus of Adventure Creator (the pause, Options, save and load) sound when a button is pressed or pointed at. The sounds, their
/// volume and the list of menus: OkiSettings > Main menu.
/// <para>The mouse over a button plays the hover sound. Not a finger (GameFingerHover), and not a menu that opens under a still mouse.</para>
/// <para>It has its own AudioSource, which goes on in the next scene and in the pause: a press often changes the scene, and the sound of
/// the scene would be cut. An element with its own click sound in the Menu Manager keeps that one. It creates itself at the start.</para>
/// </summary>
[AddComponentMenu("")]
public class OkiMenuSounds : MonoBehaviour
{
    private const string PauseMenu = "Pause";
    private AudioSource speaker;
    private const float StillTime = 0.2f;   // seconds the mouse can be still and the hover sound still plays
    private Vector3 mouse;
    private float movedAt = -1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        GameObject go = new GameObject("OkiMenuSounds");
        DontDestroyOnLoad(go);
        go.AddComponent<OkiMenuSounds>();
    }

    private void Awake()
    {
        speaker = gameObject.AddComponent<AudioSource>();
        speaker.playOnAwake = false;
        speaker.spatialBlend = 0f;
        speaker.ignoreListenerPause = true;
    }

    private void OnEnable()
    {
        EventManager.OnMenuElementClick += Pressed;
        EventManager.OnMouseOverMenu += Over;
        EventManager.OnMenuTurnOn += Opened;
        EventManager.OnMenuTurnOff += Closed;
        MenuElement.BeforeClick += Waits;
    }

    private void OnDisable()
    {
        EventManager.OnMenuElementClick -= Pressed;
        EventManager.OnMouseOverMenu -= Over;
        EventManager.OnMenuTurnOn -= Opened;
        EventManager.OnMenuTurnOff -= Closed;
        MenuElement.BeforeClick -= Waits;
    }

    private void Update()
    {
        if (Input.mousePosition != mouse)
            movedAt = Time.unscaledTime;
        mouse = Input.mousePosition;
    }

    private void Pressed(Menu menu, MenuElement element, int slot, int buttonPressed)
    {
        pressedAt = Time.unscaledTime;
        if (element != null && element != heard && element.clickSound == null && IsOurs(menu))
            Play(PressClip);
    }

    private void Over(Menu menu, MenuElement element, int slot)
    {
        if (element != null && element.isClickable && element.hoverSound == null && IsOurs(menu)
            && !Busy && !GameFingerHover.Quiet && Time.unscaledTime - movedAt < StillTime)
            Play(OkiSettings.Current.menuHoverSound);
    }

    private static AudioClip PressClip { get { return OkiSettings.Current.menuPressSound; } }
    private static bool showing;
    private static bool Busy { get { return showing || GameButtonPress.Busy; } }

    // The menus that Adventure Creator draws by itself have no Button of Unity: here the text and the picture of the chosen button change.
    private const float ShortestBlink = 0.35f, LongestBlink = 0.66f, BlinkHalf = 0.06f;

    private IEnumerator ShowPressed(Menu menu, MenuButton button, bool leaves, float soundSeconds, System.Action action)
    {
        showing = true;
        yield return Blink(menu, button, leaves ? Mathf.Clamp(soundSeconds, ShortestBlink, LongestBlink) : ShortestBlink);
        showing = false;
        if (menu.IsOn())   // closed in the middle: the action is not done
            action();
    }

    private readonly System.Collections.Generic.HashSet<MenuElement> blinking = new System.Collections.Generic.HashSet<MenuElement>();   // a switch pressed again while it blinks goes on with the same blink

    private IEnumerator Blink(Menu menu, MenuElement element, float seconds)
    {
        if (!blinking.Add(element))
            yield break;
        Color over = element.fontHighlightColor, rest = element.fontColor;
        Texture2D picture = element.highlightTexture;
        float start = Time.unscaledTime;
        while (Time.unscaledTime - start < seconds && menu.IsOn())
        {
            bool dark = (int)((Time.unscaledTime - start) / BlinkHalf) % 2 == 1;
            element.fontHighlightColor = element.fontColor = dark ? new Color(over.r * 0.5f, over.g * 0.5f, over.b * 0.5f, 0.15f) : over;
            element.highlightTexture = dark ? null : picture;
            yield return null;
        }
        element.fontHighlightColor = over;
        element.fontColor = rest;
        element.highlightTexture = picture;
        blinking.Remove(element);
    }

    private static bool IsOurs(Menu menu)
    {
        OkiSettings settings = OkiSettings.Current;
        return menu != null && settings.menuSounds == OkiSettings.OnOff.On && settings.menusWithSounds != null
            && System.Array.IndexOf(settings.menusWithSounds, menu.title) >= 0;
    }

    // (2026-12-28 #MENU-PRESS1, #MENU-BLINK1) A press is seen before it does its action; a button that goes to another scene, or closes the
    // game, blinks while its sound lasts. The sound is heard at once.
    private MenuElement heard;   // its sound was already played

    private bool Waits(Menu menu, MenuElement element, int slot, MouseState mouse)
    {
        if (!IsOurs(menu))
            return false;
        if (Busy)
            return true;   // one at a time
        if (GameButtonPress.Acting)   // this same press, after it was seen and heard
        {
            pressedAt = Time.unscaledTime;
            heard = element;
            return false;
        }
        if ((element is MenuToggle || element is MenuCycle) && menu.IsClickable())   // (#MENU-BLINK2) it changes at once, and blinks
        {
            GameObject row = element.GetObjectToSelect(slot);
            Selectable shown = row != null ? row.GetComponent<Selectable>() : null;
            if (shown != null)
                GameButtonPress.Blink(shown);
            else if (mouse == MouseState.SingleClick)
                StartCoroutine(Blink(menu, element, ShortestBlink));
            return false;
        }
        MenuButton button = element as MenuButton;
        if (button == null || button.clickSound != null || mouse != MouseState.SingleClick || !menu.IsClickable()
            || (button.buttonClickType != AC_ButtonClickType.TurnOffMenu && button.buttonClickType != AC_ButtonClickType.Crossfade
                && button.buttonClickType != AC_ButtonClickType.RunActionList))
            return false;
        GameObject drawn = button.GetObjectToSelect(slot);
        Selectable look = drawn != null ? drawn.GetComponent<Selectable>() : null;
        AudioClip clip = PressClip;
        Play(clip);
        float length = clip != null ? clip.length : 0f;
        System.Action action = () => { pressedAt = Time.unscaledTime; heard = element; element.ProcessClick(menu, slot, mouse); heard = null; };
        if (look != null)
            GameButtonPress.Press(look, Leaves(button), length, action);
        else
            StartCoroutine(ShowPressed(menu, button, Leaves(button), length, action));
        return true;
    }

    private static bool Leaves(MenuButton button)
    {
        if (button.buttonClickType != AC_ButtonClickType.RunActionList || button.actionList == null)
            return false;
        // A list for two places asks for the scene first (Back in Options: the main menu from its own scene, the pause from a level).
        foreach (Action step in button.actionList.actions)
        {
            ActionSceneCheck place = step as ActionSceneCheck;
            if (place != null && place.chooseSceneBy == ChooseSceneBy.Name && place.sceneName != UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)
                return false;
        }
        foreach (Action step in button.actionList.actions)
            if (step is ActionScene || step is ActionEndGame)
                return true;
        return false;
    }

    // (2026-12-28 #PAUSE-SOUND1) The pause opened and closed in silence. A page opened or closed with a button has the sound of the button.
    private float pressedAt = -10f;

    private void Opened(Menu menu, bool instant) { PauseSound(menu, true); }
    private void Closed(Menu menu, bool instant) { PauseSound(menu, false); }

    private void PauseSound(Menu menu, bool opens)
    {
        if (menu != null && menu.title == PauseMenu && IsOurs(menu) && Time.unscaledTime - pressedAt > 0.5f)
            Play(opens ? OkiSettings.Current.pauseOpenSound : OkiSettings.Current.pauseCloseSound);
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
            speaker.PlayOneShot(clip, Mathf.Clamp01(OkiSettings.Current.menuSoundsVolume) * Options.GetSFXVolume());
    }
}
