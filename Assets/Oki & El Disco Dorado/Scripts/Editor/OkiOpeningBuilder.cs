using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// (Rev-2026-12-05 #OKI-OPEN1) Builds the two studio openings (Opening 01 = dark logo "Calavera", Opening 02 = round
/// badge "Sello") from the logo layer sheets, and puts them first in Build Settings (Opening 01 at index 0, so the game
/// starts with it: it draws Opening 01 or 02 at random, #OKI-OPEN2; both load Main Menu). Batch mode only, on purpose
/// not on the Tools menu:
///   Unity.exe -batchmode -quit -projectPath ... -executeMethod OkiOpeningBuilder.Build
/// Re-running it rebuilds both scenes from scratch (any hand edit in them is lost).
///
/// The layer sheets were cut from Leo's two logo pictures (Los Manny Calavera Logo - 01 / 02, kept untouched next to
/// them): every pixel of a layer is the picture's own pixel, only made transparent around it; put back at their
/// positions on the logo's background colour they rebuild the picture (largest difference 9/255, the JPG's background
/// grain). The tables below say where each layer sits in the 1024 x 1024 picture and in its sheet.
/// </summary>
public static class OkiOpeningBuilder
{
    const string Root = "Assets/Oki & El Disco Dorado/";
    const string UiFolder = Root + "UI/Opening/";
    const string Opening01Path = Root + "Scenes/00 - Opening 01.unity";
    const string Opening02Path = Root + "Scenes/01 - Opening 02.unity";
    const string Sheet01 = UiFolder + "Los Manny Calavera Logo Layers - 01.png";
    const string Sheet02 = UiFolder + "Los Manny Calavera Logo Layers - 02.png";
    const string Logo01 = UiFolder + "Los Manny Calavera Logo - 01.jpg";
    const string Logo02 = UiFolder + "Los Manny Calavera Logo - 02.jpg";
    const string Sting01 = Root + "Music/OST Los Manny Calavera Opening - 01.wav";
    const string Sting02 = Root + "Music/OST Los Manny Calavera Opening - 02.wav";

    // The logos' background colours (mean of their borders).
    static readonly Color Bg01 = new Color32(32, 41, 44, 255);
    static readonly Color Bg02 = new Color32(242, 241, 230, 255);

    // Size of the 1024 logo square on the 1920 x 1080 reference screen (the canvas scales with the screen height).
    const float Scale01 = 1.1f;
    const float Scale02 = 0.95f;

    struct Layer
    {
        public string name; public int x, y, w, h, ax, ay;
        public Layer(string n, int x, int y, int w, int h, int ax, int ay)
        { name = n; this.x = x; this.y = y; this.w = w; this.h = h; this.ax = ax; this.ay = ay; }
    }

    // Logo 01: name, x, y, w, h in the 1024 x 1024 picture (top-left origin), ax, ay in the layer sheet (top-left origin).
    static readonly Layer[] Layers01 =
    {
        new Layer("Hat", 295, 220, 434, 238, 4, 4),
        new Layer("Skull", 374, 369, 276, 232, 442, 4),
        new Layer("Jaw", 408, 550, 208, 134, 722, 4),
        new Layer("Letter 01 L", 187, 700, 43, 102, 493, 246),
        new Layer("Letter 02 O", 219, 698, 48, 105, 52, 246),
        new Layer("Letter 03 S", 260, 700, 37, 102, 540, 246),
        new Layer("Letter 04 M", 304, 698, 65, 104, 209, 246),
        new Layer("Letter 05 A", 363, 698, 45, 104, 278, 246),
        new Layer("Letter 06 N", 403, 697, 44, 105, 104, 246),
        new Layer("Letter 07 N", 443, 696, 46, 106, 934, 4),
        new Layer("Letter 08 Y", 484, 700, 45, 102, 581, 246),
        new Layer("Letter 09 C", 532, 700, 49, 102, 630, 246),
        new Layer("Letter 10 A", 564, 698, 53, 105, 152, 246),
        new Layer("Letter 11 L", 611, 700, 36, 102, 683, 246),
        new Layer("Letter 12 A", 634, 698, 54, 104, 327, 246),
        new Layer("Letter 13 V", 677, 700, 44, 106, 4, 246),
        new Layer("Letter 14 E", 709, 700, 44, 102, 723, 246),
        new Layer("Letter 15 R", 745, 698, 46, 104, 385, 246),
        new Layer("Letter 16 A", 783, 698, 54, 104, 435, 246),
    };

    // Logo 02: same columns.
    static readonly Layer[] Layers02 =
    {
        new Layer("Ring", 29, 26, 966, 969, 4, 4),
        new Layer("Medallion", 185, 173, 655, 672, 4, 977),
        new Layer("Skull Left", 78, 442, 107, 135, 663, 977),
        new Layer("Skull Right", 840, 442, 107, 135, 774, 977),
        new Layer("Letter 01 L", 96, 366, 114, 69, 467, 1773),
        new Layer("Letter 02 O", 118, 293, 109, 89, 354, 1773),
        new Layer("Letter 03 S", 149, 236, 106, 105, 818, 1653),
        new Layer("Letter 04 M", 202, 156, 121, 128, 885, 977),
        new Layer("Letter 05 A", 279, 125, 93, 112, 371, 1653),
        new Layer("Letter 06 N", 328, 93, 96, 116, 4, 1653),
        new Layer("Letter 07 N", 397, 77, 88, 113, 279, 1653),
        new Layer("Letter 08 Y", 464, 73, 76, 106, 738, 1653),
        new Layer("Letter 09 C", 547, 81, 75, 107, 659, 1653),
        new Layer("Letter 10 A", 594, 95, 80, 111, 468, 1653),
        new Layer("Letter 11 L", 647, 114, 73, 114, 104, 1653),
        new Layer("Letter 12 A", 686, 147, 94, 114, 181, 1653),
        new Layer("Letter 13 V", 732, 175, 103, 108, 552, 1653),
        new Layer("Letter 14 E", 758, 224, 112, 104, 120, 1773),
        new Layer("Letter 15 R", 786, 271, 112, 105, 4, 1773),
        new Layer("Letter 16 A", 809, 345, 114, 91, 236, 1773),
    };

    public static void Build()
    {
        AssetDatabase.Refresh();
        ImportSingleSprite(Logo01);
        ImportSingleSprite(Logo02);
        ImportSheet(Sheet01, Layers01);
        ImportSheet(Sheet02, Layers02);
        ImportSting(Sting01);
        ImportSting(Sting02);

        BuildOpening01();
        BuildOpening02();
        PutFirstInBuildSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("[OkiOpeningBuilder] Done: Opening 01 and Opening 02 built, Opening 01 is scene 0 in Build Settings.");
    }

    // ------------------------------------------------------------------------------------------------- import

    static void ImportSingleSprite(string path)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;   // no compression on game art
        ti.maxTextureSize = 2048;
        ti.filterMode = FilterMode.Bilinear;
        ti.spritePixelsPerUnit = 100;
        ti.SaveAndReimport();
    }

    static void ImportSheet(string path, Layer[] layers)
    {
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        int height = PngHeight(path);
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed;   // no compression on game art
        ti.maxTextureSize = 2048;
        ti.filterMode = FilterMode.Bilinear;
        ti.spritePixelsPerUnit = 100;
        ti.isReadable = false;
        ti.spritesheet = layers.Select(l => new SpriteMetaData
        {
            name = l.name,
            rect = new Rect(l.ax, height - l.ay - l.h, l.w, l.h),
            alignment = (int)SpriteAlignment.Center,
            pivot = new Vector2(0.5f, 0.5f),
        }).ToArray();
        ti.SaveAndReimport();
    }

    /// <summary>Height of a PNG from its header (Unity 2020 has no public call for the source size).</summary>
    static int PngHeight(string path)
    {
        byte[] head = new byte[24];
        using (FileStream f = File.OpenRead(path))
            f.Read(head, 0, 24);
        return (head[20] << 24) | (head[21] << 16) | (head[22] << 8) | head[23];
    }

    static void ImportSting(string path)
    {
        var ai = (AudioImporter)AssetImporter.GetAtPath(path);
        ai.forceToMono = false;
        ai.loadInBackground = false;
        ai.preloadAudioData = true;
        AudioImporterSampleSettings s = ai.defaultSampleSettings;
        s.loadType = AudioClipLoadType.DecompressOnLoad;
        s.compressionFormat = AudioCompressionFormat.Vorbis;
        s.quality = 1f;
        ai.defaultSampleSettings = s;
        ai.SaveAndReimport();
    }

    static Sprite SpriteNamed(string sheet, string name)
    {
        Sprite s = AssetDatabase.LoadAllAssetsAtPath(sheet).OfType<Sprite>().FirstOrDefault(x => x.name == name);
        if (s == null)
            throw new System.Exception("[OkiOpeningBuilder] No sprite '" + name + "' in " + sheet);
        return s;
    }

    // ------------------------------------------------------------------------------------------------- scenes

    static void BuildOpening01()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        OkiOpening op = MakeShell(Bg01, Sting01, out RectTransform logo, out Image fade);
        op.style = OkiOpening.OpeningStyle.Calavera;
        op.randomOpenings = new[] { "00 - Opening 01", "01 - Opening 02" };   // scene 0 draws which opening this launch shows (#OKI-OPEN2)
        logo.localScale = new Vector3(Scale01, Scale01, 1f);

        RectTransform head = Frame("Head", logo);
        op.head = head;
        op.headGroup = head.gameObject.AddComponent<CanvasGroup>();
        op.headGroup.blocksRaycasts = false;
        op.headGroup.interactable = false;
        Place(Sheet01, Layers01, "Skull", head, new Vector2(0.5f, 0.5f));
        op.jaw = Place(Sheet01, Layers01, "Jaw", head, new Vector2(0.5f, 1f));
        op.hat = Place(Sheet01, Layers01, "Hat", head, new Vector2(0.5f, 0f));

        RectTransform letters = Frame("Letters", logo);
        op.letters = Layers01.Where(l => l.name.StartsWith("Letter "))
            .Select(l => Place(Sheet01, Layers01, l.name, letters, new Vector2(0.5f, 0f))).ToArray();

        op.fadeScreen = fade;
        EditorSceneManager.SaveScene(scene, Opening01Path);
    }

    static void BuildOpening02()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        OkiOpening op = MakeShell(Bg02, Sting02, out RectTransform logo, out Image fade);
        op.style = OkiOpening.OpeningStyle.Sello;
        logo.localScale = new Vector3(Scale02, Scale02, 1f);

        RectTransform badge = Frame("Badge", logo);
        op.badge = badge;
        // Ring and medallion turn / scale around the badge's centre (511.5, 510 and 512, 508.5 in the picture).
        op.ring = Place(Sheet02, Layers02, "Ring", badge, PivotAt(Layers02, "Ring", 511.5f, 510f));
        op.medallion = Place(Sheet02, Layers02, "Medallion", badge, PivotAt(Layers02, "Medallion", 512f, 508.5f));
        op.skullLeft = Place(Sheet02, Layers02, "Skull Left", badge, new Vector2(0.5f, 0.5f));
        op.skullRight = Place(Sheet02, Layers02, "Skull Right", badge, new Vector2(0.5f, 0.5f));

        RectTransform letters = Frame("Letters", badge);
        op.letters = Layers02.Where(l => l.name.StartsWith("Letter "))
            .Select(l => Place(Sheet02, Layers02, l.name, letters, new Vector2(0.5f, 0.5f))).ToArray();

        op.fadeScreen = fade;
        EditorSceneManager.SaveScene(scene, Opening02Path);
    }

    /// <summary>Camera (with the AudioListener), the opening object with its sting, and the canvas with the
    /// background colour, the 1024 logo frame and the fade screen on top.</summary>
    static OkiOpening MakeShell(Color bg, string stingPath, out RectTransform logo, out Image fade)
    {
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.cullingMask = 0;                 // the canvas is Screen Space - Overlay: the camera only clears
        cam.orthographic = true;
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        camGo.AddComponent<AudioListener>();

        var opGo = new GameObject("Opening");
        OkiOpening op = opGo.AddComponent<OkiOpening>();
        AudioSource sting = opGo.AddComponent<AudioSource>();
        sting.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(stingPath);
        sting.playOnAwake = false;
        sting.loop = false;
        sting.spatialBlend = 0f;
        op.sting = sting;

        var canvasGo = new GameObject("Opening Canvas", typeof(RectTransform));
        canvasGo.layer = 5;
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;      // sized by the screen height: the whole logo fits on any width

        Image back = FullScreen("Background", canvasGo.transform, bg);
        back.raycastTarget = false;

        logo = Frame("Logo", (RectTransform)canvasGo.transform);

        fade = FullScreen("Fade Screen", canvasGo.transform, new Color(0f, 0f, 0f, 0f));   // OkiOpening makes it black on Awake
        fade.raycastTarget = false;
        return op;
    }

    static Image FullScreen(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image img = go.AddComponent<Image>();
        img.color = color;
        return img;
    }

    /// <summary>An empty 1024 x 1024 frame centred on its parent: children are placed in picture pixels.</summary>
    static RectTransform Frame(string name, RectTransform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1024f, 1024f);
        rt.anchoredPosition = Vector2.zero;
        return rt;
    }

    static Vector2 PivotAt(Layer[] layers, string name, float px, float py)
    {
        Layer l = layers.First(x => x.name == name);
        return new Vector2((px - l.x) / l.w, 1f - (py - l.y) / l.h);
    }

    /// <summary>The layer at its exact place in the picture, at 1:1 in the frame, turning / scaling around pivot.</summary>
    static RectTransform Place(string sheet, Layer[] layers, string name, RectTransform frame, Vector2 pivot)
    {
        Layer l = layers.First(x => x.name == name);
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(frame, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = pivot;
        rt.sizeDelta = new Vector2(l.w, l.h);
        float pivotX = l.x + pivot.x * l.w;              // picture pixels, top-left origin
        float pivotYTop = l.y + (1f - pivot.y) * l.h;
        rt.anchoredPosition = new Vector2(pivotX - 512f, 512f - pivotYTop);
        Image img = go.AddComponent<Image>();
        img.sprite = SpriteNamed(sheet, name);
        img.raycastTarget = false;
        return rt;
    }

    static void PutFirstInBuildSettings()
    {
        var list = EditorBuildSettings.scenes.Where(s => s.path != Opening01Path && s.path != Opening02Path).ToList();
        list.Insert(0, new EditorBuildSettingsScene(Opening02Path, true));
        list.Insert(0, new EditorBuildSettingsScene(Opening01Path, true));
        EditorBuildSettings.scenes = list.ToArray();
    }

    // ------------------------------------------------------------------------------------------------- check

    /// <summary>Check only (batch mode): renders both openings at a list of times into PNGs in the folder given by
    /// the OKI_OPENING_FRAMES environment variable. The scenes are not saved.</summary>
    public static void CaptureFrames()
    {
        string folder = System.Environment.GetEnvironmentVariable("OKI_OPENING_FRAMES");
        if (string.IsNullOrEmpty(folder))
            throw new System.Exception("Set OKI_OPENING_FRAMES to an output folder.");
        Directory.CreateDirectory(folder);
        float[] times = { 0.2f, 0.5f, 0.75f, 1.0f, 1.2f, 1.32f, 1.47f, 1.88f, 2.1f, 2.6f, 2.8f, 3.0f, 3.3f, 3.9f, 5f };
        foreach (string path in new[] { Opening01Path, Opening02Path })
        {
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            OkiOpening op = Object.FindObjectOfType<OkiOpening>();
            Canvas canvas = Object.FindObjectOfType<Canvas>();
            Camera cam = Camera.main;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 5f;
            cam.cullingMask = 1 << 5;
            var rt = new RenderTexture(960, 540, 24);
            cam.targetTexture = rt;
            string tag = Path.GetFileNameWithoutExtension(path);
            foreach (float t in times.Concat(new[] { -1f }))
            {
                op.ApplyPose(t < 0f ? 5f : t);
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(960, 540, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
                tex.Apply();
                string file = t < 0f ? tag + " rest.png" : tag + " t" + t.ToString("0.00") + ".png";
                File.WriteAllBytes(Path.Combine(folder, file), tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }
            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
        }
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Debug.Log("[OkiOpeningBuilder] Frames written to " + folder);
    }
}
