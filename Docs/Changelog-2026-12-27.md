# Changelog 2026-12-27: the phone page in seven languages, and speed on phones

From the first try on a real iPhone. The version is the same. Nothing was published.

## Two fingers: a clean copy for Unity (#TOUCH-LIFT1)

- **Why:** Safari hands over the same finger object every time, and Unity 2020 leaves a mark on it that it never clears: with two fingers down, lifting one could release both.
- **Now:** the page gives Unity a clean copy of the fingers each time.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed: it is played with one finger.

## Options without the Voice bar (#NO-VOICE-OPTION1)

- **Why:** the game has no voices: the bar moved no sound. The same case as the Subtitles line.
- **Now:** pause > Opciones: Música, SFX, Idioma, VSync (only on a computer build) and Volver.
- **Where:** Adventure Creator > Menus > Options > SpeechSlider, Is Visible off. The bar is kept there, hidden.
- **To undo:** Is Visible on.

## Less work for the phone, the same in every game (#DIAG-PHONE1, #STUTTER-CAP1)

- **Diagnostics:** the [Diag] lines are no longer written in the browser of a phone, where nobody can read them and each one costs time. The Editor, the PC, the Mac and the web page on a computer keep them all. Errors are written everywhere.
- **After a stutter:** the game catches up 0.1 s at most (it was 0.33 s). One long frame no longer brings a second one behind it, with up to 16 steps of physics in it. **Since 2026-12-29 only on a phone (#STUTTER-CAP2):** `GamePhonePace.cs`; the Project Settings are the ones of always.
- **Where:** `GameDiagnosticsSettings.cs` (the same file in every project) and Project Settings > Time > Maximum Allowed Timestep.

## The texts of the tap screen, in the phone's language (#WEB-DESKTOP1, #WEB-LANG1)

- **Now:** under TAP TO PLAY a line says the game was designed for desktop first and plays best on a computer. That line, TAP TO PLAY and the silent mode line come in the language of the phone: Spanish, Portuguese, French, German, Italian or Japanese. The Spanish is the one of the game (TOCÁ, jugalo, sacá). Any other language: English.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the page opened as a pretend phone of 750 x 292 (the size Leo's iPhone gives). The seven languages, one in each of the eight games that play on phones, and a phone in Chinese, which shows English.
