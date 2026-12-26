# Re-scaled assets (2026-12-26)

**71 pictures** of the 97 that the game shows are drawn through a `Scale` that is not 1.

One line for each picture, or for each group of pictures with the same scale. The scale is the final one: the object and all its parents. A flip (-1) does not count, nor a difference under 0.002.

- **Read:** the scenes of the build and the prefabs they use, objects switched off included, and the pictures that an animation puts on a re-scaled object.
- **Final PPU:** the PPU of the file divided by the scale. Two pictures of one game with a different final PPU have pixels of a different size. It does not apply to the interface.
- **Not in the list:** 3D models, particles, text, the scale of the outermost Canvas, scales and pictures set by code while the game runs, and interface pictures whose size is changed with Width and Height and not with `Scale`.
- **To fix one:** export the picture at the size it is shown, or change its Pixels Per Unit, and put the `Scale` back to 1.
- **State:** a list only. Nothing in the game was changed.

It takes the place of `Transform-Scale-Audit-2026-12-18.md`, which was listed by object.

## Uneven scale (width and height do not grow the same: squashed or stretched): 2

| Picture | Scale (x, y) | PPU → final PPU | Times | Where | Set in |
|---|---|---|---|---|---|
| `Oki & El Disco Dorado/Props/Cables Estirados.png` | 0.3 x 0.308 · 0.25 x 0.25 | 100 → 400 · 333.3 x 324.7 | 2 | `05 - Exterior De La Nave`: `_Props/Ramita Con Cables Mástil` and 1 more | Ramita Con Cables Mástil, Ramita Con Cables Unidos |
| `Oki & El Disco Dorado/UI/Voyager Golden Disc - 02.png` | 13.155 x 6.522 |  | 1 | `02 - Main Menu`: `Main Camera/Canvas/Background Image` | Background Image |

## Scale with decimals (pixels of different sizes): 67

| Picture | Scale (x, y) | PPU → final PPU | Times | Where | Set in |
|---|---|---|---|---|---|
| `Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_L01.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_L02.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_L03.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_L04.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_L05.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_L06.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_L08.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_R01.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_R02.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_R03.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_R04.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_R05.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_R06.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiIdle/OkiIdle_R08.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiTakeGround/OkiTakeGround_L.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiTakeGround/OkiTakeGround_R.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiTakeMid/OkiTakeMid_L01.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiTakeMid/OkiTakeMid_L02.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiTakeMid/OkiTakeMid_R01.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiTakeMid/OkiTakeMid_R02.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiThrow/OkiThrow_L01.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiThrow/OkiThrow_L02.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiWalk/OkiWalk (Down) v2.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiWalk/OkiWalk (Left) v2.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiWalk/OkiWalk (Right) v2.png`<br>`Oki & El Disco Dorado/Characters/Oki/OkiWalk/OkiWalk (Up) v2.png` (by animation, prefab that no scene holds: code creates it) | 0.7 x 0.7 | 100 → 142.9 | 1 | `Oki`: `Oki/Oki Sprite` | Oki |
| `Oki & El Disco Dorado/UI/Opening/Los Manny Calavera Logo Layers - 02.png` | 0.95 x 0.95 |  | 20 | `01 - Opening 02`: `Opening Canvas/Logo/Badge/Letters/Letter 07 N` and 19 more | Logo |
| `Oki & El Disco Dorado/UI/Opening/Los Manny Calavera Logo Layers - 01.png` | 1.1 x 1.1 |  | 19 | `00 - Opening 01`: `Opening Canvas/Logo/Letters/Letter 07 N` and 18 more | Logo |
| `Oki & El Disco Dorado/Props/Caca - 07.png`<br>`Oki & El Disco Dorado/Props/Caca - 12.png`<br>`Oki & El Disco Dorado/Props/Caca - 13.png`<br>`Oki & El Disco Dorado/Props/Caca - 14.png`<br>`Oki & El Disco Dorado/Props/Caca - 15.png`<br>`Oki & El Disco Dorado/Props/Caca - 16.png` (by animation) | 0.476 x 0.476 · 0.679 x 0.679 | 100 → 147.3 · 210.1 | 2 | `05 - Exterior De La Nave`: `_Props/Caca` and 1 more | Caca Que Cae, Caca |
| `Oki & El Disco Dorado/Props/Caca - 02.png`<br>`Oki & El Disco Dorado/Props/Caca - 03.png`<br>`Oki & El Disco Dorado/Props/Caca - 04.png`<br>`Oki & El Disco Dorado/Props/Caca - 05.png`<br>`Oki & El Disco Dorado/Props/Caca - 06.png`<br>`Oki & El Disco Dorado/Props/Caca - 08.png` (by animation) | 0.679 x 0.679 | 100 → 147.3 | 1 | `05 - Exterior De La Nave`: `_Props/Caca` | Caca |
| `Oki & El Disco Dorado/UI/UI - 01.png` (off at the start) | 2.433 x 2.433 |  | 2 | `02 - Main Menu`: `Main Camera/Canvas/Quit Button (Old)` and 1 more | Quit Button (Old), Start Game Button (Old) |
| `Oki & El Disco Dorado/Props/Capó (Open & Close).png` | 0.204 x 0.204 | 100 → 490.2 | 2 | `04 - Interior De La Nave`: `_Props/Capó (Abierto)` and 1 more | Capó (Abierto), Capó (Cerrado) |
| `Oki & El Disco Dorado/Props/Cables v2.png` | 0.26 x 0.26 · 0.103 x 0.103 | 100 → 970.9 · 384.6 | 2 | `04 - Interior De La Nave`: `_Props/Cables`; `05 - Exterior De La Nave`: `_Props/Ramita Con Cables Antena` | Cables, Ramita Con Cables Antena |
| `Oki & El Disco Dorado/Backgrounds/Background Campito.png` | 1.89 x 1.89 | 100 → 52.9 | 1 | `04 - Interior De La Nave`: `Backgrounds/Background Nave (Exterior)` | Background Nave (Exterior) |
| `Oki & El Disco Dorado/Props/Árbol.png` | 0.119 x 0.119 | 100 → 840.3 | 1 | `04 - Interior De La Nave`: `_Props/Árbol` | Árbol |
| `Oki & El Disco Dorado/Props/Tutorial.png` | 0.286 x 0.286 | 100 → 349.7 | 1 | `04 - Interior De La Nave`: `_Props/Tutorial` | Tutorial |
| `Oki & El Disco Dorado/Props/Silla.png` | 1.122 x 1.122 | 100 → 89.1 | 1 | `04 - Interior De La Nave`: `_Props/Silla` | Silla |
| `Oki & El Disco Dorado/Backgrounds/Background Nave (Interior).png` | 1.19 x 1.19 | 100 → 84 | 1 | `04 - Interior De La Nave`: `Backgrounds/Background Nave (Interior)` | Background Nave (Interior) |
| `Oki & El Disco Dorado/Props/Tik Tak.png` (off at the start) | 0.178 x 0.178 | 100 → 561.8 | 1 | `04 - Interior De La Nave`: `_Props/Tik Tak` | Tik Tak |
| `Oki & El Disco Dorado/Props/AVGN - 01.png` (off at the start) | 0.134 x 0.134 | 100 → 746.3 | 1 | `04 - Interior De La Nave`: `_Props/AVGN 01` | AVGN |
| `Oki & El Disco Dorado/Props/Palanca.png` | 0.532 x 0.532 | 100 → 188 | 1 | `04 - Interior De La Nave`: `_Props/Palanca` | Palanca |
| `Oki & El Disco Dorado/Backgrounds/Background Nave (Interior) (Frame).png` | 1.05 x 1.05 | 100 → 95.2 | 1 | `04 - Interior De La Nave`: `Backgrounds/Background Nave (Interior) (Frame)` | Background Nave (Interior) (Frame) |
| `Oki & El Disco Dorado/Props/Mástil v2.png` | 1.422 x 1.422 | 100 → 70.3 | 1 | `05 - Exterior De La Nave`: `_Props/Mástil` | Mástil |
| `Oki & El Disco Dorado/Props/Caca - 17.png` | 0.679 x 0.679 | 100 → 147.3 | 1 | `05 - Exterior De La Nave`: `_Props/Caca Semi-Sólida` | Caca Semi-Sólida |
| `Oki & El Disco Dorado/Props/Agujero - 01.png` | 0.249 x 0.249 | 100 → 401.6 | 1 | `05 - Exterior De La Nave`: `_Props/Base Planta De Morrones` | Base Planta De Morrones |
| `Oki & El Disco Dorado/Backgrounds/Background Campito v2.jpg` | 2.462 x 2.462 | 100 → 40.6 | 1 | `05 - Exterior De La Nave`: `Backgrounds/Background Campito` | Background Campito |
| `Oki & El Disco Dorado/Props/Planta Morrones - 02.png` | 0.28 x 0.28 | 100 → 357.1 | 1 | `05 - Exterior De La Nave`: `_Props/Planta De Morrones` | Planta De Morrones |
| `Oki & El Disco Dorado/Props/Ramita v2.png` | 0.13 x 0.13 | 100 → 769.2 | 1 | `05 - Exterior De La Nave`: `_Props/Ramita` | Ramita |
| `Oki & El Disco Dorado/Props/Antena - 01.png` | 1.468 x 1.468 | 100 → 68.1 | 1 | `05 - Exterior De La Nave`: `_Props/Antena` | Antena |
| `AdventureCreator/Graphics/Textures/marker.png` (from a package) | 1.2 x 1.2 | 250 → 208.3 | 1 | `05 - Exterior De La Nave`: `_Navigation/_Markers/Agujeritos Marker2D` | Agujeritos Marker2D |
| `Oki & El Disco Dorado/Characters/Morley/Morley - 01.png` | 0.85 x 0.85 | 100 → 117.6 | 1 | `06 - Chatarrería`: `Morley/Morley Sprite` | Morley Sprite |
| `Oki & El Disco Dorado/Backgrounds/Background Chatarrería.png` | 1.521 x 1.521 | 100 → 65.7 | 1 | `06 - Chatarrería`: `Backgrounds/Background Chatarrería` | Background Chatarrería |
| `Oki & El Disco Dorado/Props/Chicle.png` | 0.094 x 0.094 | 100 → 1063.8 | 1 | `06 - Chatarrería`: `_Props/Chicle` | Chicle |
| `Oki & El Disco Dorado/Props/Disco Sucio v2.png` | 0.215 x 0.215 | 100 → 465.1 | 1 | `06 - Chatarrería`: `_Props/Disco Sucio` | Disco Sucio |
| `Oki & El Disco Dorado/Props/Disco Limpio v2.png` | 0.215 x 0.215 | 100 → 465.1 | 1 | `06 - Chatarrería`: `_Props/Disco Limpio` | Disco Limpio |
| `Oki & El Disco Dorado/Backgrounds/Background Chatarrería (Frame).png` | 1.302 x 1.302 | 100 → 76.8 | 1 | `06 - Chatarrería`: `Backgrounds/Background Chatarrería (Frame)` | Background Chatarrería (Frame) |
| `Oki & El Disco Dorado/Props/Bebedero.png` | 0.165 x 0.165 | 100 → 606.1 | 1 | `06 - Chatarrería`: `_Props/Bebedero` | Bebedero |

## Whole-number scale (x2, x3...: pixels bigger than the rest): 2

| Picture | Scale (x, y) | PPU → final PPU | Times | Where | Set in |
|---|---|---|---|---|---|
| `Oki & El Disco Dorado/Backgrounds/Background Campito (Frame v3).png` | 2 x 2 | 100 → 50 | 2 | `05 - Exterior De La Nave`: `Backgrounds/Background Nave (Exterior) (Frame)` | Background Nave (Exterior) (Frame) |
| `Oki & El Disco Dorado/Props/Tablero.png` | 1.004 x 1.004 | 100 → 99.6 | 1 | `04 - Interior De La Nave`: `_Props/Tablero` | Tablero |

## From packages, in prefabs that no scene holds (they may never be shown): 3

| Picture | Scale (x, y) | PPU → final PPU | Times | Where | Set in |
|---|---|---|---|---|---|
| `AdventureCreator/Graphics/Textures/Exit-Icon-sprite.png`<br>`AdventureCreator/Graphics/Textures/arrow-down-sprite.png`<br>`AdventureCreator/Graphics/Textures/arrow-up-sprite.png` (from a package) | 0.699 x 0.699 |  | 1 | `ProfilesUI`: `ProfilesUI/Panel/btnDeleteActive` and 2 more | Panel |

## Animations that change the scale: 3

| Animation | From - to |
|---|---|
| `Oki & El Disco Dorado/Animators/Caca.anim` | 0.501 - 0.679 |
| `Oki & El Disco Dorado/Animators/CacaQueCae.anim` | 0.476 - 0.476 |
| `Oki & El Disco Dorado/Animators/Levitation.anim` | 1.89 - 2.691 |
