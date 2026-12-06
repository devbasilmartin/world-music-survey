using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WorldMusicSurvey.Api;
using WorldMusicSurvey.Data;
using WorldMusicSurvey.Seed;

namespace WorldMusicSurvey.Tests;

/// <summary>The whole API in memory, with SQL Server swapped for SQLite filled by the seed loader.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _conn = new("DataSource=:memory:");

    private const string SampleJson = """
        [
          {"region_stem": "latam_music", "region_label": "Latin America", "installment_number": 3, "era": "RECORDING_GOLDEN_AGE", "start_year": 1900, "end_year": 1940,
           "section_title": "Tango", "section_intro": "Buenos Aires.", "title": "Mi Buenos Aires querido", "artist": "Carlos Gardel",
           "is_traditional": false, "source_file": "survey/latam_music_3_RECORDING_GOLDEN_AGE.md", "line_number": 7},
          {"region_stem": "latam_music", "region_label": "Latin America", "installment_number": 3, "era": "RECORDING_GOLDEN_AGE", "start_year": 1900, "end_year": 1940,
           "section_title": "Tango", "section_intro": "Buenos Aires.", "title": "La cumparsita", "artist": "",
           "is_traditional": true, "source_file": "survey/latam_music_3_RECORDING_GOLDEN_AGE.md", "line_number": 8},
          {"region_stem": "latam_music", "region_label": "Latin America", "installment_number": 3, "era": "RECORDING_GOLDEN_AGE", "start_year": 1900, "end_year": 1940,
           "section_title": "Son", "section_intro": "Eastern Cuba, 100% [roots].", "title": "Chan Chan", "artist": "Compay Segundo",
           "is_traditional": false, "source_file": "survey/latam_music_3_RECORDING_GOLDEN_AGE.md", "line_number": 12},
          {"region_stem": "american_music", "region_label": "United States", "installment_number": 1, "era": "INDIGENOUS",
           "section_title": "Songs", "section_intro": "Living tradition.", "title": "Round Dance", "artist": "Northern Cree",
           "is_traditional": false, "source_file": "survey/american_music_INDIGENOUS.md", "line_number": 5}
        ]
        """;

    public async Task InitializeAsync()
    {
        await _conn.OpenAsync();
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<SurveyDbContext>();
        await db.Database.EnsureCreatedAsync();
        var rows = await TrackRowReader.ReadAsync(new MemoryStream(Encoding.UTF8.GetBytes(SampleJson)));
        await new SurveySeeder(db, TimeProvider.System).SeedAsync(rows);
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await _conn.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<SurveyDbContext>>();
            services.RemoveAll<DbContextOptions<SurveyDbContext>>();
            services.AddDbContext<SurveyDbContext>(o => o.UseSqlite(_conn));
        });
}

public sealed class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<T> Get<T>(string url) => (await _client.GetFromJsonAsync<T>(url))!;

    private async Task<string[]> TrackTitles(string url) =>
        [.. (await Get<PagedDto<TrackDto>>(url)).Items.Select(t => t.Title)];

    [Fact]
    public async Task Regions_are_listed_with_track_counts()
    {
        var regions = await Get<List<RegionSummaryDto>>("/api/regions");

        Assert.Equal(2, regions.Count);
        Assert.Equal(3, regions.Single(r => r.Stem == "latam_music").TrackCount);
        Assert.Equal(1, regions.Single(r => r.Stem == "american_music").TrackCount);
        Assert.Equal(regions.OrderBy(r => r.SortOrder), regions);
    }

    [Fact]
    public async Task Region_detail_includes_installments_and_sections()
    {
        var region = await Get<RegionDetailDto>("/api/regions/latam_music");

        var installment = Assert.Single(region.Installments);
        Assert.Equal("RECORDING_GOLDEN_AGE", installment.Era);
        Assert.Equal(["Tango", "Son"], installment.Sections.Select(s => s.Title));
        Assert.Equal([2, 1], installment.Sections.Select(s => s.TrackCount));
    }

    [Fact]
    public async Task Installment_years_are_returned_and_stay_null_when_undated()
    {
        var dated = Assert.Single((await Get<RegionDetailDto>("/api/regions/latam_music")).Installments);
        var undated = Assert.Single((await Get<RegionDetailDto>("/api/regions/american_music")).Installments);

        Assert.Equal((1900, 1940), (dated.StartYear, dated.EndYear));
        Assert.Equal((null, null), (undated.StartYear, undated.EndYear));
    }

    [Theory]
    [InlineData("/api/regions/nowhere")]
    [InlineData("/api/regions/nowhere/playlist")]
    public async Task Unknown_region_is_not_found(string url) =>
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(url)).StatusCode);

    [Fact]
    public async Task Tracks_can_be_filtered_by_region_era_and_installment()
    {
        Assert.Equal(["Round Dance"], await TrackTitles("/api/tracks?region=american_music"));
        Assert.Equal(["Round Dance"], await TrackTitles("/api/tracks?era=INDIGENOUS"));

        var id = (await Get<RegionDetailDto>("/api/regions/latam_music")).Installments[0].Id;
        Assert.Equal(["Mi Buenos Aires querido", "La cumparsita", "Chan Chan"],
            await TrackTitles($"/api/tracks?installmentId={id}"));

        Assert.Empty(await TrackTitles("/api/tracks?region=american_music&era=RECORDING_GOLDEN_AGE"));
    }

    [Fact]
    public async Task Tracks_are_paged()
    {
        var page = await Get<PagedDto<TrackDto>>("/api/tracks?region=latam_music&page=2&pageSize=2");

        Assert.Equal(3, page.TotalCount);
        Assert.Equal("Chan Chan", Assert.Single(page.Items).Title);
    }

    [Theory]
    [InlineData("/api/tracks?page=0")]
    [InlineData("/api/tracks?pageSize=201")]
    [InlineData("/api/search")]
    [InlineData("/api/search?q=a")]
    [InlineData("/api/search?q=tango&pageSize=0")]
    public async Task Bad_parameters_are_rejected(string url) =>
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.GetAsync(url)).StatusCode);

    [Theory]
    [InlineData("cumparsita", "La cumparsita")]       // title
    [InlineData("gardel", "Mi Buenos Aires querido")] // artist, ignoring case
    [InlineData("living trad", "Round Dance")]        // section intro
    [InlineData("100%", "Chan Chan")]                 // % is literal
    [InlineData("[roots]", "Chan Chan")]              // [ is literal
    public async Task Search_matches_track_and_section_text(string q, string expected) =>
        Assert.Equal([expected], await TrackTitles($"/api/search?q={Uri.EscapeDataString(q)}"));

    [Theory]
    [InlineData("__")]
    [InlineData("%%")]
    public async Task Search_does_not_treat_input_as_wildcards(string q) =>
        Assert.Empty(await TrackTitles($"/api/search?q={Uri.EscapeDataString(q)}"));

    [Fact]
    public async Task Playlist_uses_the_import_file_format()
    {
        var response = await _client.GetAsync("/api/regions/latam_music/playlist");

        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(
            "Mi Buenos Aires querido - Carlos Gardel\nLa cumparsita\nChan Chan - Compay Segundo\n",
            await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("http://localhost:4200", true)]
    [InlineData("http://example.com", false)]
    public async Task Cors_allows_only_the_angular_dev_server(string origin, bool allowed)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/regions");
        request.Headers.Add("Origin", origin);

        var response = await _client.SendAsync(request);

        Assert.Equal(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task OpenApi_document_lists_the_endpoints()
    {
        var json = await _client.GetStringAsync("/openapi/v1.json");

        foreach (var path in new[] { "/api/regions", "/api/regions/{stem}", "/api/regions/{stem}/playlist", "/api/tracks", "/api/search" })
            Assert.Contains($"\"{path}", json);
    }
}
