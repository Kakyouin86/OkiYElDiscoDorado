# Oki Y El Disco Dorado: changelog 2026-12-16 (d), names of the saves (#OKI-SAVES1)

### Summary
```
Save files: "Oki Y El Disco Dorado", and the old ones are kept (#OKI-SAVES1)
```

### Description
```
The save files were "Oki & El Disco Dorado_0.save". They are now "Oki Y El Disco Dorado_0.save", like the folder since #OKI-NAME1 (Adventure Creator > Settings > Save Filename).
NOBODY LOSES A GAME: the first time this version starts, OkiSaveNames.cs copies the saves with the old name, from the old folder and from this one (in the web build, the PlayerPrefs keys). The old ones stay, and a save with the new name is never overwritten. The options (language, volume) of a downloaded copy with the old product name start again.
The two Windows Store names, left over from a template, say the game's name.
```

- **Checked:** compiles with 0 errors. Tried in Unity with false saves: one in the old folder and one key were copied, one that already existed with the new name was not touched; everything removed after. The credits already have Osaka Studios next to Leo's name and the menu icons already go to his pages (which ones show: changelog (e)). Not tried in a build.
- **To undo:** revert the Settings Manager asset and delete `OkiSaveNames.cs`.

### To test (Leo)
- [x] OK (Leo, 2026-12-16: "Resto todo OK"). Play: save a game, stop, Play again and load it.
