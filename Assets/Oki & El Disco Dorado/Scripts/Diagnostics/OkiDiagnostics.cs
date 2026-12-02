using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using AC;

/// <summary>
/// (Rev-2026-12-01 #OKI-DIAG1, Docs/Revision-Oki-Audit-2026-12-01.md section 9) [OkiDiag] lines: what Adventure Creator
/// is doing, next to the shared Unity-only [Diag] lines of GameDiagnostics (which this file does not replace).
///
/// <para>Creates itself when Play starts (no need to add it to a scene). Same switch as [Diag]: Tools ▸ Diagnostics
/// (GameDiagnosticsSettings.diagnosticsEnabled). Lines go to the Console, the Editor.log and, in a build, the Player.log
/// (Windows: %USERPROFILE%\AppData\LocalLow\&lt;company&gt;\&lt;product&gt;\Player.log; WebGL: the browser console).
/// Each line starts with [f&lt;frame&gt; t&lt;game time&gt; ut&lt;real time&gt;].</para>
///
/// <para>Logged: every ActionList that starts / ends / pauses / resumes (with the AC state and the systems that are off),
/// GameState changes, scene changes, AC input turned off / on (while off, every 2 s: which lists still run, which Action
/// they are on, and lists destroyed or disabled without finishing), cutscene skips, every left click in Normal state and
/// what the player does 0.5 s later, Hotspot interactions, inventory (add, remove, select, use, combine), variables changed
/// by Actions, conversations and the option chosen, speech lines, menus turned on / off and menu clicks, saving and
/// loading (and failures), language, camera switches, music.</para>
/// </summary>
public class OkiDiagnostics : MonoBehaviour
{
    private const string Prefix = "[OkiDiag] ";
    private const float HeartbeatInterval = 2f;

    private static OkiDiagnostics instance;
    private static FieldInfo inputIsOffField;

    private readonly HashSet<ActionList> trackedLists = new HashSet<ActionList>();
    private readonly Dictionary<ActionList, string> listNames = new Dictionary<ActionList, string>();

    private bool lastInputOff;
    private float inputOffSince = -1f;
    private float nextHeartbeat;
    private float clickFollowUpAt = -1f;

    private static bool On { get { return GameDiagnosticsSettings.Current.diagnosticsEnabled; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (!On || instance != null) return;

        inputIsOffField = typeof(StateHandler).GetField("inputIsOff", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        GameObject go = new GameObject("OkiDiagnostics");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<OkiDiagnostics>();
        Log("Started. Version " + Application.version + " | Unity " + Application.unityVersion + " | Editor " + Application.isEditor
            + " | " + Application.platform + " | language " + (Options.optionsData != null ? Options.optionsData.language.ToString() : "?")
            + " | scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        EventManager.OnBeginActionList += OnBeginActionList;
        EventManager.OnEndActionList += OnEndActionList;
        EventManager.OnPauseActionList += OnPauseActionList;
        EventManager.OnResumeActionList += OnResumeActionList;
        EventManager.OnSkipCutscene += OnSkipCutscene;
        EventManager.OnEnterGameState += OnEnterGameState;
        // Fully qualified name: AC also has a SceneManager class (error CS0104).
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        EventManager.OnBeforeChangeScene += OnBeforeChangeScene;
        EventManager.OnAfterChangeScene += OnAfterChangeScene;

        EventManager.OnHotspotInteract += OnHotspotInteract;
        EventManager.OnInventoryAdd += OnInventoryAdd;
        EventManager.OnInventoryRemove += OnInventoryRemove;
        EventManager.OnInventorySelect += OnInventorySelect;
        EventManager.OnInventoryDeselect += OnInventoryDeselect;
        EventManager.OnInventoryInteract += OnInventoryInteract;
        EventManager.OnInventoryCombine += OnInventoryCombine;
        EventManager.OnVariableChange += OnVariableChange;

        EventManager.OnStartConversation += OnStartConversation;
        EventManager.OnClickConversation += OnClickConversation;
        EventManager.OnEndConversation += OnEndConversation;
        EventManager.OnStartSpeech += OnStartSpeech;

        EventManager.OnMenuTurnOn += OnMenuTurnOn;
        EventManager.OnMenuTurnOff += OnMenuTurnOff;
        EventManager.OnMenuElementClick += OnMenuElementClick;

        EventManager.OnBeforeSaving += OnBeforeSaving;
        EventManager.OnFinishSaving += OnFinishSaving;
        EventManager.OnFailSaving += OnFailSaving;
        EventManager.OnBeforeLoading += OnBeforeLoading;
        EventManager.OnFinishLoading += OnFinishLoading;
        EventManager.OnFailLoading += OnFailLoading;

        EventManager.OnChangeLanguage += OnChangeLanguage;
        EventManager.OnSwitchCamera += OnSwitchCamera;
        EventManager.OnPlayMusic += OnPlayMusic;
        EventManager.OnStopMusic += OnStopMusic;
    }

    private void OnDisable()
    {
        EventManager.OnBeginActionList -= OnBeginActionList;
        EventManager.OnEndActionList -= OnEndActionList;
        EventManager.OnPauseActionList -= OnPauseActionList;
        EventManager.OnResumeActionList -= OnResumeActionList;
        EventManager.OnSkipCutscene -= OnSkipCutscene;
        EventManager.OnEnterGameState -= OnEnterGameState;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        EventManager.OnBeforeChangeScene -= OnBeforeChangeScene;
        EventManager.OnAfterChangeScene -= OnAfterChangeScene;

        EventManager.OnHotspotInteract -= OnHotspotInteract;
        EventManager.OnInventoryAdd -= OnInventoryAdd;
        EventManager.OnInventoryRemove -= OnInventoryRemove;
        EventManager.OnInventorySelect -= OnInventorySelect;
        EventManager.OnInventoryDeselect -= OnInventoryDeselect;
        EventManager.OnInventoryInteract -= OnInventoryInteract;
        EventManager.OnInventoryCombine -= OnInventoryCombine;
        EventManager.OnVariableChange -= OnVariableChange;

        EventManager.OnStartConversation -= OnStartConversation;
        EventManager.OnClickConversation -= OnClickConversation;
        EventManager.OnEndConversation -= OnEndConversation;
        EventManager.OnStartSpeech -= OnStartSpeech;

        EventManager.OnMenuTurnOn -= OnMenuTurnOn;
        EventManager.OnMenuTurnOff -= OnMenuTurnOff;
        EventManager.OnMenuElementClick -= OnMenuElementClick;

        EventManager.OnBeforeSaving -= OnBeforeSaving;
        EventManager.OnFinishSaving -= OnFinishSaving;
        EventManager.OnFailSaving -= OnFailSaving;
        EventManager.OnBeforeLoading -= OnBeforeLoading;
        EventManager.OnFinishLoading -= OnFinishLoading;
        EventManager.OnFailLoading -= OnFailLoading;

        EventManager.OnChangeLanguage -= OnChangeLanguage;
        EventManager.OnSwitchCamera -= OnSwitchCamera;
        EventManager.OnPlayMusic -= OnPlayMusic;
        EventManager.OnStopMusic -= OnStopMusic;
    }

    // ------------------------------------------------------------------ output

    private static void Log(string message)
    {
        if (!On) return; // the master switch silences it at once during Play
        Debug.Log(Prefix + "[f" + Time.frameCount + " t" + Time.time.ToString("F2") + " ut" + Time.unscaledTime.ToString("F2") + "] " + message);
    }

    private static string Pos(Transform t)
    {
        Vector3 p = t.position;
        return "(" + p.x.ToString("F2") + ", " + p.y.ToString("F2") + ")";
    }

    private static string NameOf(ActionList actionList, ActionListAsset asset)
    {
        if (asset != null) return "Asset '" + asset.name + "'";
        if (actionList != null) return "'" + actionList.gameObject.name + "' (" + actionList.gameObject.scene.name + ")";
        return "(null)";
    }

    private static string ItemName(InvItem item)
    {
        return item != null ? "'" + item.label + "' (ID " + item.id + ")" : "(none)";
    }

    private static string MenuName(AC.Menu menu)
    {
        return menu != null ? "'" + menu.title + "'" : "(null)";
    }

    // ------------------------------------------------------------------ AC state

    private static bool IsInputOff()
    {
        if (KickStarter.stateHandler == null || inputIsOffField == null) return false;
        return (bool)inputIsOffField.GetValue(KickStarter.stateHandler);
    }

    // Every AC system switch that is off (AC keeps them in protected fields of StateHandler).
    private static readonly string[] SystemFlagNames =
        { "cursorIsOff", "inputIsOff", "interactionIsOff", "draggablesIsOff", "menuIsOff", "movementIsOff", "cameraIsOff", "triggerIsOff", "playerIsOff" };
    private static FieldInfo[] systemFlags;

    private static string SystemsOff()
    {
        if (KickStarter.stateHandler == null) return "?";
        if (systemFlags == null)
        {
            systemFlags = new FieldInfo[SystemFlagNames.Length];
            for (int i = 0; i < SystemFlagNames.Length; i++)
                systemFlags[i] = typeof(StateHandler).GetField(SystemFlagNames[i], BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < systemFlags.Length; i++)
        {
            if (systemFlags[i] != null && systemFlags[i].FieldType == typeof(bool) && (bool)systemFlags[i].GetValue(KickStarter.stateHandler))
                sb.Append(sb.Length == 0 ? "" : ",").Append(SystemFlagNames[i].Replace("IsOff", ""));
        }
        return sb.Length == 0 ? "none" : sb.ToString();
    }

    private static string StateSummary()
    {
        string state = KickStarter.stateHandler != null ? KickStarter.stateHandler.gameState.ToString() : "?";
        return "state=" + state + " inputOff=" + IsInputOff() + " timeScale=" + Time.timeScale + " systemsOff=" + SystemsOff();
    }

    private static string PlayerSummary()
    {
        Player player = KickStarter.player;
        if (player == null) return "player none";
        return "player " + player.name + " " + Pos(player.transform) + " charState " + player.charState;
    }

    // Every AC Player object in the scene, and which one is KickStarter.player.
    private static string PlayersReport()
    {
        Player[] all = FindObjectsOfType<Player>();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < all.Length; i++)
        {
            Player p = all[i];
            sb.Append(i == 0 ? "" : "; ").Append(p.name).Append(" ").Append(Pos(p.transform))
              .Append(p == KickStarter.player ? " (KickStarter.player)" : "").Append(p.gameObject.activeInHierarchy ? "" : " inactive")
              .Append(p.enabled ? "" : " disabled");
        }
        return all.Length + " player(s): " + sb;
    }

    // ------------------------------------------------------------------ ActionLists and state

    private void OnBeginActionList(ActionList actionList, ActionListAsset actionListAsset, int startingIndex, bool isSkipping)
    {
        string name = NameOf(actionList, actionListAsset);
        if (actionList != null)
        {
            trackedLists.Add(actionList);
            listNames[actionList] = name;
        }
        string flags = "";
        if (actionList != null) flags = " skippable=" + actionList.isSkippable + " type=" + actionList.actionListType;
        else if (actionListAsset != null) flags = " skippable=" + actionListAsset.isSkippable + " type=" + actionListAsset.actionListType;
        Log("BEGIN " + name + " from action " + startingIndex + (isSkipping ? " (skipping)" : "") + flags + " | " + StateSummary());
    }

    private void OnEndActionList(ActionList actionList, ActionListAsset actionListAsset, bool isSkipping)
    {
        if (actionList != null)
        {
            trackedLists.Remove(actionList);
            listNames.Remove(actionList);
        }
        Log("END   " + NameOf(actionList, actionListAsset) + (isSkipping ? " (skipping)" : "") + " | " + StateSummary());
    }

    private void OnPauseActionList(ActionList actionList)
    {
        Log("PAUSE " + NameOf(actionList, null) + " | " + StateSummary());
    }

    private void OnResumeActionList(ActionList actionList)
    {
        Log("RESUME " + NameOf(actionList, null) + " | " + StateSummary());
    }

    private void OnSkipCutscene()
    {
        Log("SKIP cutscene | " + StateSummary() + " | " + PlayerSummary());
    }

    private void OnEnterGameState(GameState gameState)
    {
        Log("GameState -> " + gameState + " | " + StateSummary());
    }

    // ------------------------------------------------------------------ scenes

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Log("Scene loaded: " + scene.name + " (" + mode + ") | " + PlayersReport());
    }

    private void OnBeforeChangeScene(string nextSceneName)
    {
        Log("Changing scene to '" + nextSceneName + "' | " + StateSummary());
    }

    private void OnAfterChangeScene(LoadingGame loadingGame)
    {
        Log("Scene changed (" + loadingGame + ") | " + StateSummary() + " | " + PlayerSummary());
    }

    // ------------------------------------------------------------------ interactions, inventory, variables

    private void OnHotspotInteract(Hotspot hotspot, AC.Button button)
    {
        string label = button != null ? (button.iconID >= 0 ? "icon " + button.iconID : "") + (button.invID >= 0 ? " item " + button.invID : "") : "";
        Log("HOTSPOT '" + (hotspot != null ? hotspot.name : "(null)") + "' " + label.Trim() + " | " + PlayerSummary());
    }

    private void OnInventoryAdd(InvItem item, int amount)
    {
        Log("INVENTORY + " + ItemName(item) + " x" + amount);
    }

    private void OnInventoryRemove(InvItem item, int amount)
    {
        Log("INVENTORY - " + ItemName(item) + " x" + amount);
    }

    private void OnInventorySelect(InvItem item)
    {
        Log("INVENTORY selected " + ItemName(item));
    }

    private void OnInventoryDeselect(InvItem item)
    {
        Log("INVENTORY deselected " + ItemName(item));
    }

    private void OnInventoryInteract(InvItem item, int iconID)
    {
        Log("INVENTORY use " + ItemName(item) + " icon " + iconID);
    }

    private void OnInventoryCombine(InvItem item, InvItem item2)
    {
        Log("INVENTORY combine " + ItemName(item) + " with " + ItemName(item2));
    }

    private void OnVariableChange(GVar variable)
    {
        if (variable == null) return;
        Log("VARIABLE '" + variable.label + "' (ID " + variable.id + ", " + variable.type + ") = " + variable.GetValue());
    }

    // ------------------------------------------------------------------ dialogue

    private void OnStartConversation(Conversation conversation)
    {
        Log("CONVERSATION start " + (conversation != null ? "'" + conversation.name + "'" : "(null)"));
    }

    private void OnClickConversation(Conversation conversation, int optionID)
    {
        string label = "";
        if (conversation != null && conversation.options != null)
        {
            foreach (ButtonDialog option in conversation.options)
                if (option != null && option.ID == optionID) { label = " '" + option.label + "'"; break; }
        }
        Log("CONVERSATION '" + (conversation != null ? conversation.name : "(null)") + "' chose option " + optionID + label);
    }

    private void OnEndConversation(Conversation conversation)
    {
        Log("CONVERSATION end " + (conversation != null ? "'" + conversation.name + "'" : "(null)"));
    }

    private void OnStartSpeech(AC.Char speakingCharacter, string speechText, int lineID)
    {
        Log("SPEECH " + (speakingCharacter != null ? speakingCharacter.name : "Narrator") + " line " + lineID + ": " + speechText);
    }

    // ------------------------------------------------------------------ menus

    private void OnMenuTurnOn(AC.Menu menu, bool isInstant)
    {
        Log("MENU on " + MenuName(menu) + (isInstant ? " (instant)" : ""));
    }

    private void OnMenuTurnOff(AC.Menu menu, bool isInstant)
    {
        Log("MENU off " + MenuName(menu) + (isInstant ? " (instant)" : ""));
    }

    private void OnMenuElementClick(AC.Menu menu, MenuElement element, int slot, int buttonPressed)
    {
        Log("MENU click " + MenuName(menu) + " element '" + (element != null ? element.title : "(null)") + "' slot " + slot + " button " + buttonPressed);
    }

    // ------------------------------------------------------------------ save / load

    private void OnBeforeSaving(int saveID)
    {
        Log("SAVE start, slot " + saveID + " | scene " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void OnFinishSaving(SaveFile saveFile)
    {
        Log("SAVE done" + (saveFile != null ? ", slot " + saveFile.saveID + " '" + saveFile.label + "'" : ""));
    }

    private void OnFailSaving(int saveID)
    {
        Log("SAVE FAILED, slot " + saveID);
    }

    private void OnBeforeLoading(SaveFile saveFile)
    {
        Log("LOAD start" + (saveFile != null ? ", slot " + saveFile.saveID + " '" + saveFile.label + "'" : ""));
    }

    private void OnFinishLoading()
    {
        Log("LOAD done | " + StateSummary() + " | " + PlayerSummary());
    }

    private void OnFailLoading(int saveID)
    {
        Log("LOAD FAILED, slot " + saveID);
    }

    // ------------------------------------------------------------------ options, camera, music

    private void OnChangeLanguage(int language)
    {
        Log("LANGUAGE -> " + language);
    }

    private void OnSwitchCamera(_Camera fromCamera, _Camera toCamera, float transitionTime)
    {
        Log("CAMERA " + (fromCamera != null ? fromCamera.name : "none") + " -> " + (toCamera != null ? toCamera.name : "none")
            + (transitionTime > 0f ? " over " + transitionTime.ToString("F2") + " s" : ""));
    }

    private void OnPlayMusic(int trackID, bool loop, float fadeTime, int startingSample)
    {
        Log("MUSIC play track " + trackID + (loop ? " (loop)" : "") + (fadeTime > 0f ? " fade " + fadeTime.ToString("F2") + " s" : ""));
    }

    private void OnStopMusic(float fadeTime)
    {
        Log("MUSIC stop" + (fadeTime > 0f ? " fade " + fadeTime.ToString("F2") + " s" : ""));
    }

    // ------------------------------------------------------------------ per frame: clicks and input off

    private void ProbeClicks()
    {
        if (Input.GetMouseButtonDown(0) && KickStarter.stateHandler.gameState == GameState.Normal)
        {
            Hotspot active = KickStarter.playerInteraction != null ? KickStarter.playerInteraction.GetActiveHotspot() : null;
            bool overMenu = KickStarter.playerMenus != null && KickStarter.playerMenus.IsMouseOverMenu();
            Log("CLICK at " + Input.mousePosition + " | " + StateSummary() + " | overMenu=" + overMenu
                + " hotspot=" + (active != null ? active.name : "none") + " | " + PlayerSummary());
            clickFollowUpAt = Time.unscaledTime + 0.5f;
        }
        if (clickFollowUpAt > 0f && Time.unscaledTime >= clickFollowUpAt)
        {
            clickFollowUpAt = -1f;
            Player player = KickStarter.player;
            Log("CLICK +0.5 s | " + StateSummary() + " | " + PlayerSummary()
                + (player != null ? " pathfinding=" + player.IsPathfinding() : ""));
        }
    }

    private void Update()
    {
        if (!On || KickStarter.stateHandler == null) return;

        ProbeClicks();

        bool inputOff = IsInputOff();
        if (inputOff != lastInputOff)
        {
            lastInputOff = inputOff;
            if (inputOff)
            {
                inputOffSince = Time.unscaledTime;
                nextHeartbeat = Time.unscaledTime + HeartbeatInterval;
                Log("INPUT OFF | " + StateSummary() + "\n" + RunningListsReport());
            }
            else
            {
                Log("INPUT ON after " + (Time.unscaledTime - inputOffSince).ToString("F2") + " s | " + StateSummary());
                inputOffSince = -1f;
            }
        }

        if (inputOff && Time.unscaledTime >= nextHeartbeat)
        {
            nextHeartbeat = Time.unscaledTime + HeartbeatInterval;
            Log("Input still OFF for " + (Time.unscaledTime - inputOffSince).ToString("F1") + " s | " + StateSummary() + "\n" + RunningListsReport());
        }
    }

    private string RunningListsReport()
    {
        StringBuilder sb = new StringBuilder();
        List<ActionList> dead = new List<ActionList>();

        foreach (ActionList list in trackedLists)
        {
            string name;
            listNames.TryGetValue(list, out name);

            if (list == null)
            {
                sb.Append("   ! ").Append(name).Append(" was DESTROYED without finishing (OnEndActionList never arrived)\n");
                dead.Add(list);
                continue;
            }

            if (!list.isActiveAndEnabled)
                sb.Append("   ! ").Append(name).Append(" is DISABLED without finishing: its coroutines died\n");

            bool registered = KickStarter.actionListManager != null && KickStarter.actionListManager.IsListRunning(list);
            sb.Append("   - ").Append(name).Append(registered ? " [registered]" : " [NOT registered in ActionListManager]");

            if (list.actions != null)
            {
                for (int i = 0; i < list.actions.Count; i++)
                {
                    AC.Action action = list.actions[i];
                    if (action != null && action.isRunning)
                        sb.Append(" | running action ").Append(i).Append(" (").Append(action.GetType().Name).Append(")");
                }
            }
            sb.Append('\n');
        }

        foreach (ActionList list in dead) trackedLists.Remove(list);

        if (sb.Length == 0) sb.Append("   (no ActionList in progress: nothing will turn input back on)\n");
        return sb.ToString();
    }
}
