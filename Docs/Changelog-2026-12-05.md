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
- Open question (nothing changed): the menu now starts in English. Most likely the first-launch rule (#OKI-EN1: English unless the browser is in Spanish) ran again, because a new itch upload has a new URL and so empty PlayerPrefs.
