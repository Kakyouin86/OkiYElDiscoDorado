# Oki Y El Disco Dorado: changelog 2026-12-18c, today's v2.0 builds on itch.io (#ITCH-UP5)

### Summary
```
itch.io: today's v2.0 builds uploaded, frame 960 x 540, Last update December 18 (#ITCH-UP5)
```

### Description
Leo, 2026-12-18: "subir a itch todos los juegos de nuevo, actualizar la pagina, notas (devnotes) si hace falta ... NO RENOMBRAR zips ... CHECKEA que tengan sentido, anden"; only the zips he left in `Builds/`.

- **Uploaded:** the four zips built on 2026-12-18 (Windows 12:31, Mac 12:35, Linux 12:40, Web 13:03) are on https://osakastudios.itch.io/okiyeldiscodorado with the same names, so they replaced the old v2.0 rows in place (platforms and download counts kept). The web one is ticked again as played in the browser.
- **Frame:** the embed was 960 x 600; now **960 x 540**, the game's web size since #WEB-SIZE1.
- **Page:** "Last update" says December 18, 2026 in both languages (`Marketing/Itch.io Page/Description (itch).html` and `Description.html` are the saved copies; the backup in the marketing hub too). No devlog.
- **Same version number:** these builds carry changes against the v2.0 already on itch (canvases on Expand, web size, identifier), but the zips are still v2.0: renaming was not allowed and nothing was rebuilt. A bump (2.1) needs a new build. On a Mac, the new identifier (#OKI-APP-ID1) may hide saves made by the old download.
- **How:** the web uploader (Edit project > Upload files), never butler, so the downloads keep Leo's file names. The zips were served for a few minutes from 127.0.0.1 (CORS only for https://itch.io) and handed to itch's own file picker; the server was stopped after.
- **Checked before uploading:** the four zips open with no CRC error and hold one folder each (the Mac one with its permissions .txt); the version in ProjectSettings is 2.0, the same as the zip names; the Windows build ran 25 s headless with no exception and logged version 2.0; the Web build loaded to its first screen from a local server with no console error. **Checked after:** the public page lists the three downloads, the web game loads in its frame, and the date says December 18, 2026 in both languages. Not played beyond the first screens; the Mac and Linux builds were not run.
- **To undo:** upload the previous zips with the same names, frame back to 960 x 600, date back to December 17.
