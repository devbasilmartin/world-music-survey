using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WorldMusicSurvey.Data;
using WorldMusicSurvey.Seed;

namespace WorldMusicSurvey.Tests;

/// <summary>A fixed clock so timestamps are predictable.</summary>
internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;
    public override DateTimeOffset GetUtcNow() => Now;
}

/// <summary>
/// Runs against SQLite in memory, which (unlike the EF in-memory provider)
/// enforces the unique indexes, so a duplicate insert fails the test.
/// </summary>
public sealed class SeederTests : IAsyncLifetime
{
    private readonly SqliteConnection _conn = new("DataSource=:memory:");
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero));

    public async Task InitializeAsync()
    {
        await _conn.OpenAsync();
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync() => await _conn.DisposeAsync();

    private SurveyDbContext NewContext() =>
        new(new DbContextOptionsBuilder<SurveyDbContext>().UseSqlite(_conn).Options);

    private const string SampleJson = """
        [
          {"region_stem": "latam_music", "region_label": "Latin America", "installment_number": 3, "era": "RECORDING_GOLDEN_AGE",
           "section_title": "Tango", "section_intro": "Buenos Aires.", "title": "Mi Buenos Aires querido", "artist": "Carlos Gardel",
           "is_traditional": false, "source_file": "survey/latam_music_3_RECORDING_GOLDEN_AGE.md", "line_number": 7},
          {"region_stem": "latam_music", "region_label": "Latin America", "installment_number": 3, "era": "RECORDING_GOLDEN_AGE",
           "section_title": "Tango", "section_intro": "Buenos Aires.", "title": "La cumparsita", "artist": "",
           "is_traditional": true, "source_file": "survey/latam_music_3_RECORDING_GOLDEN_AGE.md", "line_number": 8},
          {"region_stem": "latam_music", "region_label": "Latin America", "installment_number": 3, "era": "RECORDING_GOLDEN_AGE",
           "section_title": "Son", "section_intro": "", "title": "Chan Chan", "artist": "Compay Segundo",
           "is_traditional": false, "source_file": "survey/latam_music_3_RECORDING_GOLDEN_AGE.md", "line_number": 12},
          {"region_stem": "american_music", "region_label": "United States", "installment_number": 1, "era": "INDIGENOUS",
           "section_title": "Songs", "section_intro": "Living tradition.", "title": "Round Dance", "artist": "Northern Cree",
           "is_traditional": false, "source_file": "survey/american_music_INDIGENOUS.md", "line_number": 5}
        ]
        """;

    private static Task<IReadOnlyList<TrackRow>> ReadSample(string json = SampleJson) =>
        TrackRowReader.ReadAsync(new MemoryStream(Encoding.UTF8.GetBytes(json)));

    private async Task<IReadOnlyList<TableResult>> Seed(IReadOnlyList<TrackRow> rows)
    {
        await using var db = NewContext();
        return await new SurveySeeder(db, _clock).SeedAsync(rows);
    }

    [Fact]
    public async Task Reader_maps_every_json_field()
    {
        var rows = await ReadSample();

        Assert.Equal(4, rows.Count);
        var r = rows[1];
        Assert.Equal("latam_music", r.RegionStem);
        Assert.Equal("Latin America", r.RegionLabel);
        Assert.Equal(3, r.InstallmentNumber);
        Assert.Equal("RECORDING_GOLDEN_AGE", r.Era);
        Assert.Equal("Tango", r.SectionTitle);
        Assert.Equal("Buenos Aires.", r.SectionIntro);
        Assert.Equal("La cumparsita", r.Title);
        Assert.Equal("", r.Artist);
        Assert.True(r.IsTraditional);
        Assert.Equal("survey/latam_music_3_RECORDING_GOLDEN_AGE.md", r.SourceFile);
        Assert.Equal(8, r.LineNumber);
    }

    [Fact]
    public async Task Reader_rejects_unknown_fields()
    {
        var json = SampleJson.Replace("\"line_number\": 5}", "\"line_number\": 5, \"surprise\": 1}");
        await Assert.ThrowsAnyAsync<System.Text.Json.JsonException>(() => ReadSample(json));
    }

    [Fact]
    public async Task First_run_normalizes_rows_into_four_tables()
    {
        var results = await Seed(await ReadSample());

        Assert.Equal([2, 2, 3, 4], results.Select(r => r.Added));
        await using var db = NewContext();
        var tango = await db.Sections.Include(s => s.Tracks).Include(s => s.Installment).ThenInclude(i => i.Region)
            .SingleAsync(s => s.Title == "Tango");
        Assert.Equal("Latin America", tango.Installment.Region.Label);
        Assert.Equal(3, tango.Installment.Number);
        Assert.Equal(1, tango.SortOrder);
        Assert.Equal(2, tango.Tracks.Count);
        var trad = tango.Tracks.Single(t => t.LineNumber == 8);
        Assert.True(trad.IsTraditional);
        Assert.Equal("", trad.Artist);
        Assert.Equal(1, (await db.Regions.SingleAsync(r => r.Stem == "latam_music")).SortOrder);
    }

    [Fact]
    public async Task Timestamps_are_utc_from_the_clock()
    {
        await Seed(await ReadSample());

        await using var db = NewContext();
        var track = await db.Tracks.FirstAsync();
        Assert.Equal(_clock.Now.UtcDateTime, track.CreatedAt);
        Assert.Equal(_clock.Now.UtcDateTime, track.UpdatedAt);
    }

    [Fact]
    public async Task Second_run_adds_and_updates_nothing()
    {
        var rows = await ReadSample();
        await Seed(rows);
        _clock.Now = _clock.Now.AddDays(1);

        var second = await Seed(rows);

        Assert.All(second, r => Assert.Equal((0, 0), (r.Added, r.Updated)));
        Assert.Equal([2, 2, 3, 4], second.Select(r => r.Unchanged));
        await using var db = NewContext();
        Assert.Equal(4, await db.Tracks.CountAsync());
        Assert.All(await db.Tracks.ToListAsync(), t => Assert.Equal(t.CreatedAt, t.UpdatedAt));
    }

    [Fact]
    public async Task Changed_row_is_updated_in_place()
    {
        await Seed(await ReadSample());
        var created = _clock.Now.UtcDateTime;
        _clock.Now = _clock.Now.AddDays(1);

        var edited = await ReadSample(SampleJson.Replace("Chan Chan", "Chan Chan (live)"));
        var results = await Seed(edited);

        var tracks = results.Single(r => r.Table == "Tracks");
        Assert.Equal((0, 1, 3), (tracks.Added, tracks.Updated, tracks.Unchanged));
        await using var db = NewContext();
        var t = await db.Tracks.SingleAsync(t => t.LineNumber == 12);
        Assert.Equal("Chan Chan (live)", t.Title);
        Assert.Equal(created, t.CreatedAt);
        Assert.Equal(_clock.Now.UtcDateTime, t.UpdatedAt);
    }

    [Fact]
    public async Task Real_tracks_json_loads_and_reloads_cleanly()
    {
        var path = FindRepoFile(Path.Combine("survey", "tracks.json"));
        var rows = await TrackRowReader.ReadFileAsync(path);

        var first = await Seed(rows);
        var second = await Seed(rows);

        Assert.Equal(rows.Count, first.Single(r => r.Table == "Tracks").Added);
        Assert.All(second, r => Assert.Equal((0, 0), (r.Added, r.Updated)));
        await using var db = NewContext();
        Assert.Equal(rows.Select(r => r.RegionStem).Distinct().Count(), await db.Regions.CountAsync());
        Assert.Equal(rows.Select(r => r.SourceFile).Distinct().Count(), await db.Installments.CountAsync());
        Assert.Equal(rows.Select(r => (r.SourceFile, r.SectionTitle)).Distinct().Count(), await db.Sections.CountAsync());
        Assert.Equal(rows.Count, await db.Tracks.CountAsync());
    }

    private static string FindRepoFile(string relative)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, relative);
            if (File.Exists(candidate)) return candidate;
        }
        throw new FileNotFoundException(relative);
    }
}
