#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Experimental.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// (2026-12-24 #EDIT-BLACK1) The black fade screens (the openings, the main menu and the story screens) are not drawn while you
/// edit, neither in the Scene view nor in the Game view, and a click goes through them. Edit Mode Black Screens, in the settings, shows them again. In Play and in builds
/// they are always there. Nothing is written in the scene: the "do not draw" flags used here are never saved.
/// </summary>
[InitializeOnLoad]
static class EditModeBlackScreens
{
    static readonly string[] Names = { "Fade Screen" };

    static EditModeBlackScreens()
    {
        EditorSceneManager.sceneOpened += (scene, mode) => Apply();
        PrefabStage.prefabStageOpened += stage => Apply();   // a prefab opened by itself
        EditorApplication.hierarchyChanged += Apply;
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredEditMode) Apply();
            else if (state == PlayModeStateChange.ExitingEditMode) Set(false);
        };
        OkiSettings.EditorSettingsChanged += Apply;
        EditorApplication.delayCall += Apply;
    }

    public static void Apply()
    {
        if (!EditorApplication.isPlayingOrWillChangePlaymode)
            Set(OkiSettings.Current.editModeBlackScreens == OkiSettings.BlackScreensMode.Hidden);
    }

    static void Set(bool hide)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
            SetIn(SceneManager.GetSceneAt(i), hide);
        PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage != null)
            SetIn(stage.scene, hide);
    }

    static void SetIn(Scene scene, bool hide)
    {
        if (!scene.IsValid() || !scene.isLoaded) return;
        SceneVisibilityManager eye = SceneVisibilityManager.instance;
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Image image in root.GetComponentsInChildren<Image>(true))
                if (IsBlackScreen(image.gameObject))
                {
                    image.canvasRenderer.cull = hide;
                    Pick(eye, image.gameObject, hide);
                }
    }

    static bool IsBlackScreen(GameObject go)
    {
        foreach (string name in Names)
            if (go.name.StartsWith(name)) return true;
        return false;
    }

    static void Pick(SceneVisibilityManager eye, GameObject go, bool hide)
    {
        if (eye.IsPickingDisabled(go, false) == hide) return;
        if (hide) eye.DisablePicking(go, false);
        else eye.EnablePicking(go, false);
    }
}
#endif
