using AC;
using UnityEngine;

/// <summary>
/// (Rev-2026-12-25 #VSYNC1) Options > VSync. Adventure Creator draws the line (Menu Manager > Options > VSyncToggle, a Custom Script toggle)
/// and this does the work: it shows what is chosen, changes it with a click, and hides the line on the web and on a phone, where the screen
/// decides it. The choice belongs to this computer, not to a saved game: GameVSync keeps it.
/// </summary>
public static class OkiVSyncOption
{
    private const string MenuName = "Options";
    private const string ElementName = "VSyncToggle";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Listen()
    {
        EventManager.OnMenuTurnOn -= OnMenuTurnOn;
        EventManager.OnMenuTurnOn += OnMenuTurnOn;
        EventManager.OnMenuElementClick -= OnMenuElementClick;
        EventManager.OnMenuElementClick += OnMenuElementClick;
    }

    private static void OnMenuTurnOn(Menu menu, bool isInstant)
    {
        if (menu == null || menu.title != MenuName)
            return;

        MenuToggle line = menu.GetElementWithName(ElementName) as MenuToggle;
        if (line == null)
            return;

        line.isOn = GameVSync.On;
        if (line.IsVisible != GameVSync.CanBeOffered)
        {
            line.IsVisible = GameVSync.CanBeOffered;
            menu.ResetVisibleElements();
            menu.Recalculate();
        }
    }

    private static void OnMenuElementClick(Menu menu, MenuElement element, int slot, int button)
    {
        if (menu != null && menu.title == MenuName && element is MenuToggle && element.title == ElementName)
            GameVSync.On = ((MenuToggle) element).isOn;
    }
}
