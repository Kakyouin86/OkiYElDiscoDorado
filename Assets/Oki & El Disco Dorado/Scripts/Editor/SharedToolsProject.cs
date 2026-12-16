#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/*
 *  SharedToolsProject.cs (Oki & El Disco Dorado)
 *
 *  The per-game part of the shared Editor tools. The shared tools call SharedToolsProject.X and never name a game's
 *  own classes, so the tool files stay identical in every project that has them; whatever has to differ lives here.
 *  Oki only has the members its shared tools use. (Rev-2026-12-02 #OKI-TOOLS1, Docs/Revision-Oki-Audit-2026-12-01.md
 *  section 13)
 */
public static class SharedToolsProject
{
    // ── Identity ─────────────────────────────────────────────────────────────────────────────
    /// <summary>EditorPrefs key prefix of the shared tools (Tools ▸ Checkers toggles, Missing Reference cache).</summary>
    public const string PrefsPrefix = "Oki.";

    // ── Tools menu placement ─────────────────────────────────────────────────────────────────
    // The tool windows in alphabetical order, always, on one shared numbering (each game shows only its own items).
    // Oki's: 125 Asset Renamer · 128 Create Animated Effect Object · 129 Find Asset References ·
    // 131 Missing Scripts Cleaner · 132 Sorting Layer Checker · 133 Sprite Sheet Slicer · 134 Trailer Tools ·
    // 135 Unused Asset Analyzer. The windows carry their number in the shared file; these are the two it reads from here.
    public const int SpriteSheetSlicerMenuPriority = 133;
    /// <summary>Tools ▸ Trailer Tools (GameTrailerTools).</summary>
    public const int TrailerMenuPriority = 134;
    /// <summary>(Rev-2026-12-11 #TOOLS-SYNC2) Tools ▸ Diagnostics (GameDiagnosticsMenu); Diagnostics Settings is the next
    /// number. This game: the top of Tools, above the Checkers block.</summary>
    public const int DiagnosticsMenuPriority = -2;
    // ── Tools ▸ Build (BuildAllPlatformsTools, Rev-2026-12-13 #BUILD-ALL1 / #BUILD-ALL2) ────────────────────────
    /// <summary>Tools ▸ Build items: their own section at the end of Tools (2000). Every item opens the Build window first.</summary>
    // (#BUILD-ALL6) Leo: "yo creo que los build deben tener su PROPIA SECCION separadas por barra, en todos los proyectos".
    // 2000 = the last section of Tools, after the line Unity draws when two neighbours differ by more than 10 (items with no
    // number, e.g. plugins, sit at 1000). Same number in every project.
    public const int BuildMenuPriority = 2000;
    public const string BuildMenuAll = "Tools/Build: All Platforms (Windows, Mac, Linux, Web)";
    public const string BuildMenuWindows = "Tools/Build: for Windows";
    public const string BuildMenuMac = "Tools/Build: for Mac";
    public const string BuildMenuLinux = "Tools/Build: for Linux";
    public const string BuildMenuWeb = "Tools/Build: for Web (WebGL)";
    /// <summary>The Build window's default Name ("" = Player Settings ▸ Product Name): "Oki Y El Disco Dorado v1.0 (Windows).zip". The
    /// window remembers what was typed last; its Defaults button goes back to this and Player Settings ▸ Version.</summary>
    public const string BuildFileName = "Oki Y El Disco Dorado";
    /// <summary>Default output folder, under the project (git ignores Builds/).</summary>
    public const string BuildOutputFolder = "Builds";
    /// <summary>Spanish of the Mac readme that goes in the Mac build: voseo, like the game's Spanish.</summary>
    public const bool BuildReadmeVoseo = true;
    /// <summary>Extra line at the top of the Build window ("" = none).</summary>
    public const string BuildNote = "";
    /// <summary>The scenes of the build; null = the enabled scenes of Build Settings (as File ▸ Build).</summary>
    public static string[] BuildScenes() { return null; }
    /// <summary>Runs once before the first platform; false = do not build. This game: nothing to set.</summary>
    public static bool BeforeBuilds() { return true; }
    /// <summary>Runs once after the last platform (also when a build failed). This game: nothing to put back.</summary>
    public static void AfterBuilds() { }

    // ── Trailer Tools (GameTrailerTools) ─────────────────────────────────────────────────────
    /// <summary>Drift Speed in world units per second. Oki's gameplay cameras are about 10 units tall (orthographic
    /// size 5), so the wide range other games use (1-300) would cross the screen in a fraction of a second.</summary>
    public const float TrailerDriftSpeedDefault = 0.5f;
    public const float TrailerDriftSpeedMin = 0.05f;
    public const float TrailerDriftSpeedMax = 10f;
    /// <summary>The Trailer Tools asset: Tools ▸ Trailer Tools selects it (creating it the first time).
    /// Editor folder: an editor-only asset, never in a build.</summary>
    public const string TrailerToolsAssetPath = "Assets/Oki & El Disco Dorado/Scripts/Editor/Trailer Tools.asset";

    /// <summary>HUD HiddenAllUI: in-world UI that is not a Canvas. Oki: none (Adventure Creator's menus,
    /// hotspot labels and subtitles are screen UI, hidden by SetTrailerScreenUiHidden).</summary>
    public static void CollectTrailerWorldUi(System.Collections.Generic.List<Behaviour> into) { }

    /// <summary>
    /// HUD hidden: Adventure Creator draws its own menus (hotspot labels, subtitles, inventory...) and its
    /// cursor itself, without a Canvas, so the tool's Canvas pass does not see them. While hidden, AC's menu and cursor
    /// systems are switched off (the same switch as the "Engine: Manage systems" Action), re-applied every frame in case
    /// an ActionList turns them back on. On restore each one goes back to what it was before, and only if it is still
    /// off. Side effect while hidden: AC menus also take no clicks (they are not updated). AC keeps those two flags in
    /// its save data, so the two systems are put back for the length of every save (OnBeforeSaving ->
    /// OnFinishSaving / OnFailSaving: the scenes' Autosave actions included) and hidden again on the next frame after it.
    /// </summary>
    public static void SetTrailerScreenUiHidden(bool hidden)
    {
        if (!hidden && !trailerAcHidden)
            return; // the normal case, every frame: nothing to put back
        if (hidden && trailerSaving)
            return; // a save is being written: the flags stay as the game has them
        HookTrailerSaveEvents();
        AC.StateHandler handler = AC.KickStarter.stateHandler;
        if (handler == null || TrailerMenuIsOff == null || TrailerCursorIsOff == null)
        {
            trailerAcHidden = false;
            return;
        }
        if (hidden)
        {
            if (!trailerAcHidden)
            {
                trailerMenusWereOff = (bool)TrailerMenuIsOff.GetValue(handler);
                trailerCursorWasOff = (bool)TrailerCursorIsOff.GetValue(handler);
                trailerAcHidden = true;
            }
            handler.SetMenuSystem(false);
            handler.SetCursorSystem(false);
            return;
        }
        if (!trailerMenusWereOff && (bool)TrailerMenuIsOff.GetValue(handler))
            handler.SetMenuSystem(true);
        if (!trailerCursorWasOff && (bool)TrailerCursorIsOff.GetValue(handler))
            handler.SetCursorSystem(true);
        trailerAcHidden = false;
    }

    private static bool trailerAcHidden, trailerMenusWereOff, trailerCursorWasOff;
    // AC writes menuIsOff / cursorIsOff into every save file (StateHandler -> MainData): a save made while the HUD is hidden
    // (a scene's Autosave action) would come back with no menus and no cursor. The hide is lifted from OnBeforeSaving until the
    // save is written (AC takes its screenshot at the end of the frame, so the data is gathered a frame later) or fails.
    private static bool trailerSaving, trailerSaveHooked;
    private static void HookTrailerSaveEvents()
    {
        if (trailerSaveHooked) return;
        trailerSaveHooked = true;
        AC.EventManager.OnBeforeSaving += TrailerOnBeforeSaving;
        AC.EventManager.OnFinishSaving += TrailerOnFinishSaving;
        AC.EventManager.OnFailSaving += TrailerOnFailSaving;
    }
    private static void TrailerOnBeforeSaving(int saveID)
    {
        if (!trailerAcHidden) return;
        trailerSaving = true;
        SetTrailerScreenUiHidden(false);
    }
    private static void TrailerOnFinishSaving(AC.SaveFile saveFile) { trailerSaving = false; }
    private static void TrailerOnFailSaving(int saveID) { trailerSaving = false; }
    // AC 1.74 has no public getter for these two flags (StateHandler.menuIsOff / cursorIsOff, protected).
    private static readonly System.Reflection.FieldInfo TrailerMenuIsOff =
        typeof(AC.StateHandler).GetField("menuIsOff", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
    private static readonly System.Reflection.FieldInfo TrailerCursorIsOff =
        typeof(AC.StateHandler).GetField("cursorIsOff", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

    // ── Hierarchy colours (HierarchyColorDrawer) ─────────────────────────────────────────────
    /// <summary>Where HierarchyColorDrawer keeps its colour data asset (Editor folder: never in a build).</summary>
    public const string HierarchyColorDataPath = "Assets/Oki & El Disco Dorado/Scripts/Editor/HierarchyColorData.asset";

    // ── Guards ───────────────────────────────────────────────────────────────────────────────
    /// <summary>
    /// True (and a warning in the Console) while the Editor is in Play mode or entering it: the tools that write
    /// assets or scenes never run in Play. <paramref name="toolName"/> is the tool's log prefix, e.g. "[Slicer]".
    /// </summary>
    public static bool RefuseInPlayMode(string toolName)
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode)
            return false;
        Debug.LogWarning(toolName + " Leave Play mode first: this tool never runs in Play.");
        return true;
    }

    /// <summary>
    /// True when <paramref name="prefabPath"/> is open in Prefab Mode with unsaved changes (Missing Scripts Cleaner):
    /// the tool writes that prefab on disk and one of the two versions would be lost. Unity 2020.3 keeps Prefab Mode
    /// under UnityEditor.Experimental.SceneManagement (Unity 2021.2 and later use UnityEditor.SceneManagement).
    /// </summary>
    public static bool RefuseIfPrefabOpenAndDirty(string prefabPath, string toolName)
    {
        var stage = UnityEditor.Experimental.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage();
        if (stage == null || string.IsNullOrEmpty(prefabPath))
            return false;
        if (stage.assetPath != prefabPath || !stage.scene.isDirty)
            return false;
        string message = prefabPath + " is open in Prefab Mode with unsaved changes. Save or discard them (or close "
            + "the prefab) first: this tool writes that prefab on disk and one of the two versions would be lost.";
        Debug.LogError(toolName + " " + message);
        if (!Application.isBatchMode)
            EditorUtility.DisplayDialog(toolName.Trim('[', ']'), message, "OK");
        return true;
    }

    /// <summary>
    /// Paths the checkers skip (Missing Reference / Missing Script / Animation / Sprite checkers, Scene Defaults
    /// prefab sweep, Unused Asset Analyzer). Oki: third-party code and its demo content, and the packages. Adventure
    /// Creator's own folder is skipped; the game's AC managers, ActionLists and scenes live under
    /// Assets/Oki & El Disco Dorado, so they are still checked.
    /// </summary>
    public static bool ShouldSkip(string path)
    {
        if (string.IsNullOrEmpty(path)) return false;
        for (int i = 0; i < SkipList.Length; i++)
            if (path.Contains(SkipList[i]))
                return true;
        return false;
    }

    private static readonly string[] SkipList =
    {
        "Assets/AdventureCreator/",
        "/DOTween/",               // third-party tweening (its modules live in Assets/Oki & El Disco Dorado/DOTween)
        "/TextMesh Pro/",
        "(Not Used)",              // "Resources (Not Used)" and any file or folder kept but unused
        "/Plugins/",
        "/PackageCache/",
        "Packages/",
    };

    // ── Hooks ────────────────────────────────────────────────────────────────────────────────
    /// <summary>PlayModeRunSettings: around the Play-mode checkers. Oki: nothing to wait for.</summary>
    public static void BeforePlayModeCheckers() { }
    public static void AfterPlayModeCheckers() { }

    /// <summary>
    /// SettingsResetDefaultsHeader: ScriptableObject types that are CONTENT, not settings, so they get no
    /// "Restore Defaults" button. Oki: none (its only own ScriptableObject is GameDiagnosticsSettings, a settings
    /// asset; Adventure Creator's managers and ActionList assets are third-party and excluded by namespace).
    /// </summary>
    public static bool IsContentAsset(System.Type type) => false;

    /// <summary>(2026-12-16 #SOCIAL-LIVE1) SocialIconsPreview: the row of icons of the settings asset; null = hidden.</summary>
    public static SocialIconsSettings SocialIconsShown() => OkiSettings.SocialRow;
    /// <summary>SocialIconsPreview: start of the name of an icon that is never moved ("" = none).</summary>
    public const string SocialIconThatStays = "";
    /// <summary>SocialIconsPreview: the social icons of the open scenes (one object per icon).</summary>
    public static System.Collections.Generic.IEnumerable<UnityEngine.GameObject> SocialIcons()
    {
        foreach (MenuSocialLink icon in UnityEngine.Resources.FindObjectsOfTypeAll<MenuSocialLink>())
            if (icon.gameObject.scene.IsValid()) yield return icon.gameObject;
    }
}
#endif
