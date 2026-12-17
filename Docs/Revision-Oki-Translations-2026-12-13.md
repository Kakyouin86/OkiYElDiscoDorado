# Oki & El Disco Dorado: translation fixes, Spanish and English (2026-12-13)

Leo: "arreglá todo" (the findings of the read-only translation audit). Decisions: the Spanish is Argentine (voseo), so Spain slang goes; the main menu stays as it is (no Options button); in-game credit name "Leonardo J. Monge (OsakaStudios.Itch.Io)".

Tag: `#OKI-LANG1`. Edited with Unity closed, nothing committed. **Not tested in Play yet.** No code changed: only text values in scenes, Interactions assets, the Speech / Menu / Settings managers and the cinematic subtitles file. Every original is in git (`HEAD` = `4bdbde6`).

How Adventure Creator texts were changed: the Spanish original lives in its source (speech action, hotspot, menu element, settings label) **and** in the Speech Manager line's `text`; both were changed to the same value, so the next Gather Text keeps the line and its English. English = the line's `translationText`. Texts outside Adventure Creator: Unity UI `m_Text` (Spanish) and `OkiLocalizedText.english`.

Speech Manager = `Managers/Oki & El Disco Dorado_SpeechManager.asset` (SM below; numbers are line IDs).

## 1. Save slot names follow the language
- **What:** Settings Manager ▸ Save labels had no translation IDs (`saveLabelID`, `importLabelID`, `autosaveLabelID` all -1), so English players got "Partida 1" / "Autoguardado". Now 491, 492, 493.
- **Why:** SM 491 "Partida" → "Save", 492 "Import" → "Import", 493 "Autoguardado" → "Autosave" already existed with exactly the Settings Manager's strings ("Partida", "Import", "Autoguardado"); they were just not linked. AC's `SaveLabels` has the three ID fields; all three set.
- **Note:** the label is written into the save file when the game is saved. Saves made before this keep "Partida N" in both languages; new saves made in English say "Save N" / "Autosave".
- **Files:** `Managers/Oki & El Disco Dorado_SettingsManager.asset`.
- **Test:** English, save in a new slot → "Save 1 ..."; Spanish → "Partida 1 ...". Autosave slot: "Autosave" / "Autoguardado".

## 2. Subtitles toggle: "Sí" / "No" (On / Off)
- **What:** Options ▸ Subtitles showed "On" for both states (SM 520 and 521 were both "On"). Now on = "Sí" (EN "On"), off = "No" (EN "Off"), in the menu element and in the SM.
- **Does the toggle do anything?** No, not in this game. Speech Manager ▸ "Force subtitles to display when no speech audio is found" is on and the game has no voice audio, so every line is always subtitled whatever the toggle says (AC `PlayerMenus`: `forceSubtitles && !FoundAudio()`). The cinematic subtitles (`SubtitleDisplayer`) do not read it either. Left as it is; only the words fixed.
- **Files:** `Managers/Oki & El Disco Dorado_MenuManager.asset` (SubtitlesToggle `onText` / `offText`), SM 520-521.
- **Test:** In game, Esc ▸ Opciones ▸ "Subtítulos : Sí", click → "Subtítulos : No". English: "On" / "Off".

## 3. Ending 01 (English): "incurable"
- **What:** "...because his obsession is hopeless..." → "...because his obsession is incurable..." (Spanish "irremediable").
- **Files:** `Scenes/07 - Ending 01.unity` (OkiLocalizedText `english`).
- **Test:** Finish with Ending 01 in English.

## 4. English wording
| SM | Before | After |
|---|---|---|
| 174 | Who's PEACE? | Who's this PEACE guy? (the joke: "Paz" is a name) |
| 226 | ...And a branch. | ...And a twig. |
| 560 | It's a branch with cables... | It's a twig with cables... (the item is "Twig With Cables") |
| 361 | Today I'm just living in the moment and trying to get Morley... | These days I just take it one day at a time and try to get Morley... |
| 409 | No, it's fine like this, thanks. | No, I'm good, thanks. |
| 465 | Bare cables. | Bare wires. |

## 5. Spanish wording (source + SM)
| SM | Before | After |
|---|---|---|
| 560 | Es una rama con cables... de ténder... | Es una ramita con cables... de tender... |
| 226 | ...Y una rama. | ...Y una ramita. (the item is "Ramita Con Cables") |
| 384 | No tengo idea lo que es eso... | No tengo idea de lo que es eso... |
| 186 | ...me decía que no deje las cosas... | ...me decía que no dejara las cosas... |
| 271, 280, 305, 310 | Quién iba a creer que logré ingeniármelas ... la nave. | ¿Quién iba a creer que lograría ingeniármelas ... la nave? (all four end the same way; one ungathered copy with line ID -1 in the Exterior changed too) |
| 547, 548 | El mero uso de este libro es enseñarme cosas. | La única función de este libro es enseñarme cosas. |
| 353 | ...pensar que soy indeciso... | ...pensar que era indeciso... |

Outside Adventure Creator:
- `Scripts/Subs Cinemática.txt` block 7: "quienes quiera que sean" → "quienesquiera que sean" (UTF-8, CRLF kept).
- `Scenes/08 - Ending 02.unity`: "¿Son los rusos? ¿los japoneses?, o... ¿es un ovni...?" → "¿Son los rusos? ¿Los japoneses? ¿O... es un ovni...?" (English already "Is it the Russians? The Japanese? Or... is it a UFO...?").
- `Scenes/11 - Credits.unity`: "guión" → "guion" (2×); "Leonardo Jorge Monge" → "Leonardo J. Monge (OsakaStudios.Itch.Io)" in the Spanish text and in the English text. Order still by surname (Galindo, Mastrandrea, Monge, Vercelli). Same number of lines; the name line (40 characters) is shorter than the role lines, so Best Fit keeps the same size.

**Checked, not changed:** SM 230 / 231 (Mástil CCC) "La agarro... Es corta, no puedo moverme mucho con ella encima." The feminine is right: Oki does not take the mast, he picks the twig with the cables up from the ground (OkiTakeGround animation, then he gets "Cables Tirantes"). Same lines on the Antena side (220 / 221). 229 "con él" is about the mast.

## 6. "click" → "clic"
Argentine usage: "clic", "hacer clic". SM 199/536, 200/537, 201/538 ("clic izquierdo", "doble clic izquierdo", "clic derecho"), 204/541 ("seleccionar uno y hacer clic sobre otro"), 206/543 ("Obsérvelo con clic derecho"), 546 ("Insiste en hacer \"clic derecho\"..."). English unchanged.
- **Files:** `Scenes/04 - Interior De La Nave.unity` (Tutorial Trigger), `Interactions/Tutorial_Use.asset`, `Tutorial_Examine.asset`, `Tutorial_Unhandled_Hotspot.asset`, `Tutorial_Unhandled_Combine.asset`, SM.

## 7. Spain slang → Argentine
| SM | Before | After | English |
|---|---|---|---|
| 136 | Estos cables me van a venir bien para reparar la nave. ¡Venga! | ...¡Vengan con papá! | Come to papa! (unchanged, now the same joke) |
| 262 | Venga, morroncito. | Vení, morroncito. | Come here, little pepper. (unchanged) |
| 355 | Ese bebedero se ve guay... | Ese bebedero se ve bárbaro... | looks cool (unchanged) |
| 400 | Se ve bastante guay... | Se ve bastante copado... | looks pretty cool (unchanged) |
| 553 | ¡Ea! ¡Mira cómo se mueve! | ¡Epa! ¡Mira cómo se mueve! | Whoa! (unchanged) |

## 8. Mint candy: one name
- **What:** the Interior hotspot was "Caramelo Mentol" / "Mint Candy" (SM 585) while the same candy in the inventory is "Tik Tak" (SM 495). Now the hotspot is "Tik Tak" in both languages.
- **Why:** it is the same object (hotspot "Tik Tak Hotspot2D"; Use = "No debo desperdiciar la comida. Me lo llevo." and the item "Tik Tak" is added) and the two names were not a joke; the brand joke is "Tik Tak" itself, so that name stays.
- **Files:** `Scenes/04 - Interior De La Nave.unity` (hotspotName), SM 585.

## 9. Voseo: every tú becomes vos (#OKI-VOS1)
- **What:** Leo: Oki's Spanish goes to Rioplatense voseo. Every tú form the player can read is now vos, in the SM line and in its source (scene speech actions, Interactions assets). English unchanged.
- **Why:** the 2026-12-01 audit had made Oki and Morley use tú throughout; the game is Argentine.
- **Lines (SM ID, before → after):**

| SM | Who / where | Before | After |
|---|---|---|---|
| 194 | Oki to his ship, Interior, ending sequence | ¡NAVE, marca las coordenadas de la Tierra! | ¡NAVE, **marcá**...! |
| 274 | Oki, Exterior, Lago + Disco Roto Y Sucio | ¿Qué me cuentas? | ¿Qué me **contás**? |
| 343 | Oki → Tobby | ¿Por qué no sales a correr o jugar? | ...no **salís**... |
| 347 | Oki → Tobby | ¿Crees que tu amo...? | ¿**Creés** que tu amo...? |
| 351 | Oki → Tobby | ...no tienes otros pasatiempos? | ...no **tenés**... |
| 352 | Tobby → Oki | Mira, lo más emocionante... | **Mirá**, ... |
| 357 | Oki → Tobby | ¿Me lo prestas? | ¿Me lo **prestás**? |
| 359 | Oki → Tobby | Debes tener muchos años encima... | **Debés**... |
| 362 | Oki → Tobby | No haces actividad física, ¿verdad? | No **hacés**... |
| 370 | Oki → Tobby (Bebedero ▸ Usar) | ¿Me lo prestas un momento? | ¿Me lo **prestás** un momento? |
| 372 | Oki → Tobby (Disco Limpio on Tobby) | Tobby, ve por él. | Tobby, **andá a buscarlo**. |
| 385, 391 | Oki → Morley (a disc on Morley) | Morley, ¿tienes algo parecido a esto? | ...¿**tenés**...? |
| 408 | Morley → Oki | ¿Quieres ver detalles de costura y demás? | ¿**Querés**...? |
| 411 | Morley → Oki | Buen día será para ti o el perro. | ...para **vos** o el perro. |
| 413 | Tobby (a proverb) | Ríe y el mundo ríe contigo, ronca y dormirás solo. | **Reí** y el mundo ríe **con vos**, **roncá** y dormirás solo. |
| 416 | Oki → Morley | ...no tienes unos tapones...? | ...no **tenés**...? |
| 418 | Oki → Morley | ¿No lo sacas a correr? | ¿No lo **sacás**...? |
| 422 | Morley → Oki | ¿Vienes a llevarte algo...? | ¿**Venís**...? |
| 426 | Morley → Oki | ...de los que me dices... ¿Qué tienes para mí? | ...me **decís**... ¿Qué **tenés** para mí? |
| 427 | Oki → Morley | ...puedes usarlos para lo que sea... | ...**podés** usarlos... |
| 428 | Morley → Oki | Mira, ... Si no tienes eso, anda saliendo, porque de acá no te llevas nada. | **Mirá**, ... Si no **tenés** eso, **andá** saliendo, ... no te **llevás** nada. |
| 432 | Oki → Morley | ¿Tienes algo? | ¿**Tenés** algo? |
| 440, 449 | Morley → Oki | Está bien, aquí tienes un disco de repuesto. | Está bien, **acá tenés**... ("acá" like everywhere else in the game) |
| 553 | Oki, to the player | ¡Epa! ¡Mira cómo se mueve! | ¡Epa! ¡**Mirá** cómo se mueve! |
| 577 | Oki, to the player | ...que ese que le quieres dar... | ...que le **querés** dar... |

- **Usted kept on purpose:**
  - 206 / 543, the tutorial book quoted: "Amíguese con su inventario. Obsérvelo con clic derecho o selecciónelo con el izquierdo". It is the manual's own text between quotes, written like an instruction booklet that addresses its reader formally.
  - 424 / 425, Oki to Morley: "¿No tendrá usted alguno de estos?" / "¿no podría usted amablemente prestarme...?". This is Oki going mock-polite when he asks for a favour. The joke works because the rest of the chat is informal.
- **Imperatives to the player:** 553 "¡Mirá!" and 577 "querés" are vos. The tutorial lines 199 / 536 ("utilizar...") and 204 / 541 ("seleccionar uno y hacer clic...") use infinitives, so they stay as they are.
- **Same in vos, not changed:** "te" (360, 406, 412, 416, "Se te ve cansado."), "tu" / "tuyo" (346, 347, option "Tu edad."), past tense "sacaste" / "contestaste" (443, 452, 350), subjunctive "hayas" (386), conditional "deberías" (433), "¿Ves?" (414), the impersonal "estás" (335). Plural "ustedes" (171, the Voyager greetings) is Rioplatense too.
- **Checked, nothing to change:** `Scripts/Subs Cinemática.txt` ("Te saludamos, oh grande." has no tú verb; the rest is "ustedes"), the Unity UI texts (Main Menu, PreLoad intro, Científica, Endings, Credits), menus and hotspot / item names, and the ungathered lines with ID -1.
- **Files:** SM; `Scenes/04 - Interior De La Nave.unity` (194), `Scenes/05 - Exterior De La Nave.unity` (274), `Scenes/06 - Chatarrería.unity` (343-440), `Interactions/DiscoRotoPeroLimpio_Examine.asset` (553), `Interactions/Morrón_Unhandled_Hotspot.asset` (577).
- **Checks:** done again after this pass, with the same results: every file parses, the SM has 515 lines with 1 translation each, 514 source ↔ SM pairs are equal and there are 0 mismatches. Compared with git, 128 values differ in total: the 76 from sections 1-8 plus 52 here.
- **Test:** steps 25-33 below.

## Files
`Managers/`: SpeechManager, MenuManager, SettingsManager. `Scenes/`: 04 Interior, 05 Exterior, 06 Chatarrería, 07 Ending 01, 08 Ending 02, 11 Credits. `Interactions/`: DiscoRotoPeroLimpio_Examine, RamitaConCables_Examine, Tutorial_Use, Tutorial_Examine, Tutorial_Unhandled_Hotspot, Tutorial_Unhandled_Combine. `Scripts/Subs Cinemática.txt`. Escaped YAML style kept (`\xE9`, `​`); LF kept in the YAML files.

## Checks done (outside Unity)
- Every edited scene / asset parses (all YAML documents); a value-by-value comparison with git `HEAD` shows only the 76 intended value changes, nothing else.
- SM: 515 lines, 2 languages (Español, English), 1 translation each, IDs unique.
- 514 source ↔ SM pairs (speech, hotspots, labels, menu toggle texts, save labels): source text = SM `text` in all of them.

## Not done (report only)
- 24 lines no player can reach still have English in the Spanish slot (left as the audit found them).
- "OKI & EL DISCO DORADO" brand title: left as it is.
- Spanish "Import" label (SM 492): only shown for imported saves, a feature the game does not use; not translated.
- Tú / vos: done afterwards, section 9.
- Credits: Leo's line shows the itch address twice (in the name, and after the role as for every author). Leo: keep it like that.
- `Marketing/Itch.io Page/*.html` still say "Leonardo Jorge Monge" (not in the game).
- `Not Used (Outside Unity)/English Tool/English.json` (the one-time import data, not used by the game) still has the old English.

## To test (Leo), not tested in Play yet
Language: Esc ▸ Opciones ▸ Idioma. Each step: Spanish first, then the same in English.
1. Interior, start of a New Game (after the intro): Oki says "...Tendría que haber escuchado a mi madre cuando me decía que no **dejara** las cosas para el final." (EN unchanged.)
2. Interior, walk into the tutorial area: "Para caminar, utilizar "**clic** izquierdo". Para correr, "doble **clic** izquierdo"." / "...Para cambiar entre acciones, "**clic** derecho"." / "...seleccionar uno y **hacer clic** sobre otro." / "Obsérvelo con **clic** derecho...". (EN unchanged: "left-click", "right-click".)
3. Inventory ▸ Tutorial: Usar → the same "clic" lines; Mirar → "Insiste en **hacer** "**clic** derecho" para cambiar entre acciones..."; use the book on a hotspot, or on another item → "**La única función de este libro** es enseñarme cosas." / "The sole purpose of this book is to teach me things."
4. Interior, hover the candy: label "**Tik Tak**" in both languages (was "Caramelo Mentol" / "Mint Candy"); take it → item "Tik Tak".
5. Interior ▸ Cables ▸ Usar/Agarrar: "Estos cables me van a venir bien para reparar la nave. **¡Vengan con papá!**" / "...Come to papa!"
6. Exterior ▸ use Ramita Con Cables on the Antena: "...Y una **ramita**." / "...And a **twig**."
7. Inventory ▸ Ramita Con Cables ▸ Mirar: "Es una **ramita** con cables. Súper útil... si la quiero usar de **tender**..." / "It's a **twig** with cables..."
8. Exterior, once the plant has grown ▸ Planta De Morrones ▸ Usar/Agarrar: "**Vení**, morroncito." / "Come here, little pepper."
9. Exterior, plant grown ▸ use Cables Tirantes on the Mástil / Antena, or the full Bebedero / Semillas on Agujeritos: "Mi planta de morrones. **¿Quién** iba a creer que **lograría** ingeniármelas para sacar una planta sin arreglar la nave**?**" (EN unchanged.)
10. Exterior ▸ Mástil Con Cables Colgando ▸ Usar/Agarrar: unchanged on purpose: "La agarro... Es corta, no puedo moverme mucho con ella encima." (it is the twig with the cables).
11. Inventory ▸ Disco Roto Pero Limpio ▸ Mirar: "Es un disco limpio y liviano. **¡Epa! ¡Mirá** cómo se mueve!" / "...Whoa! Look at it go!"
12. Chatarrería ▸ Tobby ▸ Hablar ▸ "Bebedero.": "Ese bebedero se ve **bárbaro**, y sirve para transportar agua. ¿Me lo das?" / "That water bowl looks cool..."
13. Chatarrería ▸ Tobby ▸ Hablar ▸ his age branch ("Tu edad."): "...Siempre solía pensar que **era** indeciso..." and, in English, "**These days I just take it one day at a time and try** to get Morley to give me something good to eat."
14. Chatarrería ▸ Morley ▸ Hablar ▸ "Bonitas vestimentas.": Oki ends with "No, está bien así, gracias." / "**No, I'm good, thanks.**"
15. Chatarrería ▸ Morley ▸ Hablar ▸ "Problemas con la nave.": option "Cables pelados." / "**Bare wires.**"
16. Chatarrería ▸ Arcade ▸ Hablar: "No tengo idea **de** lo que es eso ni si habla..." (EN unchanged.)
17. Chatarrería ▸ Cabeza De Mono ▸ Usar/Agarrar: "Se ve bastante **copado**, pero en la nave entra la cabeza del mono, o entro yo." / "It looks pretty cool..."
18. Interior ▸ Palanca ▸ Usar (the radio greeting, after the repair): Oki "¿Quién es PAZ?" / "**Who's this PEACE guy?**"
19. Video (the Voyager greetings, about 0:35): "Saludos, **quienesquiera** que sean." (Spanish only.)
20. Ending 01 in English: "...because his obsession is **incurable**..."
21. Ending 02 in Spanish: "- ¿Son los rusos? **¿Los** japoneses? **¿O...** es un ovni...?"
22. Credits: "**Leonardo J. Monge (OsakaStudios.Itch.Io)**" in both languages; Spanish "...lógicas & **guion**" and "...animaciones & **guion**"; the text still fits the screen.
23. Esc ▸ Opciones: "Subtítulos : **Sí**", click → "Subtítulos : **No**"; English "On" / "**Off**". Subtitles keep showing either way (expected, section 2).
24. Esc ▸ Guardar Partida ▸ new save in Spanish → "**Partida** N"; switch to English, new save → "**Save** N"; the autosave slot "Autoguardado" / "**Autosave**". Older saves keep the name they had.

25. Chatarrería ▸ Tobby ▸ Hablar ▸ "Hola." / "¿Aburrido?" / "Morley.": "¿Por qué no **salís** a correr o jugar?", "¿**Creés** que tu amo tiene lo que necesito...?"
26. Chatarrería ▸ Tobby ▸ Hablar ▸ "Tu edad.": "**Debés** tener muchos años encima...", "No **hacés** actividad física, ¿verdad?", "¿Y con esa edad no **tenés** otros pasatiempos?", Tobby "**Mirá**, lo más emocionante..."
27. Chatarrería ▸ Tobby ▸ "Bebedero." → "¿Me lo **prestás**?"; Bebedero ▸ Usar/Agarrar → "¿Me lo **prestás** un momento?"; Disco Roto Pero Limpio on Tobby → "Tobby, **andá a buscarlo**."
28. Chatarrería ▸ Morley ▸ Hablar ▸ "Buen día.": Morley "Buen día será para **vos** o el perro."; Tobby "**Reí** y el mundo ríe **con vos**, **roncá** y dormirás solo..."
29. Chatarrería ▸ Morley ▸ "Bonitas vestimentas.": "¿**Querés** ver detalles de costura y demás?"; "Se te ve cansado." → "...no **tenés** unos tapones...?"; "Tobby parece aburrido." → "¿No lo **sacás** a correr?", then Morley "¿**Venís** a llevarte algo o a darme lecciones de vida?"
30. Chatarrería ▸ Morley ▸ "Problemas con la nave." (the spare-disc request): Oki keeps the **usted** ("¿No tendrá usted alguno de estos?"); Morley "...me **decís**... ¿Qué **tenés** para mí?"; Oki "...**podés** usarlos..."; Morley "**Mirá**, ... Si no **tenés** eso, **andá** saliendo, ... no te **llevás** nada."; option "Cables pelados." → "¿**Tenés** algo?"
31. Chatarrería ▸ a disc (dirty or clean) on Morley: "Morley, ¿**tenés** algo parecido a esto?"; later, with a morrón: Morley "Está bien, **acá tenés** un disco de repuesto."
32. Exterior ▸ Disco Roto Y Sucio on the Lago: "¿Qué me **contás**? Ahora tengo un disco roto... pero limpio."; Inventory ▸ Morrón on a hotspot: "...que ese que le **querés** dar..."
33. Interior, ending sequence after the radio greeting: "¡NAVE, **marcá** las coordenadas de la Tierra!" The tutorial book still says "Amíguese... Obsérvelo..." (usted, on purpose).

## To undo
`git checkout -- <file>` for any file above (nothing else was touched).
