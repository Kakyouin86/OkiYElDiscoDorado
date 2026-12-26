# Oki Y El Disco Dorado: changelog 2026-12-25, the game with fingers

## Summary

On a phone or tablet the game has buttons for walk, use, talk and look and one for the pause, a tap acts on what is under the finger, and the tutorial speaks of fingers. The web page no longer says that phones are not supported. The videos can be skipped with a finger, and the menus are much bigger on every screen (#TOUCH1, #TOUCH-SKIP1, #MENUS-BIG1, #WEB-SOUND1, #WEB-FULL1, #WEB-ICON1)

## Description

Leo: "para poder controlarlo con los dedos". A test for his phone first; nothing was published.

**Why it could not be finished with a finger.** The right click changes the action and examines the inventory, the pause opens with a key, and a finger has none of them. Also, a tap could act on the thing under the previous tap: the game knew the finger's place one frame too late.

**Buttons.** Four at the left, with the game's own pointer drawings: walk, hand (use / take), mouth (talk), eye (look). The chosen one is yellow. One at the bottom right opens the pause. They show only while Oki can be controlled: not in the main menu, the scenes that play by themselves, nor the pause. Touching one lets go of the object in hand, as the right click does. The lit button is the one that counts: the action stays chosen after opening the inventory and after a pause (with a mouse the game forgets it there). After using an object in hand it goes back to walk, as with a mouse.

**Inventory.** Touching the top of the screen opens it, and that touch picks nothing. With the eye chosen, a tap on an object examines it. With any other action it is picked, to use it or combine it.

**Small things.** With an action or an object in hand, a tap just beside a thing counts as on it (Finger Reach, 0.045 of the screen's height: 17 pixels on a 375 high phone; 0 = off).

**Tutorial.** The lines that say "clic" or "ratón" say what a finger does, in Spanish and English, only when the game is played with fingers. IDs 199, 200, 201, 203, 204, 206, 536, 537, 538, 540, 541, 543 and 546. The lines in the Speech Manager and in the scene are not changed. Leo read the Spanish lines and approved them (2026-12-25).

**Where it is.** `OkiTouchControls.cs` (new) and `Assets/Resources/Oki Touch Controls.prefab` (new): places, sizes, colours, Finger Reach and the lines are changed there. It makes itself; nothing to place in a scene. No file of Adventure Creator is changed.

**When it starts.** On a phone or tablet, from the start. On anything else, with the first finger on the screen. With only a mouse, never.

**Settings > Touch Controls.** On (default) or Off.

**Web page (`Itch Embed`).** The notice "WebGL builds are not supported on mobile devices" is gone. The page now takes the real width of the phone, does not zoom, and a long press does not select it. (`index.html`)

## After the first try on Leo's iPhone

Leo: "no puedo saltear la cinematica" and "agrandaria URGENTE los menus de Oki (el de pausa) porque son muy chicos. Desktop tambien".

**Skip a video (#TOUCH-SKIP1).** The three videos (`03 - PreLoad 01`, `13 - Científica`, `14 - Video`) were skipped only with Enter or Space, and a phone has neither. While one plays, a skip button shows at the bottom right, where the pause button goes in the game. Only with fingers; the keys go on as before. (`OkiTouchControls.cs`, `Skip` in the prefab, `Props/Skip Button - 01.png`)

**Bigger menus (#MENUS-BIG1).** On every screen, computers too. Each row was 5 or 6 % of the picture's height; on a phone, about 20 pixels, and a finger needs some 40.

| Menu | Row height | Text size |
|---|---|---|
| Pause | 5 > 11 % | 2 > 3.2 |
| Options, Save, Load, Load from the main menu | 5 or 6 > 10.5 % | 2 > 3 |
| Conversation (the answers) | 5.2 > 8.5 % | 2 > 2.6 |

They are wider too. In Adventure Creator > Menus. Not touched: the inventory (its boxes were 11 % already), the subtitles, and the menus that this game does not use.

**Sound on an iPhone (#WEB-SOUND1).** Safari lets a page sound only after a whole tap on it. The game's first sound (the opening's music) waited in silence and came out late, at the first tap. Now a phone shows TAP TO PLAY (TOCÁ PARA JUGAR in Spanish) before the game loads, and every tap wakes the sound up, also after a call or a locked screen. On a computer nothing shows. (`Itch Embed/index.html`)

**Full screen (#WEB-FULL1).** Leo: "podrias poner ese boton pantalla completa?". A full screen button (four corners), above the pause button, on phones and tablets that allow it: Android and iPad. It hides in full screen, and the phone's own gesture leaves it. An iPhone allows full screen only for videos, so there the button does not show; the page added to the home screen (Share > Add to Home Screen) opens without Safari's bars. That works with the game's own page, not inside itch.io's. On a computer nothing shows, nor when itch.io already opened the game in full screen. (`Itch Embed/index.html`)

**Icon of the web page (#WEB-ICON1).** Leo: "ahora me aparece el de Unity". The browser's tab and the iPhone's home screen show the golden disc now, from the same picture as the icon of the computer builds. Only on the game's own page: inside itch.io the tab and the home screen icon are the ones of itch.io's page. (`TemplateData/favicon.ico`, `TemplateData/apple-touch-icon.png`; the old one is in `Assets/Not Used`)

## Checked

In a separate copy, Unity 2020.3.49f1, a Web build in Chrome made to act as a phone (812 x 375, real touch events):

- **Buttons:** hidden in the main menu; in the ship, outside it and in the junkyard they are seen, over the black bars on a long phone and over the picture on a 16:9 screen; the chosen one is yellow.
- **Actions:** walk, double tap on the exit (it goes to the junkyard), look at the book and the twig, take the twig with the hand.
- **Inventory:** the touch that opens it picks nothing; the eye examines; the hand picks and combines; touching a button lets go of the object.
- **Pause:** opens with its button; Continue, Save, a new save, Load and that save, all by finger.
- **Tutorial:** lines for fingers seen in Spanish and English (not every one of the thirteen); taps pass the lines.
- **The same build with a mouse (960 x 540):** no buttons; the right click changes the action and examines the inventory; Escape opens the pause; the book says "clic derecho".
- **Second build, by finger:** TAP TO PLAY wakes the sound up; the three videos are skipped with their button; Pause, Options (a volume by dragging), Save and Load with the five saves full, Load from the main menu, and an answer to Morley; nothing runs off the screen.
- **Second build, as a PC (960 x 540):** no buttons and no TAP TO PLAY, Enter still skips the video, and the bigger Pause, Options and Load fit.
- **Full screen button:** shows on the phone, asks for full screen when tapped, hides in it and comes back. Chrome's test mode does not let a page go full screen, so the full screen itself was not seen.
- No errors in the browser's console.

The buttons are drawn in OnGUI because Adventure Creator paints its black bars there, over any canvas. The component must keep `useGUILayout` on: without it Unity ignores the depth and the bars cover them.

**Leo, on his iPhone (Safari), first build:** it plays, and the sound is perfect.

**Leo, second build (2026-12-25):** "Yo lo veo bien!". He did not go through the points of the list one by one.

**Not checked:** the second build on a real iPhone, the full screen on a real Android or iPad, a conversation with five answers, the whole game from start to end with fingers, and the match with itch.io's own page around it.

## If it fails

- **The buttons are in the way or a tap does something odd:** Settings > Touch Controls = Off: a finger is a left click only, as before.
- **A tap picks the thing beside the one touched:** Finger Reach = 0 in `Assets/Resources/Oki Touch Controls`.
- **The menus are too big:** Adventure Creator > Menus, or restore `Managers/Oki & El Disco Dorado_MenuManager.asset` from git.
- **The web page looks wrong:** restore `Assets/WebGLTemplates/Itch Embed/index.html` from git.
- **Anything else:** restore the files from git and delete `OkiTouchControls.cs` and `Oki Touch Controls.prefab` with their `.meta`.

## To test (Leo)

1. Play in the editor with the mouse: everything as before, no buttons at the sides, and the tutorial book still says "clic derecho".
2. Tools > Oki Y El Disco Dorado Settings > Touch (phone and tablet) > Touch Controls: On. Rest the mouse on it and read the infotip.
3. On the phone, held sideways: menu, NUEVA PARTIDA, and tap to pass the lines. In the ship: four drawings at the left, walk in yellow, and three lines at the bottom right.
4. Walk in yellow: tap the floor, Oki goes. Tap it twice: he runs.
5. Eye, then the book on the floor: Oki reads the tutorial, and it speaks of touching and not of clicks.
6. Tap the top of the screen: the inventory opens and nothing is picked. With the eye, tap the book: he examines it.
7. Hand, open the inventory, tap an object: it is in hand. Tap another: he tries to combine them. Tap any drawing: he lets go of it.
8. Bottom right: the pause. Continue. The drawing that was yellow still is.
9. Phone and computer: Pause, Options, Save, Load, and Load from the main menu are big and easy to hit, and nothing runs off the screen.
10. Phone: NUEVA PARTIDA. During the video, the button at the bottom right skips it. On the computer, Enter or Space, as always.
11. Junkyard: talk to Morley. The answers are bigger; tap one.
12. Phone: TOCÁ PARA JUGAR shows first, and the opening's music is heard from the start.
13. On an Android phone or an iPad, if there is one at hand: the button with four corners, above the pause, goes to full screen and hides.
14. On the iPhone: Share > Add to Home Screen, and open it from there: no Safari bars.

## Version and vibration

**Version (#VERSION-01).** 2.0 is **2.01** now, in Project Settings > Player > Version and in the text of the main menu. Leo: "A TODOS los juegos les ponemos xx.01 en su version. Project settings y main menu. Porque todos salen con novedades." The builds on itch.io still say 2.0 until the next upload.

**No vibration, on purpose (#NO-VIBRATION1).** Leo, 2026-12-25: "Oki no vibra". Neither the gamepad nor the phone vibrates in this game. It is a decision, not something missing: do not add it when comparing with other games.

## VSync in the options (#VSYNC1)

Leo: "Quisiera que veas eso del screen shake, y vibration dentro de Options. Ah y el VSync." The game does not shake the screen and does not vibrate, so only VSync was missing.

- **Options > VSync: Sí / No**, between Subtítulos and Volver, in the pause (the main menu has no options). It starts on Sí and is kept between sessions. On the web and on a phone it is not shown: there the screen decides it. (`OkiVSyncOption.cs`, `GameVSync.cs`, the Menu Manager)
- Checked: in Play, in a copy, the line was clicked twice: it says No and Sí, changes VSync and is kept; the eight lines fit in the panel. In a web build, as a phone: the line is not there, no errors.
- To test (Leo): on the computer, pause > Opciones: **VSync: Sí**, under Subtítulos; click: No; close and open the game: as you left it. On the phone, pause > Opciones is as before, without VSync.

## The corner of the main menu on a wide phone (#MENU-CORNER1)

On a screen wider than 16:9 the icons and the version at the bottom right were under the black bar: only a piece of the first icon showed. They are measured from the middle of the screen now (`Social Links`, in `02 - Main Menu`), so they stay inside the picture. On 16:9 and 16:10 they are in the same place as before.

- Checked: a web build at 812 x 375 (a phone) and at 1280 x 720: the three icons and v2.01 are whole in both.
- To test (Leo): on the phone, main menu: three icons and v2.01 at the bottom right, whole.

## The main menu in Spanish for an English player (#MENU-LANG1)

The first launch showed the menu in the right language. From the second launch on, the four texts of the main menu were in Spanish even with the game in English, on the computer and on the web. The menu asked for the language before Adventure Creator had loaded the options. `OkiLocalizedText` asks again in Start.

- Checked: a web build opened twice from nothing, in an English browser: the menu is in English both times. With the old build the second time was in Spanish. Not opened as a Windows build.
- To test (Leo): pause > Options > Language: English, Back, close the game and open it again. The main menu says NEW GAME, LOAD GAME and CREDITS.

## The two cut plants outside the ship (#PLANTS-CUT1)

The plants at the front are one picture, `Background Campito (Frame v3).png`, used twice side by side, and its two ends showed as straight cuts. No drawing was changed: the copy on the right (`Background Nave (Exterior) (Frame) - 01`, in `05 - Exterior De La Nave`) is mirrored and moved from x 3.28 to 15.23. Both copies meet at the same end of the picture, so the purple plant is whole and the other end is out of sight.

- **Checked:** in Play, in a copy, photos before and after at the three places of the camera: no cuts, no gap between the copies, nothing to click is covered.
- **To test (Leo):** walk outside the ship from the junkyard side to the lake: the big purple plant is whole and there is no straight cut.
- **Approved:** Leo saw the before and after photo, 2026-12-25: "Yo lo veo bien lo de Oki".
- **To undo:** x 3.28 and Flip X off.

## Nine pictures for the itch.io page (#SHOTS-NEW1, 2026-12-26)

Chosen by Leo. The old ones showed things that are no longer so (the front plants cut in a straight line, the text "hace sus necesidad", no cursor).

- 01 the intro; 02 the bird; 03 the junkyard; 04 the ship and the twig; 05 inside the ship; 06 Oki and the bird; 07 "Qué linda mañana"; 08 the lake; 09 the way to the junkyard.
- From a Windows test build of a copy, 1920 x 1080. Nothing was added to the game.
- `Marketing/Itch.io Screenshots`, 01 to 09. The old ones are in `Not Used`, numbered 01, 02, 03... with no gaps (never "08 - 02"), here and in the all-games backup.
- **Not on itch.io yet.**
- **To undo:** take the old ones out of Not Used, without "(Not Used)" in the name.

## The other questions about this game were already done (#OKI-TEXT2)

Leo: "PERO REVISA OKI PORQUE ME PAREE QUE YA HABIA COSAS ARREGLADAS". He was right. A sheet of 2026-12-26 asked again about Morley's two lines, the hood called "tablero", the Cables, Tobby's age, "este bebedero", the Cables Tirantes at the junkyard exit and the animation at the mast. All were done on 2026-12-02: [Revision-Oki-Audit-2026-12-01.md](Revision-Oki-Audit-2026-12-01.md), section 18. Read again today in the three scenes and in `Cables_Examine.asset`: all in place, nothing changed. **Do not ask again.**

**The dialogue options end with a period: decided.** Leo, 2026-12-25: "54 NO. me gusta el punto final". The 22 options are so; questions and "..." stay as they are.

## Mobile friendly on itch.io (#MOBILE-FRIENDLY1)

Leo, 2026-12-25: "ahora ya es todo Mobile friendly para todos esos juegos". Tick "Mobile friendly" on the page when the new builds go up, and take out the line of the description that says it does not run on phones. Until then the page has the old build, without finger controls.

The page text for that day is ready, Spanish and English: `Marketing/Itch.io Page/Description (next build).html` (the phone line, the finger controls, the iPhone sound line). **Not on the page yet.** The "last update" date in it is changed on the day of the upload.

## The page text and the devlog for the next build (#ITCH-NEXT1, 2026-12-26)

- The text was ready: `Marketing/Itch.io Page/Description (next build).html`.
- Devlog: `Marketing/Itch.io Devlogs/Oki - Devlog 02 (2026-12-25, ES-EN).md`, up to date with everything of these days. **NOT POSTED.**
- `Description (itch).html` was compared word by word with the live page: the same.
- Nothing went up to itch.io. The day of the build: that text, the "Last update" date in both languages, the nine screenshots and the devlog.
