# World Music Survey

A deep, chronological, *listenable* survey of the music of the entire planet — **18 regional surveys
plus a global-fusion capstone, 107 installments, 4,843 deduplicated tracks, ~128,000 words**, built
region by region.

Every region gets the same treatment: the story of how its music actually evolved, from the earliest
layer we can represent through to today, weaving **art music + folk/traditional + popular music** into
one chronological narrative. Each installment is delivered twice — as something you read, and as
something you listen to.

**The web app:** this corpus is also a full-stack app — an **ASP.NET Core (.NET 10) API** over
**SQL Server** with an **Angular** front end ([how to run it](src/README.md)). Hosting on **Azure**
is next; see [`ROADMAP.md`](ROADMAP.md).

![The Europe page of the web app, with its era timeline drawn to scale](docs/images/web-timeline.jpg)

**About this project.** I designed and directed this as a data pipeline: an automated loop of AI
sessions generated each installment from Python build scripts, and a validation tool and CI checks
catch duplicates and formatting errors on every push. My work is the design, the rules, the tooling
and the review; the music writing was AI-generated under those rules.

**Start here:** [`survey/MASTER_GUIDE_world_survey.md`](survey/MASTER_GUIDE_world_survey.md) — the grand index, the
planet-wide through-lines, and a route into all nineteen surveys.

---

## Listening

All the files named below live in `survey/`.

Import files are plain `Title - Artist`, one per line, ready to paste into
[TuneMyMusic](https://www.tunemymusic.com/) for YouTube Music, Spotify or Apple Music.

| Want | File |
|---|---|
| The whole planet | `MASTER_WORLD_FULL_SURVEY_IMPORT.txt` (4,843 tracks) |
| One region | `MASTER_<REGION>_FULL_SURVEY_IMPORT.txt` (18 of them) |
| One era of one region | the per-installment `_IMPORT.txt` |

A **bare title with no artist** means a living tradition or a work with no single definitive recording
— the search will surface versions for you to choose between. That is deliberate, not an omission.
`MASTER_WORLD_DEDUP_REPORT.md` records exactly how the world master was assembled and what it left out.

## Reading

| Want | File |
|---|---|
| The whole thing | `MASTER_GUIDE_world_survey.md` |
| One region's arc | `MASTER_GUIDE_<region>_survey.md` |
| One era in depth | the per-installment `.md` |

`SURVEY_FILE_MANIFEST.md` is the generated inventory of every file.

## The regions

United States · Europe · Latin America · Sub-Saharan Africa (West, Southern, Central, East, Sahel) ·
South Asia · East Asia (China, Japan, Korea) · MENA · Southeast Asia · Caribbean · Central Asia & the
Caucasus · Oceania/Pacific · the Jewish diaspora · and a Global Fusion capstone tying them together.

---

## Editorial conventions

These are load-bearing, and they're why the surveys read as one work:

1. **Weave the streams.** Every era shows art music, folk and pop running in parallel and cross-feeding.
   That braid *is* the story; siloing them would destroy it.
2. **Name the work, not the performer** for classical and art music — many recordings exist.
3. **Bare title for living traditions** with no definitive recording. Be honest that these need a human
   to pick a version.
4. **Be honest about pre-recording eras.** A Gregorian chant entry is a modern choir. Say so.
5. **Flag scope calls, don't bury them.** When an artist's region is a judgment call, keep or cut them
   with a stated reason in the prose.
6. **Preserve difficult history** with context and content warnings rather than sanding it off — US
   minstrelsy is in here, as is the Marshall Islands' nuclear-exile song and gengetone's censorship.
7. **Cross-link.** The surveys are a connected web, not nineteen silos. West Africa → US blues; Arab
   maqam → Andalusian Spain; Cuban son → Congolese rumba → Afrobeats.
8. **One song per line**, and every title unique within its region.

## Repo layout

```
README.md, ROADMAP.md, LICENSE
survey/                             the corpus
  MASTER_GUIDE_world_survey.md        the grand index — start here
  MASTER_WORLD_FULL_SURVEY_IMPORT.txt the whole planet, deduplicated
  MASTER_GUIDE_<region>_survey.md     18 region guides
  MASTER_<REGION>_FULL_SURVEY_IMPORT.txt  18 region playlists
  <region>_<N>_<ERA>.md / _IMPORT.txt 107 installments
  SURVEY_FILE_MANIFEST.md             generated inventory of every file
  build/build_<name>.py               85 build scripts (the data source of truth)
tools/                              validate, build masters, build manifest
docs/                               build roadmap, backlog, and the loop's runbook
```

## Tools

```sh
tools/validate.py --all                    # check the whole corpus
tools/validate.py --gate <STEM>            # the gate the build loop runs per installment
tools/build_masters.py --world             # rebuild the world master + dedup report
tools/build_masters.py --region <stem> --out <file>
tools/build_manifest.py                    # regenerate SURVEY_FILE_MANIFEST.md
```

CI runs `validate.py --all` and a manifest freshness check on every push.

## How it was built

An unattended, self-re-arming loop. A scheduled trigger fired a **fresh, zero-context session**, which
read `docs/CLAUDE_CODE_CONTINUE_SURVEY.md` for the procedure and `docs/WORLD_MUSIC_SURVEY_ROADMAP.md` for what was
next, built exactly **one** installment, ran the validation gate, updated the roadmap, committed, pushed,
and scheduled its own successor. All continuity lived on disk, so context never accumulated across ~107
iterations. The loop stopped itself when the roadmap went fully COMPLETE.

**The loop is currently stopped.** `docs/FUTURE_ROADMAP.md` §7 explains how to restart it for a new region.

## License

Code (`tools/`, `survey/build/`) is MIT. The guides and playlists are CC BY 4.0. See [`LICENSE`](LICENSE).

## Status

Phase 1 — the nineteen surveys — is **complete**. What it doesn't yet cover, and what it could grow
into, is enumerated in [`docs/FUTURE_ROADMAP.md`](docs/FUTURE_ROADMAP.md). The largest known gap is the **Horn of
Africa** (Ethiopia, Eritrea, Somalia, Sudan), which the East African survey explicitly set aside as a
separate survey that was never built.
