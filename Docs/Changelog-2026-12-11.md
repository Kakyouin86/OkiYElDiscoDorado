Fonts and shared tools equal to the other projects; F10 panel also closes with Esc or a click outside (#FONTS-SYNC1, #TOOLS-SYNC2, #CHEAT-CLOSE1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 31.

- Fonts: the 4 the game uses keep their names; 46 unused own fonts renamed "(Not Used)" (GUIDs kept); BradBunR Font.ttf removed (unused byte copy of the engine's BradBunR.ttf); 52 fonts of the shared set added as "(Not Used)" with their shared GUIDs, plus Fonts/Licenses (4 OFL texts). Chunkfive here already has "¡".
- Shared tools: new Scripts/SharedToolsProjectRuntime.cs; SceneDefaultsCheckerRuntime.cs and Editor/GameDiagnosticsMenu.cs are now the shared files (menu places unchanged).
- F10: Esc or a click outside the panel closes it; AC does not see that key or click. Title "CHEATS  (F10 / Esc / click outside)".
- Batchmode import + compile: 0 errors, 0 GUID conflicts. Not played.
- Re-checked (compile, fonts, references); risks written in section 31: nothing the game uses was changed.
- Review 2 (2026-12-12): F10 no longer skips the scenes that go on with any key (ChangebtwScenes); tooltips fixed. Section 31.
- Review 3 (2026-12-12): F10 panel, the chosen speed and UI: HIDDEN tinted teal like the other games; the opening left as it was. Section 31.
- Settings (2026-12-12): OkiSettings has Cheat Panel and Opening Skip (values kept); Tools ▸ Oki & El Disco Dorado Settings. Section 31.
- Settings (2026-12-12): OkiSettings shows every F10 button (QA cheats, Play only), same code as the panel, with tooltips. Section 31.
- Cheat panel key (2026-12-12): OkiSettings > Cheat Panel Key, F1 by default (was F10). Section 31.
- Cheat panel hover (2026-12-12): every button explains itself in a box by the mouse. Section 31.
- Scene names with numbers (2026-12-12): "00 - Opening 01" ... "14 - Video" in Build Settings order; AC switches, menu, openings updated. Old saves inside a renamed scene break. Section 31.
- Settings (2026-12-12): menu Tools ▸ Oki Y El Disco Dorado Settings (the "&" was hidden); Opening Skip Off by default (the opening plays to the end). Section 31.
- Cheat panel language (2026-12-12): the panel follows Options ▸ Language live (Español / English): buttons, headers, hints, status. Section 31.
- Cheat panel scroll (2026-12-12): a box taller than the screen gets a vertical bar (mouse wheel or drag); a box that fits looks as before. Section 31.
