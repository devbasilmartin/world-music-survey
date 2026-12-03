using System.Linq.Expressions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WorldMusicSurvey.Data;
using WorldMusicSurvey.Data.Entities;

namespace WorldMusicSurvey.Api.Endpoints;

public static class TrackEndpoints
{
    private const int MinSearchLength = 2;
    private const int MaxSearchLength = 100;
    private const string LikeEscape = "\\";

    private static readonly Expression<Func<Track, TrackDto>> ToDto = t => new TrackDto(
        t.Id, t.Title, t.Artist, t.IsTraditional,
        t.Section.Installment.Region.Stem, t.Section.Installment.Region.Label,
        t.Section.InstallmentId, t.Section.Installment.Number, t.Section.Installment.Era,
        t.SectionId, t.Section.Title);

    public static void MapTrackEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/tracks", ListAsync).WithTags("Tracks")
            .WithSummary("Tracks in survey order, filtered by region stem, era or installment id.");
        routes.MapGet("/search", SearchAsync).WithTags("Tracks")
            .WithSummary("Tracks whose title, artist, section title or section intro contains q.");
    }

    /// <summary>The order the survey presents tracks in.</summary>
    public static IOrderedQueryable<Track> InSurveyOrder(this IQueryable<Track> tracks) => tracks
        .OrderBy(t => t.Section.Installment.Region.SortOrder)
        .ThenBy(t => t.Section.Installment.Number)
        .ThenBy(t => t.Section.Installment.SourceFile)
        .ThenBy(t => t.Section.SortOrder)
        .ThenBy(t => t.LineNumber);

    private static async Task<Results<Ok<PagedDto<TrackDto>>, ValidationProblem>> ListAsync(
        SurveyDbContext db, CancellationToken ct,
        string? region = null, string? era = null, int? installmentId = null,
        int page = 1, int pageSize = Paging.DefaultPageSize)
    {
        var errors = Paging.Validate(page, pageSize);
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var query = db.Tracks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(region)) query = query.Where(t => t.Section.Installment.Region.Stem == region);
        if (!string.IsNullOrWhiteSpace(era)) query = query.Where(t => t.Section.Installment.Era == era);
        if (installmentId is not null) query = query.Where(t => t.Section.InstallmentId == installmentId);

        return TypedResults.Ok(await query.InSurveyOrder().Select(ToDto).ToPageAsync(page, pageSize, ct));
    }

    private static async Task<Results<Ok<PagedDto<TrackDto>>, ValidationProblem>> SearchAsync(
        SurveyDbContext db, CancellationToken ct,
        string? q = null, int page = 1, int pageSize = Paging.DefaultPageSize)
    {
        var term = q?.Trim() ?? "";
        var errors = Paging.Validate(page, pageSize);
        if (term.Length is < MinSearchLength or > MaxSearchLength)
            errors["q"] = [$"q must be between {MinSearchLength} and {MaxSearchLength} characters."];
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var pattern = $"%{EscapeLike(term)}%";
        var result = await db.Tracks.AsNoTracking()
            .Where(t => EF.Functions.Like(t.Title, pattern, LikeEscape)
                || EF.Functions.Like(t.Artist, pattern, LikeEscape)
                || EF.Functions.Like(t.Section.Title, pattern, LikeEscape)
                || EF.Functions.Like(t.Section.Intro, pattern, LikeEscape))
            .OrderBy(t => t.Title).ThenBy(t => t.Id)
            .Select(ToDto)
            .ToPageAsync(page, pageSize, ct);

        return TypedResults.Ok(result);
    }

    /// <summary>Makes LIKE treat the user's text literally ('[' is a wildcard on SQL Server).</summary>
    private static string EscapeLike(string text) => text
        .Replace(LikeEscape, LikeEscape + LikeEscape)
        .Replace("%", LikeEscape + "%")
        .Replace("_", LikeEscape + "_")
        .Replace("[", LikeEscape + "[");
}
