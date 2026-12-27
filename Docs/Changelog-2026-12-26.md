# 2026-12-26: final pass before the 2.01 builds

Leo wants the game closed. It was checked again from the files and played in web builds, as a phone (812x375 and 667x375) and as a computer (960x540). The version stays at 2.01. What follows was wrong or missing.

## 1. The game pauses by itself when its page is hidden (`#AUTO-PAUSE1`)

- **What:** on a phone or tablet, a call, another app or tab, or a locked screen opens the game's own pause. The player comes back to it and touches Continuar. A computer does not pause, and neither does a click outside the game.
- **Why:** Leo said yes ("Sí, en los tres"). Before, the first frame after coming back was worth 0.33 seconds: Oki went on walking, and a finger that was down stayed "pressed".
- **Files:** `Assets/Plugins/WebGL/GamePageHidden.jslib` (new), `OkiTouchControls.cs` (`WatchPage`, `AskPage`, `ForgetFinger`, `ForgottenIsDown`), `OkiSettings.cs` and `Assets/Resources/OkiSettings.asset` (`Pause When Hidden`, On). `Touch Controls` is now written in that asset too: it was missing, and only the default in the code made it On.
- **What it does at each moment** is what the pause key does there: in play, in a cutscene and in the choices of a dialogue, the pause opens and everything waits. In the openings, the main menu, its list of saves, the videos, the credits and the endings, nothing.
- **Checked:** Oki moves 0 and the clock advances 0 (before: 1.1 units and 0.33 s). Two hides in a row, already paused, only a loss of focus, setting Off, a finger held during the hide, a save made in the same moment, a hide with the F2 panel open. As an iPhone, an iPad (it says it is a Mac), an Android phone; not on Windows with a touch screen.
- **To undo:** `Pause When Hidden` = Off in the settings.

## 2. A call in the middle of a video no longer skips it (`#MOVIE-HIDDEN1`)

- **Why:** a phone may stop the video of a hidden page. Adventure Creator took that for the end of the video and went to the next scene: the player lost the introduction.
- **What:** on coming back the video goes on from where it was. One that did end is left alone. `OkiTouchControls.cs`, `GoOnWithMovie`.
- **Checked:** the three videos, stopped by the page as a phone would. Before: the next scene, in the three. Now: it goes on, with its sound.

## 3. Subtitles that were late (`#SUBS-LATE1`)

- After a jump of the video, the lines already past were shown one by one. Now they are thrown away together. `SRTParser.cs`, `GetForTime`. Checked by reading and with the video of the disc playing normally.

## 4. A sharp picture on the phone (`#WEB-PHONE1`)

- **Why:** the web page asked for one dot per point, and a phone has 2 or 3. The picture was drawn small and stretched: blurry letters and lines. It was Unity's default, not a decision.
- **What:** up to 2 dots per point. `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** same memory. With no graphics card at all, 33 to 42 frames per second (62 to 69 before).
- **To undo:** `config.devicePixelRatio = 1` in that file. If a phone runs slow, 1.5.

## 5. The F2 panel

- **A click outside closes it on the whole screen (`#CHEAT-CLOSE3`).** On the right half it did nothing.
- **Esc closes only the panel (`#CHEAT-ESC1`).** It also opened the pause; with the pause open, it closed the pause too.
- **Go to scene from the pause (`#CHEAT-PAUSE1`).** The new scene came with the pause open, no time and no sound.
- One text said "aquí" and now says "acá". The small picture behind the hints is destroyed with the panel.
- All in `OkiCheatPanel.cs`. **Checked:** clicks at the far right, the bottom and the top right, inside each box, over the buttons of the menu, over Continuar, over a hotspot, on the ground and over a dialogue choice, short, long and dragged; Esc short and held; fingers; gamepad buttons held; a save with every cheat on, loaded after closing the game; 1920x1080, 960x540 and 812x375.

## 6. The endings asked Adventure Creator for its state (`#TOUCH-ENDINGS1`)

- The openings and the endings have no Adventure Creator engine, and the finger buttons asked it for the state of the game there in every frame. On the web that reads memory that is not there. Now they ask only where there is an engine. `OkiTouchControls.cs`, `HasEngine`.

## 7. Silence while the page is hidden (`#WEB-SOUND3`)

- **What:** with another tab or app in front, or a locked screen, the music and the videos stop. On coming back they go on from the same second. On computers too, where the game does not pause. Leo said yes on 2026-12-26.
- **How:** the page itself stops and wakes the sound output, and puts the videos at speed 0. It is not a pause: Adventure Creator takes a video that stopped for one that ended (2). (`Assets/WebGLTemplates/Itch Embed/index.html`)
- **Checked:** In Chrome, with another tab really in front, in the introduction video: it stood at 7.4 s for 8 seconds and went on from there. Before, it went on by itself with its sound. After four quick changes of tab it still plays.

## Not tested

- A real phone: a real call, the locked screen, and the sound after it on an iPhone.
- The programs for Windows, Mac and Linux with these changes (they do not use 1, 2 and 4).

## To test

1. On the phone, walk with Oki and go to another app. Come back: the pause is open and Oki is where it was. Touch **Continuar**: time and music go on.
2. **Nueva partida**, and in the first video lock the phone and unlock it: the video goes on.
3. On the computer, press F2 and click at the far right: the panel closes. F2 and Esc: the panel closes and the pause does not open.

## No sound on an iPhone: a line under TAP TO PLAY (#WEB-SILENT1)

- **Why:** Leo heard nothing on his iPhone. It was in silent mode, which mutes web games without saying so. With it off, the game sounds.
- **Now:** on an iPhone or iPad, under TAP TO PLAY: "No sound? Turn off silent mode.", "¿No suena? Sacá el modo silencio." in Spanish. On Android and on a computer it does not show.
- **Why not force the sound:** it could stop the player's own music, or play aloud where it should not.
- **File:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** in the web build of 2026-12-27.

## Options without the Subtitles line (#NO-SUBS-OPTION1)

- **Why:** Leo: "NO TIENE SENTIDO la opcion subtitulos On/off. Por lo que veo SIEMRPE esta el texto y ESTA BIEN que sea asi". The game has no voices, and with no voice the text always shows: the line changed nothing.
- **Now:** pause > Opciones: Voz, Música, SFX, Idioma, VSync (only on a computer build) and Volver. The text of the game is as before, also for a player who had it on "No".
- **Where:** Adventure Creator > Menus > Options > SubtitlesToggle, Is Visible off. The line is kept there, hidden.
- **Checked:** in the web build of 2026-12-27: Options shows Voice, Music, SFX, Language and Back.
- **To undo:** Is Visible on.
