# Oki & El Disco Dorado: why there is no web build (2026-12-01)

Leo: "Oki no se por que no se puede. Dsps revisamos el repo si querés!!!" / "hay que bajar el repo de gh... pero si, dale."

## What itch.io has
Three downloads, each tagged with its platform: `Oki & El Disco Dorado v1.0 (Windows).zip` (208 MB), `(Linux).zip` (222 MB) and `(Mac).zip` (217 MB). There was never an HTML5 upload, so the page cannot be played in the browser. (A first read on 2026-12-01 said "Windows only": wrong, the page was read cut off. Corrected the same day in §299.4.)

## The project
- Repo: https://github.com/Kakyouin86/OkiYElDiscoDorado, cloned on 2026-12-01 to `C:\Leo\Repos\OkiYElDiscoDorado`. Last commit `a1150da v2.0`. The same afternoon Leo moved the Unity project from the `Oki & El Disco Dorado` subfolder to the repo root (`Assets`, `Packages`, `ProjectSettings` at the top; not committed yet).
- Unity **2020.3.27f1**. Installed on this computer: 2020.3.49f1 (same LTS line, opens it), **without** WebGL support. WebGL is installed only on 6000.3.29f1.
- Adventure Creator + DOTween. 13 scenes in the build. WebGL player settings exist (32 MB initial memory, Gzip, exceptions on) but nothing was ever built for WebGL.

## What blocks a web build
1. **The 3 cinematics.** `Científica.mp4` (36 MB), `Historia Del Disco.mp4` (49 MB) and `Voyager Golden Record.mp4` (64 MB) play through a VideoPlayer with **Source = Video Clip** (scenes `PreLoad 01`, `Científica`, `Video`). On WebGL, Unity's VideoPlayer only plays from a **URL**: imported VideoClips do not play there. Fix: copy the three mp4 files to `Assets/StreamingAssets`, switch the three VideoPlayers to Source = URL, and set the URL to `Application.streamingAssetsPath + "/<file>.mp4"` from a small script on Awake (the path is only known at run time on WebGL).
2. **Unity version.** Install the WebGL module for 2020.3.49f1 (Unity Hub ▸ Installs ▸ 2020.3.49f1 ▸ Add modules ▸ WebGL Build Support), or open the project in 2020.3.27f1 with that module.
3. **Size.** About 150 MB are the videos alone. That fits itch.io's limit for browser games (500 MB unpacked, 1,000 files max), but loading is slow. Re-encoding the videos (for example 720p, H.264, about 2 Mbps) would bring them down a lot.

Not a blocker: `MainMenu.QuitGame()` calls `Application.Quit()`, which does nothing in a browser (hide the Quit button on WebGL). The subtitles load through `Resources.Load<TextAsset>` (works on WebGL). Adventure Creator saves through PlayerPrefs on WebGL.

## Done (2026-12-01, Leo: "Sí, hacelo") #OKI-WEB1
Edited with the Oki project closed; nothing committed; **not tested in Unity yet**.
- The 3 mp4 files moved (with their GUIDs) from `Assets/Oki & El Disco Dorado v1.0/` (now `Assets/Oki & El Disco Dorado/`) to `Assets/StreamingAssets/`: `Cientifica.mp4` (renamed without the accent so the web server path is plain ASCII), `Historia Del Disco.mp4`, `Voyager Golden Record.mp4`. Their `.meta` files are now plain `DefaultImporter` (StreamingAssets is copied as is, not imported). The Windows build no longer carries them twice: one copy, read by URL on every platform.
- New script `Assets/Oki & El Disco Dorado/Scripts/StreamingAssetsVideo.cs` (Leo renamed the folder `Oki & El Disco Dorado v1.0` → `Oki & El Disco Dorado` right after; Unity then showed `error CS0006: Metadata file 'Assets/Oki & El Disco Dorado v1.0/DOTween/DOTween.dll' could not be found` because it compiled while the folder moved: nothing in the project points to the old path any more, Assets ▸ Refresh or reopening the project clears it): on Awake it sets its VideoPlayer to Source = URL and the URL to `Application.streamingAssetsPath` + the file name (escaped on WebGL, `Path.Combine` elsewhere).
- The three VideoPlayers (`Video Player` object in `PreLoad 01`, `Científica`, `Video`): Video Clip → none, Source = URL, **Play On Awake off** (Adventure Creator's OnStart cutscene already plays each one with "Engine: Play movie", waits for it and lets Submit skip it; it does not touch the URL when its own Movie URL field is empty), plus a `StreamingAssetsVideo` component with the file name.
- Videos are H.264 + AAC, 1920×1080, ~6 Mbps: browsers play them. Audio output stays Direct (what WebGL supports).

**To test (Leo):** open the project (2020.3.49f1 is fine), let it import, Play from the Main Menu through the first cinematic (Historia Del Disco), the Científica scene and the Voyager video: each must play with sound, end and move on, and Submit must skip it. Then a Windows build, same check.

## To do (Leo's call)
1. Add WebGL to 2020.3.49f1.
2. ~~Videos to StreamingAssets + URL~~ done (#OKI-WEB1). Test the three cinematics in a local WebGL build (Build And Run serves it locally; opening index.html from disk does not work).
3. Build WebGL, zip the folder with `index.html` at the root, upload to itch as HTML, tick "This file will be played in the browser", viewport at the game's size with the fullscreen button.

**To undo #OKI-WEB1:** move the 3 mp4 back to `Assets/Oki & El Disco Dorado v1.0/` (Científica with its accent) and restore their `.meta` from git (`a1150da`, old path under `Oki & El Disco Dorado/`), delete `StreamingAssetsVideo.cs` + `.meta`, and restore the 3 scenes from git.

## Published on itch.io (2026-12-01, v2.0)
Leo: "ya tenes Oki Windows y Oki Web! Anda subiendo" (then Mac and Linux). Builds from his Desktop (`Oki & El Disco Dorado v2.0 (Web)` folder; Windows, Mac and Linux zips), pushed with butler, user version 2.0: channels `windows`, `osx`, `linux` and `web`.
- **Web:** the `index.html` was replaced with the itch one (game fills the 960×600 frame, no Unity footer, title "Oki & El Disco Dorado"); a copy is in `Web Build (itch index.html)/index.html`. The 4 files in `Build/` were renamed from "Oki & El ..." to "Oki And El ..." (and the 4 paths in `index.html`).
- **Trap:** the first push (channel `html5`, files with "&" in the name) gave "There was a problem loading your project: Failed to find index.html", and a re-push without "&" to the same upload kept the error (itch keeps the failed extraction per upload). A fresh push to a new channel `web` worked at once. The failed `html5` upload (186 MB, 0 downloads) was deleted from Edit project the same night (Leo asked); the page embeds the `web` upload. **Next time: no "&" in web build file names**, and push the web build to `web`.
- Edit project: Kind of project → **HTML**, the `web` upload "played in the browser", embed **960×600**, fullscreen button on. The three v1.0 zips (Windows, Linux, Mac) are **hidden** (kept, not downloadable); the v2.0 zips are named "Oki & El Disco Dorado v2.0 (Windows/Mac/Linux).zip".
- Description: "Para Windows, Mac y Linux." → "Se juega en el navegador o en Windows, Mac y Linux." (EN: "Play it in the browser or on Windows, Mac and Linux."), in itch and in both Description HTML files here.
- Status: In development → **Released** (Leo: "Sí, Released").
- **Checked live:** Platforms HTML5, Windows, macOS, Linux; downloads = the 3 v2.0 zips; Run → Main Menu in English (no Quit button), New Game → the intro video plays from StreamingAssets.

**Same night: the movies were skipped in the browser** (Leo: "oki arranca con un video... no aparece..."). Adventure Creator's Play movie action, only in WebGL builds, set the VideoPlayer URL to its default "http://" over the StreamingAssets one. Patched in the Oki repo (#OKI-WEB2, `ActionMovie.cs`, see its audit doc section 11); Leo rebuilt it as "Oki Y El Disco Dorado v2.0 (Web)" (no "&"), pushed to `web` (build #2568307): checked live, the intro movie plays.
