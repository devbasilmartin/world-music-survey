# Audit of the 71 title-dated installments

The 71 installments dated from their "# " titles were checked against the text
of each narrative and against history (mostly Wikipedia, used to sanity-check a
year, not scholarly citations). 61 hold up; the five below were changed in
`survey/installment_years.json`, each with a `source` note.

| Installment | Was | Now | Why |
|---|---|---|---|
| `american_music_2020s_DEEP` | 2020-2029 | 2020-present | Text opens "The present"; 2029 is a decade title, not a fact. |
| `ssa_central_music_6_ANGOLA_CAMEROON_MAKOSSA_BIKUTSI` | 1955-2000 | -2000 | Ngola Ritmos formed 1947; bikutsi recorded in the 1940s. Old, living traditions get no invented start. |
| `ssa_central_music_4_ZAIKO_RUMBA_ROCK` | 1970-1980 | 1969-1980 | Zaiko Langa Langa formed 24 Dec 1969. |
| `south_asia_music_7_MODERN_GLOBAL_WIDER_SOUTH_ASIA` | 2010-present | 1980-present | Sections start c. 1972, 1980, 1990. |
| `mena_music_6_MODERN_PANARAB_MIZRAHI_TODAY` | 1990-present | 1980-present | Mizrahi section is headed c. 1980-present. Lower confidence. |

Content errors fixed (in the build scripts, narratives, import files, masters and exports):
"Sweet Disposition" (The Temper Trap) became "Sway" for Bic Runga (the song meant is a guess; "Drive" is the alternative);
the Marshallese stick dance is "jobwa", not "bwebwenato" (storytelling); the guitar trio is McLaughlin, Di Meola and de Lucia, not Corea.

## Entries moved

- Gianni Schicchi (1918), Turandot (1926) and Rachmaninoff's Paganini Rhapsody (1934) moved from `european_music_5_ROMANTIC_pt2` (ends 1910) to a new section in `european_music_6_MODERNISM_POP`.
- Keita's Yamore (2002), Madan (2003), La Difference (2009) and the 2005 'Debe' moved from `ssa_west_music_6` (ends 2000) to a new section in `ssa_west_music_7`. Done in the build scripts; 'Tekere' (year unverified) stays.

## Not changed

- `european_music_6_MODERNISM_POP`: operetta heading says c. 1890-1930; range kept.
- Optional starts: `latam_music_6` 1970, `latam_music_7` 1990, `ssa_east_music_1` empty.
- About 35 more ranges have a few entries just outside them (a "c." range); kept.
- Several song years were checked from search snippets or memory rather than an opened page.
