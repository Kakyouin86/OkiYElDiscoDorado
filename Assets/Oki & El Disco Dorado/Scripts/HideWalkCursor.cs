using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AC;

public class HideWalkCursor : MonoBehaviour
{
    // Turning the walk cursor back on when this object goes away: only the Interior scene had ShowWalkCursor, so
    // loading a save in Exterior or Chatarrería left it off. (Rev-2026-12-01 #OKI-AUDIT#M6)
    private void OnDisable()
    {
        if (AC.KickStarter.cursorManager != null) AC.KickStarter.cursorManager.allowWalkCursor = true;
    }

    private void OnEnable()
    {
        AC.KickStarter.cursorManager.allowWalkCursor = false;
    }
}