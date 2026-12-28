using AC;
using UnityEngine;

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
    }

    private void OnDisable()
    {
        EventManager.OnMenuElementClick -= Pressed;
        EventManager.OnMouseOverMenu -= Over;
    }

    private void Update()
    {
        if (Input.mousePosition != mouse)
            movedAt = Time.unscaledTime;
        mouse = Input.mousePosition;
    }

    private void Pressed(Menu menu, MenuElement element, int slot, int buttonPressed)
    {
        if (element != null && element.clickSound == null && IsOurs(menu))
            Play(OkiSettings.Current.menuPressSound);
    }

    private void Over(Menu menu, MenuElement element, int slot)
    {
        if (element != null && element.isClickable && element.hoverSound == null && IsOurs(menu)
            && !GameFingerHover.Quiet && Time.unscaledTime - movedAt < StillTime)
            Play(OkiSettings.Current.menuHoverSound);
    }

    private static bool IsOurs(Menu menu)
    {
        OkiSettings settings = OkiSettings.Current;
        return menu != null && settings.menuSounds == OkiSettings.OnOff.On && settings.menusWithSounds != null
            && System.Array.IndexOf(settings.menusWithSounds, menu.title) >= 0;
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
            speaker.PlayOneShot(clip, Mathf.Clamp01(OkiSettings.Current.menuSoundsVolume) * Options.GetSFXVolume());
    }
}
