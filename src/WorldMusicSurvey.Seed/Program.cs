using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WorldMusicSurvey.Data;
using WorldMusicSurvey.Seed;

// Fills the survey database from survey/tracks.json. Safe to re-run.
//
// Configuration, later sources win: appsettings.json, user-secrets,
// environment variables (ConnectionStrings__Survey), command line
// (--ConnectionStrings:Survey "...", --Seed:TracksJson <path>, --Seed:LogDirectory <dir>).
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .AddCommandLine(args)
    .Build();

var connectionString = config.GetConnectionString("Survey")
    ?? throw new InvalidOperationException("Set ConnectionStrings:Survey in appsettings.json, user-secrets or the environment.");
var tracksPath = config["Seed:TracksJson"] ?? FindUpward(Path.Combine("survey", "tracks.json"))
    ?? throw new FileNotFoundException("survey/tracks.json not found; pass --Seed:TracksJson <path>.");
var logDir = config["Seed:LogDirectory"] ?? "logs";

var clock = TimeProvider.System;
await using var log = new FileLog(logDir, clock);
try
{
    log.Write($"Reading {Path.GetFullPath(tracksPath)}");
    var rows = await TrackRowReader.ReadFileAsync(tracksPath);
    log.Write($"{rows.Count} track rows");

    var options = new DbContextOptionsBuilder<SurveyDbContext>().UseSqlServer(connectionString).Options;
    await using var db = new SurveyDbContext(options);
    var conn = db.Database.GetDbConnection();
    log.Write($"Applying migrations to {conn.DataSource} / {conn.Database}");
    await db.Database.MigrateAsync();

    await new SurveySeeder(db, clock, log.Write).SeedAsync(rows);
    log.Write($"Done. Log written to {log.Path}");
    return 0;
}
catch (Exception ex)
{
    log.Write($"FAILED: {ex}");
    return 1;
}

static string? FindUpward(string relative)
{
    for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir is not null; dir = dir.Parent)
    {
        var candidate = Path.Combine(dir.FullName, relative);
        if (File.Exists(candidate)) return candidate;
    }
    return null;
}
