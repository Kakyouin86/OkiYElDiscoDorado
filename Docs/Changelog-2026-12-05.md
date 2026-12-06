WebGL template "Itch Embed": web builds come out ready for itch (#OKI-WEB3)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 23.

- New Assets/WebGLTemplates/Itch Embed/: Unity 2020.3.49f1's Default template with 4 edits to index.html (title without "Unity WebGL Player | ", a <style> line so the game fills the frame with no Unity footer, canvas tabindex="-1", canvas at 100% on desktop). Built with this build's values it gives the same index.html that was fixed by hand for the v2.0 web upload.
- Player ▸ WebGL Template set to "Itch Embed" (ProjectSettings webGLTemplate: PROJECT:Itch Embed).
- Not built or uploaded at that point (done later the same day, below). On itch, after replacing the web zip: tick "This file will be played in the browser" again, same zip name, web uploader only.

itch.io: first web build made with "Itch Embed" replaces the web upload (#OKI-ITCH5)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 24.

- Oki Y El Disco Dorado v2.0 (Web).zip (195,167,341 bytes, SHA-256 e5984924...a18f5) built with the template: its index.html already fills itch's frame, no hand edit.
- Same zip name, itch web uploader: web upload 21029655 replaced by 21122698; Windows / Mac / Linux untouched. "Played in the browser" ticked again; embed 960x600, autostart.
- Checked live (and by Leo): starts by itself, fills the frame, no Unity footer. "Last update" on the itch page moved to December 5, 2026 (was December 2).
- Language: the menu now starts in English in a browser that is not in Spanish. The first-launch rule (#OKI-EN1: English unless the browser is in Spanish) ran again, because a new itch upload has a new URL and so empty PlayerPrefs. Left as it is (Leo: "dejalo como venga").

Company Name = "Osaka Studios" (#OKI-COMPANY1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 25.

- Player ▸ Company Name: the list of the four authors → "Osaka Studios" (ProjectSettings companyName, one line). Product Name and Version untouched.
- No script reads it; the credits have their own text and still show the four names. The "Itch Embed" template passes it to Unity's loader, so the next web build says "Osaka Studios".
- Warning, not fixed: on Windows / Mac / Linux, saves (LocalLow / Application Support / .config) and PlayerPrefs (registry / plist / prefs: language, Options, window size) are kept under Company + Product. The next desktop build will not see the v2.0 saves or settings (they stay under the old name; the first-launch language rule runs again). The Editor's Play starts fresh too.
- The builds on itch today keep the old name until the next build. Web saves are per page URL, not per company, so the web loses nothing extra.

Studio opening "Los Manny Calavera": two versions to choose from, Opening 01 starts the game (#OKI-OPEN1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 26.

- New scenes Opening 01 (dark logo: skull rises, hat drops, jaw chatters, hat tipped, letters fall) and Opening 02 (round badge: ring spins in, medallion stamped, letters pop, little skulls pop), 7.4 s each, fade in / out, any key / click / button skips (not F10), then Main Menu.
- Build Settings: Opening 01 = scene 0, Opening 02 = scene 1, Main Menu = scene 2 (every scene switch of the game goes by name, checked).
- New: Leo's two logo pictures (untouched), two layer sheets cut from them (pixel-exact, uncompressed), two original synthesised stings (OST Los Manny Calavera Opening - 01 / 02), OkiOpening.cs (sting volume = the player's Music volume), Editor/OkiOpeningBuilder.cs (batch mode).
- Leo kept both (next entry).

Both openings stay: each launch shows one at random (#OKI-OPEN2)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 27.

- OkiOpening.cs: new Random Openings list (Opening 01, Opening 02); scene 0 draws one per launch, 50/50, and loads Opening 02 at once when it comes up (one black frame). Play on Opening 02 always shows Opening 02.
- style marked [DefaultsCheckerIgnore] (Opening 02 = Sello on purpose). Scenes and Build Settings unchanged.

Company Name = "Los Manny Calavera" (#OKI-COMPANY2)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 28.

- Set by Leo in Unity (was "Osaka Studios"). As with #OKI-COMPANY1: the next desktop build will not see older saves / settings (kept under the old company name); web unaffected.

itch.io: final builds, "Los Manny Calavera" cover and byline, marketing in the repo (#OKI-ITCH6, #OKI-MKT1, 2026-12-06)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 29.

- itch: all four zips replaced (Web, Windows, Mac, Linux; same names, web uploader), browser box ticked again on the web zip, $5 suggested and autostart kept. New cover with the Los Manny Calavera badge. Description: "Un juego de / A game by Los Manny Calavera" (credits keep "Leonardo Jorge Monge (Osaka Studios)"), Last update 6 December 2026.
- Cover badge made smaller the same night (64 px on the cover, near the old studio logo's size; Leo: "ES ENORME EL LOGO"). Credits: Leo's script line merged into his own ("Game design, programación y guion" / "Game design, programming & script"), the separate Guion / Script line removed (Marti keeps "... y guion").
- New Marketing/ folder: itch page material, covers (old one " (Not Used)"), the 7 itch screenshots, Tools/make_itch_cover.py.
