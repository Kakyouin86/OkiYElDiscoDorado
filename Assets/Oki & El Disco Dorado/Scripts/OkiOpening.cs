using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// (Rev-2026-12-05 #OKI-OPEN1) Studio opening shown before the Main Menu: the "Los Manny Calavera" logo, built from
/// pixel-exact layers of the logo (Los Manny Calavera Logo Layers - 01 / 02), animated in time with its sting
/// (OST Los Manny Calavera Opening - 01 / 02). Two versions, one scene each (Opening 01, Opening 02); Leo kept both
/// and each launch shows one at random (Random Openings, on Opening 01, the scene the game starts with).
///
/// Everything on screen is a pure function of the time since the scene started (ApplyPose), so the picture always
/// matches the sting. The cue times in Calavera() / Sello() are the times the sounds were placed at in the sting:
/// change one, change the other. At rest (every offset 0, scale 1, alpha 1) the layers rebuild the logo exactly, and
/// that is how the scene is saved, so Edit mode shows the finished logo.
/// </summary>
public class OkiOpening : MonoBehaviour
{
    public enum OpeningStyle
    {
        /// <summary>Opening 01, dark logo: the skull rises, the hat drops on it, the jaw chatters, the hat is tipped,
        /// the letters fall in.</summary>
        Calavera = 0,
        /// <summary>Opening 02, round badge: the ring spins in, the medallion is stamped, the letters pop around the
        /// arc, the two little skulls pop.</summary>
        Sello = 1,
    }

    [Header("Opening")]
    [Tooltip("Which choreography this scene plays. Calavera = Opening 01 (dark logo), Sello = Opening 02 (round badge).")]
    [DefaultsCheckerIgnore]   // per scene by design (Opening 02 = Sello is not a forgotten default)
    public OpeningStyle style = OpeningStyle.Calavera;

    [Tooltip("Scene loaded at the end (or on a skip). Exact name as in Build Settings.")]
    public string nextScene = "02 - Main Menu";

    // (Rev-2026-12-05 #OKI-OPEN2) Leo: "LOS DOS!!! RANDOMIZA!!!" - both openings stay; each launch shows one at random.
    [Tooltip("Only on the scene the game starts with (scene 0 in Build Settings, Opening 01): each launch picks one of "
        + "these scenes at random, 50/50 for two. If the pick is another scene it is loaded at once (one black frame, then "
        + "it fades in). Exact names as in Build Settings. Ignored on any other scene (Play on Opening 02 always shows "
        + "Opening 02). Empty = no draw.")]
    public string[] randomOpenings = { "00 - Opening 01", "01 - Opening 02" };   // (2026-12-12 #SCENE-NAMES1) were "Opening 01" / "Opening 02"

    [Tooltip("Seconds after the start when the fade to black begins. The sting is 7.4 s long.")]
    [Min(1f)] public float fadeOutStart = 6.4f;

    [Tooltip("Seconds of the fade from black at the start.")]
    [Min(0.05f)] public float fadeInDuration = 0.6f;

    [Tooltip("Seconds of the fade to black at the end.")]
    [Min(0.05f)] public float fadeOutDuration = 1f;

    [Tooltip("Seconds of the fade to black (and the sting fading with it) when the player skips.")]
    [Min(0.05f)] public float skipFadeDuration = 0.5f;

    // (2026-12-12 #OKI-SETTINGS2) Whether a press skips is Opening Skip in OkiSettings (was the per-scene Any Button Skips).

    [Tooltip("Seconds at the start in which a press does not skip yet (keeps a key still held from the launch out).")]
    [Min(0f)] public float noSkipSeconds = 0.25f;

    [Header("Screen")]
    [Tooltip("Full-screen black Image on top of everything (the fades).")]
    public Image fadeScreen;

    [Tooltip("AudioSource that plays the sting once at the start (its volume follows the player's Music volume).")]
    public AudioSource sting;

    [Header("Layers (Opening 01 - Calavera)")]
    [Tooltip("Parent of Skull, Jaw and Hat (rises in, squashes when the hat lands).")]
    public RectTransform head;
    [Tooltip("CanvasGroup on Head (its fade in).")]
    public CanvasGroup headGroup;
    [Tooltip("The hat: drops on the skull, then it is tipped.")]
    public RectTransform hat;
    [Tooltip("The jaw: chatters.")]
    public RectTransform jaw;

    [Header("Layers (Opening 02 - Sello)")]
    [Tooltip("Parent of every layer of the badge (shakes when the medallion is stamped).")]
    public RectTransform badge;
    [Tooltip("The ring of the badge: spins in.")]
    public RectTransform ring;
    [Tooltip("The round picture in the middle: stamped on the ring.")]
    public RectTransform medallion;
    [Tooltip("The little skull at the left of the badge: pops in after the letters.")]
    public RectTransform skullLeft;
    [Tooltip("The little skull at the right of the badge: pops in after the letters.")]
    public RectTransform skullRight;

    [Header("Layers (both)")]
    [Tooltip("The 16 letters of LOS MANNY CALAVERA, in reading order.")]
    public RectTransform[] letters = new RectTransform[0];

    private Vector2[] _basePos;
    private RectTransform[] _baseOwners;
    private float _clock;
    private float _skipAt = -1f;
    private float _alphaAtSkip;
    private float _stingVolume = 1f;
    private bool _loading;
    private bool _redirecting;

    // One draw per launch: the opening the draw sends us to does not draw again.
    private static bool s_drawn;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDraw()
    {
        s_drawn = false;   // also when Play starts without a domain reload
    }

    private void Awake()
    {
        CacheBasePositions();
        ApplyPose(0f);
        SetFade(1f);

        bool draw = !s_drawn && gameObject.scene.buildIndex == 0 && randomOpenings != null && randomOpenings.Length > 0;
        s_drawn = true;
        if (!draw)
            return;
        string pick = randomOpenings[Random.Range(0, randomOpenings.Length)];
        if (string.IsNullOrEmpty(pick) || pick == gameObject.scene.name)
            return;
        if (!Application.CanStreamedLevelBeLoaded(pick))
        {
            Debug.LogWarning("[OkiOpening] Random opening '" + pick + "' is not in Build Settings; showing this one.", this);
            return;
        }
        _redirecting = true;   // stays black (Fade Screen at 1), no sting
        SceneManager.LoadScene(pick);
    }

    private void Start()
    {
        if (_redirecting)
            return;
        Cursor.visible = false;
        _stingVolume = ReadMusicVolume();
        if (sting != null)
        {
            sting.volume = _stingVolume;
            sting.Play();
        }
    }

    /// <summary>The player's Music volume from Adventure Creator's saved options (100% on a first launch, #VOLUME-FULL1).
    /// Read straight from the options store: this scene has no Adventure Creator engine of its own.</summary>
    private static float ReadMusicVolume()
    {
        try
        {
            AC.OptionsData data = AC.Options.LoadPrefsFromID(AC.Options.GetActiveProfileID(), false, false);
            if (data != null)
                return Mathf.Clamp01(data.musicVolume);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[OkiOpening] Could not read the Music volume, the sting plays at full volume. " + e.Message);
        }
        return 1f;
    }

    private void Update()
    {
        if (_redirecting)
            return;

        // Own clock (a scene-load hitch is capped), pulled to the sting's clock while it plays so they never drift.
        _clock += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        if (sting != null && sting.isPlaying && sting.time > 0f && Mathf.Abs(sting.time - _clock) > 0.05f)
            _clock = sting.time;

        if (_skipAt < 0f && OkiSettings.OpeningSkips && _clock >= noSkipSeconds && SkipPressed())
        {
            _skipAt = _clock;
            _alphaAtSkip = CurrentFadeAlpha(_clock, false);
        }

        ApplyPose(_clock);
        float alpha = CurrentFadeAlpha(_clock, true);
        SetFade(alpha);

        if (sting != null && _skipAt >= 0f)
            sting.volume = _stingVolume * (1f - Seg(_clock, _skipAt, _skipAt + skipFadeDuration));

        bool ended = _skipAt >= 0f ? _clock >= _skipAt + skipFadeDuration : _clock >= fadeOutStart + fadeOutDuration;
        if (ended && !_loading)
            LoadNext();
    }

    private static bool SkipPressed()
    {
        if (OkiCheatPanel.BlocksGameInput || OkiCheatPanel.CheatKeyDownThisFrame)
            return false;
        return Input.anyKeyDown;   // keyboard, mouse buttons and joystick buttons
    }

    private float CurrentFadeAlpha(float t, bool withSkip)
    {
        float a = Mathf.Max(1f - Seg(t, 0f, fadeInDuration), Seg(t, fadeOutStart, fadeOutStart + fadeOutDuration));
        if (withSkip && _skipAt >= 0f)
            a = Mathf.Max(a, Mathf.Lerp(_alphaAtSkip, 1f, Seg(t, _skipAt, _skipAt + skipFadeDuration)));
        return a;
    }

    private void SetFade(float alpha)
    {
        if (fadeScreen == null)
            return;
        Color c = fadeScreen.color;
        c.a = alpha;
        fadeScreen.color = c;
    }

    private void LoadNext()
    {
        _loading = true;
        Cursor.visible = true;
        if (!string.IsNullOrEmpty(nextScene) && Application.CanStreamedLevelBeLoaded(nextScene))
        {
            SceneManager.LoadScene(nextScene);
            return;
        }

        // Fallback: the first scene in Build Settings that is not an opening.
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (!name.Contains("Opening"))   // the scenes are "00 - Opening 01", "01 - Opening 02"
            {
                Debug.LogError("[OkiOpening] Next Scene '" + nextScene + "' is not in Build Settings; loading '" + name + "'.", this);
                SceneManager.LoadScene(i);
                return;
            }
        }
        Debug.LogError("[OkiOpening] Next Scene '" + nextScene + "' is not in Build Settings and no other scene is.", this);
    }

    // ----------------------------------------------------------------------------------------------------- poses

    private void CacheBasePositions()
    {
        RectTransform[] owners = { head, hat, jaw, badge, ring, medallion, skullLeft, skullRight };
        int n = owners.Length + (letters != null ? letters.Length : 0);
        _baseOwners = new RectTransform[n];
        _basePos = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            RectTransform rt = i < owners.Length ? owners[i] : letters[i - owners.Length];
            _baseOwners[i] = rt;
            _basePos[i] = rt != null ? rt.anchoredPosition : Vector2.zero;
        }
    }

    private Vector2 Base(RectTransform rt)
    {
        for (int i = 0; i < _baseOwners.Length; i++)
            if (_baseOwners[i] == rt)
                return _basePos[i];
        return rt.anchoredPosition;
    }

    /// <summary>Puts every layer where it is at time t (seconds since the scene started).</summary>
    public void ApplyPose(float t)
    {
        if (_basePos == null)
            CacheBasePositions();
        if (style == OpeningStyle.Calavera)
            Calavera(t);
        else
            Sello(t);
    }

    /// <summary>Opening 01. Sting cues: whoosh 0.28, skull note 0.62, hat lands 1.35 (bounce 1.60), teeth 1.95 /
    /// 2.15 / 2.35, hat tip 2.45, letters 2.70 + 0.055 each, E7 strum 3.55, Am "ta-da" 3.80.</summary>
    private void Calavera(float t)
    {
        if (head != null)
        {
            float rise = OutBack(Seg(t, 0.30f, 0.90f), 1.4f);
            float squash = Mathf.Sin(Mathf.PI * Seg(t, 1.35f, 1.60f));
            float pop = Mathf.Sin(Mathf.PI * Seg(t, 3.80f, 4.10f));
            float s = (0.88f + 0.12f * rise) * (1f + 0.05f * pop);
            head.anchoredPosition = Base(head) + new Vector2(0f, -70f * (1f - rise));
            head.localScale = new Vector3(s * (1f + 0.03f * squash), s * (1f - 0.05f * squash), 1f);
            if (headGroup != null)
                headGroup.alpha = Seg(t, 0.30f, 0.55f);
        }

        if (hat != null)
        {
            float fall = Seg(t, 0.95f, 1.35f);
            float bounce = Seg(t, 1.35f, 1.60f);
            float tip = OutCubic(Seg(t, 2.45f, 2.65f)) * (1f - InOutQuad(Seg(t, 2.80f, 3.05f)));
            float y = 700f * (1f - fall * fall) + 22f * 4f * bounce * (1f - bounce) + 26f * tip;
            hat.anchoredPosition = Base(hat) + new Vector2(0f, y);
            hat.localEulerAngles = new Vector3(0f, 0f, 9f * tip);
            SetAlpha(hat, t >= 0.95f ? 1f : 0f);
        }

        if (jaw != null)
        {
            float open = 0f;
            float[] chatter = { 1.80f, 2.00f, 2.20f };   // each closes (teeth click) 0.15 s later
            for (int i = 0; i < chatter.Length; i++)
            {
                float u = (t - chatter[i]) / 0.15f;
                if (u > 0f && u < 1f)
                    open = u < 0.53f ? OutCubic(u / 0.53f) : 1f - InQuad((u - 0.53f) / 0.47f);
            }
            jaw.anchoredPosition = Base(jaw) + new Vector2(0f, -9f * open);
        }

        for (int i = 0; letters != null && i < letters.Length; i++)
        {
            RectTransform l = letters[i];
            if (l == null) continue;
            float start = 2.70f + 0.055f * i;
            float p = OutBack(Seg(t, start, start + 0.28f), 1.7f);
            l.anchoredPosition = Base(l) + new Vector2(0f, 55f * (1f - p));
            SetAlpha(l, Seg(t, start, start + 0.10f));
        }
    }

    /// <summary>Opening 02. Sting cues: whoosh 0.28-1.03 (ring), stamp 1.30, letters 1.55 + 0.055 each, skulls
    /// 2.55 / 2.80, E7 strum 3.10, Am "ta-da" 3.35.</summary>
    private void Sello(float t)
    {
        if (badge != null)
        {
            float shake = Seg(t, 1.30f, 1.60f);
            Vector2 offset = Vector2.zero;
            if (shake > 0f && shake < 1f)
            {
                float amp = 10f * (1f - shake) * (1f - shake);
                offset = new Vector2(Mathf.Sin(t * 95f), Mathf.Cos(t * 120f)) * amp;
            }
            float pulse = 1f + 0.03f * Mathf.Sin(Mathf.PI * Seg(t, 3.35f, 3.65f));
            badge.anchoredPosition = Base(badge) + offset;
            badge.localScale = new Vector3(pulse, pulse, 1f);
        }

        if (ring != null)
        {
            float p = OutCubic(Seg(t, 0.30f, 1.05f));
            float s = 0.35f + 0.65f * p;
            ring.localScale = new Vector3(s, s, 1f);
            ring.localEulerAngles = new Vector3(0f, 0f, -200f * (1f - p));
            SetAlpha(ring, Seg(t, 0.30f, 0.55f));
        }

        if (medallion != null)
        {
            float p = Seg(t, 1.05f, 1.30f);
            float settle = 1f - 0.03f * Mathf.Sin(Mathf.PI * Seg(t, 1.30f, 1.50f));
            float s = (1.8f - 0.8f * p * p) * settle;
            medallion.localScale = new Vector3(s, s, 1f);
            SetAlpha(medallion, Seg(t, 1.05f, 1.18f));
        }

        PopSkull(skullLeft, t, 2.55f);
        PopSkull(skullRight, t, 2.80f);

        for (int i = 0; letters != null && i < letters.Length; i++)
        {
            RectTransform l = letters[i];
            if (l == null) continue;
            float start = 1.55f + 0.055f * i;
            float s = OutBack(Seg(t, start, start + 0.22f), 2.2f);
            l.localScale = new Vector3(s, s, 1f);
            SetAlpha(l, Seg(t, start, start + 0.06f));
        }
    }

    private static void PopSkull(RectTransform skull, float t, float start)
    {
        if (skull == null)
            return;
        float p = Seg(t, start, start + 0.30f);
        float s = OutBack(p, 2.5f);
        skull.localScale = new Vector3(s, s, 1f);
        skull.localEulerAngles = new Vector3(0f, 0f, 14f * Mathf.Sin(p * Mathf.PI * 2f) * (1f - p));
        SetAlpha(skull, p > 0f ? 1f : 0f);
    }

    private static void SetAlpha(RectTransform rt, float alpha)
    {
        Graphic g = rt.GetComponent<Graphic>();
        if (g == null)
            return;
        Color c = g.color;
        if (!Mathf.Approximately(c.a, alpha))
        {
            c.a = alpha;
            g.color = c;
        }
    }

    // ----------------------------------------------------------------------------------------------------- easing

    private static float Seg(float t, float a, float b)
    {
        return Mathf.Clamp01((t - a) / (b - a));
    }

    private static float OutBack(float x, float s)
    {
        float y = x - 1f;
        return 1f + (s + 1f) * y * y * y + s * y * y;
    }

    private static float OutCubic(float x)
    {
        float y = 1f - x;
        return 1f - y * y * y;
    }

    private static float InQuad(float x)
    {
        return x * x;
    }

    private static float InOutQuad(float x)
    {
        return x < 0.5f ? 2f * x * x : 1f - 2f * (1f - x) * (1f - x);
    }
}
