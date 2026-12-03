using Microsoft.EntityFrameworkCore;

namespace WorldMusicSurvey.Api;

public static class Paging
{
    public const int DefaultPageSize = 50;
    public const int MaxPageSize = 200;
    private const int MaxPage = 1_000_000;

    /// <summary>Errors for out-of-range paging values, keyed by parameter name; empty when valid.</summary>
    public static Dictionary<string, string[]> Validate(int page, int pageSize)
    {
        var errors = new Dictionary<string, string[]>();
        if (page is < 1 or > MaxPage) errors["page"] = [$"page must be between 1 and {MaxPage}."];
        if (pageSize is < 1 or > MaxPageSize) errors["pageSize"] = [$"pageSize must be between 1 and {MaxPageSize}."];
        return errors;
    }

    /// <summary>Runs an already ordered query for one page, plus a count of all matches.</summary>
    public static async Task<PagedDto<T>> ToPageAsync<T>(
        this IQueryable<T> query, int page, int pageSize, CancellationToken ct)
    {
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedDto<T>(items, page, pageSize, total);
    }
}
