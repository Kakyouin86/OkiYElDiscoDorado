# Oki Y El Disco Dorado: changelog 2026-12-24, F2 panel, menu click, tools, Not Used

## Summary

The F2 panel keeps its clicks and keys and no longer leaves its marks in a save, it changes the language, a button let go outside is no longer pressed by the next click, one line of Spanish, shared tools fixed, four new fonts, unused files marked, no black screen while editing, Settings hides what does nothing (#CHEAT-CLICK1 #CHEAT-INPUT1 #CHEAT-CLOSE2 #CHEAT-LANGUAGE1 #CHEAT-SAVE1 #CHEAT-SAVE2 #CHEAT-SCENE1 #OKI-SUBMIT1 #OKI-LANG2 #TOOLS-FIX24 #BUILD-ALL12 #FONTS-EVEN1 #OKI-NOTUSED1 #EDIT-BLACK1 #SETTINGS-HIDE1 #OKI-OPEN-NEXT1 #GIT-EOL1).

Committed on 2026-12-25 at Leo's word, before his own test.

## Description

**F2 panel, clicks and keys.** A click on the panel could also press the menu button behind it, and the click or Esc that closed the panel could reach the game. Now the menus read from a mouse and keys that do nothing while the panel is open, and the game stays off until that click or key is let go. The screens that any key skips (`ChangebtwScenes.cs`) and the openings (`OkiOpening.cs`) ask `OkiCheatPanel.BlocksGameInput`.

**F2 panel, language (#CHEAT-LANGUAGE1).** A new row with the two languages: the same setting as Options. The row is also in Tools ▸ Oki Y El Disco Dorado Settings, where the cheat buttons now have the explanation of the panel as their tooltip.

**F2 panel and saves.** Adventure Creator writes in every save which of its systems are on, the game speed and Oki's walking speed.

- A save made with the panel open came back with no hotspots and no walking (#CHEAT-SAVE1).
- A save made with a Speed or Walk cheat on came back fast, with the panel saying x1 (#CHEAT-SAVE2).

Now all of it goes back to normal while the save is written, and comes back after it. A save made before this fix is put right when it is loaded.

**F2 panel, scenes without hotspots (#CHEAT-SCENE1).** After playing, opening the panel in an opening gave a red error (NullReferenceException). It was there before today. The same can happen in any scene with no hotspots. Fixed.

**F2 panel, Hide UI.** Its text said not to save while the UI is hidden. Such a save comes out right, so the warning is gone.

**Menu click (#OKI-SUBMIT1, 2026-12-25).** A button of the main menu pressed and let go outside of it was pressed by the next click anywhere, even on nothing: the left mouse button was also "Submit", the key that presses the selected button. Submit is now only Enter, Space and the gamepad. A normal click on a button works as before, and a click still skips the videos. (`ProjectSettings/InputManager.asset`)

**Spanish (#OKI-LANG2, 2026-12-25).** The game is in Argentine Spanish and stays so (Leo). One line was left out of the revision of 2026-12-13, ID 286: "Aquí es donde nacen las plantas que cultivo" is now "Acá es donde nacen las plantas que cultivo", in `05 - Exterior De La Nave` and in the Speech Manager. On December 24 39 lines were made neutral for some hours; they are back as they were, letter by letter.

**Shared tools (#TOOLS-FIX24, #BUILD-ALL12).** Nine files updated: Asset Renamer, Asset Usage Finder, Build, Trailer Tools, Hierarchy Color, Missing Reference, Scene Defaults and Sprite Settings checkers, Unused Asset Analyzer. The copies here had nothing of their own.

**Fonts (#FONTS-EVEN1).** Nintendo NES Font v2, display font Arcade, display font Big v2 and display font Upright, as "(Not Used)", with the shared GUIDs.

**Not Used (#OKI-NOTUSED1).** What no build scene, setting or `Resources` file reaches is renamed "(Not Used)", with its `.meta` and its GUID: 100 files and the folders `Brain` (233 files) and `Bird` (2 files). Nothing deleted.

**Editing.** The Fade Screen of the openings, the main menu and the story screens no longer covers the Scene and Game views (#EDIT-BLACK1). Settings has the option to show it: Editor ▸ Edit Mode Black Screens. Settings also hides Cheat Panel Key when the panel is Off, and the list of icons when the icons are Hidden (#SETTINGS-HIDE1).

**Opening (#OKI-OPEN-NEXT1).** If Next Scene is missing from Build Settings, the opening looks for the first scene that is not an opening. It still looked for names that start with "Opening", so it would have loaded the opening again. Six fields without a tooltip have one.

**Names.** In `05 - Exterior De La Nave`, "Mástil Con Cables Colgando Hotspot2D (1)" is now "... - 02". The game finds it by reference, not by name.

**Git (#GIT-EOL1).** `.gitattributes`: git keeps the line endings of text files even.

## Files marked "(Not Used)"

- `Action List`: CargarPartidaGuardada_BackButton_OnClick 1.asset, OkiTakeGround.asset
- `Backgrounds`: Background Campito (Frame v1).png, Background Campito (Frame v2).png, Background Campito (Viejo) (Frame).png, Background Campito (Viejo).png, Background Chatarrería (Viejo).jpg, Background Espacio 01.png, Background Espacio 02.png, Background Nave (Exterior) (Frame).png, Background Nave (Exterior).png, Background Nave (Interior) (Viejo).png, Background Unión Exterior Con Chatarrería (Frame).png, Background Unión Exterior Con Chatarrería.png, Referencia Escenarios.JPG
- `Characters/Dog`: Tobby (Boceto).png, Tobby - 02.png
- `Characters/Oki/OkiIdle`: OkiIdle_L.png, OkiIdle_L07.png, OkiIdle_R.png, OkiIdle_R07.png
- `Characters/Oki/OkiTakeMid`: OkiTakeMid_L.png, OkiTakeMid_R.png
- `Characters/Oki/OkiThrow`: OkiThrow_R01.png, OkiThrow_R02.png
- `Characters/Oki/OkiWalk`: OkiWalk (Down).png, OkiWalk (Left).png, OkiWalk (Right).png, OkiWalk (Up).png
- `Characters/Pajarito`: Pajarito (Referencia 01).gif, Pajarito (Referencia 02).png
- `Interactions`: RamitaConCables_Unhandled_Interaction.asset
- `Music`: AMB - Viento Que Sopla.mp3, AMB - Wind Chimes.mp3, Far Away Puzzle Places - 01.mp3, SFX - Presurizado 1.mp3, SFX - Presurizado 2.mp3, SFX - Spaceship 2.mp3, SFX - Spaceship 3.mp3
- `Props`: AVGN - 02.png, Agujero - 02.png, Cables.png, Caca (Referencia).gif, Caca - 01.png, Caca - 09.png, Caca - 10.png, Caca - 11.png, Caminar - 01.png, Caminar - 02.png, Cursores - 01.png, Cursores - 02.png, Disco De Oro B.png, Disco Limpio.png, Disco Sucio.png, Hablar - 01.png, Hablar - 02.png, Mano - 01.png, Mano - 02.png, Mano - 03.png, Mano - 04.png, Mano - 05.png, Mano - 06.png, Mirar - 01.png, Mirar - 02.png, Mástil.png, Palanca v2.png, Planta Morrones - 01.png, Ramita.png, Semillas v2.png
- `UI/ActionLists`: DeselectInventory.asset
- `UI`: Box - 01.png, Box - 02.png, Box - 03.png, Coin - 01.png, Congratulations! - 01.png, Fantasy Map - 01.png, Foxy's Tale - 01.png, Hearts - 01.png, Life Bar Container - 01.png, Life Bar Container - 02.png, Life Bar Container - 03.png, Life Bar Container - 04.png, Life Bar Container - 05.png, Life Bar Container - 06.png, Life Count - 01.png, Numbers - 01.png, Portraits - 01.png, Portraits - 02.png, Portraits - 03.png, Portraits - 04.png, Portraits - 05.png, Portraits - 06.png, Portraits - 07.png, Portraits - 08.png, Press Enter - 01.png, Rose Of The winds - 01.png, Title Placeholder - 01.png, UI - 04.png, Voyager Golden Disc - 01.jpg, Voyager Golden Disc - 03.png
- `Characters`: Brain, Bird

Left with their names although no scene uses them: the two `Los Manny Calavera Logo` jpg (the opening's builder and the cover's script read them), the Adventure Creator `ManagerPackage`, the font sheet and shader of Arcade Tall, licences and DOTween.

## Values before

- `ProjectSettings/InputManager.asset`, first "Submit": Alt Positive Button was `mouse 0`. Now empty.
- `ChangebtwScenes.cs`, `OkiOpening.cs`: asked `OkiCheatPanel.IsOpen`. Now `BlocksGameInput`.
- `OkiOpening.LoadNext`: `StartsWith("Opening")`. Now `Contains("Opening")`.
- `OkiCheatPanel.MuteAc`: always called `SetInteractionSystem(false)`. Now only where there are hotspots.
- Everything else is in git, commit ee1ca734.

## Checked

In a copy of the project, Unity 2020.3.49f1, from the command line, with no window:

- Compiles with 0 errors and 0 warnings.
- Played from Opening 01: the opening goes to the main menu by itself, New Game goes to `03 - PreLoad 01`. Then each of the 15 scenes, loaded one by one: the F2 panel opens, blocks the game, closes and gives the input back. 0 exceptions, 0 errors.
- With a pretend mouse in the main menu: a click over a button with the panel open does not press it. A click on a button presses it once, when let go; pressed and let go outside, the next click on nothing presses nothing.
- The Spanish lines read again, all of them: no neutral line left, apart from the "usted" of 424 and 425 and the quote of the tutorial, kept on purpose since 2026-12-13.
- Language row: the menu changes to NEW GAME and to NUEVA PARTIDA.
- A save written in the ship with the panel open, UI hidden, Speed x2 and Walk x2: in its data every system is on, speed 1, walk 4, run 7. After it, the cheats go on.
- The data of a save made before the fix (systems off, everything x2), loaded in the same scene: hotspots, walking and speeds are normal again.
- The Fade Screen is hidden in the 10 scenes that have one, and no scene is marked as changed.
- Nine checkers of Tools ▸ Checkers: no missing scripts or references, the 15 build scenes clean. 11 more items of Tools open without errors.
- Every line of the Speech Manager is the same as its source (388 pairs). No repeated GUID, no file without its `.meta`.

## Not checked

- Anything seen with the eyes: how the panel, the Settings and the new texts look, and if every text fits.
- The real mouse and the real F2 and Esc keys.
- Changes of scene made by Adventure Creator (doors, Load Game): without a window they never finish. So a save loaded from the Load Game screen was not played.
- Builds, the web, and the Mac text in a build.


## If something fails

- **A menu or hotspot does not answer after closing F2:** `ReturnGameInput` in `OkiCheatPanel.cs`. Look for "[Cheats] Panel closed" in the log.
- **Oki too fast or too slow after loading:** `HealWalk` in `OkiCheatPanel.cs`. It only acts when the save has exactly his speed times 1.5, 2 or 3.
- **A picture is missing:** the renamed files keep their GUID; the list is above.

## To test (Leo)

1. Main menu: F2, click on the panel over a menu button: the button must not be pressed. Click outside over New Game: the panel closes and the game does not start.
2. F2 ▸ Language: English, then Español. The menu changes at once.
3. In the ship: F2, Speed x2 and Walk x2, close, save, set both to x1, load that save. Oki must walk at his normal speed, and the hotspots must answer.
4. Save with F2 open, close the game, open it and load: hotspots and walking work.
5. Video screens: F2 opens the panel and does not skip the video; Esc, or a click outside, closes the panel and does not skip it either. With the panel closed, any key skips it.
6. Talk to Morley and Tobby, and read the letter: the Spanish is Argentine. Outside the ship, look at the place of the plants: "Acá es donde nacen las plantas...".
7. Open `02 - Main Menu` in the Editor, not in Play: no black screen over it.
8. Main menu: press Credits, let go outside of it, then click on an empty place: nothing opens. Click on Credits: it opens.
9. Videos: a click still skips them.
