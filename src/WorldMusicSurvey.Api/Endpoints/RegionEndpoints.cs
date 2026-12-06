using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WorldMusicSurvey.Data;

namespace WorldMusicSurvey.Api.Endpoints;

public static class RegionEndpoints
{
    public static void MapRegionEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/regions").WithTags("Regions");
        group.MapGet("/", ListAsync).WithSummary("All regions with their track counts.");
        group.MapGet("/{stem}", GetAsync).WithSummary("One region with its installments and sections.");
        group.MapGet("/{stem}/playlist", PlaylistAsync)
            .WithSummary("The region's tracks as plain 'Title - Artist' lines.")
            .Produces<string>(StatusCodes.Status200OK, "text/plain")
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<Ok<List<RegionSummaryDto>>> ListAsync(SurveyDbContext db, CancellationToken ct) =>
        TypedResults.Ok(await db.Regions.AsNoTracking()
            .OrderBy(r => r.SortOrder)
            .Select(r => new RegionSummaryDto(
                r.Stem, r.Label, r.SortOrder,
                r.Installments.SelectMany(i => i.Sections).SelectMany(s => s.Tracks).Count()))
            .ToListAsync(ct));

    private static async Task<Results<Ok<RegionDetailDto>, NotFound>> GetAsync(
        string stem, SurveyDbContext db, CancellationToken ct)
    {
        var region = await db.Regions.AsNoTracking()
            .Where(r => r.Stem == stem)
            .Select(r => new RegionDetailDto(
                r.Stem, r.Label, r.SortOrder,
                r.Installments
                    .OrderBy(i => i.Number).ThenBy(i => i.SourceFile)
                    .Select(i => new InstallmentDto(
                        i.Id, i.Number, i.Era, i.StartYear, i.EndYear,
                        i.Sections
                            .OrderBy(s => s.SortOrder)
                            .Select(s => new SectionDto(s.Id, s.Title, s.Intro, s.SortOrder, s.Tracks.Count))
                            .ToList()))
                    .ToList()))
            .SingleOrDefaultAsync(ct);

        return region is null ? TypedResults.NotFound() : TypedResults.Ok(region);
    }

    private static async Task<IResult> PlaylistAsync(string stem, SurveyDbContext db, CancellationToken ct)
    {
        if (!await db.Regions.AnyAsync(r => r.Stem == stem, ct)) return TypedResults.NotFound();

        var tracks = await db.Tracks.AsNoTracking()
            .Where(t => t.Section.Installment.Region.Stem == stem)
            .InSurveyOrder()
            .Select(t => new { t.Title, t.Artist, t.IsTraditional })
            .ToListAsync(ct);

        // Same line format as the corpus _IMPORT.txt files (see tools/export_tracks.py).
        var text = new StringBuilder();
        foreach (var t in tracks)
        {
            text.Append(t.Title);
            if (!t.IsTraditional && t.Artist.Length > 0) text.Append(" - ").Append(t.Artist);
            text.Append('\n');
        }

        return TypedResults.Text(text.ToString(), "text/plain", Encoding.UTF8);
    }
}
