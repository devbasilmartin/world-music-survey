# World Music Survey — database and seed loader

.NET 10 solution that puts the survey into SQL Server.

| Project | What it is |
|---|---|
| `WorldMusicSurvey.Data` | EF Core model (`Regions` → `Installments` → `Sections` → `Tracks`) and migrations. The API will reuse it. |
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
