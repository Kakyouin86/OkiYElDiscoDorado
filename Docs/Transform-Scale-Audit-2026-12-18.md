# Oki y El Disco Dorado - Transform Scale Audit (2026-12-18)

Every object below draws pixel art (sprite, UI image, text, tilemap, particles) through a Transform whose scale is not 1 (flips to -1 are fine and not listed). The scale is listed where it is AUTHORED: the scene or prefab that holds it, or the prefab override in a scene. A scaled parent is listed once and "Draws" shows what it carries underneath.

Categories, worst first:

1. **Fractional scale** - the art is resampled; pixels come out uneven (some 1 px, some 2 px) or squashed. Fix first.
2. **Integer scale** (x2, x3) - pixels stay square but bigger than the rest of the game (mixels).
3. **Particles** - a scaled particle system scales its particles when its Scaling Mode is Hierarchy or Local (shown in "Draws"); the pixels of the particle texture grow or shrink. Shape mode only moves the emitter and is filed under 4.
4. **Text / solid colour / no sprite** - no sprite art underneath (plain colour, text, or a renderer without a sprite); matters for pixel fonts.
5. **Zero** - hidden at rest, grown by an animation or code (pop-ins). Runtime scaling, review case by case.
6. **World-space canvas** - the canvas scale is its pixels-per-unit; expected, listed for completeness.

How to fix without scaling: re-export the sprite at the size it is shown, or change the sprite's **Pixels Per Unit**, or use the Sprite Renderer / Image **Draw Mode Sliced or Tiled** with a Size for stretchable pieces (roads, frames, bars).

Watch for **compensation**: a parent scaled up and a child scaled down (or the reverse) so the art "looks right". Both rows are listed; the real size is the product, and it almost never lands on whole pixels.

Reading the tables:

- **Where = Transform**: a plain object of that scene/prefab. Fix it right there.
- **Where = prefab override of X**: the prefab X is fine; this scene changed the scale of its copy. Fix in the scene (right-click Scale > Revert), the prefab is not touched.
- **Where = Transform, added inside an instance of X**: an object added by hand under a copy of prefab X in this scene.
- **Prefab sections** say which scenes reference the prefab (directly, or through another prefab). Fixing the prefab fixes all of them.
- **Draws**: the sprites under the scaled object; `[Sliced]`/`[Tiled]` = draw mode, `[renderer off]` = renderer disabled in the asset (may be switched on by code), `prefab X` = a prefab instance underneath, `particles (mode)` = particle scaling mode.

Source: read-only scan of the .unity / .prefab / .anim YAML (2026-12-18). Nothing in the game was changed.

## Highlights (read this first)

- **Oki himself**: `Oki.prefab` root at **0.7** (`OkiIdle_R01.png`), used in `04 - Interior De La Nave`, `05 - Exterior De La Nave` and `06 - Chatarrería`.
- **`04 - Interior De La Nave`**: `Árbol` **0.119**, `Capó (Abierto/Cerrado)` **0.204**, `Tutorial` **0.286**, `Silla` **1.122**, `Background Nave (Exterior)` **1.89**.
- **`05 - Exterior De La Nave`**: `Background Campito` **2.46** (a .jpg), `Background ... (Frame)` **x2**, `Mástil` **1.42**, cables **0.25 / 0.26**, `Caca` **0.679**, `Base Planta De Morrones` **0.249**.
- **`06 - Chatarrería`**: `Chicle` **0.094**, `Disco Sucio/Limpio` **0.215**, `Bebedero` **0.165**, `Morley Sprite` **0.85**, backgrounds **1.52 / 1.30**.
- **`02 - Main Menu`**: `Background Image` **13.155 x 6.522**, `Quit Button (Old)` **2.433**; openings `Logo` **1.1** and **0.95**.
- **Animations**: `Caca` (0.50..0.68), `CacaQueCae` (0.476) and `Levitation` (1.89..2.69) scale the sprite while they play.
- The `UI/ContainerUI`, `CraftingUI`, `InventoryUI` and `ProfilesUI` prefabs (0.699 / 1.431) are not referenced anywhere; they are copies of the Adventure Creator defaults.

## Summary (scenes + prefabs, backups excluded)

| Category | Objects |
|---|---|
| Fractional scale (pixels squashed / stretched unevenly) | 40 |
| Integer scale (pixels bigger than the rest of the art) | 2 |
| Text / solid colour / renderer with no sprite | 49 |

Third-party packages (Adventure Creator, Rewired, Corgi, ...) were skipped: 43 hits there.

`(*)` = several objects with the same name pattern (numbered copies) grouped in one row.

## Scenes in the build

### `Assets/Oki & El Disco Dorado/Scenes/00 - Opening 01.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Opening Canvas/Logo` | 1 | 1.1, 1.1 | Los Manny Calavera Logo Layers - 01.png | Transform |

### `Assets/Oki & El Disco Dorado/Scenes/01 - Opening 02.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Opening Canvas/Logo` | 1 | 0.95, 0.95 | Los Manny Calavera Logo Layers - 02.png | Transform |

### `Assets/Oki & El Disco Dorado/Scenes/02 - Main Menu.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Main Camera/Canvas/Background Image` | 1 | 13.1555, 6.522 | Voyager Golden Disc - 02.png | Transform |
| 1 | `Main Camera/Canvas/Quit Button (Old)` | 1 | 2.4333, 2.4333 | UI - 01.png [Sliced] | Transform |
| 1 | `Main Camera/Canvas/Start Game Button (Old)` | 1 | 2.4333, 2.4333 | UI - 01.png [Sliced] | Transform |
| 4 | `Main Camera/Canvas/Credits Button` | 1 | 1.5331, 2.4333 | none [Sliced] | Transform |
| 4 | `Main Camera/Canvas/Load Game Button` | 1 | 2.3763, 2.4333 | none [Sliced] | Transform |
| 4 | `Main Camera/Canvas/Quit Game Button` | 1 | 1.0394, 2.4333 | none [Sliced] | Transform |
| 4 | `Main Camera/Canvas/Start Game Button` | 1 | 2.19, 2.4333 | none [Sliced] | Transform |
| 4 | `Main Camera/Canvas/Title Text` | 1 | 0.4749, 0.6123 | UI Text x1 | Transform |
| 4 | `Main Camera/Canvas/Title Text (Old)` | 1 | 0.6123, 0.6123 | UI Text x1 | Transform |
| 4 | `Main Camera/Canvas/Credits Button/Text` | 1 | 0.2507, 0.1492 | UI Text x1 | Transform |
| 4 | `Main Camera/Canvas/Load Game Button/Text` | 1 | 0.1536, 0.1492 | UI Text x1 | Transform |
| 4 | `Main Camera/Canvas/Quit Button (Old)/Text` | 1 | 0.1218, 0.1218 | UI Text x1 | Transform |
| 4 | `Main Camera/Canvas/Quit Game Button/Text` | 1 | 0.3519, 0.1492 | UI Text x1 | Transform |
| 4 | `Main Camera/Canvas/Start Game Button/Text` | 1 | 0.1644, 0.1492 | UI Text x1 | Transform |
| 4 | `Main Camera/Canvas/Start Game Button (Old)/Text` | 1 | 0.094, 0.094 | UI Text x1 | Transform |

### `Assets/Oki & El Disco Dorado/Scenes/04 - Interior De La Nave.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Backgrounds/Background Nave (Exterior)` | 1 | 1.8904, 1.8904 | Background Campito.png | Transform |
| 1 | `Backgrounds/Background Nave (Interior)` | 1 | 1.1903, 1.1903 | Background Nave (Interior).png | Transform |
| 1 | `Backgrounds/Background Nave (Interior) (Frame)` | 1 | 1.05, 1.05 | Background Nave (Interior) (Frame).png | Transform |
| 1 | `_Props/AVGN` | 1 | 0.1342, 0.1342 | AVGN - 01.png | Transform |
| 1 | `_Props/Cables` | 1 | 0.1026, 0.1026 | Cables v2.png | Transform |
| 1 | `_Props/Capó (Abierto)` | 1 | 0.2038, 0.2038 | Capó (Open & Close).png | Transform |
| 1 | `_Props/Capó (Cerrado)` | 1 | 0.2038, 0.2038 | Capó (Open & Close).png | Transform |
| 1 | `_Props/Palanca` | 1 | 0.5321, 0.5321 | Palanca.png | Transform |
| 1 | `_Props/Silla` | 1 | 1.122, 1.122 | Silla.png | Transform |
| 1 | `_Props/Tablero` | 1 | 1.0044, 1.0044 | Tablero.png | Transform |
| 1 | `_Props/Tik Tak` | 1 | 0.1777, 0.1777 | Tik Tak.png | Transform |
| 1 | `_Props/Tutorial` | 1 | 0.2859, 0.2859 | Tutorial.png | Transform |
| 1 | `_Props/Árbol` | 1 | 0.1187, 0.1187 | Árbol.png | Transform |
| 4 | `Scene Transitions/Square Down` | 1 | 18.0003, 10.8696 | none [renderer off] | Transform |
| 4 | `Scene Transitions/Square Up` | 1 | 18.0003, 10.4661 | none [renderer off] | Transform |

### `Assets/Oki & El Disco Dorado/Scenes/05 - Exterior De La Nave.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Backgrounds/Background Campito` | 1 | 2.4624, 2.4624 | Background Campito v2.jpg | Transform |
| 1 | `_Navigation/_Markers/Agujeritos Marker2D` | 1 | 1.2, 1.2 | marker.png | Transform |
| 1 | `_Props/Antena` | 1 | 1.4683, 1.4683 | Antena - 01.png | Transform |
| 1 | `_Props/Base Planta De Morrones` | 1 | 0.2493, 0.2493 | Agujero - 01.png | Transform |
| 1 | `_Props/Caca` | 1 | 0.6793, 0.6793 | Caca - 02.png | Transform |
| 1 | `_Props/Caca Que Cae` | 1 | 0.4759, 0.4759 | Caca - 07.png [renderer off] | Transform |
| 1 | `_Props/Caca Semi-Sólida` | 1 | 0.6793, 0.6793 | Caca - 17.png | Transform |
| 1 | `_Props/Mástil` | 1 | 1.4219, 1.4219 | Mástil v2.png | Transform |
| 1 | `_Props/Planta De Morrones` | 1 | 0.2797, 0.2797 | Planta Morrones - 02.png | Transform |
| 1 | `_Props/Ramita` | 1 | 0.1304, 0.1304 | Ramita v2.png | Transform |
| 1 | `_Props/Ramita Con Cables Antena` | 1 | 0.2604, 0.2604 | Cables v2.png | Transform |
| 1 | `_Props/Ramita Con Cables Mástil` | 1 | 0.2503, 0.2503 | Cables Estirados.png | Transform |
| 1 | `_Props/Ramita Con Cables Unidos` | 1 | 0.2997, 0.3076 | Cables Estirados.png | Transform |
| 2 | `Backgrounds/Background Nave (Exterior) (Frame) (*)` | 2 | 2, 2 | Background Campito (Frame v3).png | Transform |

### `Assets/Oki & El Disco Dorado/Scenes/06 - Chatarrería.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Backgrounds/Background Chatarrería` | 1 | 1.5212, 1.5212 | Background Chatarrería.png | Transform |
| 1 | `Backgrounds/Background Chatarrería (Frame)` | 1 | 1.3023, 1.3023 | Background Chatarrería (Frame).png | Transform |
| 1 | `Morley/Morley Sprite` | 1 | 0.8502, 0.8502 | Morley - 01.png | Transform |
| 1 | `_Props/Bebedero` | 1 | 0.1649, 0.1649 | Bebedero.png | Transform |
| 1 | `_Props/Chicle` | 1 | 0.0945, 0.0945 | Chicle.png | Transform |
| 1 | `_Props/Disco Limpio` | 1 | 0.2155, 0.2155 | Disco Limpio v2.png | Transform |
| 1 | `_Props/Disco Sucio` | 1 | 0.2155, 0.2155 | Disco Sucio v2.png | Transform |

## Prefabs

### `Assets/Oki & El Disco Dorado/Oki.prefab`

Referenced in scenes: 04 - Interior De La Nave (build), 05 - Exterior De La Nave (build), 06 - Chatarrería (build). Referenced by data assets: Oki & El Disco Dorado_SettingsManager, OkiTakeGround.

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Oki` | 1 | 0.7, 0.7 | OkiIdle_R01.png | Transform |

### `Assets/Oki & El Disco Dorado/UI/ContainerUI.prefab`

Referenced in scenes: none directly - spawned from data assets (below). Referenced by data assets: Oki & El Disco Dorado_MenuManager.

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 4 | `ContainerUI/Panel/ContainerGrid` | 1 | 1.4311, 1.4311 | none [Sliced] | Transform |
| 4 | `ContainerUI/Panel/InventoryGrid` | 1 | 1.4311, 1.4311 | none [Sliced] | Transform |
| 4 | `ContainerUI/Panel/ContainerGrid/btnSlot (*)` | 5 | 0.6987, 0.6987 | none [Sliced] | Transform |
| 4 | `ContainerUI/Panel/InventoryGrid/btnSlot (*)` | 5 | 0.6987, 0.6987 | none [Sliced] | Transform |

### `Assets/Oki & El Disco Dorado/UI/CraftingUI.prefab`

Referenced in scenes: none directly - spawned from data assets (below). Referenced by data assets: Oki & El Disco Dorado_MenuManager.

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 4 | `CraftingUI/Panel/IngredientsGrid` | 1 | 1.4311, 1.4311 | none [Sliced] | Transform |
| 4 | `CraftingUI/Panel/InventoryGrid` | 1 | 1.4311, 1.4311 | none [Sliced] | Transform |
| 4 | `CraftingUI/Panel/IngredientsGrid/btnSlot (*)` | 4 | 0.6987, 0.6987 | none [Sliced] | Transform |
| 4 | `CraftingUI/Panel/InventoryGrid/btnSlot (*)` | 4 | 0.6987, 0.6987 | none [Sliced] | Transform |

### `Assets/Oki & El Disco Dorado/UI/InventoryUI.prefab`

Referenced in scenes: none directly - spawned from data assets (below). Referenced by data assets: Oki & El Disco Dorado_MenuManager.

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 4 | `InventoryUI/Panel/Grid/btnSlot (*)` | 13 | 0.6987, 0.6987 | none [Sliced] | Transform |

### `Assets/Oki & El Disco Dorado/UI/ProfilesUI.prefab`

Referenced in scenes: none directly - spawned from data assets (below). Referenced by data assets: Oki & El Disco Dorado_MenuManager.

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `ProfilesUI/Panel` | 1 | 0.6987, 0.6987 | none [Sliced], arrow-down-sprite.png, arrow-up-sprite.png | Transform |

## Animation clips that animate localScale

Runtime scaling (category 1 while the clip plays). Path = object inside the animated character.

| Clip | Path | Scale range |
|---|---|---|
| `Assets/Oki & El Disco Dorado/Animators/Caca.anim` | `(root)` | 0.501..0.6793 |
| `Assets/Oki & El Disco Dorado/Animators/CacaQueCae.anim` | `(root)` | 0.4759..0.4759 |
| `Assets/Oki & El Disco Dorado/Animators/Levitation.anim` | `(root)` | 1.8904..2.6914 |
