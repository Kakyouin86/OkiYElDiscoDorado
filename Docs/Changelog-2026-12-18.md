# Oki Y El Disco Dorado: changelog 2026-12-18, canvases 1920 x 1080 + Expand (#UI-EXPAND2); web size 960 x 540 (#WEB-SIZE1); cheat key texts say F2 (#CHEAT-KEY3)

### Summary
```
Opening canvases on Expand like every game (#UI-EXPAND2); web size 960 x 540 (#WEB-SIZE1); cheat key comments say F2 (#CHEAT-KEY3)
```

### Description
Leo, 2026-12-18 (with a picture of a Canvas Scaler at 1920 x 1080 + Expand): "esto también en todos lados? que se ajuste?"; and "el problema del webgl también?".

- **Canvases (#UI-EXPAND2).** Every Canvas Scaler in every game: Scale With Screen Size, 1920 x 1080, Expand, 100. The two Opening Canvas (00 - Opening 01, 01 - Opening 02) were Match Width Or Height 1 (sized by the height): now Expand. On a 16:9 screen nothing moves; on 16:10 or 4:3 the whole canvas fits instead of being sized by one side. OkiOpeningBuilder.cs writes Expand too, so a rebuild does not undo it. Not changed: the 15 Adventure Creator UI prefabs at 640 x 480 (Oki & El Disco Dorado/UI), which the game does not show (its menus are drawn by Adventure Creator); changing them means rescaling their layout.
- **Web size 960 x 540 (#WEB-SIZE1).** Player Settings > Resolution (WebGL) was 960 x 600, Unity's default (16:10). Every Osaka Studios game now starts its web canvas at 960 x 540, 16:9, the same shape as the itch frame and the game (Stranded, AfroPenguin and B.I.O. Siege already had it). `defaultScreenHeightWeb` 600 -> 540 in ProjectSettings.asset, with Unity closed. The Itch Embed template stretches the canvas to the frame, so on itch this mostly changes the starting size.
- **Cheat key texts say F2 (#CHEAT-KEY3).** Comments and summaries still said F10 or F1 for the cheat panel key (it has been F2 in every game since #CHEAT-KEY2); they now say F2 or "the Cheat Panel Key". Comments only; Leo's quotes that name the old keys are kept as they were said.

- **Checked:** one line per scene (m_ScreenMatchMode 0 -> 1), with Unity closed; nothing played. **If it fails:** an opening logo smaller or larger than before on a non-16:9 screen: set that canvas back to Match Width Or Height 1. **To undo:** the lines above.
