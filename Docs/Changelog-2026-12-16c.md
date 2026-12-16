# Oki & El Disco Dorado: changelog 2026-12-16 (c), product name with "Y" (#OKI-NAME1)

### Summary
```
Product name: "Oki Y El Disco Dorado" (#OKI-NAME1)
```

### Description
```
Player Settings > Product Name: "Oki & El Disco Dorado" is now "Oki Y El Disco Dorado". A folder called "Oki _ El Disco Dorado" showed up in AppData/LocalLow/Los Manny Calavera: the built game makes it, because Unity changes the "&" of the product name into "_" for that folder. With "Y" the Editor and the built game use the same name.
The game's title, the texts and the Assets folder keep the "&".
```

- **What else changes:** the title of the game's window says "Y".
- **Saves:** the copies already downloaded (v2.0) keep their old folder. A new build starts with no saves and default options, in "Oki Y El Disco Dorado".
- **Not built yet** with the new name.
- **To undo:** `ProjectSettings/ProjectSettings.asset`, `productName`.

### To test (Leo)
Make a build for Windows, open it and look in `AppData/LocalLow/Los Manny Calavera`: "Oki Y El Disco Dorado" appears. The two old folders can be deleted if their saves are not needed.
