#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/*
 *  DOTweenMenuPlacement.cs (Oki & El Disco Dorado, Rev-2026-12-02 #OKI-TOOLS2, Docs/Revision-Oki-Audit-2026-12-01.md
 *  section 13.6)
 *
 *  Leo: "demigiant mandalo debajo de checkers. Luego la barra separadora."
 *  DOTween's "Tools ▸ Demigiant ▸ DOTween Utility Panel" comes from its compiled DLL with no priority, so Unity put it
 *  at the bottom of the Tools menu, after the tool windows. This moves it right under Tools ▸ Checkers: the item is
 *  taken out and added again, with the same name and the same action, at priority 21. Unity sorts a submenu by its
 *  lowest priority and draws a separator only when two neighbours differ by more than 10, so the menu reads:
 *  Diagnostics · Diagnostics Settings | Checkers ▸ (12) · Demigiant ▸ (21) | Asset Renamer (125) ...
 *
 *  Unity has no public API for this: it calls the internal UnityEditor.Menu.RemoveMenuItem / AddMenuItem (both in
 *  Unity 2020.3). If a Unity or DOTween version lacks them, it does nothing (DOTween's item stays where it was) and
 *  logs one warning. Unity rebuilds the menus from the attributes after every script reload, and this runs again then.
 *  After the move the menu bar is redrawn with the internal EditorUtility.Internal_UpdateAllMenus (#OKI-TOOLS3).
 *  The empty "Demigiant" submenu is removed too, or the item lands back in its old place (#OKI-TOOLS4), and the real
 *  order of Tools is written to the Console once per Editor session: "[Tools] Tools menu order: ...".
 */
[InitializeOnLoad]
public static class DOTweenMenuPlacement
{
    private const string ItemPath = "Tools/Demigiant/DOTween Utility Panel";
    private const string SubmenuPath = "Tools/Demigiant";
    private const int Priority = 21; // after Tools ▸ Checkers (12-40, sorted by its lowest, 12); 125+ is behind a separator

    static DOTweenMenuPlacement()
    {
        if (Application.isBatchMode) return;
        EditorApplication.delayCall += Apply;
    }

    private static void Apply()
    {
        const BindingFlags anyStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        Type window = Type.GetType("DG.DOTweenEditor.UI.DOTweenUtilityWindow, DOTweenEditor");
        MethodInfo show = window != null ? window.GetMethod("ShowWindow", anyStatic, null, Type.EmptyTypes, null) : null;
        MethodInfo remove = typeof(Menu).GetMethod("RemoveMenuItem", anyStatic, null, new[] { typeof(string) }, null);
        MethodInfo add = typeof(Menu).GetMethod("AddMenuItem", anyStatic, null,
            new[] { typeof(string), typeof(string), typeof(bool), typeof(int), typeof(Action), typeof(Func<bool>) }, null);
        if (show == null || remove == null || add == null)
        {
            Debug.LogWarning("[Tools] Could not move Tools ▸ Demigiant under Tools ▸ Checkers in this Unity / DOTween "
                + "version: it stays where DOTween puts it (DOTweenMenuPlacement.cs).");
            return;
        }
        try
        {
            remove.Invoke(null, new object[] { ItemPath });
            // Rev-2026-12-02 #OKI-TOOLS4: Leo's second test, still at the bottom. Removing the item leaves its empty
            // "Demigiant" submenu where it was (a submenu keeps the place of the first item that made it), and the item
            // was added back into it there. The submenu itself is removed too, so it is made again at priority 21.
            remove.Invoke(null, new object[] { SubmenuPath });
            Action open = () => show.Invoke(null, null);
            add.Invoke(null, new object[] { ItemPath, string.Empty, false, Priority, open, null });
            // Rev-2026-12-02 #OKI-TOOLS3: Leo's test showed Demigiant still at the bottom. Remove/Add only change Unity's
            // list of items; the menu bar is redrawn from it by the internal EditorUtility.Internal_UpdateAllMenus (what
            // Unity's own Mode Service calls after the same Remove/Add).
            MethodInfo redraw = typeof(EditorUtility).GetMethod("Internal_UpdateAllMenus", anyStatic, null, Type.EmptyTypes, null)
                ?? typeof(Menu).GetMethod("Internal_UpdateAllMenus", anyStatic, null, Type.EmptyTypes, null);
            if (redraw != null) redraw.Invoke(null, null);
            else Debug.LogWarning("[Tools] Moved Tools ▸ Demigiant, but could not redraw the menu bar in this Unity version "
                + "(DOTweenMenuPlacement.cs).");
            ReportOrderOnce(anyStatic);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Tools] Could not move Tools ▸ Demigiant under Tools ▸ Checkers ("
                + (e.InnerException ?? e).GetType().Name + "): it stays where DOTween puts it.");
        }
    }

    // (#OKI-TOOLS4) Writes the real order of the Tools menu to the Console once per Editor session, so the move can be
    // checked from the Editor.log: "[Tools] Tools menu order: Diagnostics | Diagnostics Settings | Checkers ▸ | ...".
    private static void ReportOrderOnce(BindingFlags anyStatic)
    {
        const string key = "OkiDOTweenMenuPlacementReported";
        if (SessionState.GetBool(key, false)) return;
        SessionState.SetBool(key, true);
        string[] items = Unsupported.GetSubmenusIncludingSeparators("Tools");
        if (items == null) return;
        System.Collections.Generic.List<string> top = new System.Collections.Generic.List<string>();
        foreach (string item in items)
        {
            if (string.IsNullOrEmpty(item)) continue;
            string rest = item.StartsWith("Tools/") ? item.Substring("Tools/".Length) : item;
            if (rest.Length == 0) { top.Add("—"); continue; } // a separator of Tools itself ("Tools/")
            int slash = rest.IndexOf('/');
            string name = slash < 0 ? rest : rest.Substring(0, slash) + " ▸";
            if (top.Count == 0 || top[top.Count - 1] != name) top.Add(name);
        }
        Debug.Log("[Tools] Tools menu order: " + string.Join(" | ", top.ToArray()));
    }
}
#endif
