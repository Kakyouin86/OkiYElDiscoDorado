# Changelog 2026-12-30: the phone work read again, line by line

The version is the same. Nothing was published. Asked by Leo: "revisa todo lo que hicimos en mobile... sin bugs, ni escapes, todo bien documentado".

## What was read (#REVIEW-PHONE1)

Every line of the finger buttons, the skip button of the videos, the pause when the page is hidden, the page of the web build and its browser file, and every note about them. Nothing in this game vibrates: checked. No crash, no button that stays pressed and no screen without a way out for a player with only fingers was found. What was found is below.

## A finger that slides goes on sliding

- **Before:** the pointer followed a held finger only while it was more than 4 % of the screen's height from where it landed, asked again every picture. A volume knob taken with a finger could not be left near the place it was taken from: it stayed at the last value outside that zone.
- **Now:** once the finger has left the zone it is followed until it lifts. A tap that shakes a little still does not move the pointer.
- **Where:** `OkiTouchControls.cs` (`Read`, `FingerDown`).
- **Checked:** by reading and by compiling. Not on a phone.

## Touch Controls off: the tap on the skip button skips

- **Before:** with Settings > Touch Controls off, a finger made the skip button of a video show, and tapping it did nothing: the video had to be seen whole. The tooltip says the button is always there.
- **Now:** with the setting off a finger is the mouse, and its tap on the button skips.
- **Only** with the setting changed; with it on (the default) nothing changes.
- **Where:** `OkiTouchControls.cs` (`WatchSkip`).

## A browser that refuses the sound still loads the game

- **Before:** on a phone the page makes the sound output before anything else. If the browser refused it, the page stopped there: black, no TAP TO PLAY, no game.
- **Now:** the refusal is caught and the game loads (without sound, as that browser wants).
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** the script of the page has no syntax error. A browser that refuses was not at hand.

## A count after the pause, off by default (#RESUME-CD1)

Asked by Leo: "la cuenta regresiva después de la pausa VA EN TODOS LOS JUEGOS. Solo que el float queda en 0."

- **Before:** the game went on the moment the pause closed.
- **Now:** Settings > Pause > **Resume Countdown** (0 to 5 seconds, with decimals). **0 is the default: no count, and the game does exactly what it did.** Above 0: when the pause closes to go back to the game (Continuar, the pause key, a finger), the menu goes away, the game stays frozen (time, sound, clicks) and a big number counts down in the middle of the screen, with one decimal, in the font of the pause's buttons. At zero the game goes on. A slow frame counts as 0.1 s at most.
- **On a phone** the finger buttons are seen during the count, in their places, so the player knows where to press ("sino no saben dónde apretar"). Only the pause button answers; no other touch gets to the game.
- **Pause again during the count** (the key, the finger button, or the page hidden on a phone) opens the pause menu again. Closing it starts the count from the top.
- **No count** when the pause goes to Options, save or load, when "Salir al menú" is pressed, when a save is loaded or the scene changes. Any of those during the count ends it and puts time and sound back.
- If the pause was opened in the middle of a cutscene, the count runs too, without the finger buttons (they are not there in a cutscene).
- **How it hooks:** `OkiResumeCountdown.cs` listens to Adventure Creator's own events (menu turned on / off, before a scene change, before a load, restart). When the menu "Pause" is gone and no other pausing menu is on, it turns on Adventure Creator's switch for a pause without a menu (`StateHandler.EnforcePauseMode`) in that same frame, before Adventure Creator looks at its state, so the pause never ends for it. At zero it turns the switch off, and Adventure Creator resumes by itself in its usual way. **No file of Adventure Creator was changed.** With 0 the script sleeps: no Update, no drawing.
- **Where:** `OkiResumeCountdown.cs` (new; Unity will make its .meta the first time it opens), `OkiSettings.cs` (`resumeCountdown`, `ResumeCountdown`), `Assets/Resources/OkiSettings.asset` (`resumeCountdown: 0`), `OkiTouchControls.cs` (`CountingToPlay`, `ShowButtons`, `PressButton`, `AskPage`).
- **Checked:** by reading only, not compiled, not played. To see it: set Resume Countdown to 3, open and close the pause.
- **Not sure until it is played:** that the pause key during the count opens the menu (read in Adventure Creator's code: it does, by its own "crossfade" path); that the number sits well over the picture on a phone held upright; that the sound stays silent during the count (it should: nothing un-pauses it).

## A phone that says it is a computer is still a phone (#DESKTOP-SITE1)

Leo, 2026-12-30: Chrome on Android with "Desktop site" ticked. "Arreglá si hay que arreglar", the same in every game.

- **Before:** with "Desktop site" ticked, Chrome on Android says it is a computer (an iPad says so always). The page had two answers: the tap to play and the full screen button asked the touch screen and came; the phone picture, the loading bar and the sound care asked the browser's name and did not. The game (`Application.isMobilePlatform`) only heard the browser's name: no buttons on the screen until a finger touched the game, and everything else for phones (pause when the page hides, the phone pace, the texts for fingers) stayed off, on an iPad only half on.
- **Now:** one answer, asked once in the page (`fingerDevice`): the browser says phone or tablet, or it is an iPad, or it has a touch screen and its main pointer is a finger (`pointer: coarse`). Every part of the page reads it, and before the game starts it is handed to Unity, so `Application.isMobilePlatform` says the same in every script: such a phone or tablet plays as the same one without the tick. A computer with mouse and keys sees no change, a laptop with a touch screen and a mouse is still a computer. The rules for the iPhone alone (no full screen button, the silent mode line) are as they were.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html` (`fingerDevice`, `window.gameFingerDevice`), `Assets/Plugins/WebGL/GamePageHidden.jslib` (`GamePageWasHidden__postset`, `phone`). No C# changed.
- **Checked:** by reading (the page's script parses; Unity's own `SystemInfo.js` and loader of this version read to see where `isMobilePlatform` comes from). Not built, not on a phone: to try on Android with "Desktop site" ticked and on an iPad.

## Known, left as it is (for Leo to decide)

1. **No pause button during a cutscene or while the answers of a conversation show:** the button is there only in normal play (written as design on 2026-12-25). Esc opens the pause in those moments on a computer. The answers can always be chosen, so nobody is stuck.
2. **The endings and the credits go on with "any key":** a tap counts as one because the game gets the first finger as the left mouse button, as the menus prove. The whole game was never played to the end with fingers.
3. **Phone upright, Android:** the full-screen button of the page touches the pause button (0 to 5 px over it).
4. The finger script draws (OnGUI) every picture on a computer too, where it shows nothing; in the openings and endings it looks for the adventure engine several times a picture.
5. Notes that later notes replaced: `Changelog-2026-12-26.md` #WEB-SILENT1 "why not force the sound" (#WEB-RINGER1 does it now); `Changelog-2026-12-25.md` #TOUCH-SKIP1 "only with fingers" (#MOVIE-SKIP1: on a computer too). Not written before: the full-screen button also locks the screen lying down.

## The itch page says today as its last update (#ITCH-LASTUPDATE-1230)

Leo: "Hoy vamos a actualizar todos los itch asi que documenta hoy como last update en todos". In `Marketing/Itch.io Page/Description (next build).html`, the text to paste on itch: "Última actualización: 30 de diciembre de 2026." and "Last update: December 30, 2026." (both languages). The copy/paste page for the upload was made again with it.

## Build window: the version always comes from Project Settings (#BUILD-VER1)

Leo: "no esta reflejando la NUEVA VERSION que vamos a buildear. Deberia tomar siempre la de Project Settings."

- **Before:** Tools ▸ Build opened with the last version typed in that window (kept in EditorPrefs); Project Settings ▸ Version was used only the first time. After the .01 bump of 2026-12-25 the window still offered the old number, so the zips came out with the old version in their names.
- **Now:** the window (and the batch build without `-buildVersion`) always starts from Project Settings ▸ Version, and the typed version is no longer remembered. Name, folder, platforms and zip are still remembered as before.
- File: `BuildAllPlatformsTools.cs` (the same file in every game).


## Archive copies outside the repo: names with version and date (#ARCHIVE-NAMES1)

Leo: "Todos con fecha. Mantengamos UN formato para repo y ejecutable". The copies kept in `C:\Leo\Coding\Projects & Assets\Project Files & Misc\Oki & El Disco Dorado` now follow one format: `Oki & El Disco Dorado - Build [Label] vX (Platform, YYYY-MM-DD).zip` and `Oki & El Disco Dorado - Project [Label] vX (GitHub, YYYY-MM-DD).zip`. A project zip carries the date of the last commit inside it; a version is read from the zip itself (ProjectSettings or the game settings), never guessed. Old copies replaced by a newer one went to the Recycle Bin.

| Now | Before 2026-12-30 |
|---|---|
| `Oki & El Disco Dorado - Project v2.0 (GitHub, 2026-12-19).zip` | `Oki & El Disco Dorado - Project v2.0 (GitHub).zip` |
| `Oki & El Disco Dorado - Build v2.0 (Windows, 2026-12-19).zip` | unchanged |

## itch.io: v2.01 up, devlog 02 posted (#ITCH-UP-301)

Done after midnight, on 2026-12-31, so the page says that date.

- **Files:** the four `Oki Y El Disco Dorado v2.01` zips (Windows 228938091, Mac 238774961, Linux 243429485, Web 197094916 bytes); sizes on itch equal `Builds/`. Built 20:55–21:41, after the last commit (21:10, the `OkiResumeCountdown.cs.meta`). Windows, Mac and Linux visible with their platform; Web played in the browser at **960x540**, **Mobile friendly** on, fullscreen button on. The four v2.0 rows deleted.
- **Description:** the new one, Last update: December 31, 2026 / 31 de diciembre de 2026. Cover, banner, background and section headers on itch were already the current files (checked by md5), left as they were.
- **Screenshots:** the seven on itch were already in `Not Used`; deleted, 01–09 uploaded one by one, in order.
- **Devlog 02** posted: https://osakastudios.itch.io/okiyeldiscodorado/devlog/1942667/versin-201-ahora-se-juega-con-los-dedos-now-playable-with-your-fingers (Update; tags pointandclick, adventure, update).
- **Project Files & Misc/Oki & El Disco Dorado:** `Oki & El Disco Dorado - Build v2.01 (Windows, 2026-12-30).zip` (copy of the Windows zip that went to itch) and `Oki & El Disco Dorado - Project v2.01 (GitHub, 2026-12-31).zip` (`git archive` of HEAD after the commit above); both open without errors. The old Build v2.0 / Project v2.0 (2026-12-19) went to the Recycle Bin.

## Screenshot names: `<Game> - Screenshot - NN` (#SHOT-NAMES1, 2026-12-31)

- **What:** Leo's rule for every repository: the screenshots are named `<Game> - Screenshot - 01`, `- 02`, `- 03`... (a dash before the number, as every other numbered file). The old names were `<Game> - Screenshot 01` or `<Game> - Itch Screenshot - 01`. 16 files renamed with `git mv` in `Marketing/Itch.io Screenshots` and its `Not Used` folder; the pictures did not change.
- **Order:** 01 to 09 are the ones on itch.io, in the order of the page; the Not Used ones go on from 10 with no gaps and keep their `(Detail) (Not Used)` ending.
- **References:** every script and current note that named a screenshot was changed to the new name; dated changelogs keep the names of their day.
- **How to undo:** `git revert` of this commit (renames only).

## The line under the title on itch.io, saved in the repository (#PROFILE-ORDER1, 2026-12-31)

- **What:** `Marketing/Itch.io Page/Itch Short Description.txt`: the short description (the line under the title on the studio profile and in itch's search), the genre, the release status, the page and the itch id, copied from Edit project. It was saved nowhere before. The same file is in the studio's folder (`Osaka Studios (All Games)/Marketing/Itch.io Pages/<game>/`).
- **How to undo:** delete the file.

## itch.io genre: Adventure, with the point-and-click tag (#PROFILE-ANSWERS1, 2026-12-31)

- **What:** Leo: "Es point And Click". Edit project ▸ Genre: **Adventure** (was Interactive Fiction); Tags: **point-and-click** added (comedy, graphic-adventure, science-fiction, spanish were already there). itch has no point & click genre; the tag is how it is searched. Checked on the public page. `Marketing/Itch.io Page/Itch Short Description.txt` says so.
- **How to undo:** Genre back to Interactive Fiction, remove the tag.

## The page text here is byte-for-byte the one on itch.io (#ITCH-EQUAL1, 2026-12-31)

- **Checked:** the description stored on itch (Edit project) against every HTML file of `Marketing/Itch.io Page`, by SHA-256. One file must be identical.
- **Found and fixed:** `Description (next build).html` said "Last update: December 30" / "30 de diciembre"; itch says 31. Fixed here and in the studio's folder.
- **Now:** `Description (next build).html` is identical to the live page.
- **How to undo:** `git revert` of this commit.

## The commit history cleaned and the GitHub "About" saved (#HISTORY-CLEAN1, #GITHUB-ABOUT1, 2026-12-31)

- **What (Leo, 2026-12-31):** old commit messages ended with an extra trailer line, so GitHub listed a second contributor on this repository. That line was taken out of every commit message (`git filter-branch --msg-filter`, branches and tags) and the history was pushed again with force. Files, authors and dates did not change; only the commit numbers did.
- **Commit numbers:** `Docs/Commit-Hash-Map-2026-12-31.txt` has the old number, the new number and the title of all 231 commits. Notes written before today quote the old numbers: look them up there.
- **GitHub About:** `Marketing/GitHub About.txt` keeps the text under the repository name on GitHub, which was saved nowhere before. On 2026-12-31: "in Spanish" is now "in English and Spanish": the game has both languages. The studio's folder has every repository in `Osaka Studios (All Games)/Marketing/GitHub/GitHub Repos - 01.md`.
- **GitHub About, read again later on 2026-12-31:** the website (https://osakastudios.itch.io/okiyeldiscodorado) and the topics are on GitHub, and `Marketing/GitHub About.txt` has them now. The description did not change.
- **How to undo:** the history before today was kept in a `git bundle` of the repository (made before the rewrite); the old commits are also kept in the local `refs/original/`.

## Notes reworded: no tool names (#NOTES-CLEAN1, 2026-12-31)

- **What (Leo, 2026-12-31):** the notes name the people who make the game, not the programs used to write them. Every text file of the repository was searched and reworded where needed; work-folder paths were made neutral.
- **Commit messages (second pass, 2026-12-31):** the messages of today's commits were reworded the same way, and old trailer lines that only repeated the author or named an editor were taken out. Files, authors and dates did not change; `Docs/Commit-Hash-Map-2026-12-31.txt` has the new numbers. Pushed again with force.
- **How to undo:** `git revert` of this commit (text only).
## No "next build" text left: the itch.io page text is the live one (#ITCH-OLD-OUT1, 2026-12-31)

- **What (Leo, 2026-12-31):** nothing "old" may stay next to the new builds. The page text that went live with the new builds was still called `(next build)`.
- **Now:** in `Marketing/Itch.io Page`, the text live on itch.io has the plain name (`Description (itch).html`, or `Racer X - Itch Description.html`) and is byte-for-byte the one on itch. The texts before it moved to `Not Used`, with the next ladder number and " (Not Used)" (`- 01 (Older Text)`, `- 02 (Live Until 2026-12-30)`). Devlog notes that named the `(next build)` file now name the live one.
- **Checked on itch.io, the same day:** only the three new zips, the nine pictures 01-09 in order, the new devlog first, the "Last update" date, Mobile friendly on, 960 x 540.
- **How to undo:** `git revert` of this commit (renames only).

## Devlog notes put right (#ITCH-FIX1, 2026-12-31)

- **What (Leo, 2026-12-31: "Sí, corregilos"):** itch.io answers 404 to a devlog link without the title at the end. The devlog links of these notes are complete now.
- **The note of the last devlog** still read as a list of things to do before posting: it says it is done.
- **On itch.io:** devlog 01 (v2.0) still said "Se adapta a pantallas 16:9 y 16:10 sin bordes" / "Fits 16:9 and 16:10 screens with no borders", not true since 2.01. Now "La imagen 16:9 se ve entera en cualquier pantalla." / "The whole 16:9 picture shows on any screen." Only that line changed; read again on the public page. To undo: edit the post and put the old line back.
- **How to undo:** `git revert` of this commit (text only; nothing of the game changed).

## Archive copy outside the repo brought up to date (#ARCHIVE-UPDATE1, 2026-12-31)

- **What (Leo, 2026-12-31: "Ultimo build, ultimo Github"):** in `Project Files & Misc/Oki & El Disco Dorado`, `Oki & El Disco Dorado - Project v2.01 (GitHub, 2026-12-31).zip` is this repository as it is on GitHub with this note (`git archive` of the last commit). The project zip before it went to the Recycle Bin.
- **Build:** the Windows zip there is byte for byte the one of `Builds/`, the same that is on itch.io.
- **Texts and pictures there:** the page text, the devlogs, the nine screenshots, the covers and the YouTube text are the ones of `Marketing/` today. What they replaced went to the Recycle Bin; what had no other copy went to a `Not Used` folder.
- **How to undo:** restore the old files from the Recycle Bin. Nothing of the game changed.
