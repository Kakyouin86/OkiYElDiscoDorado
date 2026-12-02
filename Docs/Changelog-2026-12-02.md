Tooltips on the game's own scripts (#OKI-TIPS1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 12.

- Every Inspector field of ChangebtwScenes, FadeScreenController, MainMenu, OkiLocalizedText and SubtitleDisplayer has a tooltip now (attributes only, nothing else changes).

The shared editor tools (#OKI-TOOLS1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 13.

- Tools ▸ Checkers (Animation, Animation Events, Missing References, Missing Scripts, Scene/Prefab Defaults, Scene Integrity, Sprite Pivot, Sprite Settings) and the tool windows Asset Renamer, Create Animated Effect Object, Find Asset References, Missing Scripts Cleaner, Sorting Layer Checker, Sprite Sheet Slicer, Trailer Tools (hides Adventure Creator's menus and cursor) and Unused Asset Analyzer; Hierarchy colours (right-click ▸ Hierarchy Color); Restore Defaults button on Diagnostics Settings. Editor-only except five small components the tools add or read.
- Tools ▸ Demigiant (DOTween) moved right under Tools ▸ Checkers, before the separator and the tool windows (#OKI-TOOLS2; the menu bar is redrawn after the move, #OKI-TOOLS3, and the old empty submenu is removed first, #OKI-TOOLS4).

Textures: compression undone (#OKI-TEX1-UNDO)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 14.

- The texture compression tried today made the art look worse, so every texture and its import settings are back exactly as in the previous commit (nothing graphic changes in this commit).

Credits wording (#OKI-CREDITS1) and Reset PlayerStart (#OKI-PS1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 15.

- Credits, Spanish and English: names first, then the surname; every link written as Name.Itch.Io.
- Reset scene: off-screen default PlayerStart added, so Adventure Creator no longer warns "No default PlayerStart was found".

F10 cheat panel (#OKI-CHEATS1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 16.

- F10 opens a cheat panel (Editor and builds): Give all items, game speed x0.25-x6, Oki's walk speed x1-x3, auto-skip cutscenes, hide the UI, go to any scene.

Console warnings and English fixes (#OKI-WARN1, #OKI-DIAG2, #OKI-TEXT1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 17.

- No more Adventure Creator warnings for the Reset scene's camera, Tobby's talk animation, the bird's up/down flight (it uses its right-flight animation) and Interior's On Start save data; no more NullReferenceException from the diagnostics during a scene change.
- English: the mint candy in the ship is "Mint Candy" (it was still in Spanish), and Morley's "good morning" reply reads right.

Dialogue fixes from Leo's answers (#OKI-TEXT2)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 18.

- Morley's two disc lines swapped, the ship's hood is called "capó" / "hood", the Cables' Examine and Tobby's flea lines no longer contradict or repeat, Tobby always says "este bebedero", "supuestos" removed from the bare-wires line.
- The taut cables also leave when walking to the junkyard; using the Cables on the cables, the open hood or the mint candy now gets a line; Oki's take animation added to the mast with cables, whose line no longer calls it an antenna.
- Every conversation option ends with a period.

Slow scene changes (#OKI-DIAG3, #OKI-PERF1, #OKI-PERF2)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 19.

- Scene changes in the Editor no longer freeze for seconds: Adventure Creator made a new animation engine for every character on almost every frame (Editor only), and Unity had to free hundreds of thousands of them at the next scene change.
- Entering the Exterior no longer freezes 1.2-1.4 s (and the Interior 0.2 s): Adventure Creator built its walking-path table about six times on the first frame; now once, when first needed, and kept for coming back.
- Diagnostics: at each scene change, which kind of object piled up in the scene and where the time of any frame over 200 ms went, by every timer Unity has (it named the Exterior's freeze); both reports are off again (WatchObjects / WatchSlowFrames).

DOTween warning on subtitled videos (#OKI-DOTW1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 20.

- Leaving a subtitled video in the middle of a subtitle fade no longer logs a DOTween warning about a destroyed Text.

- itch.io page: "Última actualización: 2 de diciembre de 2026." / "Last update: December 2, 2026." under the release line (#OKI-ITCH3). Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 21.

- itch.io: the four v2.0 builds (Windows, Mac, Linux, Web) uploaded with Leo's file names; all 7 old uploads deleted; $5 suggested, autostart and Last update kept (#OKI-ITCH4). Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 22.
