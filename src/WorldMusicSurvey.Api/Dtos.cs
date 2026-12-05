namespace WorldMusicSurvey.Api;

public record RegionSummaryDto(string Stem, string Label, int SortOrder, int TrackCount);

public record RegionDetailDto(string Stem, string Label, int SortOrder, IReadOnlyList<InstallmentDto> Installments);

/// <summary>StartYear alone means up to the present; EndYear alone means before that year.</summary>
public record InstallmentDto(
    int Id, int Number, string Era, int? StartYear, int? EndYear, IReadOnlyList<SectionDto> Sections);

public record SectionDto(int Id, string Title, string Intro, int SortOrder, int TrackCount);

public record TrackDto(
    int Id, string Title, string Artist, bool IsTraditional,
    string RegionStem, string RegionLabel,
    int InstallmentId, int InstallmentNumber, string Era,
    int SectionId, string SectionTitle);

public record PagedDto<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
