using Microsoft.EntityFrameworkCore;
using WorldMusicSurvey.Data;
using WorldMusicSurvey.Data.Entities;

namespace WorldMusicSurvey.Seed;

/// <summary>Per-table counts of what one seed run did.</summary>
public sealed record TableResult(string Table, int Added, int Updated, int Unchanged);

/// <summary>
/// Upserts tracks.json rows into the database. Each table is matched on its
/// natural key (region stem, installment source file, section title within the
/// installment, track line number within the installment), so re-running adds
/// nothing and only rewrites rows whose values changed. Rows that are no longer
/// in the JSON are left alone.
/// </summary>
public sealed class SurveySeeder(SurveyDbContext db, TimeProvider clock, Action<string>? log = null)
{
    private readonly Action<string> _log = log ?? (_ => { });

    public async Task<IReadOnlyList<TableResult>> SeedAsync(IReadOnlyList<TrackRow> rows, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var results = new List<TableResult>();

        // Regions, numbered in first-appearance (build) order.
        var regions = await db.Regions.ToDictionaryAsync(r => r.Stem, ct);
        var counter = new Counter("Regions");
        var order = 0;
        foreach (var g in rows.GroupBy(r => r.RegionStem))
        {
            var label = g.First().RegionLabel;
            var sortOrder = ++order;
            if (!regions.TryGetValue(g.Key, out var region))
            {
                region = new Region { Stem = g.Key, Label = label, SortOrder = sortOrder, CreatedAt = now, UpdatedAt = now };
                db.Regions.Add(region);
                regions[g.Key] = region;
                counter.Added++;
            }
            else
            {
                region.Label = label;
                region.SortOrder = sortOrder;
                counter.Track(MarkIfChanged(region, now));
            }
        }
        await db.SaveChangesAsync(ct);
        results.Add(counter.Result());

        // Installments, keyed by source file.
        var installments = await db.Installments.ToDictionaryAsync(i => i.SourceFile, ct);
        counter = new Counter("Installments");
        foreach (var g in rows.GroupBy(r => r.SourceFile))
        {
            var first = g.First();
            var regionId = regions[first.RegionStem].Id;
            if (!installments.TryGetValue(g.Key, out var inst))
            {
                inst = new Installment { SourceFile = g.Key, RegionId = regionId, Number = first.InstallmentNumber, Era = first.Era, StartYear = first.StartYear, EndYear = first.EndYear, CreatedAt = now, UpdatedAt = now };
                db.Installments.Add(inst);
                installments[g.Key] = inst;
                counter.Added++;
            }
            else
            {
                inst.RegionId = regionId;
                inst.Number = first.InstallmentNumber;
                inst.Era = first.Era;
                inst.StartYear = first.StartYear;
                inst.EndYear = first.EndYear;
                counter.Track(MarkIfChanged(inst, now));
            }
        }
        await db.SaveChangesAsync(ct);
        results.Add(counter.Result());

        // Sections, keyed by (installment, title), numbered in file order.
        var sections = await db.Sections.ToDictionaryAsync(s => (s.InstallmentId, s.Title), ct);
        counter = new Counter("Sections");
        foreach (var file in rows.GroupBy(r => r.SourceFile))
        {
            var instId = installments[file.Key].Id;
            var pos = 0;
            foreach (var g in file.GroupBy(r => r.SectionTitle))
            {
                var intro = g.First().SectionIntro;
                var sortOrder = ++pos;
                if (!sections.TryGetValue((instId, g.Key), out var section))
                {
                    section = new Section { InstallmentId = instId, Title = g.Key, Intro = intro, SortOrder = sortOrder, CreatedAt = now, UpdatedAt = now };
                    db.Sections.Add(section);
                    sections[(instId, g.Key)] = section;
                    counter.Added++;
                }
                else
                {
                    section.Intro = intro;
                    section.SortOrder = sortOrder;
                    counter.Track(MarkIfChanged(section, now));
                }
            }
        }
        await db.SaveChangesAsync(ct);
        results.Add(counter.Result());

        // Tracks, keyed by (installment, line number), so a track that moves to
        // another section of the same file is updated rather than duplicated.
        var installmentOfSection = sections.Values.ToDictionary(s => s.Id, s => s.InstallmentId);
        var tracks = (await db.Tracks.ToListAsync(ct))
            .ToDictionary(t => (installmentOfSection[t.SectionId], t.LineNumber));
        counter = new Counter("Tracks");
        foreach (var r in rows)
        {
            var instId = installments[r.SourceFile].Id;
            var sectionId = sections[(instId, r.SectionTitle)].Id;
            if (!tracks.TryGetValue((instId, r.LineNumber), out var track))
            {
                track = new Track { SectionId = sectionId, LineNumber = r.LineNumber, Title = r.Title, Artist = r.Artist, IsTraditional = r.IsTraditional, CreatedAt = now, UpdatedAt = now };
                db.Tracks.Add(track);
                tracks[(instId, r.LineNumber)] = track;
                counter.Added++;
            }
            else
            {
                track.SectionId = sectionId;
                track.Title = r.Title;
                track.Artist = r.Artist;
                track.IsTraditional = r.IsTraditional;
                counter.Track(MarkIfChanged(track, now));
            }
        }
        await db.SaveChangesAsync(ct);
        results.Add(counter.Result());

        foreach (var t in results)
            _log($"{t.Table}: {t.Added} added, {t.Updated} updated, {t.Unchanged} unchanged");
        return results;
    }

    /// <summary>Bumps UpdatedAt only if EF's change tracker saw a real value change.</summary>
    private bool MarkIfChanged(AuditedEntity entity, DateTime now)
    {
        var entry = db.Entry(entity);
        entry.DetectChanges();
        if (entry.State != EntityState.Modified) return false;
        entity.UpdatedAt = now;
        return true;
    }

    private sealed class Counter(string table)
    {
        public int Added, Updated, Unchanged;
        public void Track(bool changed) { if (changed) Updated++; else Unchanged++; }
        public TableResult Result() => new(table, Added, Updated, Unchanged);
    }
}
