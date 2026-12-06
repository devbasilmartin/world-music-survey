# Survey — File Manifest

Auto-generated inventory of every file in the corpus. Regenerate with
`tools/build_manifest.py`; CI fails if it drifts.

Generated: 2026-12-06

---

## Control documents

- `../README.md` — what this is, and how to use it
- `../ROADMAP.md` — where the project is going: the web app
- `../docs/WORLD_MUSIC_SURVEY_ROADMAP.md` — the Phase 1 build roadmap — complete
- `../docs/FUTURE_ROADMAP.md` — the content and tooling backlog
- `../docs/CLAUDE_CODE_CONTINUE_SURVEY.md` — cold-start runbook for the build loop
- `SURVEY_FILE_MANIFEST.md` — this file

## The world master

- `MASTER_GUIDE_world_survey.md` — the grand index — start here
- `MASTER_WORLD_FULL_SURVEY_IMPORT.txt`  (4843 tracks) — every region, deduplicated
- `MASTER_WORLD_DEDUP_REPORT.md` — how the world master was assembled

## Tools

- `../tools/surveylib.py` — shared normalizers and parsing
- `../tools/validate.py` — the validation gate
- `../tools/build_masters.py` — region and world master builders
- `../tools/build_manifest.py` — this manifest's generator
- `../tools/export_tracks.py` — structured track export for the database seed
- `../tools/tests/test_export_tracks.py` — pytest tests for the track export

## Exports

- `tracks.json` — every installment track as structured rows
- `tracks.csv` — the same rows as CSV

## Regions

| Region | Installments | Tracks (master) | Master guide | Master import |
|---|---|---|---|---|
| United States | 12 | 885 | `MASTER_GUIDE_american_music_survey.md` | `MASTER_USA_FULL_SURVEY_IMPORT.txt` |
| Europe | 9 | 403 | `MASTER_GUIDE_european_music_survey.md` | `MASTER_EUROPE_FULL_SURVEY_IMPORT.txt` |
| Latin America | 7 | 371 | `MASTER_GUIDE_latam_survey.md` | `MASTER_LATAM_FULL_SURVEY_IMPORT.txt` |
| Sub-Saharan Africa: West | 7 | 256 | `MASTER_GUIDE_ssa_west_survey.md` | `MASTER_SSA_WEST_FULL_SURVEY_IMPORT.txt` |
| Sub-Saharan Africa: Southern | 7 | 249 | `MASTER_GUIDE_ssa_south_survey.md` | `MASTER_SSA_SOUTH_FULL_SURVEY_IMPORT.txt` |
| Sub-Saharan Africa: Central | 7 | 268 | `MASTER_GUIDE_ssa_central_survey.md` | `MASTER_SSA_CENTRAL_FULL_SURVEY_IMPORT.txt` |
| Sub-Saharan Africa: East | 5 | 229 | `MASTER_GUIDE_ssa_east_survey.md` | `MASTER_SSA_EAST_FULL_SURVEY_IMPORT.txt` |
| Sub-Saharan Africa: Sahel | 4 | 175 | `MASTER_GUIDE_ssa_sahel_survey.md` | `MASTER_SSA_SAHEL_FULL_SURVEY_IMPORT.txt` |
| South Asia | 7 | 318 | `MASTER_GUIDE_south_asia_survey.md` | `MASTER_SOUTH_ASIA_FULL_SURVEY_IMPORT.txt` |
| East Asia: China | 5 | 212 | `MASTER_GUIDE_china_survey.md` | `MASTER_CHINA_FULL_SURVEY_IMPORT.txt` |
| East Asia: Japan | 5 | 209 | `MASTER_GUIDE_japan_survey.md` | `MASTER_JAPAN_FULL_SURVEY_IMPORT.txt` |
| East Asia: Korea | 5 | 205 | `MASTER_GUIDE_korea_survey.md` | `MASTER_KOREA_FULL_SURVEY_IMPORT.txt` |
| MENA | 6 | 259 | `MASTER_GUIDE_mena_survey.md` | `MASTER_MENA_FULL_SURVEY_IMPORT.txt` |
| Southeast Asia | 4 | 174 | `MASTER_GUIDE_sea_survey.md` | `MASTER_SEA_FULL_SURVEY_IMPORT.txt` |
| Caribbean | 4 | 172 | `MASTER_GUIDE_carib_survey.md` | `MASTER_CARIB_FULL_SURVEY_IMPORT.txt` |
| Central Asia & the Caucasus | 4 | 164 | `MASTER_GUIDE_casia_survey.md` | `MASTER_CASIA_FULL_SURVEY_IMPORT.txt` |
| Oceania / the Pacific | 4 | 168 | `MASTER_GUIDE_pacific_survey.md` | `MASTER_PACIFIC_FULL_SURVEY_IMPORT.txt` |
| Jewish diaspora | 4 | 167 | `MASTER_GUIDE_jewish_survey.md` | `MASTER_JEWISH_FULL_SURVEY_IMPORT.txt` |
| Capstone: Global Fusion | 1 | 44 | — | — |
| **Total** | **107** | **4928** | | |

## Installments by region

### United States

- `american_music_INDIGENOUS.md` + `american_music_INDIGENOUS_IMPORT.txt` — 15 tracks
- `american_music_EARLY_expanded.md` + `american_music_EARLY_expanded_IMPORT.txt` — 67 tracks
- `american_music_MINSTRELSY_restored.md` + `american_music_MINSTRELSY_restored_IMPORT.txt` — 12 tracks
- `american_music_survey_PART1.md` + `american_music_survey_PART1_IMPORT.txt` — 222 tracks
- `american_music_1890-1960_DEEP.md` + `american_music_1890-1960_DEEP_IMPORT.txt` — 136 tracks
- `american_music_1960s_DEEP.md` + `american_music_1960s_DEEP_IMPORT.txt` — 98 tracks
- `american_music_1970s_DEEP.md` + `american_music_1970s_DEEP_IMPORT.txt` — 100 tracks
- `american_music_1980s_DEEP.md` + `american_music_1980s_DEEP_IMPORT.txt` — 87 tracks
- `american_music_1990s_DEEP.md` + `american_music_1990s_DEEP_IMPORT.txt` — 90 tracks
- `american_music_2000s_DEEP.md` + `american_music_2000s_DEEP_IMPORT.txt` — 93 tracks
- `american_music_2010s_DEEP.md` + `american_music_2010s_DEEP_IMPORT.txt` — 89 tracks
- `american_music_2020s_DEEP.md` + `american_music_2020s_DEEP_IMPORT.txt` — 62 tracks

### Europe

- `european_music_1_MEDIEVAL_RENAISSANCE.md` + `european_music_1_MEDIEVAL_RENAISSANCE_IMPORT.txt` — 47 tracks
- `european_music_2_BAROQUE.md` + `european_music_2_BAROQUE_IMPORT.txt` — 40 tracks
- `european_music_3_CLASSICAL.md` + `european_music_3_CLASSICAL_IMPORT.txt` — 37 tracks
- `european_music_4_ROMANTIC_pt1.md` + `european_music_4_ROMANTIC_pt1_IMPORT.txt` — 54 tracks
- `european_music_5_ROMANTIC_pt2.md` + `european_music_5_ROMANTIC_pt2_IMPORT.txt` — 38 tracks
- `european_music_6_MODERNISM_POP.md` + `european_music_6_MODERNISM_POP_IMPORT.txt` — 48 tracks
- `european_music_7_POSTWAR_ARTMUSIC.md` + `european_music_7_POSTWAR_ARTMUSIC_IMPORT.txt` — 31 tracks
- `european_music_8_POP_ROCK_50s70s.md` + `european_music_8_POP_ROCK_50s70s_IMPORT.txt` — 50 tracks
- `european_music_9_POP_80s_NOW.md` + `european_music_9_POP_80s_NOW_IMPORT.txt` — 59 tracks

### Latin America

- `latam_music_1_INDIGENOUS_COLONIAL.md` + `latam_music_1_INDIGENOUS_COLONIAL_IMPORT.txt` — 29 tracks
- `latam_music_2_INDEPENDENCE_CRIOLLO.md` + `latam_music_2_INDEPENDENCE_CRIOLLO_IMPORT.txt` — 55 tracks
- `latam_music_3_RECORDING_GOLDEN_AGE.md` + `latam_music_3_RECORDING_GOLDEN_AGE_IMPORT.txt` — 53 tracks
- `latam_music_4_MIDCENTURY_GOLDEN_AGE.md` + `latam_music_4_MIDCENTURY_GOLDEN_AGE_IMPORT.txt` — 53 tracks
- `latam_music_5_THE_BOOM.md` + `latam_music_5_THE_BOOM_IMPORT.txt` — 58 tracks
- `latam_music_6_LATE20C_POP.md` + `latam_music_6_LATE20C_POP_IMPORT.txt` — 62 tracks
- `latam_music_7_CONTEMPORARY_GLOBAL.md` + `latam_music_7_CONTEMPORARY_GLOBAL_IMPORT.txt` — 61 tracks

### Sub-Saharan Africa: West

- `ssa_west_music_1_GRIOT_MANDE_ROOTS.md` + `ssa_west_music_1_GRIOT_MANDE_ROOTS_IMPORT.txt` — 43 tracks
- `ssa_west_music_2_PALMWINE_EARLY_RECORDING.md` + `ssa_west_music_2_PALMWINE_EARLY_RECORDING_IMPORT.txt` — 33 tracks
- `ssa_west_music_3_HIGHLIFE_GOLDEN_AGE.md` + `ssa_west_music_3_HIGHLIFE_GOLDEN_AGE_IMPORT.txt` — 30 tracks
- `ssa_west_music_4_JUJU_FUJI_GUITARPOP.md` + `ssa_west_music_4_JUJU_FUJI_GUITARPOP_IMPORT.txt` — 30 tracks
- `ssa_west_music_5_AFROBEAT_AFROFUNK.md` + `ssa_west_music_5_AFROBEAT_AFROFUNK_IMPORT.txt` — 36 tracks
- `ssa_west_music_6_MANDE_SUPERSTARS_WORLDMUSIC.md` + `ssa_west_music_6_MANDE_SUPERSTARS_WORLDMUSIC_IMPORT.txt` — 35 tracks
- `ssa_west_music_7_MODERN_AFROBEATS_GLOBAL.md` + `ssa_west_music_7_MODERN_AFROBEATS_GLOBAL_IMPORT.txt` — 49 tracks

### Sub-Saharan Africa: Southern

- `ssa_south_music_1_DEEP_TRADITIONAL.md` + `ssa_south_music_1_DEEP_TRADITIONAL_IMPORT.txt` — 38 tracks
- `ssa_south_music_2_MARABI_MISSION_EARLY_RECORDING.md` + `ssa_south_music_2_MARABI_MISSION_EARLY_RECORDING_IMPORT.txt` — 30 tracks
- `ssa_south_music_3_KWELA_TOWNSHIP_JAZZ.md` + `ssa_south_music_3_KWELA_TOWNSHIP_JAZZ_IMPORT.txt` — 31 tracks
- `ssa_south_music_4_MBAQANGA_ISICATHAMIYA.md` + `ssa_south_music_4_MBAQANGA_ISICATHAMIYA_IMPORT.txt` — 35 tracks
- `ssa_south_music_5_MBIRA_CHIMURENGA_LIBERATION.md` + `ssa_south_music_5_MBIRA_CHIMURENGA_LIBERATION_IMPORT.txt` — 38 tracks
- `ssa_south_music_6_GRACELAND_BUBBLEGUM_KWAITO.md` + `ssa_south_music_6_GRACELAND_BUBBLEGUM_KWAITO_IMPORT.txt` — 34 tracks
- `ssa_south_music_7_AMAPIANO_GLOBAL_PRESENT.md` + `ssa_south_music_7_AMAPIANO_GLOBAL_PRESENT_IMPORT.txt` — 43 tracks

### Sub-Saharan Africa: Central

- `ssa_central_music_1_RUMBA_ROOTS_BIRTH.md` + `ssa_central_music_1_RUMBA_ROOTS_BIRTH_IMPORT.txt` — 32 tracks
- `ssa_central_music_2_RUMBA_GOLDEN_AGE.md` + `ssa_central_music_2_RUMBA_GOLDEN_AGE_IMPORT.txt` — 32 tracks
- `ssa_central_music_3_SOUKOUS_SECOND_GENERATION.md` + `ssa_central_music_3_SOUKOUS_SECOND_GENERATION_IMPORT.txt` — 35 tracks
- `ssa_central_music_4_ZAIKO_RUMBA_ROCK.md` + `ssa_central_music_4_ZAIKO_RUMBA_ROCK_IMPORT.txt` — 36 tracks
- `ssa_central_music_5_SOUKOUS_GLOBAL_NDOMBOLO.md` + `ssa_central_music_5_SOUKOUS_GLOBAL_NDOMBOLO_IMPORT.txt` — 38 tracks
- `ssa_central_music_6_ANGOLA_CAMEROON_MAKOSSA_BIKUTSI.md` + `ssa_central_music_6_ANGOLA_CAMEROON_MAKOSSA_BIKUTSI_IMPORT.txt` — 46 tracks
- `ssa_central_music_7_MODERN_GLOBAL_AFROPOP.md` + `ssa_central_music_7_MODERN_GLOBAL_AFROPOP_IMPORT.txt` — 49 tracks

### Sub-Saharan Africa: East

- `ssa_east_music_1_ROOTS_TAARAB_GUITAR_DANSI.md` + `ssa_east_music_1_ROOTS_TAARAB_GUITAR_DANSI_IMPORT.txt` — 45 tracks
- `ssa_east_music_2_BENGA_DANCE_BAND_GOLDEN_AGE.md` + `ssa_east_music_2_BENGA_DANCE_BAND_GOLDEN_AGE_IMPORT.txt` — 46 tracks
- `ssa_east_music_3_CASSETTE_ERA_SWAHILI_POP.md` + `ssa_east_music_3_CASSETTE_ERA_SWAHILI_POP_IMPORT.txt` — 43 tracks
- `ssa_east_music_4_BONGO_FLAVA_GENGE_HIPHOP.md` + `ssa_east_music_4_BONGO_FLAVA_GENGE_HIPHOP_IMPORT.txt` — 47 tracks
- `ssa_east_music_5_STREAMING_ERA_GLOBAL.md` + `ssa_east_music_5_STREAMING_ERA_GLOBAL_IMPORT.txt` — 48 tracks

### Sub-Saharan Africa: Sahel

- `ssa_sahel_music_1_DESERT_SAVANNA_ROOTS.md` + `ssa_sahel_music_1_DESERT_SAVANNA_ROOTS_IMPORT.txt` — 44 tracks
- `ssa_sahel_music_2_MALIAN_FOUNDATION_DESERT_BLUES.md` + `ssa_sahel_music_2_MALIAN_FOUNDATION_DESERT_BLUES_IMPORT.txt` — 43 tracks
- `ssa_sahel_music_3_GLOBAL_DESERT_BLUES_WASSOULOU.md` + `ssa_sahel_music_3_GLOBAL_DESERT_BLUES_WASSOULOU_IMPORT.txt` — 44 tracks
- `ssa_sahel_music_4_CRISIS_NEW_GENERATION_TODAY.md` + `ssa_sahel_music_4_CRISIS_NEW_GENERATION_TODAY_IMPORT.txt` — 44 tracks

### South Asia

- `south_asia_music_1_CLASSICAL_ROOTS_RAGA_TALA.md` + `south_asia_music_1_CLASSICAL_ROOTS_RAGA_TALA_IMPORT.txt` — 48 tracks
- `south_asia_music_2_CLASSICAL_MASTERS.md` + `south_asia_music_2_CLASSICAL_MASTERS_IMPORT.txt` — 45 tracks
- `south_asia_music_3_FOLK_REGIONAL_TRADITIONS.md` + `south_asia_music_3_FOLK_REGIONAL_TRADITIONS_IMPORT.txt` — 50 tracks
- `south_asia_music_4_DEVOTIONAL_BHAJAN_QAWWALI.md` + `south_asia_music_4_DEVOTIONAL_BHAJAN_QAWWALI_IMPORT.txt` — 43 tracks
- `south_asia_music_5_BOLLYWOOD_GOLDEN_AGE.md` + `south_asia_music_5_BOLLYWOOD_GOLDEN_AGE_IMPORT.txt` — 43 tracks
- `south_asia_music_6_MODERN_FILMI_INDIPOP.md` + `south_asia_music_6_MODERN_FILMI_INDIPOP_IMPORT.txt` — 45 tracks
- `south_asia_music_7_MODERN_GLOBAL_WIDER_SOUTH_ASIA.md` + `south_asia_music_7_MODERN_GLOBAL_WIDER_SOUTH_ASIA_IMPORT.txt` — 44 tracks

### East Asia: China

- `china_music_1_CLASSICAL_FOLK_ROOTS.md` + `china_music_1_CLASSICAL_FOLK_ROOTS_IMPORT.txt` — 49 tracks
- `china_music_2_OPERA_GOLDEN_AGE_REPUBLIC.md` + `china_music_2_OPERA_GOLDEN_AGE_REPUBLIC_IMPORT.txt` — 41 tracks
- `china_music_3_SHIDAIQU_MAO_ERA.md` + `china_music_3_SHIDAIQU_MAO_ERA_IMPORT.txt` — 41 tracks
- `china_music_4_CANTOPOP_MANDOPOP.md` + `china_music_4_CANTOPOP_MANDOPOP_IMPORT.txt` — 40 tracks
- `china_music_5_MAINLAND_ROCK_CPOP_TODAY.md` + `china_music_5_MAINLAND_ROCK_CPOP_TODAY_IMPORT.txt` — 41 tracks

### East Asia: Japan

- `japan_music_1_CLASSICAL_TRADITIONAL_ROOTS.md` + `japan_music_1_CLASSICAL_TRADITIONAL_ROOTS_IMPORT.txt` — 45 tracks
- `japan_music_2_MEIJI_RYUKOKA_ENKA_ROOTS.md` + `japan_music_2_MEIJI_RYUKOKA_ENKA_ROOTS_IMPORT.txt` — 38 tracks
- `japan_music_3_POSTWAR_KAYOKYOKU_GS_FOLK.md` + `japan_music_3_POSTWAR_KAYOKYOKU_GS_FOLK_IMPORT.txt` — 40 tracks
- `japan_music_4_NEWMUSIC_CITYPOP_IDOLS.md` + `japan_music_4_NEWMUSIC_CITYPOP_IDOLS_IMPORT.txt` — 41 tracks
- `japan_music_5_JPOP_ANIME_VOCALOID_GLOBAL.md` + `japan_music_5_JPOP_ANIME_VOCALOID_GLOBAL_IMPORT.txt` — 45 tracks

### East Asia: Korea

- `korea_music_1_CLASSICAL_FOLK_ROOTS_GUGAK.md` + `korea_music_1_CLASSICAL_FOLK_ROOTS_GUGAK_IMPORT.txt` — 46 tracks
- `korea_music_2_OCCUPATION_TROT_EARLY_POP.md` + `korea_music_2_OCCUPATION_TROT_EARLY_POP_IMPORT.txt` — 35 tracks
- `korea_music_3_FOLK_ROCK_TROT_BALLAD.md` + `korea_music_3_FOLK_ROCK_TROT_BALLAD_IMPORT.txt` — 37 tracks
- `korea_music_4_KPOP_BIRTH_HALLYU.md` + `korea_music_4_KPOP_BIRTH_HALLYU_IMPORT.txt` — 45 tracks
- `korea_music_5_MODERN_GLOBAL_KPOP.md` + `korea_music_5_MODERN_GLOBAL_KPOP_IMPORT.txt` — 42 tracks

### MENA

- `mena_music_1_ARAB_CLASSICAL_MAQAM_ROOTS.md` + `mena_music_1_ARAB_CLASSICAL_MAQAM_ROOTS_IMPORT.txt` — 44 tracks
- `mena_music_2_EGYPTIAN_GOLDEN_AGE_DIVAS.md` + `mena_music_2_EGYPTIAN_GOLDEN_AGE_DIVAS_IMPORT.txt` — 40 tracks
- `mena_music_3_PERSIAN_CLASSICAL_POP.md` + `mena_music_3_PERSIAN_CLASSICAL_POP_IMPORT.txt` — 44 tracks
- `mena_music_4_TURKISH_OTTOMAN_AREBESK_ROCK_POP.md` + `mena_music_4_TURKISH_OTTOMAN_AREBESK_ROCK_POP_IMPORT.txt` — 43 tracks
- `mena_music_5_MAGHREB_RAI_GNAWA_AMAZIGH.md` + `mena_music_5_MAGHREB_RAI_GNAWA_AMAZIGH_IMPORT.txt` — 47 tracks
- `mena_music_6_MODERN_PANARAB_MIZRAHI_TODAY.md` + `mena_music_6_MODERN_PANARAB_MIZRAHI_TODAY_IMPORT.txt` — 41 tracks

### Southeast Asia

- `sea_music_1_GAMELAN_ISLAND_CLASSICAL.md` + `sea_music_1_GAMELAN_ISLAND_CLASSICAL_IMPORT.txt` — 42 tracks
- `sea_music_2_MAINLAND_CLASSICAL_FOLK.md` + `sea_music_2_MAINLAND_CLASSICAL_FOLK_IMPORT.txt` — 44 tracks
- `sea_music_3_CROONER_FILM_ERA.md` + `sea_music_3_CROONER_FILM_ERA_IMPORT.txt` — 45 tracks
- `sea_music_4_MODERN_POP_GLOBAL.md` + `sea_music_4_MODERN_POP_GLOBAL_IMPORT.txt` — 43 tracks

### Caribbean

- `carib_music_1_CUBAN_AFRO_ROOTS.md` + `carib_music_1_CUBAN_AFRO_ROOTS_IMPORT.txt` — 44 tracks
- `carib_music_2_JAMAICA_SKA_REGGAE_DUB.md` + `carib_music_2_JAMAICA_SKA_REGGAE_DUB_IMPORT.txt` — 42 tracks
- `carib_music_3_CALYPSO_SOCA_WIDER_ISLES.md` + `carib_music_3_CALYPSO_SOCA_WIDER_ISLES_IMPORT.txt` — 43 tracks
- `carib_music_4_DANCEHALL_REGGAETON_MODERN.md` + `carib_music_4_DANCEHALL_REGGAETON_MODERN_IMPORT.txt` — 43 tracks

### Central Asia & the Caucasus

- `casia_music_1_TURKIC_STEPPE_THROAT_SINGING.md` + `casia_music_1_TURKIC_STEPPE_THROAT_SINGING_IMPORT.txt` — 41 tracks
- `casia_music_2_SILK_ROAD_MAQAM_MUGHAM.md` + `casia_music_2_SILK_ROAD_MAQAM_MUGHAM_IMPORT.txt` — 41 tracks
- `casia_music_3_CAUCASUS_POLYPHONY_DUDUK.md` + `casia_music_3_CAUCASUS_POLYPHONY_DUDUK_IMPORT.txt` — 43 tracks
- `casia_music_4_SOVIET_MODERN_POP.md` + `casia_music_4_SOVIET_MODERN_POP_IMPORT.txt` — 39 tracks

### Oceania / the Pacific

- `pacific_music_1_ABORIGINAL_MELANESIA.md` + `pacific_music_1_ABORIGINAL_MELANESIA_IMPORT.txt` — 42 tracks
- `pacific_music_2_POLYNESIA.md` + `pacific_music_2_POLYNESIA_IMPORT.txt` — 43 tracks
- `pacific_music_3_MICRONESIA_ISLAND_POP.md` + `pacific_music_3_MICRONESIA_ISLAND_POP_IMPORT.txt` — 40 tracks
- `pacific_music_4_MODERN_POP.md` + `pacific_music_4_MODERN_POP_IMPORT.txt` — 43 tracks

### Jewish diaspora

- `jewish_music_1_LITURGICAL_ROOTS.md` + `jewish_music_1_LITURGICAL_ROOTS_IMPORT.txt` — 41 tracks
- `jewish_music_2_ASHKENAZI_KLEZMER.md` + `jewish_music_2_ASHKENAZI_KLEZMER_IMPORT.txt` — 44 tracks
- `jewish_music_3_SEPHARDI_MIZRAHI.md` + `jewish_music_3_SEPHARDI_MIZRAHI_IMPORT.txt` — 42 tracks
- `jewish_music_4_MODERN_ISRAEL_DIASPORA.md` + `jewish_music_4_MODERN_ISRAEL_DIASPORA_IMPORT.txt` — 40 tracks

### Capstone: Global Fusion

- `capstone_music_GLOBAL_FUSION.md` + `capstone_music_GLOBAL_FUSION_IMPORT.txt` — 44 tracks

## Build scripts

85 installment build scripts hold the track data as Python and emit both the
`.md` and the `_IMPORT.txt`. The United States and Europe installments predate this
convention and have no build script — their data lives only in the committed output.

<details><summary>All build scripts</summary>

- `build/build_capstone.py`
- `build/build_carib_1.py`
- `build/build_carib_2.py`
- `build/build_carib_3.py`
- `build/build_carib_4.py`
- `build/build_casia_1.py`
- `build/build_casia_2.py`
- `build/build_casia_3.py`
- `build/build_casia_4.py`
- `build/build_china_1.py`
- `build/build_china_2.py`
- `build/build_china_3.py`
- `build/build_china_4.py`
- `build/build_china_5.py`
- `build/build_japan_1.py`
- `build/build_japan_2.py`
- `build/build_japan_3.py`
- `build/build_japan_4.py`
- `build/build_japan_5.py`
- `build/build_jewish_1.py`
- `build/build_jewish_2.py`
- `build/build_jewish_3.py`
- `build/build_jewish_4.py`
- `build/build_korea_1.py`
- `build/build_korea_2.py`
- `build/build_korea_3.py`
- `build/build_korea_4.py`
- `build/build_korea_5.py`
- `build/build_latam_2.py`
- `build/build_latam_3.py`
- `build/build_latam_4.py`
- `build/build_latam_5.py`
- `build/build_latam_6.py`
- `build/build_latam_7.py`
- `build/build_mena_1.py`
- `build/build_mena_2.py`
- `build/build_mena_3.py`
- `build/build_mena_4.py`
- `build/build_mena_5.py`
- `build/build_mena_6.py`
- `build/build_pacific_1.py`
- `build/build_pacific_2.py`
- `build/build_pacific_3.py`
- `build/build_pacific_4.py`
- `build/build_sea_1.py`
- `build/build_sea_2.py`
- `build/build_sea_3.py`
- `build/build_sea_4.py`
- `build/build_south_asia_1.py`
- `build/build_south_asia_2.py`
- `build/build_south_asia_3.py`
- `build/build_south_asia_4.py`
- `build/build_south_asia_5.py`
- `build/build_south_asia_6.py`
- `build/build_south_asia_7.py`
- `build/build_ssa_central_1.py`
- `build/build_ssa_central_2.py`
- `build/build_ssa_central_3.py`
- `build/build_ssa_central_4.py`
- `build/build_ssa_central_5.py`
- `build/build_ssa_central_6.py`
- `build/build_ssa_central_7.py`
- `build/build_ssa_east_1.py`
- `build/build_ssa_east_2.py`
- `build/build_ssa_east_3.py`
- `build/build_ssa_east_4.py`
- `build/build_ssa_east_5.py`
- `build/build_ssa_sahel_1.py`
- `build/build_ssa_sahel_2.py`
- `build/build_ssa_sahel_3.py`
- `build/build_ssa_sahel_4.py`
- `build/build_ssa_south_1.py`
- `build/build_ssa_south_2.py`
- `build/build_ssa_south_3.py`
- `build/build_ssa_south_4.py`
- `build/build_ssa_south_5.py`
- `build/build_ssa_south_6.py`
- `build/build_ssa_south_7.py`
- `build/build_ssa_west_1.py`
- `build/build_ssa_west_2.py`
- `build/build_ssa_west_3.py`
- `build/build_ssa_west_4.py`
- `build/build_ssa_west_5.py`
- `build/build_ssa_west_6.py`
- `build/build_ssa_west_7.py`

</details>

## Totals

- **107** installments
- **5115** raw track entries across all installment import files
- **4843** tracks in the deduplicated world master
- **85** build scripts

