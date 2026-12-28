# Changelog 2026-12-27: one file, one name (#ONE-NAME1)

The same file now has the same name in every place where Leo keeps it. 3 files renamed here, each with its `.meta`: same contents, same GUID, so every scene and prefab keeps it.

| Before | Now |
|---|---|
| `Assets/Oki & El Disco Dorado/UI/Rose Of The winds - 01 (Not Used).png` | `Rose Of The Winds - 01 (Not Used).png` |
| `Assets/Oki & El Disco Dorado/Music/On Hover - 01.mp3` | `UI Hover (On Hover 01) - 01.mp3` |
| `Assets/Oki & El Disco Dorado/Fonts/Chunkfive Font.otf` | `Chunkfive.otf` |

- **Checked:** contents and GUID of each file before and after; no GUID of the last commit is missing; no scene, prefab or script asks for an old name. Opened in Unity on a copy: it imports with 0 errors and every GUID stays.
- **To undo:** rename back, file and `.meta` together.
