# Installment dates: review

36 installments had no dates. This change proposes ranges for 11 and leaves 25 undated.
To change one, edit `survey/installment_years.json` and run `python tools/export_tracks.py`.
Sources are mostly Wikipedia, used to sanity-check a year; they are not scholarly citations.
The 71 installments dated before this change were not audited.

## Proposed ranges

| Installment | Range | Confidence | Why | Check before approving |
|---|---|---|---|---|
| `american_music_MINSTRELSY_restored` | 1828–1879 | medium | From Rice's 'Jump Jim Crow' (1828) to the latest song listed (James Bland, 1879). [source](https://en.wikipedia.org/wiki/Minstrel_show) | Stage minstrelsy lasted to about 1910; some sources date Rice's song to about 1830. |
| `carib_music_2_JAMAICA_SKA_REGGAE_DUB` | 1960–1980 | low on the end | Ska (early 1960s), rocksteady, reggae and dub, ending where dancehall (installment 4) takes over. [source](https://en.wikipedia.org/wiki/Reggae_genres) | The text states no end year; mento and 1930s Rastafari are earlier background. |
| `carib_music_4_DANCEHALL_REGGAETON_MODERN` | 1980–present | medium | The text dates dancehall to the early 1980s and runs to the present. [source](https://en.wikipedia.org/wiki/Dancehall) | Wikipedia puts dancehall's origin in the late 1970s. |
| `capstone_music_GLOBAL_FUSION` | 1980–present | medium | The late-20th and 21st century world-music story the text ties to WOMAD, which began in 1980. [source](https://realworldrecords.com/features/womad/womad-giving-the-world-back-to-the-world/) | 'West Meets East' (1967) is earlier; the first WOMAD festival was 1982. |
| `china_music_1_CLASSICAL_FOLK_ROOTS` | before 1900 | low | The text calls this the deep pre-modern tradition before the 20th-century upheavals. [source](https://en.wikipedia.org/wiki/Peking_opera) | Includes a 1950 recording and living minority traditions; overlaps installment 2 (from 1850). |
| `japan_music_1_CLASSICAL_TRADITIONAL_ROOTS` | before 1868 | medium | The text calls this the pre-modern foundation before Meiji Westernization; the Meiji Restoration was 1868. [source](https://en.wikipedia.org/wiki/Meiji_Restoration) | Includes 'Haru no Umi' (1929) and post-war ensemble taiko. |
| `korea_music_1_CLASSICAL_FOLK_ROOTS_GUGAK` | before 1900 | low | The text calls this the pre-modern roots before the 20th century of occupation, war and K-pop. [source](https://en.wikipedia.org/wiki/Korea_under_Japanese_rule) | Samulnori (1978) has its own section; Japanese colonial rule itself began in 1910. |
| `sea_music_3_CROONER_FILM_ERA` | 1940–1975 | low on the end | A mid-century popular-song era, from 'Bengawan Solo' (1940) to the 1975 break in Saigon and Phnom Penh. [source](https://en.wikipedia.org/wiki/Bengawan_Solo_(song)) | A 1920s kundiman is earlier; Thai singer Pumpuang (career to 1992) is later. |
| `sea_music_4_MODERN_POP_GLOBAL` | 1970–present | medium-low | Opens with dangdut, which emerged in the late 1960s and took off in the 1970s, and runs to the present. [source](https://en.wikipedia.org/wiki/Dangdut) | The text itself prints no year before the 1990s. |
| `casia_music_4_SOVIET_MODERN_POP` | 1922–present | high | The Soviet century (USSR formed 1922) through independence to the present. [source](https://en.wikipedia.org/wiki/Soviet_Union) | Soviet rule reached parts of the region a few years earlier. |
| `jewish_music_4_MODERN_ISRAEL_DIASPORA` | 1881–present | medium-low | Opens with Zionist-built Hebrew song; the First Aliyah (Zionist immigration wave) began in 1881. [source](https://en.wikipedia.org/wiki/First_Aliyah) | HaTikvah's words (1877-78) are slightly earlier; one source dates most of the songbook to the 1930s-40s. Linking the text to 1881 is an inference. |

## Left undated

| Installment | Reason |
|---|---|
| `american_music_INDIGENOUS` | A living, continuous tradition; the text rejects treating it as a past era. |
| `american_music_survey_PART1` | Spans pre-1770 to now with no firm start. Its section headings carry years, but dates are stored per installment. |
| `ssa_west_music_1_GRIOT_MANDE_ROOTS` | Framed as ancient or living tradition with no real beginning. 'c. 1235' dates the Sundiata epic's hero only. |
| `ssa_south_music_1_DEEP_TRADITIONAL` | Framed as ancient or living tradition with no real beginning. |
| `south_asia_music_1_CLASSICAL_ROOTS_RAGA_TALA` | Framed as ancient or living tradition with no real beginning. |
| `south_asia_music_3_FOLK_REGIONAL_TRADITIONS` | Framed as ancient or living tradition with no real beginning. |
| `south_asia_music_4_DEVOTIONAL_BHAJAN_QAWWALI` | Framed as ancient or living tradition with no real beginning. The medieval bhakti movement is one strand only. |
| `mena_music_1_ARAB_CLASSICAL_MAQAM_ROOTS` | Framed as ancient or living tradition with no real beginning. Only some sections are dated. |
| `mena_music_3_PERSIAN_CLASSICAL_POP` | The classical half has no stated beginning; the dated pop sections cover only part. |
| `mena_music_4_TURKISH_OTTOMAN_AREBESK_ROCK_POP` | Ottoman, Sufi and bard traditions have no stated beginning. |
| `mena_music_5_MAGHREB_RAI_GNAWA_AMAZIGH` | Amazigh and Gnawa traditions have no stated beginning. |
| `sea_music_1_GAMELAN_ISLAND_CLASSICAL` | Framed as ancient or living tradition with no real beginning. |
| `sea_music_2_MAINLAND_CLASSICAL_FOLK` | Framed as ancient or living tradition with no real beginning. It also covers 1975-79 and the revival. |
| `carib_music_1_CUBAN_AFRO_ROOTS` | A fusion over centuries plus living sacred traditions. |
| `carib_music_3_CALYPSO_SOCA_WIDER_ISLES` | Many islands' living folk traditions with no shared beginning. |
| `casia_music_1_TURKIC_STEPPE_THROAT_SINGING` | Framed as ancient or living tradition with no real beginning. |
| `casia_music_2_SILK_ROAD_MAQAM_MUGHAM` | Framed as ancient or living tradition with no real beginning. |
| `casia_music_3_CAUCASUS_POLYPHONY_DUDUK` | Framed as ancient or living tradition with no real beginning. |
| `pacific_music_1_ABORIGINAL_MELANESIA` | Framed as ancient or living tradition with no real beginning. |
| `pacific_music_2_POLYNESIA` | Framed as ancient or living tradition with no real beginning. |
| `pacific_music_3_MICRONESIA_ISLAND_POP` | Opens with chant and stick dance that have no beginning date, alongside 20th-century pop. |
| `pacific_music_4_MODERN_POP` | The text gives no start. **Your call:** 1980 to present is defensible (Warumpi Band formed 1980; Herbs 1978). |
| `jewish_music_1_LITURGICAL_ROOTS` | Framed as ancient or living tradition with no real beginning. |
| `jewish_music_2_ASHKENAZI_KLEZMER` | Klezmer and Yiddish folk song are older than the 1880s theatre it mentions. |
| `jewish_music_3_SEPHARDI_MIZRAHI` | 1492 starts only the Sephardi strand; the Yemenite and other traditions are older. |

## Possible content errors found along the way (not changed)

Flagged during research; check each before editing.

- `pacific_music_4_MODERN_POP.md` line 50: "Sweet Disposition" is credited to Bic Runga; the known song of that name is by The Temper Trap.
- `pacific_music_3_MICRONESIA_ISLAND_POP.md` line 10: calls the stick dance "bwebwenato", which sources define as storytelling; the Marshallese stick dance is "jobwa".
- `capstone_music_GLOBAL_FUSION.md` line 81: "de Lucia, McLaughlin & Corea"; the well-known guitar trio had Al Di Meola, not Corea.
