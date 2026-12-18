# Oki Y El Disco Dorado: changelog 2026-12-18b, identifier and Docs README

### Summary
```
Identifier com.LosMannyCalavera.OkiYElDiscoDorado (#OKI-APP-ID1); Docs/README.md with the Marketing section like every game (#MARKETING-README1)
```

### Description
Leo, 2026-12-18: "yo quiero siempre que todos los proyectos queden bien parejos en todo lo que se pueda", and on the open choices "Lo que vos digas".

- **Identifier (#OKI-APP-ID1).** Player Settings > Other Settings > Bundle Identifier was empty (every other game has one): now `com.LosMannyCalavera.OkiYElDiscoDorado`, the company name as written in Company Name. A Mac build uses it as its bundle id. On a Mac, saves made by an older build may not show in the new one; Windows, Linux and Web keep theirs (their saves go by company and product name).
- **Web settings:** already Gzip + Decompression Fallback and 32 MB, what every game uses now (#WEB-GZIP1).
- **Docs/README.md (#MARKETING-README1):** new, like every game: every document of this folder in a table, and the Marketing section (itch.io address, what each `Marketing/` folder holds).

- **Checked:** the settings file (Unity closed). **If it fails:** a Mac player who lost a save: the save files of the old build are still on the disk. **To undo:** the identifier back to empty.
