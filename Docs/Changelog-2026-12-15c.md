# Changelog — 2026-12-15 c (Oki & El Disco Dorado): the shared build tool can show a build set as a tick box (#BUILD-ALL10)

Paste into GitHub Desktop: **Summary** in Summary, **Description** in Description. One commit on `main`. Editor only: nothing changes in the game.

### Summary
```
Build tool: a build set can be a tick box in the Build window (#BUILD-ALL10)
```

### Description
```
BUILD TOOL (#BUILD-ALL10) — a build set registered with BuildAllPlatformsTools.RegisterProfile can now be a tick box in another set's Build window (TickOf, TickLabel, TickTip), with its own fields under it while ticked (TickOptions), instead of having its own Tools items. This project registers none, so Tools ▸ Build and its window look and work as before. Shared file, the same in every project that has it. Compiles without errors; window checked by Leo.
```

### To test (Leo)
- [x] OK (Leo, 2026-12-15: "anda todo joya") Tools ▸ Build: ... ▸ the Build window opens as always, with no tick box on top and no red in the Console.
