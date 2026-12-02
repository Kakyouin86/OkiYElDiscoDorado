# Not Used (Outside Unity)

Files kept as a backup but moved out of `Assets/` so Unity no longer imports them (2026-12-01, `Docs/Revision-Oki-Audit-2026-12-01.md` #OKI-AUDIT2).

- `Fonts (TMP Font Assets)/`: 54 TextMeshPro font assets that were in `Assets/Oki & El Disco Dorado/Fonts/`. No scene, prefab or asset used them (the game draws text with Adventure Creator and legacy Unity fonts), and they showed "Missing (Font)" / missing shader in the Inspector: their source fonts and the TMP shaders were never in the project. To bring one back, move the `.asset` and its `.meta` back into `Assets/` (same GUID).
- `English Tool/`: the one-shot editor menu that added English (Tools ▸ Oki ▸ Add English: AC Gather text + fill from `English.json`, 425 Spanish → English pairs) and its table. It already ran (511/511 lines, 2026-12-01): the English now lives in the Speech Manager. Leo: "podes borrar la tool si no va mas". If texts change and need translating again, move both files back into `Assets/` (the script into an `Editor` folder) and run the menu.
