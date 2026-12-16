# Oki Y El Disco Dorado: changelog 2026-12-16 (e), icons of the menu chosen in the settings, wider save and load boxes (#SOCIAL-ROW1, #SOCIAL-LIVE1, #CREDITS-LEO3, #OKI-SAVEBOX1)

### Summary
```
Icons of the menu chosen in the settings, wider save and load boxes (#SOCIAL-ROW1, #SOCIAL-LIVE1, #CREDITS-LEO3, #OKI-SAVEBOX1)
```

### Description
```
ICONS (#SOCIAL-ROW1). Leo: "sacas totalmente cosas rigidas de codigo y pasa todo a settings. Todos los proyectos, con todos los iconos, todos iguales. Si me falta algun link, apago ese icono y se autoajusta".
- OkiSettings ▸ Main menu: one line per network (Itch.io, Instagram, YouTube, Facebook, X, Steam), the same in every game: Shown or Hidden, the page it opens, and two arrows to change the order.
- The icons close up by themselves at the right, whatever the number. One with no link is not shown.
- Below the list: Position (moves the row), Spacing (the space between icons) and Size. As they come, the row is where it was.
- No address is written in a script or in the scene any more.
- The Facebook, X and Steam icons are new here: the same family of drawings.
- By default: Itch.io, Instagram and YouTube (Social Icons = Shown, Leo's choice; it was Hidden).
OUTSIDE PLAY TOO (#SOCIAL-LIVE1). What the settings say shows at once in the Game window, without pressing Play. The scene does not change.
CREDITS (#CREDITS-LEO3). Leo: "Jorge Monge deberia ser, la J entera". His name is now "Leonardo Jorge Monge (OsakaStudios.Itch.Io)", as in every game and in the itch.io pages: in the two languages.
VERSION. v2.0: no change, it went up on itch.io this week.
SAVE AND LOAD (#OKI-SAVEBOX1). Leo: "debe tener mas espacio ese cuadro". The three boxes are wider (44% of the screen, it was 30%) and each line a bit taller, so the name and the date fit in one line. In the Menu Manager: Save, Load (both in the game) and Cargar Partida Guardada (the one of the main menu).
```

- **Files:** `SocialIconsRow.cs` (the row and its settings), `SocialIconsDrawer.cs` and `SocialIconsPreview.cs` (Editor), identical in every project that has them; the settings script and its asset; scene `02 - Main Menu` (three icons added); `Assets/Oki & El Disco Dorado/UI/Social` (three pictures).
- **Checked:** compiles with 0 errors. In Unity: all six shown, one hidden, one with no link, two swapped, bigger and moved, all hidden: the places are right each time and the scene stays clean. In Play: the right icons, in their place, each one with its link. The longest line, an autosave with its date, needs 37.6% of the width (measured with the game's font). The boxes are drawn only in Play: Leo has to look at them.
- **To undo:** revert the scene, the settings script and its asset, and the scripts of the icons; delete the three new files and the three pictures.

### To test (Leo)
- [x] OK (Leo, 2026-12-16: "Tema iconos 100% OK!!", "todo de diez"). Scene `02 - Main Menu`, without Play: in OkiSettings ▸ Main menu, hide one icon, show it, move one with the arrows, change Position, Spacing and Size. The menu follows at once.
- [x] OK (Leo, 2026-12-16). Play: click each icon.
- [x] OK (Leo, 2026-12-16: "Resto todo OK"). Play: the load box of the main menu, and in the game Save and Load: each game in one line, and it looks good.
