Main menu: version and social icons; new OkiSettings asset with "Social Icons" (#OKI-VERSION1, #OKI-SOCIAL1, #OKI-SOCIAL2, #OKI-SETTINGS1)

Details: Docs/Revision-Oki-Audit-2026-12-01.md, section 30.

- Main Menu scene: new Canvas ▸ Social Links at the bottom right: itch.io, Instagram and YouTube icons (Osaka Studios links) in a row above a Version Label, the same layout as Leo's other games.
- Version Label: "v" + Application.version (shows v2.0), always visible.
- Icons: mouse only (not Selectable, menu navigation unchanged), hover colour and scale, the menu buttons' hover / click sounds; PNGs in UI/Social/ with pixel-art import (32 PPU, point, no compression).
- New Assets/Resources/OkiSettings.asset (OkiSettings.cs): Social Icons = Hidden (default) / Shown, applied live in Play, Restore Defaults puts back Hidden. Only the icons: the version is never hidden.
- New scripts: MenuSocialLink, MenuVersionLabel, MenuSocialLinksVisibility, OkiSettings. Compiled clean outside Unity; not yet opened in Unity.
