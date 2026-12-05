using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorldMusicSurvey.Seed;

/// <summary>One row of survey/tracks.json, as written by tools/export_tracks.py.</summary>
public sealed record TrackRow(
    [property: JsonPropertyName("region_stem")] string RegionStem,
    [property: JsonPropertyName("region_label")] string RegionLabel,
    [property: JsonPropertyName("installment_number")] int InstallmentNumber,
    [property: JsonPropertyName("era")] string Era,
    [property: JsonPropertyName("section_title")] string SectionTitle,
    [property: JsonPropertyName("section_intro")] string SectionIntro,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("artist")] string Artist,
    [property: JsonPropertyName("is_traditional")] bool IsTraditional,
    [property: JsonPropertyName("source_file")] string SourceFile,
    [property: JsonPropertyName("line_number")] int LineNumber,
    [property: JsonPropertyName("start_year")] int? StartYear = null,
    [property: JsonPropertyName("end_year")] int? EndYear = null);

public static class TrackRowReader
{
    private static readonly JsonSerializerOptions Options = new()
    {
        // Fail loudly if export_tracks.py adds or renames a field.
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    public static async Task<IReadOnlyList<TrackRow>> ReadAsync(Stream json, CancellationToken ct = default)
    {
        var rows = await JsonSerializer.DeserializeAsync<List<TrackRow>>(json, Options, ct)
            ?? throw new InvalidDataException("tracks.json is empty");
        return rows;
    }

    public static async Task<IReadOnlyList<TrackRow>> ReadFileAsync(string path, CancellationToken ct = default)
    {
        await using var fs = File.OpenRead(path);
        return await ReadAsync(fs, ct);
    }
}
