# Roadmap

Agreed direction (2026-11-28): turn the finished survey into a full-stack web app
that shows off C#/.NET, Angular, SQL Server and Azure.

## Stack
- **Data:** parse every installment in `survey/` into structured rows (region, era,
  section, title, artist) and load them into **SQL Server**.
- **API:** **ASP.NET Core on .NET 10 (LTS)**, with parameterized queries or EF Core.
  Endpoints for regions, eras, search and playlist export.
- **Front end:** **Angular** (standalone components, signals). Region pages, era
  timelines, full-text search, and one-click playlist export.
- **Hosting:** **Azure** (App Service for the API, Static Web Apps for Angular,
  Azure SQL for the database), deployed by GitHub Actions.

## Steps
Open work is tracked in [GitHub Issues](https://github.com/devbasilmartin/world-music-survey/issues).

1. Repo cleanup: folders, README, license. *(done)*
2. `tracks.json` / `tracks.csv` export from the Python tools, with tests. *(done)*
3. Database schema and a seed loader. *(done)*
4. ASP.NET Core API with tests. *(done)*
5. Angular front end. *(done)* ([#5](https://github.com/devbasilmartin/world-music-survey/issues/5))
6. Azure deployment and a live demo link plus screenshot in the README. ([#6](https://github.com/devbasilmartin/world-music-survey/issues/6))
   Template, deploy workflow and steps are written ([`docs/azure.md`](docs/azure.md)); creating the Azure resources is next.

The content and tooling backlog from the survey phase is in `docs/FUTURE_ROADMAP.md`.
