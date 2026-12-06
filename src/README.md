# World Music Survey — database, seed loader and API

.NET 10 solution that puts the survey into SQL Server.

| Project | What it is |
|---|---|
| `WorldMusicSurvey.Data` | EF Core model (`Regions` → `Installments` → `Sections` → `Tracks`) and migrations. The seed loader and API share it. |
| `WorldMusicSurvey.Api` | Read-only ASP.NET Core Web API over the same model. |
| `WorldMusicSurvey.Seed` | Console app that applies migrations and upserts `survey/tracks.json`. Safe to re-run. |
| `WorldMusicSurvey.Tests` | xUnit tests, run against SQLite in memory. |

## Run the loader

From the repo root, with SQL Server LocalDB installed:

```powershell
dotnet run --project src/WorldMusicSurvey.Seed
```

Each run writes a timestamped log to `logs/seed-<UTC time>.log` and prints per-table
counts of rows added, updated and unchanged. A second run adds nothing.

To use another server, override the connection string without committing it:

```powershell
dotnet user-secrets set "ConnectionStrings:Survey" "<connection string>" --project src/WorldMusicSurvey.Seed
```

The environment variable `ConnectionStrings__Survey` or the argument
`--ConnectionStrings:Survey "<connection string>"` also work.

## Run the API

Fill the database with the loader first (it also applies new migrations), then:

```powershell
dotnet run --project src/WorldMusicSurvey.Api
```

Swagger UI is at <http://localhost:5080/swagger>. The connection string is overridden
the same way as the loader's, with `--project src/WorldMusicSurvey.Api`.

| Endpoint | Returns |
|---|---|
| `GET /api/regions` | Regions with track counts |
| `GET /api/regions/{stem}` | One region with its installments and sections |
| `GET /api/regions/{stem}/playlist` | Plain text, one `Title - Artist` line per track |
| `GET /api/tracks?region=&era=&installmentId=&page=&pageSize=` | Filtered, paged tracks (`pageSize` up to 200) |
| `GET /api/search?q=&page=&pageSize=` | Tracks whose title, artist, section title or intro contains `q` |

Browser calls are allowed from `http://localhost:4200` (the Angular dev server);
change the list under `Cors:Origins`.

## Web front end

The Angular app is in [`web/`](web/README.md).

## Tests and migrations

```powershell
dotnet test src/WorldMusicSurvey.slnx
```

```powershell
dotnet tool restore; dotnet ef migrations add <Name> --project src/WorldMusicSurvey.Data
```

Each table matches rows on a natural key (one taken from the data itself, not the
generated `Id`): region stem, installment source file, section title within its
installment, and track line number within its installment. `CreatedAt` and
`UpdatedAt` are stored in UTC, and `UpdatedAt` changes only when a value does.
