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
- **To test:** on itch, New Game → the Historia Del Disco movie plays (and Científica / Video later).
- **To undo:** restore the original `if (!string.IsNullOrEmpty (movieURL))` line.
