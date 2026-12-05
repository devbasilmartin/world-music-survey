# World Music Survey — web front end

An Angular 22 app (standalone components, signals) over the API in
`src/WorldMusicSurvey.Api`. It needs Node 24 or another version Angular 22 supports.

| Page | Route |
|---|---|
| Region list | `/` |
| Region detail: era timeline, installments, sections, tracks | `/regions/{stem}` |
| Full-text search | `/search?q=` |
| Playlist export: copy or download `Title - Artist` lines | `/playlist/{stem}` |

## Run it

From the repo root, with the database loaded and the API running (see [`../README.md`](../README.md)):

```powershell
npm.cmd --prefix src/web install
```

```powershell
npm.cmd --prefix src/web start
```

Then open <http://localhost:4200>.

The API address comes from `src/environments`: `environment.development.ts` points at
`http://localhost:5080`; `environment.ts` (production builds) leaves it empty, meaning
the same origin as the page.

## Test and build

```powershell
npm.cmd --prefix src/web test -- --watch=false
```

```powershell
npm.cmd --prefix src/web run build
```

## Timeline dates

Each installment's `start_year` and `end_year` come from the years in its title. A start
alone means "to the present"; an end alone means "before". Installments with neither are
listed beside the timeline. To date or correct one, edit `survey/installment_years.json`,
then run `tools/export_tracks.py` and the seed loader again.
