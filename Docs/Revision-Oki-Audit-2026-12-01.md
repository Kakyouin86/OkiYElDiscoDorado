# Oki & El Disco Dorado: full audit before the itch.io build (2026-12-01)

Leo: "Quiero un curado importante de Oki antes de subir una build. Escapes, bugs, dialogos mal, lo que consideres. ADEMAS si hay algo critico, o escapes, visuales mal, algo de eso... a tu criterio."

Three read-only reviews (texts, game logic, visuals/references/settings), every finding re-checked, then fixed with the project closed in Unity. Tag in code: `Rev-2026-12-01 #OKI-AUDIT`. Nothing committed. The originals of every file are in git (`a1150da`, under the old `Oki & El Disco Dorado/` subfolder: Leo moved the project to the repo root and renamed `Oki & El Disco Dorado v1.0` → `Oki & El Disco Dorado` the same day, also not committed).

**The game can be finished:** the whole critical path was walked statically (tutorial → seeds, water and fertiliser in all 8 orders → morrón → Morley → Golden Disc + chicle → lever → videos → endings → credits → Reset → Main Menu). No hard softlock.

## 1. Critical
| # | Problem | Fix |
|---|---|---|
| C1 | `MainMenu.cs` called `PlayerPrefs.DeleteAll()` on New Game, Load and Credits. On WebGL Adventure Creator keeps the saves in PlayerPrefs, so opening "Cargar partida" erased every save; on desktop it reset volume, language and resolution. | The three calls removed. |
| C2 | WebGL Gzip compression without Decompression Fallback: the page fails if the host doesn't send `Content-Encoding: gzip`. | `webGLDecompressionFallback: 1`. |
| C3 | Build scene list pointed at the old `v1.0` folder. | Unity had already rewritten it on close (13 paths, GUIDs match). The Actions Manager's custom-actions folder `v1.0/Action List` → `Action List`. |
| C4 | The menu/subtitle font (Chunkfive, both copies, identical) had no `¡` (23 lines use it; blank on WebGL, a different font on desktop). | `¡` added to `AdventureCreator/Graphics/Fonts/Chunkfive.otf` and `Oki & El Disco Dorado/Fonts/Chunkfive Font.otf`: the `!` rotated 180°, placed like `¿` is to `?` (fontTools; same files, same GUIDs). |

## 2. Visible
| # | Problem | Fix |
|---|---|---|
| V1 | The 3 cinematics were Stretch (squashed at 16:10 and in the 960×600 WebGL canvas). | VideoPlayer Aspect Ratio → Fit Inside (PreLoad 01, Científica, Video). |
| V2 | Oki (persistent player) spawned at (0,0) in Video, Científica and Credits, in front of the video. | Their PlayerStart moved to x = -20.02, like Main Menu and PreLoad. No camera follows the player there. |
| V3 | A video that fails to load left a black screen forever. | `StreamingAssetsVideo` listens to `errorReceived` and tells Adventure Creator's "Play movie" the movie was skipped. |
| V4 | Subtitles timed from `Time.time`, ahead of a URL video that starts late (WebGL). | `SubtitleDisplayer` waits for the video to play and reads `VideoPlayer.time`. |
| V5 | Props drawn 3-13× smaller than their pixels, no mipmaps: shimmering outlines. | Mipmaps on 18 small props (Chicle, Ramitas, Cables v2, Árbol, Bebederos, AVGN, Agujero, Agujeritos, Discos, Planta, Tik Tak, Tutorial, Morrón, Semillas). |
| V6 | Max Size 2048 shrank Oki's side-walk sheets (3181 px) to 64% and 5 big textures. | Max Size 4096 on Oki walk L/R, Background Campito, Chatarrería (+Frame), Cables Estirados, Capó (4935 px: 4096, not 8192). |
| V7 | Equal sorting orders drawn at random (Planta/Ramita vs Oki, Tobby vs Oki). | Graphics ▸ Transparency Sort Mode = Custom Axis (0, 1, 0): ties sort by height. |
| V8 | Tobby had Point and Bilinear frames mixed; Morley Point at ~0.7×. | All Bilinear (the art is hand-drawn, not pixel art). |
| V9 | Music/ambience Decompress On Load + preload: ~150 MB of decoded audio. | 8 long clips (5 music tracks, Viento, Creaks Y Pájaros, Spaceship 1) → Streaming, preload off. |

## 3. Logic
| # | Problem | Fix |
|---|---|---|
| L1 | Endings/Credits: any key loaded the next scene every frame (double loads) and could skip Ending 01-03 before they faded in. | `ChangebtwScenes`: one load only, not in the first second. |
| L2 | Exterior "Hole - 01" was a solid collider on the hotspot layer before planting: it pushed Oki and covered part of Agujeritos. Chatarrería "Hole" was an invisible wall the pathfinding ignored. | Both trigger + Ignore Raycast layer (the state Adventure Creator gives a hole anyway). |
| L3 | Using an item on Capó, Cables or Tik Tak did nothing (an empty inventory button counted as handled). | `provideInvInteraction` off on those three: the item's own "doesn't work" line plays. |
| L4 | The "Cargar Partida" menu was unlocked in Main Menu and ran the Credits back-button list (loads Main Menu) on turn on. | Its turn-on list cleared; the Main Menu action now locks it. |
| L5 | Walk cursor stayed off after loading a save in Exterior/Chatarrería. | `HideWalkCursor.OnDisable` turns it back on. |
| L6 | Tobby's idle state was `TobbyIddle_L`; Adventure Creator asks for `TobbyIdle_L` (stuck pose + warning every frame). | State renamed. |
| L7 | Quit does nothing in a browser. | `MainMenu` hides the buttons wired to QuitGame on WebGL. |
| L8 | `SRTParser(string)` threw away its result. | Fixed. |
| L9 | WebGL paused when the iframe lost focus. | Run In Background on. |

## 4. Texts (about 90 edits)
Speech lines (Chatarrería, Exterior, Interior), item texts (`Interactions/*.asset`), hotspot names, dialogue options, menus, save labels and the screen texts of Endings, Científica and Credits. Highlights: "Si" → "Sí" (yes, 10×), "Ese bebederos", "sus necesidad", "permite" → "permita", "no se me ocurra" → "ocurre", "récord", a stray ",...", forced line breaks inside two Tobby lines, double/trailing spaces, "…" → "...", "Hm......" → "Hm...", **Morley and Oki now use tú throughout** (tenés, decís, vos, Mirá, querés, contás were mixed in), dialogue options without final periods, "Caramelo Mentol", "Caca Semisólida". Menus: save slot label "Save" → "Partida", "Autosave" → "Autoguardado", "Resumir" → "Continuar", "Salir al menú", "Menú", "Guardar Partida" / "Guardar", "Nuevo guardado". Ending 02: the "¿es un ovni...”" quote → "...?". **Credits:** "Por orden alfabético del apellido." added, **"Mastrandrea" → "Mastrandea"**, Leo's link kakyouin.itch.io → OsakaStudios.Itch.Io (Leo: "Ojo las mayúsculas"), Vercelli's link on the same line as the others. Kept on purpose: "guay", "click", Oki's mock-polite "usted" to Morley.

## 5. Other
- AC demo `Resources` folders (Demo, 2D Demo) → `Resources (Not Used)`: everything in a Resources folder ships (2 MB of demo voices, demo prefabs).
- Compiled outside Unity with Unity 2020.3.27f1's Roslyn and the project's references: 0 errors as Standalone and as a WebGL player (no UNITY_EDITOR). All 3027 YAML documents of the edited scenes/assets parse.

## To test (Leo)
1. Open the project (Unity re-imports the changed textures/audio). Console clean?
2. New Game: PreLoad video fits (no stretch), no Oki on top, Submit skips. Play to the end: Científica and Video the same; subtitles in time; Endings can't be skipped in the first second; the Credits text fits its box (one more line now) and shows Mastrandea.
3. "¡" visible in subtitles (e.g. "¡Wow, es dorado!").
4. Exterior: walk to Agujeritos (no pushing), plant. Use Cables on the open Capó → a "doesn't work" line.
5. Save in Exterior, back to Main Menu, Load: the save is still there, walk cursor visible.
6. Tobby idles normally after smoking / the disc.
7. A WebGL build: loads on itch (Gzip + fallback), no Quit button.

## Not done (decisions or bigger work)
- 21:9 and wider shows black bars at the sides (would need forcing 16:9 in AC or wider art).
- Infinite Golden Discs (the plant gives a new morrón whenever you have none); a stale poop hotspot after the poop is gone; Morley's root at (0,0); OkiThrow only has _L/_U.
- 59 MB of unused audio/images/fonts in the project (they don't ship).
- `bundleVersion` is 1.0 while the last commit is "v2.0".

## To undo
Everything is plain files: restore any of them from git (`a1150da`, path under `Oki & El Disco Dorado/`), or revert the single change listed above. The Chunkfive originals are in git too.

## 6. Second pass (#OKI-AUDIT2), after Leo opened it in 2020.3.49f1
Leo: "Hay que revisar missings en escena y referencias de Oki, eso no lo hiciste." / "todas las escenas deben ser la resolucion correcta y aceptar el rescalado de manera CORRECTA" / the console warnings he pasted.

- **Missing references, whole project** (every scene, prefab, asset, material, controller, animation): the game had 55 files with broken references. 54 were TextMeshPro font assets in `Fonts/` (missing source font + the TMP shader, never imported; "Missing (Font)" in the Inspector) that **nothing uses**: moved, with their `.meta`, to `Not Used (Outside Unity)/Fonts (TMP Font Assets)/` at the repo root (kept, but Unity no longer imports them; README there). The other was `OkiAnimator.controller`: two orphan states (old OkiTalk_D / OkiTalk_U pointing at deleted clips, not in any state machine) removed. **Now: 0 missing references in the game.** Only Adventure Creator's own demo content (Demo, 2D Demo: demo materials, timelines, TMP demo UIs) still has some; it does not ship.
- **Scaling:** the 8 scenes with a UI canvas (Main Menu, PreLoad 01, Científica, Video, Ending 01-03, Credits) were 1920×1080 matched by width only, so text went off-screen on screens wider than 16:9: now **Expand** (the Racer X / Akuma rule). Adventure Creator's Settings ▸ Aspect ratio was "None": now **Fixed 16:9** (1.7778), so the world camera letterboxes instead of showing the edges of the backgrounds (21:9) or cropping (4:3). AC's own menus (Pause, Options, Save, Load, Inventory, Hotspot, Conversation, Subtitles) are AC-drawn and scale by themselves.
- **Console warnings:** "A local EventSystem object was found in the scene": the 8 scenes above had their own EventSystem while Adventure Creator creates one; the local ones removed (each was a root object with no children and no references). "Transition ... doesn't have an Exit Time or any condition": `Levitation.controller` and `Scene Transition.controller` had 2 dead transitions each (Idle → animation, animation → Exit); the animations are started from code, so the transitions were never used: removed (adding an exit time instead would have made them play by themselves). Left on purpose: "No NavMesh set" and "PlayerStart has no Camera On Start" in the scenes where nobody walks (menu, videos, endings): harmless.

## 7. English (#OKI-EN1)
- `Scripts/Editor/OkiEnglishTool.cs`: **Tools ▸ Oki ▸ Add English (gather text + translate)**. It runs Adventure Creator's Gather text, adds the "English" language and fills every line from `Localization/English.json` (Spanish → English, matched by text). Lines it can't match keep the Spanish and are listed in `Localization/Untranslated.txt`.
- `Scripts/OkiLocalizedText.cs`: English for the Unity UI texts Adventure Creator doesn't manage (intro, Científica, endings, credits, main menu buttons); follows the language chosen in Options.
- `SubtitleDisplayer`: `SubtitleEnglish` (an English .srt) used when the language is not Spanish.
- `MainMenu`: on the very first launch, English unless the computer is in Spanish; then the player chooses in Options ▸ Language.

**Done on 2026-12-01 (files in place, the AC part runs when Leo uses the menu):** `Localization/English.json` = 400 Spanish → English pairs (every speech line, item text, hotspot, inventory name, dialogue option, menu label and save label; translated in a LucasArts-comedy voice, names and references kept: Oki, Tobby, Morley, Tik Tak, the Monkey Island and Day of the Tentacle nods; the save label "Partida" → "Save"). `Scripts/Subs Cinemática (English).txt` = the 8 Voyager greetings with identical timings, assigned to the Video scene's SubtitleDisplayer. `OkiLocalizedText` added (with its English text) to the 12 Unity UI texts: PreLoad intro, Científica, Ending 01-03, Credits (roles only; names and links unchanged) and the Main Menu buttons (NEW GAME, LOAD GAME, CREDITS, QUIT, START GAME). Everything compiles with Unity's Roslyn (runtime + editor, 551 scripts): 0 errors. YAML of every scene: valid, no dangling references.

**To do (Leo, once):** open the project, **Tools ▸ Oki ▸ Add English (gather text + translate)**, OK in Adventure Creator's dialog (save the open scene if it asks). The final dialog says how many lines were translated; anything left is in `Localization/Untranslated.txt` (send it and it gets translated). Then Play: Options ▸ Language ▸ English.

**First run (Leo, 2026-12-01):** AC gathered 511 entries; 483 translated. The 28 left were dialogue-option labels, inventory item names and two menu words that live in fields the first extraction missed; added to `English.json` (425 pairs now, same glossary: water bowl, twig, cables, bell pepper, Golden Disc). Run the menu again → all lines. The gather also showed two more dead animator transitions (`Disco Sucio`, `Disco Limpio`: Idle → animation with no exit time or condition, never used): removed like the others. AC's "Conflicting ID number ... Changing to N" warnings during the gather are AC renumbering duplicated menu text IDs by itself: harmless.

**Second run: 511 of 511 lines in English.** Then (Leo: "podes borrar la tool si no va mas") the tool and `English.json` were moved out of Assets to `Not Used (Outside Unity)/English Tool/` (kept as a backup; the translations live in the Speech Manager). `OkiLocalizedText`, the English subtitles and the `MainMenu` first-launch language stay: they are part of the game. The Disco Sucio / Disco Limpio warnings Leo still saw came from Unity's in-memory copy: the files on disk have no dead transition; Assets ▸ Refresh clears them.

## 8. Third pass (#OKI-AUDIT3): the warnings Leo still saw in Play
- **"Audio file 'Resources/Speech/PlayerNNN' not found"** (dozens): after Gather text every line has an ID and the Speech Manager looked for a voice file per line by naming convention. The game has no voices: Speech Manager ▸ reference speech files = By direct reference, search audio files = off.
- **"Cannot play animation PajaritoIdle_U"**: `Pajarito.controller` only had the _R idle state although PajaritoIdle_U/_D/_L clips exist: the three states added with those clips.
- **Morley "Animator is not playing an AnimatorController" / "idle_U"**: Morley is a still sprite with an Animator and no controller; his AC idle/walk/talk/run animation names emptied, so AC never asks the Animator for anything.
- **"The sprite child of 'Tobby' / 'Morley' is not positioned at (0,0,0)"**: each character root moved to where its sprite is (Morley (0,0) → (16.21, -5.77); Tobby (11.86, 0) → (12.98, -0.25)) and the sprite to (0,0,0); their Sound child moves with them (it was at the root). Same picture on screen; now his collider, his sound and "face Morley" point at Morley. Their clips have no position curves.
- **"Cannot send message - no receiving object set!" (Tablero: Usar/Agarrar, action 11)**: a Send message with no target. It is kept enabled (its ending is Stop; disabling it would make AC run action 12) and now sends a custom "OkiNoOp" message to the player with AC's DontRequireReceiver: nothing happens, no warning.
- **"No NavMesh set" / "Could not initialise NavMesh" / "PlayerStart has no Camera On Start"** in Main Menu, PreLoad 01, Científica, Video, Credits, Load Game (and the NavMesh one in Reset): each got a tiny trigger "Default NavMesh (Off Screen)" at x = -20.02 (where the player waits) set as the scene's NavMesh, and the six got a disabled "GameCamera2D (Static)" (a copy of the scene's main camera: same position, rotation and orthographic size; locked, not following anyone) as the PlayerStart's Camera On Start, so the framing is unchanged. The Endings have no Adventure Creator scene settings, so they never warned.
- **"GameObject GameCamera2D (Static) was not saved because it does not have a 'Constant ID' script"** (Leo saw it after the cameras above): Adventure Creator saves the active camera by its Constant ID. Each of the six "GameCamera2D (Static)" got a ConstantID component (unique number, Retain in prefab off, Automatic). Written with Unity closed; the six scenes parse (566 documents), no duplicated or dangling file IDs, no duplicated Constant IDs.
- **"Sigue habiendo un flash" (Leo) when the game autosaves:** Settings Manager ▸ Save screenshots was **Always** (`saveScreenshots: 1`; the old `takeSaveScreenshots: 0` bool is only its legacy copy, which an earlier note misread as "off"). Every save, autosaves included, hid the menus for one frame and captured the screen: the flash. No save list in the game shows screenshots (the three SavesList elements are Label only), so → **Never**. Written with Unity closed.
- Aspect ratio → **Range**, minimum 1.6 (16:10), maximum 1.79: 16:10 to a hair over 16:9 fills the window with no bars (the itch 960×600 player and 1366×768 laptops included; 16:10 shows a little less at the sides, as the game always did); 21:9 gets side bars, 4:3 top/bottom bars. Written with Unity closed. It did **not** remove the thin light line on the top and right edge of Leo's Game view (it stays with no bars at all), so that line is not the aspect ratio (see the next point).
- **A grey flash before the first frame of the cinematics:** the VideoPlayers of PreLoad 01, Científica and Video draw on the main camera's far plane, and those cameras cleared to **Skybox** (a light grey sky), visible while a URL video (#OKI-WEB1) prepares and around a Fit Inside video (V1). Both cameras of each of those 3 scenes → **Solid Color black** (opaque). Written with Unity closed. (It was first blamed for the light line too; it was not: see the next point.)
- **The thin light line on the top and right edges** (Leo: "esto NO lo arreglaste... Creo que es el autosave", screenshot of a dimmed scene with the line marked; it happens on every scene change and camera crossfade, which is also when the autosave runs): Adventure Creator's `MainCamera.TakeOverlayScreenshot` (scene changes) and `StartCrossfade` capture the screen into a texture and, **in the Editor only** (`#if UNITY_EDITOR`), read **width−1 × height−1** pixels, so the texture's top row and right column are never written and keep Unity's default light colour; that texture is drawn full-screen while it fades: the line. A build reads the full screen and never shows it. Patched (#OKI-AUDIT4) in `AdventureCreator/Scripts/Camera/MainCamera.cs`: after each of the two Editor reads, `OkiFillUnreadEdge` copies the last read row and column into the unread ones. Editor-only code; builds unchanged. To undo: remove the helper and its two calls (tagged #OKI-AUDIT4).
- **"… exceeds the WebGL maximum cursor size of 128. Clamping texture size to 128."** (14 warnings when Leo switched to WebGL): the 16 cursor images in `Props/` (Caminar, Hablar, Mano, Mirar: 136×135 frames and their spritesheets) were imported as Texture Type **Cursor**, which is only for hardware cursors; Adventure Creator draws Oki's cursor in **Software** (Cursor Manager), so on WebGL they were being shrunk to 128 px for nothing (a slightly blurred cursor). Texture Type → **Default**, every other setting as it was (no mipmaps, clamp, no NPOT scaling, uncompressed, readable): same picture, no warning. To undo: Texture Type back to Cursor on those 16.
- Checked: all 3023 YAML documents of the edited scenes, controllers and managers parse; no duplicated or dangling file IDs; 0 missing references in the game.

## 9. Diagnostics (#OKI-DIAG1): log everything, like the other games
Leo: "se pueden agregar las herramientas de diagnostico ... Para loguear TODO". Two layers, both created by themselves when Play starts (nothing added to any scene), both writing to the Console, the Editor.log and, in a build, the Player.log (WebGL: the browser console). Each line starts with `[f<frame> t<game time> ut<real time>]`.
- **`[Diag]` (shared, Unity only):** `Scripts/Diagnostics/GameDiagnostics.cs` + `GameDiagnosticsSettings.cs`, the same shared files as the other projects (only the header comments say "every project"). Startup (version, Unity, platform, resolution, quality), scenes, Time.timeScale changes, the context of every error/exception (scene, frame, timeScale, FPS; repeats counted, not repeated), focus/pause, screen changes, hitches over 100 ms, and a session summary when Play stops or the game quits. Game code can add lines with `GameDiagnostics.Event("Puzzle", "...")`.
- **`[OkiDiag]` (Adventure Creator):** `Scripts/Diagnostics/OkiDiagnostics.cs`. Every ActionList that starts / ends / pauses / resumes, with the AC state, input on/off and which AC systems are off; GameState changes; scene changes (with every Player in the scene); AC input turned off and on (while off, every 2 s: which lists are still running, the Action they are on, and lists destroyed or disabled without finishing, the classic "game frozen" cause); cutscene skips; every left click in Normal state (hotspot under the mouse, over a menu or not) and where the player is 0.5 s later; Hotspot interactions; inventory add / remove / select / deselect / use / combine; variables changed by Actions (name and value); conversations and the option chosen; every speech line (who and the text); menus on / off and menu clicks; saving and loading, and failures; language changes; camera switches; music.
- **Switch:** Tools ▸ Diagnostics (check mark) and Tools ▸ Diagnostics Settings (selects `Assets/Resources/GameDiagnosticsSettings.asset`, every option ON). Turning it off during Play silences both at once; turning it on needs a new Play. `Scripts/Editor/GameDiagnosticsMenu.cs` is the shared menu file.
- Compiled with Unity 2020.3's Roslyn against the project (runtime, editor, and runtime without UNITY_EDITOR as in a build), together with the #OKI-AUDIT4 MainCamera patch: 0 errors, 0 warnings in these files.
- **To test (Leo):** Play from Main Menu, start a new game, click around, use an item, save and load: the Console shows `[Diag]` and `[OkiDiag]` lines. Tools ▸ Diagnostics off → silence.
- **To undo:** delete `Scripts/Diagnostics/`, `Scripts/Editor/GameDiagnosticsMenu.cs` and `Assets/Resources/GameDiagnosticsSettings.asset` (with their .meta). Nothing else references them.

## 10. Published on itch.io (2026-12-01, v2.0)
Windows, Mac, Linux and web builds pushed with butler (channels `windows`, `osx`, `linux`, `web`); the page is now played in the browser (960×600, fullscreen button) and the v1.0 zips are hidden. Web build trap: no "&" in the web build's file names (itch could not extract it: "Failed to find index.html"). Full notes in the marketing repo: `Marketing/Itch.io Pages/Oki & El Disco Dorado/Web Build Notes.md`. Player settings still say version 1.0 (only the itch upload says 2.0): set Project Settings ▸ Player ▸ Version to 2.0 before the next build.

## 11. Web: the cinematics were skipped (#OKI-WEB2)
Leo, after the itch upload: "oki arranca con un video... no aparece...". On itch the web build skipped all three movies (console: "Video failed, skipping it: Historia Del Disco.mp4 (VideoPlayer cannot play url : http://)"). The files were served fine (206, video/mp4) and the browser played them; Unity handed the `<video>` element the URL **"http://"**.
- **Cause:** Adventure Creator's "Engine: Play movie clip" action has, **only in WebGL builds** (`#if UNITY_WEBGL`), a `movieURL` field whose default is "http://", and on Run it does `runtimeVideoPlayer.url = movieURL` when it is not empty. The project was always edited with the Standalone target, so the field was never saved with a real value; in the WebGL build it is "http://" and it overwrote the URL that `StreamingAssetsVideo` had set. Windows, Mac and Linux never compile that code: not affected.
- **Fix:** `AdventureCreator/Scripts/Actions/ActionMovie.cs`: the URL is replaced only when `movieURL` is a real URL (not empty, not just "http://" or "https://"). Tagged #OKI-WEB2. Compiled with Unity 2020.3's Roslyn as WebGL (`UNITY_WEBGL`) and for the Editor: 0 errors.
- **To do (Leo):** rebuild **only WebGL** and hand it over; it gets the itch `index.html`, the files renamed without "&", and goes to the `web` channel. The Windows, Mac and Linux uploads stay as they are.
- **Done the same night:** Leo rebuilt WebGL as "Oki Y El Disco Dorado v2.0 (Web)" (no "&" in the file names), itch `index.html` applied, pushed to `web` (build #2568307). **Checked live on itch:** Unity now hands the video element `StreamingAssets/Historia Del Disco.mp4`, it fires "playing", and the movie is on screen (NASA control room with its captions). Científica and Video use the same code path; not watched to the end.
- **To undo:** restore the original `if (!string.IsNullOrEmpty (movieURL))` line.

## 12. Tooltips on the game's own scripts (#OKI-TIPS1, 2026-12-02)
Leo: "si hay custom scripts, poner infotips". Every Inspector field of the game's own scripts now has a `[Tooltip]` (hover the field name), tagged `Rev-2026-12-02 #OKI-TIPS1`:
- `ChangebtwScenes`: Scene Name.
- `FadeScreenController`: Fade Screen, Fade Speed (alpha per second: 0.5 = 2 s; 0 = stays black).
- `MainMenu`: Start Scene, Load Scene, Credits Scene.
- `OkiLocalizedText`: English.
- `SubtitleDisplayer`: Subtitle, Subtitle English, Text, Text 2, Fade Time.
Already had them: `StreamingAssetsVideo`, `GameDiagnosticsSettings`. No fields, so nothing to show: `HideWalkCursor`, `ShowWalkCursor`, `StartSubtitles`, `SRTParser`, `GameDiagnostics`, `OkiDiagnostics`. Attributes only: no behaviour or serialized data changes.

## 13. The shared editor tools (#OKI-TOOLS1, 2026-12-02)
Leo: "me gustaria traerme las tools que usamos en [los otros juegos]" → groups A + B ("Sí, A + B"). Tag in code: `Rev-2026-12-02 #OKI-TOOLS1`. All in `Assets/Oki & El Disco Dorado/Scripts/Editor/` unless noted.

**13.1 Shared files, unchanged copies** (the same file in every game that has them; never edit them here only: a change goes to every copy):
- Checkers: `AnimationCheckerTools`, `AnimationEventCheckerTools`, `MissingReferenceCheckerTools`, `MissingScriptCheckerTools`, `SceneDefaultsCheckerTools` (Scene + Prefab Defaults), `SceneIntegrityCheckerTools`, `SpritePivotCheckerTools`, `SpriteSettingsCheckerTools`, `PlayModeRunSettings` (which checkers run when Play starts; Oki has no "Checkers Settings" window: in the other games it is part of each game's own settings window, not shared).
- Windows: `AssetRenamerWindow`, `AnimatedEffectCreatorWindow`, `AssetUsageFinderWindow` (Find Asset References), `MissingScriptsCleanerWindow`, `SortingLayerCheckerWindow`, `SpriteSheetSlicerWindow`, `GameTrailerTools` + `GameTrailerToolsSettings`, `UnusedAssetAnalyzerWindow` (lists candidates, never deletes).
- Hierarchy colours: `HierarchyColorDrawer`, `HierarchyColorData`, `HierarchyColorPickerWindow` (right-click a GameObject ▸ Hierarchy Color), with the runtime `Scripts/HierarchyColorMarker.cs` and `Scripts/HierarchyColorStyle.cs`.
- Support: `SettingsResetDefaultsHeader` ("Restore Defaults" button on settings assets: here Diagnostics Settings), `SharedToolsStyles`, `EditorDestroyedSelectionGuard`, `InspectorLiveRepaint`, runtime `Scripts/DefaultsCheckerIgnoreAttribute.cs`.

**13.2 Oki's own versions:**
- `SharedToolsProject.cs`: the per-game part. EditorPrefs prefix `Oki.`; Slicer 133 and Trailer 134 in the menu; Trailer drift speed 0.05-10 (cameras are ~10 units tall); Trailer Tools asset and the Hierarchy colour data in this Editor folder (never in a build); the HUD-hide for Trailer Tools switches Adventure Creator's menu and cursor systems off (and back on around every save, so a save made while hidden keeps its menus); skip list: AdventureCreator, DOTween, TextMesh Pro, anything "(Not Used)", Plugins, packages; no content ScriptableObjects (GameDiagnosticsSettings gets the reset button).
- `Scripts/SceneDefaultsCheckerRuntime.cs`: the shared file with the script folder set to `Oki & El Disco Dorado/Scripts` (plain "Scripts" would also match Adventure Creator's).
- `Scripts/DestroyThisGameObject.cs`: what Create Animated Effect Object puts on every effect (destroyed when its clip ends, or after a delay); plain checkboxes.

**13.3 Tools menu** (alphabetical block, the same numbers as the other games): Diagnostics · Diagnostics Settings | Checkers ▸ · Demigiant ▸ (13.6) | Asset Renamer 125 · Create Animated Effect Object 128 · Find Asset References 129 · Missing Scripts Cleaner 131 · Sorting Layer Checker 132 · Sprite Sheet Slicer 133 · Trailer Tools 134 · Unused Asset Analyzer 135.

**13.4 Not brought (group C):** bitmap font bakers (Oki uses Chunkfive OTF), LZ4HC build compression (Oki ships WebGL Gzip), foldout inspectors (the scripts are tiny), the tools tied to other games' own code. Cheat panel (F10): not asked.

**13.5 Checked:** Unity was open, so compiled outside it with Unity 2020.3.49's Roslyn and the project's references: 0 errors as Editor (all 583 scripts) and as a player build (no UNITY_EDITOR, no editor DLLs, no Editor folders). Not yet run inside Unity: Leo's list below. Also: `StreamingAssetsVideo.cs` no longer names another repo in its comment.

**13.6 Demigiant under Checkers (#OKI-TOOLS2).** Leo: "demigiant mandalo debajo de checkers. Luego la barra separadora." DOTween's Tools ▸ Demigiant ▸ DOTween Utility Panel comes from its DLL with no priority, so it sat at the very bottom, after the tool windows. `Scripts/Editor/DOTweenMenuPlacement.cs` takes the item out and adds it back (same name, same window) at priority 21, after every script reload: Checkers ▸ (12) and Demigiant ▸ (21) together, then the separator, then the windows (125+). It uses Unity's internal Menu.RemoveMenuItem / AddMenuItem (present in 2020.3); if they are missing it changes nothing and logs one warning. Compiled outside Unity: 0 errors.

**13.6.1 Demigiant still at the bottom (#OKI-TOOLS3, 2026-12-02).** Leo's test (screenshot): Tools ▸ Demigiant was still last, behind its own separator. No warning in the log, so the item was taken out and added at priority 21, but only in Unity's list of items: the menu bar is drawn from that list and was not redrawn. `DOTweenMenuPlacement.cs` now also calls the internal `EditorUtility.Internal_UpdateAllMenus` (what Unity's own Mode Service calls after the same remove/add); if a Unity version lacks it, one warning is logged. Compiled for the Editor: 0 errors.

**13.6.2 Still at the bottom after the redraw (#OKI-TOOLS4, 2026-12-02).** Leo's next test (screenshot): unchanged, still no warning, so remove, add and redraw all ran. Removing the item leaves the empty "Demigiant" submenu where it was (a submenu keeps the place of the item that first made it), and the item was added back into it there. `DOTweenMenuPlacement.cs` now also removes `Tools/Demigiant` before adding the item, so the submenu is made again at priority 21. It also writes the real order of Tools to the Console once per Editor session (`[Tools] Tools menu order: ...`, read with the public `Unsupported.GetSubmenusIncludingSeparators`), so the result can be read in the Editor.log. Compiled for the Editor: 0 errors.

**To undo:** delete the files listed in 13.1-13.2 and 13.6 (and their `.meta`); nothing else in the project was changed.

## 14. Textures compressed (#OKI-TEX1, 2026-12-02) — REVERTED the same day (#OKI-TEX1-UNDO)

**Reverted (#OKI-TEX1-UNDO, 2026-12-02).** Leo compared a character in the build with the original (screenshots) and the compressed art looked clearly worse: "Por favor devolvé lo original de TODO lo que es gráfico". With Unity closed, all 73 textures and their `.meta` files were put back from git (HEAD, the last commit, byte-identical to the saved originals except line endings), `Background Campito v2.png` removed and its original `.jpg` + `.meta` restored. Checked afterwards: no image, `.meta` or other graphic file under Assets differs from the last commit. Nothing below is in the game anymore; it stays here only as a record. The backup folder `Not Used (Outside Unity)/Texture Originals (Before OKI-TEX1)/` mentioned below was deleted after the revert (Leo: "Sí, borrala"); the originals are the ones in git. Rule from now on: no change to the compression, size or padding of game art without a side-by-side in the game and Leo's OK.

Leo: "hay algo optimizable en Oki?" → "Sí, texturas". 86 of the 110 textures the game uses were uncompressed (RGBA32): about 200 MB of texture data in the build and in the browser's memory. Unity 2020.3 only compresses (DXT) a texture whose width and height are multiples of 4, and a texture **with mipmaps** only when both sides are powers of two (tested: a mipmapped 288×224 stayed RGBA32, 1024×1024 became DXT5).

**What changed (73 textures, all Oki's own sprites of 128 px or more):**
- Import settings: Compression None → **Normal Quality** (no Crunch), in every platform block. Result: 70 DXT5 + 3 DXT1 (the opaque ones: Background Campito, Background Campito v2, Voyager Golden Disc - 02). **These 73 textures: 192.8 MB → 54.7 MB (−72%)**, counting mipmaps.
- Sizes: 59 PNGs got 1-3 px added at the **top and right** (Unity measures sprite rects and pivots from the bottom-left, so sheet slices don't move): transparent on art with alpha, the edge repeated on the opaque backgrounds (they stay without alpha: DXT1, half the size). The 17 mipmapped props (V5 of section 2: Agujero, Agujeritos, AVGN, Árbol, Bebederos, Cables v2, Chicle, Discos, Morrón Carnoso, Planta Morrones, Ramitas, Semillas, Tik Tak, Tutorial) were padded with transparency to the next power of two (e.g. Árbol 927×963 → 1024×1024). **Capó (Open & Close)** (4935×2088, imported at max 4096) → 4992×2106, which Unity scales to exactly 4096×1728 (about 1% less detail than before; it was already being shrunk).
- Single sprites: pivot switched to Custom with the value that keeps the drawing exactly where it was (55 + 17 sprites). Sheets (Oki's walks, TakeGround, Capó) need nothing.
- `Background Campito v2.jpg` → `Background Campito v2.png` (same name, same `.meta`, same GUID: nothing loses its reference; saving a JPG again would lose quality).
- Not touched: Adventure Creator's textures, the 3 small 9-slice UI frames, textures under 128 px, anything already compressed.

**Checked** (Unity closed, batch 2020.3.49): every original pixel is identical inside the new PNGs (73/73); a snapshot of all 106 sprites before and after: same sprites, the drawing's position moved by at most 0.01 source pixel (rounding), sheets identical; all 73 import as DXT5/DXT1; console without errors. **Not checked:** how DXT looks on the hand-drawn gradients (Leo's list below). Sprite outlines in the Scene view are bigger on the padded props (transparent area; the Tight mesh doesn't draw it).

**To undo:** originals + `.meta` in `Not Used (Outside Unity)/Texture Originals (Before OKI-TEX1)/` (README there), or git. To undo only the compression of one texture: Inspector ▸ Compression ▸ None.

## 15. Credits wording and the Reset scene's PlayerStart (#OKI-CREDITS1, #OKI-PS1, 2026-12-02)

**Credits** (Leo: "Itch.Io en todos (mayus) y mejor poner los nombres y luego apellido. Es solo wording. Todos los idiomas."). `Scenes/Credits.unity`, both languages (the Spanish `Text` and its `OkiLocalizedText` English):
- Names first, then the surname: Jaime Galindo, Iván Jesús Mastrandea, Leonardo Jorge Monge, Marti Vercelli. Still in the same order (alphabetical by surname, as the line above them says).
- Every link written like `OsakaStudios.Itch.Io`: `Monsterdroid.Itch.Io`, `Diskeletton-Studios.Itch.Io`, `Martiver.Itch.Io` (the first word capitalised too, so the four match).
- Nothing else changed (roles, line breaks, font, layout).

**PlayerStart warning** (Leo pasted AC's "No default PlayerStart was found ..." from `SceneSettings.AssignPlayerStart`). Every AC scene has a default PlayerStart except `Reset.unity` (Default PlayerStart: None). Reset only runs "Engine: End game" and goes to the Main Menu, but Oki (AC's persistent player) is there for that frame, so AC warns. Reset got a `PlayerStart2D` at x -20 (off screen, like Video's), set as its Default PlayerStart. Ending 01-03 have no AC scene settings, so they cannot raise it.

## 16. F10 cheat panel (#OKI-CHEATS1, 2026-12-02)

Leo: "Me gustaria agregar los cheats con f10 como Noir! para acelerar el asunto, incluido acelerar el gameplay, walk. Igualito bah, con lo que se pueda poner."

`Scripts/OkiCheatPanel.cs`: same panel, look and rules as the other games' F10 panels (top-left, dark box, yellow titles, ON switches green, no scroll bar, every action logged `[Cheats] ...` and `[Diag] EVENT [Cheats]`). F10 opens / closes it in the Editor and in builds (web too); `OkiCheatPanel.CheatPanelEnabled = false` removes it from a build. Nothing to add to a scene: it creates itself.

| Section | What it does |
|---|---|
| QA | **Give all items**: every item of the Inventory Manager that Oki does not carry yet, one of each (AC's own Add). |
| Speed | x0.25 · x0.5 · x1 · x2 · x3 · x4 · x5 · x6, game speed through AC's `SetTimeScale` (AC's pause keeps working); put back after a scene change. |
| Walk | x1 · x1.5 · x2 · x3, Oki's walk and run speed only (his own values × the factor). |
| Cutscenes / Screen | **Auto-skip cutscenes** (a skippable cutscene ends the frame it starts, like AC's skip; dialogue choices stay) · **UI: hidden** (AC menus + cursor + every overlay canvas, for clean shots; put back while a save is written). This Play only. |
| Go to scene | The list of build scenes in a second box on the right; a jump goes through AC's scene change, turns every AC system on first and closes the panel. Items and variables stay as they are (a QA jump, not the route). |

Not ported (Oki has none of it): per-player items, versions (2019/2022/2026), mirrors, rain, avatars, CRT.

While the panel is open AC's Input, Interaction and Movement systems and the UI input module are off (a click on the panel does not walk Oki), and the pointer is shown; closing it puts back only what it switched off.

**Checked:** compiles with 0 errors for the Editor and for the player (WebGL defines), outside Unity with 2020.3.49's compiler. **Not checked:** in Play (Leo's list).

## 17. Console warnings after 15-16, and a read of every line of the game (#OKI-WARN1, #OKI-DIAG2, #OKI-TEXT1, 2026-12-02)

**Warnings Leo pasted, fixed:**
- *"PlayerStart 'PlayerStart2D' has no Camera On Start"* (Reset, from 15): Reset got a `GameCamera2D (Static)` (the same as Video's, with its own Constant ID), set as the PlayerStart's Camera On Start.
- *"Cannot play animation talk_U on Tobby"*: Tobby's Animator has no talk animation at all; his Talking animation name was `talk`, so AC looked for `talk_U` every time he spoke and nothing changed on screen. The name is now empty: AC plays his idle while he talks, which is what was already seen. No art added.
- *"Cannot play animation PajaritoWalk_U / PajaritoWalk_D"*: the bird has only `PajaritoWalk_R`, and both of its paths go to the right, diagonally (up-right and down-right), so AC picked Up or Down on the steep parts and the bird slid in its idle pose. `Pajarito.controller` got two states, `PajaritoWalk_U` and `PajaritoWalk_D`, that play the same `PajaritoWalk_R` clip: it flies to the right the whole way. No new art; if Leo draws up/down flights, they replace the clip in those states.
- *"Data for the ActionList 'On Start' was not saved because it has no Constant ID"*: Interior De La Nave's `On Start` got a Constant ID (439563) so AC can store it when the scene is left.
- *NullReferenceException in OkiDiagnostics.ProbeClicks* (#OKI-DIAG2): AC's `gameState` reads `KickStarter.playerInteraction` without checking it, and during a scene change it can be missing for a frame. The diagnostics read the state through `SafeGameState()` ("?" when AC cannot say).

**Every line of the game read** (Spanish and English, both scenes' hotspots, conversations in the order they play, the inventory's Examine lists). Fixed (translation, ours):
- "Caramelo Mentol" (the Tik Tak hotspot in the Interior) had no English: it showed in Spanish in English. Now **Mint Candy** (Speech Manager line 585).
- Morley's "Buen día será para ti o el perro." was "Good for you, or for the dog, maybe." Now "Maybe it's a good morning for you, or for the dog."

Found, not changed (the game's own writing; waiting for Leo):

| # | Where | What |
|---|---|---|
| 1 | Chatarrería, give Morley the **dirty** disc | He says "Por más que lo hayas limpiado sigue siendo un disco roto" (no matter how much you cleaned it). With the **clean** disc he only says the short line. The two look swapped. |
| 2 | Interior, the **Capó** (hood) | Its lines call it "tablero" ("Es un tablero...", "No puedo hablar con un tablero. Menos abierto."), in English "control panel", while the real Tablero (Control Panel, the computer) is another hotspot in the same room. |
| 3 | Inventory, **Cables** ▸ Examine | "No tengo idea de dónde los saqué ... No los puedo usar en mi nave", but Oki picks them up inside his ship saying "Estos cables me van a venir bien para reparar la nave". |
| 4 | Chatarrería, Tobby ▸ Tu edad | Two lines in a row say the same thing: "la cosa más emocionante ... fue contar pulgas en este contenedor" and "...y no hay nada que ... me haga emocionar más que ver si supero mi récord de pulgas en este contenedor". |
| 5 | Chatarrería, Bebedero ▸ Usar (dog there) | Tobby calls his own bowl "**ese** bebedero"; in his conversation it is "**este** contenedor". |
| 6 | Exterior, carrying the **Cables Tirantes** | Going into the ship takes them out of the inventory ("no puedo moverme mucho con ella encima"), but walking to the Chatarrería keeps them. |
| 7 | Interior: Cables, Capó (open) and Tik Tak hotspots | Each has a "use Cables on it" slot with no ActionList: using the cables there does nothing, not even a line. |
| 8 | Exterior, Mástil with cables ▸ Usar | Same lines as the Antena version, but Oki's animation is missing there (the Antena one has it). |
| 9 | Conversations | Some option labels end with a period ("Disco de reemplazo.", "Se te ve cansado.") and others don't ("Problemas con la nave", "Adiós"). |
| 10 | Interior, Tablero ▸ Usar | "tengo unos **supuestos** cables pelados" (supposedly) reads odd. |

Checked and fine: no line without English, no line missing from the Speech Manager, no Action that can never run, every NPC line spoken by the right character, the intro and the conversations in a sensible order.

## 18. Leo's answers to the 10 findings of 17, applied (#OKI-TEXT2, 2026-12-02)

Every text change is in both places AC reads it: the scene/asset (Spanish) and the Speech Manager (Spanish + English).

1. **Morley and the disc** (Chatarrería): the two Morley lines are swapped. Clean disc (line 386): "Sí, pero gratis no es. Necesito morrones. Por más que lo hayas limpiado sigue siendo un disco roto." Dirty disc (392): "Sí, pero gratis no es. Necesito morrones."
2. **Capó** (Interior): "tablero" → "capó", English "control panel" → "hood" in lines 119, 127, 156 ("No puedo hablar con un capó (. Menos abierto.)"), 142 ("Es un capó. Ahora que está abierto, creo que veo algo...") and 160 ("Es un capó. Probablemente tapa una parte importante de la nave..."). The real Tablero (148, 110, 237) keeps "tablero".
3. **Cables ▸ Examine** (Cables_Examine.asset, 527-528): "Son unos bonitos cables coloridos. Los saqué de mi nave y creo que me serán útiles." / "Pensé que me iban a servir para arreglar la nave, pero son suaves y resbalosos. Tal vez les pueda dar otro uso." (Oki picks them up in his ship saying they will help with the repair; now the examine follows that.)
4. **Tobby ▸ Tu edad** (352, 354): no repeated line any more: "Mira, lo más emocionante que me pasó en estos últimos milenios fue contar las pulgas en este bebedero." / "...y ahora nada me emociona más que intentar superar mi récord."
5. **Bebedero**: Tobby always says "este bebedero" (352, 356, 369; English "this water bowl"). "Contenedor" is gone from the game.
6. **Cables Tirantes** leave on any scene change: Exterior's `Chatarrería: Exit Right` now removes them before loading the scene (same InvSet as `Puerta: Exit Left`). These are the only two exits of the Exterior, the only scene where the item exists.
7. **Using the Cables** on three Interior hotspots that had an empty slot now answers (new lists, lines 586-588):
   - Cables (unreachable in normal play, the hotspot is gone once picked up): "No hace falta, ya los tengo."
   - Capó abierto: "Estos cables no sirven para los cables pelados. Necesito algo que los aísle." (points to the gum)
   - Tik Tak: "No tiene sentido atar un caramelo con cables."
8. **Mástil with cables ▸ Usar**: Oki's `OkiTakeGround` animation added between "Es corta..." and receiving the item, the same node and place as the Antena version (the node sits to the right in the ActionList editor). Its first line called the mast "una buena antena receptora" (copied from the Antena): now "Parece ser un mástil firme. Con cables. Y una ramita. Pero no se me ocurre qué hacer con él." (line 229).
9. **Conversation options all end with a period** (Spanish and English, lines 467-490): "Hola.", "Adiós.", "Tu edad.", "Volver al menú anterior.", "Problemas con la nave.", "Buen día.", "Bonitas vestimentas.", "Morley.", "Bebedero." ("Water bowl."). Questions and "..." stay as they are ("¿Aburrido?", "¿Morrones?", "Acerca de los repuestos...").
10. **Tablero ▸ Usar** (112): "cables pelados" stays (correct in Argentina); only "supuestos" is gone, the word that read odd: "Primero, tengo unos cables pelados que fueron masticados por las termitas-octo-roedoras." English: "First, I have some bare wires...".

Also fixed: the Speech Manager's `maxID` was still 584 after line 585 (Mint Candy, section 17) was added by hand, so AC's next "Gather text" could have reused 585. It is now 588.

Checked after the change: no duplicate or dangling fileIDs in the three scenes, Cables_Examine and the Speech Manager; every file loads as YAML; the Speech Manager has 515 lines with no repeated ID; a fresh dump of every dialogue shows only the changes above.

## 19. Slow scene changes: objects piling up every frame (#OKI-DIAG3, #OKI-PERF1, 2026-12-02)

Leo: "tarda una bocha en cargar la siguiente escena", everywhere. What the Editor.log shows (Oki and Noir run at the same time and write the same Editor.log; the Oki lines are the [OkiDiag] ones):
- Loading a scene itself is quick, but Unity frees every unused object at each scene change, and that pile grows with the time spent in the scene: about **8-18 objects per frame**, in every scene (Main Menu too). After 97 s in the Chatarrería, going back to the Exterior had to free **577,532 objects**: UnloadTime 733 ms, Integration 3,015 ms, then a **4,382 ms** frozen frame and another of 422 ms (about 5 s). After 14 s in a scene the same change takes about 0.3 s.
- Not the F10 panel (the pile is there in the log before the panel existed) and not the two diagnostics scripts (they create no objects per frame).
- To find the cause, `OkiDiagnostics` now writes two reports (the first version, every 10 s, said nothing in Leo's 32 s test because a scene change in between freed the pile): **OBJECTS**: 2 s after each scene loads every loaded object is counted by type, and when leaving the scene the types that grew are logged with the names of the newest ones; **SLOW FRAME**: every frame over 200 ms is broken down by Unity's own timers (loading, scripts, rendering, audio, garbage collection). `WatchObjects` / `WatchSlowFrames = false` turn them off once fixed. Compiled for player and Editor: 0 errors.
- Leo's 32 s test (2026-12-02 12:20, normal speed) also showed that **entering the Exterior always freezes 1.3-1.5 s** after its 0.4-0.6 s load, even with almost nothing to free; the Chatarrería freezes 0.14 s and the Interior 0.28 s. Not the audio (no Decompress-On-Load clip is used in any scene) and not the walkable area (76 + 14 points).

Web build, separately: Player ▸ WebGL memory size is 32 MB, the live itch build still has uncompressed textures (compression came after it, section 14), and the browser decodes whole audio clips on each scene load (AMB - Viento 1:47, SFX - Creaks Y Pájaros 2:15, SFX - Spaceship 1 1:18). To do with the next web build.

**Found and fixed (#OKI-PERF1).** Leo's second test (12:25) named it: `OBJECTS in 'Exterior De La Nave' ... AnimEngine_SpritesUnity +9396` in under 2 s, the same in every scene (~16 per frame). Adventure Creator's `Char.GetAnimEngine ()` calls `ResetAnimationEngine ()` on every call **in the Editor only** (`#if !UNITY_EDITOR` guard), and that compared `animEngine.ToString ()` with `"AnimEngine_SpritesUnity"`. A ScriptableObject's ToString () is `" (AC.AnimEngine_SpritesUnity)"`, so it never matched: a new engine was created (and declared again) on every call, and Unity freed the whole pile at the next scene change. Builds were not affected (there the engine is only made when missing).
- Fix, in `Char.ResetAnimationEngine`, `ActionAnim` and `ActionCharAnim` (same comparison): compare the engine's type name (`GetType ().Name` or `FullName`) with the class name. Each has the original line in a comment. Compiled for player and Editor: 0 errors.
- **To undo:** put back the three `// Original:` lines.

**The Exterior's own freeze (1.2-1.4 s on every entry):** Leo's third test (13:00) confirmed the leak fix (every OBJECTS line: "nothing piled up"; each scene change now frees about 300-430 objects). The freeze is **inside the game**, not the Editor: `PlayerLoop` 1,214-1,365 ms of a 1,226-1,372 ms frame (Interior: 238 ms). Unity's named timers cover only ~0.27 s of it (`EarlyUpdate.UpdatePreloading` / `Loading.AwakeFromLoad`); none of the script, rendering, audio or physics timers in the list passed 15 ms. So SLOW FRAME now times **every timer Unity has** (each script's Update/Start/Awake, coroutines, loading, rendering), picked up again at each scene load, and reports the 30 biggest: the second visit to the Exterior names the part that takes the ~1 s. Compiled for player and Editor: 0 errors.

**Found and fixed (#OKI-PERF2).** Leo's fourth test (2026-12-02, "para mí está igual") named the freeze: `EarlyUpdate.ScriptRunDelayedStartupFrame 1,098-1,760 ms | Physics2D.OverlapCircleAll 855-1,305 ms` on the Exterior (Interior: 335 / 214 ms). Adventure Creator's 2D pathfinding (`NavigationEngine_PolygonCollider`) builds a table of which NavMesh points can see each other, testing every pair with a row of Physics2D circle checks every 0.04 units (Accuracy 1); the Exterior's walkable area is 30 units wide with 76 points plus a 14-point hole. On the first frame AC built that table about **six times** (engine reset, NavMesh TurnOn, the saved NavMesh turned on twice, RememberNavMesh2D clearing and re-adding its hole) and only the last one was ever used; meshes with Character evasion (Interior, Chatarrería) never read it at all.
- Fix, in `NavigationEngine_PolygonCollider`: `ResetHoles` now only marks the table as pending; it is built once, the first time a path needs it, from the same points and colliders (same paths as before). Meshes with Character evasion no longer build it. A built table is kept for the session by its exact points, so coming back to a scene costs nothing. Compiled for player and Editor: 0 errors.
- **To undo:** put back the three `// Original: CreateCache (p);` lines and remove the `EnsureCache` line in `GetPointsArray`.
- Left as is: with Character evasion on, AC still tests all pairs on every click to walk (Interior / Chatarrería, about 50 ms per click).
- **Confirmed** by Leo's fifth test (2026-12-02, "Ahora sí anda"): 6 entries into the Exterior and several into the Interior and Chatarrería, none with a frame over 200 ms (before: 1.2-2.2 s on every Exterior entry). The one slow frame left (2.2 s in the Interior at 57 s) shows only `Idle 33 ms`: the Editor waiting outside the game, not the game. `WatchObjects` and `WatchSlowFrames` are now off (the slow-frame report times about 2,560 Unity timers on every frame); set them back to true to measure again.

## 20. DOTween warning when a subtitled video is left mid-fade (#OKI-DOTW1, #OKI-TOOLS4, 2026-12-02)

Leo's Console: `DOTWEEN ► Target or field is missing/null () ► The object of type 'Text' has been destroyed but you are still trying to access it`, from `SubtitleDisplayer.Fade` (line 112). The subtitle fade is a plain `DOTween.To` on the Text's colour with no target, so when the scene changes in the middle of a fade (the video skipped or ended) the Text is destroyed and the tween keeps setting its colour. Fix: the tween gets `.SetTarget(text).SetLink(text.gameObject)`, so DOTween kills it together with the Text's GameObject (the coroutine waiting on it ends as well). Original line kept in a comment. It was the only DOTween tween in the game's scripts. Compiled for player and Editor: 0 errors.

Also in this round: Leo confirmed Tools ▸ Demigiant now sits right under Tools ▸ Checkers (13.6.2, "Si, ahora sí").

## 21. itch.io: "Last update" line (#OKI-ITCH3, 2026-12-02)
Leo: "poné Last update ... cuándo subí por última vez la build de Windows" and "Oki va a ser HOY la nueva, poné 2 de dic". Under the release line of the itch description, in both languages: **Última actualización:** 2 de diciembre de 2026. / **Last update:** December 2, 2026. (The v2.0 Windows upload was 2026-12-02 01:54 UTC; the date is the new build Leo uploads today.) Nothing else on the page changed. **To do (Leo):** after a new upload, change the date; to undo, delete the two lines.


## 22. itch.io: the v2.0 builds replace every old upload (#OKI-ITCH4, 2026-12-02)
Leo: "oki chau todo a la basura por los nuevos" / "Tenes tambien todos los zips de oki para reemplazar. Todos. Acordate, 5 USD, que siempre empiecen los juegos a cargar, Last update".
- **Uploaded with itch's web uploader (Edit project > Upload files), so the downloads keep Leo's file names:** `Oki & El Disco Dorado v2.0 (Windows).zip` (Windows), `Oki & El Disco Dorado v2.0 (Mac).zip` (macOS), `Oki & El Disco Dorado v2.0 (Linux).zip` (Linux), `Oki Y El Disco Dorado v2.0 (Web).zip` (played in the browser). The web zip has `index.html` at its root (the itch index that fills the 960x600 frame) and "Y" instead of "&", because "&" breaks the web build's file names.
- **Deleted (7):** the hidden v1.0 Windows / Mac / Linux zips, and the four v2.0 zips sent earlier today with butler, which downloaded as `okiyeldiscodorado-windows.zip` and so on (itch can only change a display name, never the file name).
- Same page settings as before: $0 or donate with **$5.00 suggested**, the web build **starts loading by itself** (autostart), "Last update: December 2, 2026" (section 21).
- Checked live: the page starts the game by itself and reaches the main menu (New Game / Load Game / Credits).
- **To undo:** not possible for the deleted files; upload them again from a backup.

## 23. WebGL template "Itch Embed": web builds come out ready for itch (#OKI-WEB3, 2026-12-05)
Leo wanted every web build to fit itch's frame with no hand edits. Until now the project built with Unity's Default WebGL template, which draws the game at fixed pixels (960x600) with a Unity footer underneath; the v2.0 web build on itch (upload 21029655, 2026-12-02) only looks right because its `index.html` was replaced by hand (section 10; that file is kept in the marketing repo at `Marketing/Itch.io Pages/Oki & El Disco Dorado/Web Build (itch index.html)/index.html`). The next web build would have brought the footer back.
- **New:** `Assets/WebGLTemplates/Itch Embed/`, a copy of every file of Unity 2020.3.49f1's Default template (`Editor/Data/PlaybackEngines/WebGLSupport/BuildTools/WebGLTemplates/Default`: `index.html`, `thumbnail.png`, `TemplateData/` with `style.css`, `favicon.ico` and 8 images). Only `index.html` differs from Default; the rest is byte-identical. Unity writes the folder's `.meta` files the first time it opens the project.
- **Changed lines in `index.html` (diff against Default):**
  - line 6: `<title>Unity WebGL Player | {{{ PRODUCT_NAME }}}</title>` → `<title>{{{ PRODUCT_NAME }}}</title>` (the tab shows only "Oki & El Disco Dorado").
  - line 9, new, right after the `TemplateData/style.css` link: `<style>/* itch embed: the game fills the frame, no Unity footer */html,body{margin:0;width:100%;height:100%;overflow:hidden;background:#000}#unity-container.unity-desktop{position:absolute;left:0;top:0;width:100%;height:100%;transform:none}#unity-canvas{display:block;width:100%;height:100%;background:#000}#unity-footer{display:none}</style>`.
  - line 13: the canvas gets `tabindex="-1"` (`<canvas id="unity-canvas" width={{{ WIDTH }}} height={{{ HEIGHT }}} tabindex="-1"></canvas>`), as in the hand-fixed file: a click on the game gives it the keyboard inside itch's iframe.
  - lines 92-93 (desktop branch): `canvas.style.width/height = "{{{ WIDTH }}}px"/"{{{ HEIGHT }}}px"` → `"100%"`.
- **Checked against the hand-fixed file:** filling the template's tags with this build's values (960x600, the "Oki Y El Disco Dorado v2.0 (Web)" file names, company and product name) gives exactly the hand-fixed `index.html`, line for line. Two differences remain, both expected: Unity writes the "&" of the product name as is in `<title>` and in the (hidden) footer title, where the hand-fixed file has `&amp;` (browsers show the same text); and `productVersion` now comes out "2.0" (Player ▸ Version is already 2.0), where the hand-fixed file says "1.0". The mobile branch, the loading bar and the fullscreen call are Default's, as in the hand-fixed file.
- **Selected:** `ProjectSettings/ProjectSettings.asset` `webGLTemplate: APPLICATION:Default` → `PROJECT:Itch Embed` (Player ▸ Resolution and Presentation ▸ WebGL Template shows "Itch Embed"). Written with the project closed in Unity (checked: no Unity.exe had `-projectpath` on this repo); a copy of the file as it was (identical to the committed one) was kept outside the repo.
- **Opened in Unity (2026-12-05, Leo):** the 12 template files imported with no error, Unity wrote the 15 `.meta` files (`Assets/WebGLTemplates.meta` included) and kept `webGLTemplate: PROJECT:Itch Embed`.
- **Not done (at the time):** no build, nothing on itch, nothing committed. Built and uploaded later the same day: section 24.
- **Itch, after any re-upload of the web build:** itch drops the "This file will be played in the browser" tick when the web zip is replaced: tick it again. Keep the zip's name (`Oki Y El Disco Dorado v2.0 (Web).zip`, never "&" in the build folder or zip name, because Unity names the files in `Build/` after the build folder) and upload it with itch's web uploader (Edit project ▸ Upload files), not butler, so the file name stays Leo's (section 22). Then check embed 960x600, fullscreen button, autostart, and the "Last update" date (section 21).
- **To test (Leo):** open the project in 2020.3.49f1, Player ▸ WebGL Template = "Itch Embed"; build WebGL to a folder without "&", Build And Run: the game fills the browser window with no footer and the tab is titled "Oki & El Disco Dorado"; open the built `index.html` in a text editor: the `<style>` line is there and there is no "Unity WebGL Player". Upload the zip as above and check the page on itch.
- **To undo:** Player ▸ WebGL Template back to "Default" (or `webGLTemplate: APPLICATION:Default`) and delete `Assets/WebGLTemplates/` with its `.meta`.

## 24. itch.io: first web build made with "Itch Embed" (#OKI-ITCH5, 2026-12-05)
Leo built WebGL with the "Itch Embed" template (section 23) and the zip replaced the web upload on itch. This is the first build made with the template, and it works: no hand edit to `index.html`.
- **The zip:** `Oki Y El Disco Dorado v2.0 (Web).zip` (same name as before), 195,167,341 bytes, SHA-256 `e59849245286e2b65171a5ea556e195c5202e425b3cf236f8f9de9fd464a18f5`. Its `index.html` comes straight from the build with the itch `<style>` line, the title "Oki & El Disco Dorado" and the canvas `tabindex="-1"`.
- **Uploaded** with itch's web uploader (Edit project ▸ Upload files), same file name (section 22). itch replaced the previous web upload **21029655** with **21122698**. Windows / Mac / Linux untouched (21029565 / 21029593 / 21029620).
- **itch dropped "This file will be played in the browser"** on the new upload, as expected (section 23): ticked again and saved. Embed unchanged: 960x600, the game starts loading by itself (autostart).
- **Checked live:** the page plays 21122698; it starts by itself and fills the 960x600 frame with no Unity footer. Leo confirmed it too: "arranca solo y no lo muestra" (the Unity bar).
- **"Last update" moved to today** (Leo: "Sí, poné última actualización hoy"): the itch description now says **Última actualización:** 5 de diciembre de 2026. / **Last update:** December 5, 2026. (it said December 2, section 21). The only change in the description (same length, 3770 characters); checked on the public page.
- **Question (Leo), nothing changed; closed below ("dejalo como venga"):** the main menu now shows in **English** (NEW GAME / LOAD GAME / CREDITS); earlier on 12-05, with upload 21029655, it showed in Spanish (NUEVA PARTIDA / CARGAR PARTIDA / CRÉDITOS). On 12-02 the same old upload had shown it in English (section 22). What the repo says:
  - Nothing that picks the language changed since the v2.0 builds: no commit after 2026-12-02; `MainMenu.cs` and `OkiLocalizedText.cs` only gained tooltips (#OKI-TIPS1); the Speech Manager still lists Español (0, the original) and English (1), with only English line wording edited (#OKI-TEXT2); the uncommitted `ProjectSettings.asset` change is the WebGL template line alone.
  - The start language is decided once, in `MainMenu.Start` (#OKI-EN1, section 7): if PlayerPrefs has no `OkiLanguageChosen`, it saves that key and sets English unless `Application.systemLanguage` is Spanish. After that the saved AC Options language wins until the player changes it in Options ▸ Language. `OkiLocalizedText` (the menu buttons) follows that language.
  - In a web build `Application.systemLanguage` is the **browser's** language, not the computer's (Unity 2020.3 reads `navigator.userLanguage || navigator.language`: `WebGLSupport/BuildTools/UnityLoader/UnityLoader.js`, used by `lib/SystemInfo.js`).
  - In a web build PlayerPrefs live in the browser's IndexedDB, in a folder Unity names after the page's URL (Unity's documented `/idbfs/<md5 of the page's folder URL>`); itch serves each upload from its own URL (with the upload number), so **a new upload starts with empty PlayerPrefs**: the first-launch rule runs again, and saves made in the browser with the old upload do not carry over to the new one.
  - Most likely, then: the Spanish menu came from a language already saved in that browser for upload 21029655 (chosen in Options, or a first launch in a Spanish browser); upload 21122698 started from zero in a browser that is not in Spanish, so English. This is the designed behaviour, not a change in the build. Not tested here (nothing touched on itch): opening the page in a browser set to Spanish, in a private window, should show the menu in Spanish.
  - If Leo wants another rule (always Spanish first, for example), it is a one-line change in `MainMenu.Start`; not done.
  - **Decided (Leo, 2026-12-05): "dejalo como venga".** The start language stays as it is (#OKI-EN1: English unless the computer or browser is in Spanish). Question closed, nothing changed.
- **To undo:** replace the web zip with an older web build (itch keeps no copy of a replaced file; Leo's own copy, if any), same name, web uploader, and tick the browser box again; the date: set both lines back to 2 de diciembre / December 2, 2026.

## 25. Company Name = "Osaka Studios" (#OKI-COMPANY1, 2026-12-05)
Leo: "Oki no tiene Osaka pero debería". Player ▸ Company Name held the list of the four authors instead of the studio; Leo's other projects use "Osaka Studios".
- **Changed:** `ProjectSettings/ProjectSettings.asset` `companyName: "Leonardo Jorge Monge - Marti Vercelli - Iv\xE1n Mastrandea - Jaime Galindo"` (two lines in the file; `\xE1` is "á") → `companyName: Osaka Studios` (one line). Product Name ("Oki & El Disco Dorado"), Version (2.0) and everything else untouched. Written with the project closed in Unity (checked: no Unity.exe had `-projectpath` on this repo); a copy of the file as it was kept outside the repo; LF line endings kept, as committed.
- **What reads it (checked in the repo):** no script of the game reads `Application.companyName` or the old text. The credits do not depend on it: `Credits.unity` has its own text (Spanish and English), so they still show the four names. The only other user is the "Itch Embed" template (section 23): `index.html` passes `companyName: {{{ JSON.stringify(COMPANY_NAME) }}}` to Unity's loader, so the next web build's `index.html` says "Osaka Studios" there.
- **Warning, not fixed (Leo's call): the next desktop build will not find the v2.0 saves and settings.** On Windows, Mac and Linux, Unity names the folders where a build keeps its data after Company Name + Product Name:
  - **Save files:** Adventure Creator writes them as files (`SaveFileHandler_SystemFile`) into `Application.persistentDataPath` (`SaveSystem.cs` defines `SAVE_IN_PLAYERPREFS` only for web and consoles; prefix "Oki & El Disco Dorado" from the Settings Manager). Windows `%USERPROFILE%\AppData\LocalLow\<Company>\Oki & El Disco Dorado\`; Mac `~/Library/Application Support/<Company>/Oki & El Disco Dorado/`; Linux `~/.config/unity3d/<Company>/Oki & El Disco Dorado/`. Unity's `Player.log` lives in the same folder.
  - **PlayerPrefs:** Adventure Creator's Options (`OptionsFileHandler_PlayerPrefs`: language, volumes, subtitles, save profiles, `AC_ActiveProfile`), `OkiLanguageChosen` (`MainMenu`, #OKI-EN1) and Unity's own window size / fullscreen. Windows registry `HKEY_CURRENT_USER\Software\<Company>\Oki & El Disco Dorado`; Mac `~/Library/Preferences/unity.<Company>.Oki & El Disco Dorado.plist`; Linux `~/.config/unity3d/<Company>/Oki & El Disco Dorado/prefs`.
  - So the first desktop build with "Osaka Studios" looks in new, empty places: Load Game shows none of the v2.0 saves, Options are back to their defaults, the window opens at its default size, and the first-launch language rule runs again (English unless the computer is in Spanish). Nothing is deleted: the v2.0 data stays under the old company name. A player who wants it back copies the old folder over the new one (on Windows also the registry key); a one-time copy at startup could be scripted. Not done.
  - **The builds on itch today keep the old name** (Windows / Mac / Linux 21029565 / 21029593 / 21029620 and web 21122698 were built before this change): nothing changes for players until the next build is uploaded.
  - **Web:** there Adventure Creator keeps saves and Options in PlayerPrefs (`SAVE_IN_PLAYERPREFS`), which live in the browser's IndexedDB under a folder named after the page's URL (section 24), not the company name. And every new itch upload already starts empty (section 24). So the rename itself costs nothing extra on the web.
  - **In the Editor** too: Play's PlayerPrefs are `HKEY_CURRENT_USER\Software\Unity\UnityEditor\<Company>\Oki & El Disco Dorado` and `persistentDataPath` follows the company, so the first Play after this change starts with no saves and runs the first-launch language rule again.
- **To test (Leo):** open the project in 2020.3.49f1, Player ▸ Company Name shows "Osaka Studios"; the Console has no errors.
- **To undo:** Player ▸ Company Name back to "Leonardo Jorge Monge - Marti Vercelli - Iván Mastrandea - Jaime Galindo" (or, before committing, `git checkout -- ProjectSettings/ProjectSettings.asset`). Builds made with the old name find the v2.0 data again.
