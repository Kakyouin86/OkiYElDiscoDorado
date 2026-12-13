Translations: Argentine Spanish, English fixes, save names and subtitles toggle follow the language (#OKI-LANG1)

Details and Play list: Docs/Revision-Oki-Translations-2026-12-13.md

- Not tested in Play yet. Edited with Unity closed; text values only, no code.
- Save slots: Settings Manager save labels linked to Speech Manager lines 491 / 492 / 493 ("Partida" → "Save", "Autoguardado" → "Autosave"). Saves made before keep their old name.
- Options ▸ Subtítulos: "Sí" / "No" (English "On" / "Off"); both states said "On". The toggle changes nothing in this game (subtitles are forced when there is no voice audio, and there is none).
- Spain slang → Argentine: "¡Venga!" → "¡Vengan con papá!", "Venga, morroncito" → "Vení, morroncito", "guay" → "bárbaro" / "copado", "¡Ea!" → "¡Epa!".
- "click" / "clickear" → "clic" / "hacer clic" in the tutorial lines (11 lines).
- Spanish: "ramita" like the item, "tender", "No tengo idea de lo que es eso", "que no dejara", "¿Quién iba a creer que lograría ingeniármelas...?" (4 lines + 1 ungathered copy), "La única función de este libro...", "que era indeciso", "quienesquiera" (cinematic subtitles), Ending 02 "¿Los japoneses? ¿O... es un ovni...?", Credits "guion". The Mástil "La agarro / Es corta" lines checked and kept (it is the twig with the cables).
- English: "Who's this PEACE guy?", "twig" (2 lines), "These days I just take it one day at a time...", "No, I'm good, thanks.", "Bare wires.", Ending 01 "incurable".
- The candy hotspot is "Tik Tak" like the inventory item (was "Caramelo Mentol" / "Mint Candy").
- Credits: "Leonardo J. Monge (OsakaStudios.Itch.Io)" in Spanish and English.
- Checked outside Unity: every edited file parses; only the 76 intended values differ from git; Speech Manager 515 lines, 1 translation each; 514 source texts = their Speech Manager text.
- Voseo (#OKI-VOS1): every tú the player reads is now vos, in 27 Speech Manager lines and their sources (Tobby, Morley, Oki: "Mirá", "tenés", "podés", "querés", "andá", "para vos"...). Usted kept on purpose in the tutorial book's quote and in Oki's mock-polite request to Morley. English unchanged. Credits left as they are (Leo). Not tested in Play yet. Section 9.
