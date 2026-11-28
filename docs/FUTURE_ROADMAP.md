# World Music Survey — Where It Stands & Where It Goes Next

*Written 2026-09-22. Companion to `WORLD_MUSIC_SURVEY_ROADMAP.md`, which is the **build** roadmap for
Phase 1 (the regional surveys) and is now fully checked off. This file is the **forward** plan: what
exists, what's broken, and the enumerated menu of everything we could build next.*

---

## Part 1 — What this actually is, today

A finished, corpus-scale editorial project: a deep, chronological, *listenable* survey of the music of
the entire planet, built region by region, delivered as (a) narrative guides you read and (b) plain
`Title - Artist` lists that import straight into YouTube Music or Spotify via TuneMyMusic.

Phase 1 completed 2026-07-23. Verified inventory as of today:

| | |
|---|---|
| Regional surveys | **18**, plus 1 global-fusion capstone |
| Installments | **107** (each = one narrative `.md` + one `_IMPORT.txt`) |
| Track entries | **4,882** across all region masters + capstone |
| Unique titles | 4,819 (63 legitimate cross-region overlaps — see Part 2) |
| Narrative prose | ~114,000 words in the installments, ~14,000 more in the master guides |
| Region master guides | 18 (`MASTER_GUIDE_<region>_survey.md`) |
| Region master imports | 18 deduplicated `MASTER_<REGION>_FULL_SURVEY_IMPORT.txt` |
| Build scripts | 85 Python files (`build_*.py`) — the data source of truth |
| Repo size | 2.9 MB, 340 files, all flat at the repo root |

Track counts by region:

| Region | Files | Tracks | | Region | Files | Tracks |
|---|---|---|---|---|---|---|
| United States | 12 | 839* | | MENA | 6 | 259 |
| Europe | 9 | 403 | | SSA East | 5 | 229 |
| Latin America | 7 | 371 | | China | 5 | 212 |
| South Asia | 7 | 318 | | Japan | 5 | 209 |
| SSA Central | 7 | 268 | | Korea | 5 | 205 |
| SSA West | 7 | 256 | | SSA Sahel | 4 | 175 |
| SSA Southern | 7 | 249 | | Southeast Asia | 4 | 174 |
| Caribbean | 4 | 172 | | Oceania / Pacific | 4 | 168 |
| Central Asia & Caucasus | 4 | 164 | | Jewish diaspora | 4 | 167 |
| | | | | Capstone: Global Fusion | 1 | 44 |

\* 1,071 raw lines across 12 US installments, deduplicated to 839 in the master.

**How it was made.** An unattended, self-re-arming loop: a scheduled trigger fired a fresh
zero-context Claude session, which read `CLAUDE_CODE_CONTINUE_SURVEY.md` (the cold-start runbook) and
`WORLD_MUSIC_SURVEY_ROADMAP.md` (what's next), built exactly one installment, ran a validation gate,
updated the roadmap, committed, pushed, and scheduled the next session. All continuity lived on disk,
so context never accumulated. **The loop is currently stopped** — it stopped itself when the roadmap
went fully COMPLETE, exactly as designed. Restarting it is a matter of adding rows to a status table
and firing one trigger.

**The editorial conventions** (locked in and consistently honored): weave art music + folk + popular
chronologically rather than siloing them; name the *work* not the performer for classical pieces; use a
bare title with no artist for living traditions that have no definitive recording; flag region-integrity
judgment calls in prose with a stated reason; preserve difficult history with context rather than
sanding it off; cross-link connected traditions.

---

## Part 2 — What's broken or missing right now

Verified, not speculative. These are the concrete debts Phase 1 left behind.

### Documentation is stale enough to actively mislead

1. **`README.md` is roughly a year out of date.** It says "The United States and Europe are complete;
   Latin America is in progress" and ends with a section titled *"Status: waiting on reference
   uploads"* asking for files to be placed in a `reference/` directory that does not exist. The first
   thing anyone opening this repo reads is a description of a project state that ended in July.
2. **`SURVEY_FILE_MANIFEST.md` is dated 2026-07-19** and inventories 22 of the 107 installments. It
   instructs you to regenerate it with `build_manifest.py`, which is not in the repo.

### Naming and structure traps

3. **`MASTER_FULL_SURVEY_IMPORT.txt` is the *US* survey** (839 tracks), not the full survey. Its name
   promises the planet and delivers one country. This will bite someone.
4. **There is no planet-wide master of any kind** — no index guide linking the 18 region guides, no
   globally deduplicated import list. The original roadmap lists "Grand master index" under *Open
   decisions*, and it was never resolved.
5. **340 files flat at the repo root.** Finding anything means scrolling.

### Reproducibility gaps

6. **The US and Europe installments have no build scripts.** 85 scripts cover 107 installments; the
   two oldest, largest regions (21 installments, 1,242 tracks) exist only as hand-authored output. If
   we ever want to re-emit them in a new format, that data has to be parsed back out of Markdown.
7. **The validation gate isn't a file.** It lives as a Python code block pasted inside a Markdown
   runbook, copied out and run inline each iteration. It can't be invoked, can't be tested, and has
   never been run across the whole corpus at once.
8. **85 copies of the same `build()` function.** Every build script re-declares the identical emitter.
   Any format change means 85 edits.
9. **No CI.** Nothing checks any of the above on commit.

### Data hygiene

10. **63 cross-region duplicate titles.** Most are real and arguably correct — "Mambo No. 5", "Gasolina",
    "Son de la Loma" genuinely belong to both the Caribbean and Latin America surveys, and each region
    master is meant to stand alone. But a global master needs a stated policy, and a few are false
    collisions the normalizer creates ("Summer Time" by Vybz Kartel vs. Gershwin's "Summertime").
11. **The validator's two-separator rule has false positives.** It flags real song titles that contain
    " - ": *River Deep - Mountain High*, *Say It Loud - I'm Black and I'm Proud*. Six hits, all legitimate.
12. **Stray non-ASCII** in files whose convention is transliterated ASCII (`ñ`, `è`, `é`, `î`, `º`, `ɓ`,
    and two em-dashes that shouldn't be in an import file at all).

### Declared-but-unbuilt content

13. **The Horn of Africa is a hole the project dug for itself.** The SSA East survey explicitly says
    *"the Horn of Africa (Ethiopia, Eritrea, Somalia, Sudan) is treated as a separate survey"* — and
    that survey was never built, never added to the status tracker, and is now invisible. The original
    roadmap had even named **Ethio-jazz / Mulatu Astatke** as planned East Africa content. Mulatu
    appears nowhere in the corpus. This is the single clearest content gap.
14. Other traditions with no thread of their own, found by absence: **Romani/Gypsy music** (passing
    mentions only — and it is exactly the cross-regional diaspora shape the Jewish diaspora survey was
    invented for), **Kurdish music** (zero), **Sámi and the Arctic** (zero), **Portugal/fado and the
    Lusophone Atlantic** (one mention, inside a postwar art-music installment).

---

## Part 3 — Three directions to grow

The project can expand along three independent axes. They don't compete; they need different kinds of
work, and any of them can run while the others sit.

- **↓ CLOSEOUT** — finish Phase 1 honestly. Small, bounded, high value per hour. Mostly janitorial.
- **→ PLATFORM** — turn 4,882 rows and 128,000 words of Markdown into something you can search,
  browse, chart, and export. This is where the corpus stops being a folder and starts being a thing.
- **↗ CONTENT** — restart the editorial loop on new axes: the missing regions, second-pass depth,
  and thematic surveys that cut across regions.

---

## Part 4 — The enumerated plan

Effort is given in **loop iterations** (one unattended session, the unit this project is already built
in) or in plain sessions for non-loop work.

### Phase 0 — Closeout ✅ **DONE (2026-09-24)**

| # | Feature | What it is | Status |
|---|---|---|---|
| 0.1 | **Rewrite the README** | Replaced the stale "Latin America in progress / waiting on uploads" text with the real state, the numbers, how to listen, the editorial conventions, and how the loop works. | ✅ |
| 0.2 | **Rename the US master** | `MASTER_FULL_SURVEY_IMPORT.txt` → `MASTER_USA_FULL_SURVEY_IMPORT.txt`; references updated. | ✅ |
| 0.3 | **`MASTER_GUIDE_world_survey.md`** | The grand index: nine planet-wide through-lines (the African rhythmic taproot and its return voyage, the maqam/raga modal family, the colonial port as fusion engine, instruments as migrants, the mission hymnal, recording technology as author, the synchronised 1950–75 golden ages, diaspora-as-geography, today's convergence), all nineteen surveys, and an honest list of what's still missing. | ✅ |
| 0.4 | **`MASTER_WORLD_FULL_SURVEY_IMPORT.txt`** | **4,843 tracks**, the whole planet deduplicated, plus `MASTER_WORLD_DEDUP_REPORT.md` recording every collapse and exclusion. | ✅ |
| 0.5 | **Extract `validate.py`** | `tools/validate.py` + `tools/surveylib.py`. Four modes, false positives fixed, new checks added. | ✅ |
| 0.6 | **Regenerate the manifest** | `tools/build_manifest.py`, with a `--check` mode CI uses to stop it drifting again. | ✅ |
| 0.7 | **CI** | `.github/workflows/validate.yml` — validates the corpus, checks the manifest, and verifies the world master is reproducible from its inputs. | ✅ |

**Decisions made during Phase 0** (these were open questions in Part 6):

- **Global dedup policy — resolved.** The world master keys on **title + artist**, not title alone,
  keeping first occurrence in build order. Title-only is right as the *gate* when writing a new
  installment, but wrong for assembling a master: applied there it deletes genuinely different songs
  that share a title. Gershwin's "Summertime" and Vybz Kartel's "Summer Time" both survive; a track
  two neighbouring regions both claim is kept once. 46 cross-region collapses, all listed in the report.

**Bugs found and fixed during Phase 0** (none of these were known when the plan was written):

- **31 tracks were missing from the US master**, including *Strange Fruit* — Billie Holiday. All 31
  came from `american_music_survey_PART1` and were never folded in. The regenerated master recovers
  **55** entries in total (the other 24 were distinct songs deleted by title-only dedup — James
  Taylor's "Oh! Susanna" lost to the 2nd South Carolina String Band's, and so on). The US master goes
  from **839 → 885 tracks** with zero losses: the 9 entries whose text changed are casing and credit
  variants of songs still present. All other 17 region masters verified complete.
- **39 navigational section headers had leaked into the import files as if they were tracks**
  ("Toward Jamaica & the wider Caribbean (roads ahead)"), propagating to 78 lines across the region
  masters. Searching for those in a music service returns nothing. They are excluded from the world
  master and flagged by the validator. **They are still present in the 18 region masters** — purging
  them there changes those files' published track counts, so it's listed as 0.8 below rather than done
  silently.
- The validator's two-separator rule was flagging real titles (*River Deep - Mountain High*); it now
  parses them correctly.

**Left deliberately undone:**

| # | Item | Why it's not done |
|---|---|---|
| 0.8 | **Purge the 78 navigational headers from the 18 region masters** | Changes the published track count of every region (e.g. Caribbean 172 → 168) and every count in the roadmap, the region guides and the progress log. One command plus a counts sweep — but it rewrites the project's headline numbers, so it's your call. |
| 0.9 | **Normalise the 30 remaining non-ASCII characters** | `Konono Nº1`, `Maître Gims`, `Ali Farka Touré`, `Fulɓe`. The house convention is transliterated ASCII, and a music-service search does better without them — but some are the artist's actual name, so it's an editorial call, not a mechanical one. |

**Note on the corpus's headline number.** It was "~4,882 tracks", the sum of the 18 region masters.
That figure double-counted 46 cross-region entries, included 78 navigational non-tracks, and omitted
the 31 lost US tracks. The honest number is now **4,843 unique tracks** in the world master, from
5,115 raw entries across 107 installments.

### Phase 1 — Platform: make the corpus queryable

| # | Feature | What it is | Effort |
|---|---|---|---|
| 1.1 | **`tracks.json` / `tracks.csv`** | *The keystone.* Parse every installment into structured rows: region, installment number, era, section, section intro, title, artist, traditional-flag, source file, line. ~4,900 rows. Everything below depends on this, and it retroactively recovers the US and Europe data that has no build scripts (debt #6). | 1–2 sessions |
| 1.2 | **Shared `surveylib`** | One module with the emitter, the normalizer, and the validator; the 85 build scripts become data + an import. Future format changes become one edit. | 1 session |
| 1.3 | **Repo restructure** | `regions/<region>/{installments,build,master}/`, `masters/`, `tools/`, `docs/`. Root drops from 340 files to a dozen. Do it *after* 1.1 so the parser has one stable input format to learn, and do it in one commit with path updates. | 1 session |
| 1.4 | **Link resolution + missing report** | Resolve entries against MusicBrainz / YouTube / Spotify; emit per-region reports of what won't resolve. The runbook already admits bare-title traditional entries need manual searching — this turns that admission into an actionable list, and makes the playlists actually import cleanly. | 2–3 sessions |
| 1.5 | **The website** | A static, searchable browser for the whole survey: region pages, era timelines, per-section narrative with its track list inline, full-text search across 128,000 words, and a cross-link graph between regions. Built from `tracks.json` + the Markdown. The corpus is genuinely well-structured for this — every installment is already title / framing / sections / intros / tracks. | 3–5 sessions |
| 1.6 | **Book export** | 128,000 words of chronological narrative about the music of the world is a book. EPUB + PDF from the Markdown, with the master guide as front matter and the region guides as parts. | 1–2 sessions |
| 1.7 | **Charts & maps** | Tracks by region and era; the 63 cross-region overlaps as a connection graph; a world map weighted by coverage that makes the thin regions (debt: Southeast Asia has 174 tracks for 700 million people; the US has 839) visible at a glance. | 1–2 sessions |

### Phase 2 — Curated playlist cuts (cheap, high delight, needs only 1.1)

Derived lists, generated not hand-built. Each is a script plus a short guide.

| # | Cut | Shape |
|---|---|---|
| 2.1 | **The Planet in 500** | The single best cross-region tour — a curated pass over all 18 surveys. The list you hand someone who asks "where do I start?" |
| 2.2 | **Era slices** | "The world in the 1960s", "the world before 1900", "the world right now" — cutting *across* regions at a fixed time. The corpus is chronological, so this is nearly free, and it's the view no region guide can give you. |
| 2.3 | **The 1970s global groove** | Afrobeat + soukous + funk + cumbia + Ethio-jazz + City Pop, sequenced as one thing. |
| 2.4 | **Sacred worldwide** | Liturgy, devotion and trance across every tradition — cantillation, qawwali, gospel, Santería batá, gagaku, Gnawa. |
| 2.5 | **Protest & liberation worldwide** | Chimurenga, nueva canción, freedom songs, Anatolian rock, punk, hip-hop. |
| 2.6 | **One instrument, many hands** | The plucked-lute family as one journey: oud → lute → guitar → banjo → kora → shamisen → pipa. |
| 2.7 | **Length-targeted cuts** | 1-hour, 3-hour, and all-day versions of any of the above. |

### Phase 3 — New content (restart the loop)

**3a. The missing regions** — genuine holes, highest priority within Phase 3.

| # | Survey | Why | Effort |
|---|---|---|---|
| 3.1 | **Horn of Africa** (Ethiopia, Eritrea, Somalia, Sudan, Djibouti) | The project promised it in writing and never built it. Ethiopian *qenet* modes, the Ethio-jazz golden age (Mulatu Astatke, Mahmoud Ahmed, Tilahun Gessesse, the Éthiopiques series), Sudanese *haqiba*, Somali funk, Eritrean *guaila*, the Tigrinya *krar* and *masenqo*. One of the most distinctive sound-worlds on Earth and the loudest omission in the corpus. | 4–5 iterations |
| 3.2 | **The Romani diaspora** | Cross-regional, exactly like the Jewish diaspora survey: Rajasthan → the Balkans → Hungarian *verbunkos* → flamenco *cante jondo* → Romanian *lăutari* → Balkan brass → Gypsy jazz → Taraf de Haïdouks. Threads through six existing surveys and unifies them. | 3–4 iterations |
| 3.3 | **Kurdistan & the stateless traditions** | *Dengbêj* epic singing, Kurdish *saz*, the Yazidi and Alevi traditions. Currently zero coverage. | 2–3 iterations |
| 3.4 | **Sámi & the Arctic** | *Joik*, Inuit throat-singing, Greenlandic drum-dance, the circumpolar north as one story. | 2 iterations |
| 3.5 | **The Lusophone Atlantic** | Fado, Cape Verdean *morna* (Cesária Évora), Angolan *semba*, Brazilian cross-links — the Portuguese ocean as its own route. Currently one passing mention. | 3 iterations |

**3b. Second-pass depth** — the thin regions. Coverage is wildly uneven: the US got 12 installments and
839 tracks; Southeast Asia got 4 and 174 for a region of 700 million across eleven countries with
several distinct classical traditions. Candidates in order of how underserved they are relative to
their documented history: **Southeast Asia** (Indonesia and the Philippines each deserve their own
installment), **Oceania**, **Central Asia**, **the Caribbean** (Haiti and the French Antilles got a
shared installment), **the Sahel**.

**3c. Thematic cross-cutting surveys** — in the style of the capstone, which proved the format works.
Each is 1–2 installments: **women's voices across the world**; **the instrument families**; **exile and
migration songs**; **the recording-technology story** (how the 78, the cassette, the boombox and the
streaming algorithm each rewrote what music sounded like, region by region); **children's and lullaby
traditions**; **work songs and the rhythm of labor**.

---

## Part 5 — What I'd actually do, in order

1. ~~**Phase 0 in full.**~~ ✅ Done 2026-09-24. The README tells the truth, there's a grand master
   guide and a real planet-wide playlist, 55 lost US tracks are recovered, and CI stops the rot.
2. **1.1 `tracks.json`.** ← **next.** Nothing expensive should be attempted before this exists. It's
   the difference between a folder of text files and a dataset, and it's what makes Phase 2 nearly
   free. `tools/surveylib.py` already has the parsing primitives it needs.
3. **All of Phase 2.** Once 1.1 lands, the curated cuts are scripts, not labor — and they're the part
   you'll actually *use*, because "the world in the 1960s" is a listening experience no single region
   guide can give you.
4. **3.1 Horn of Africa.** The one true hole. Restart the loop for it: add the region to the status
   tracker, fire the trigger, and the existing machinery does the rest unattended.
5. **Then choose**: the website (1.5) if you want other people to see this, or Phase 3 content if you
   want it to keep growing. These are different projects with the same corpus.

## Part 6 — Open decisions (I can't make these for you)

1. **Who is this for?** A private listening library, or something published? Every Phase 1 answer
   changes depending — the website and the book only matter if other people see it.
2. ~~**Global dedup policy.**~~ ✅ **Resolved in Phase 0**: title+artist, first occurrence in build
   order. See the Phase 0 table above.
3. **Is Phase 1 "done" or "version one"?** If new regions keep arriving, the loop and its conventions
   stay load-bearing and deserve the investment in 1.2 and 0.7. If the corpus is frozen, the platform
   work matters more than the build machinery.
4. **Restructure or not.** Item 1.3 is objectively better and it rewrites every path in the repo. Worth
   it only if the project keeps growing.
5. **How deep is deep enough?** Is the target roughly even coverage per region (which means a lot of
   second-pass work on the thin ones), or coverage proportional to documented recorded history (which
   means the US really should be 5× Oceania, and we're already right)?

---

## Part 7 — How to restart the loop

The machinery is intact and needs no repair. To build any new region or thematic survey:

1. Add the region to the **status tracker** in `WORLD_MUSIC_SURVEY_ROADMAP.md` as `IN PROGRESS`, with
   its planned installment count and an era sketch per installment.
2. Add a **Progress-log entry** ending in a `Next: <region> #1 <era + scope>` line — the runbook reads
   that line to know what to build.
3. Fire one `create_trigger` with `create_new_session_on_fire = true` and the generic bootstrap prompt
   from **STEP 8** of `CLAUDE_CODE_CONTINUE_SURVEY.md`.
4. Each fresh session builds one installment, validates, updates the roadmap, commits, pushes, delivers
   the files, and re-arms the next. It stops when the tracker is fully COMPLETE again.

The runbook's hard rules still apply — title-only dedup across the whole region, one song per line,
region integrity, no sanitizing. Phase 0 items 0.5 and 1.2 would make that gate a real tool instead of
a code block, which is why they come first.
