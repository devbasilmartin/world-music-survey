using Microsoft.EntityFrameworkCore;
using WorldMusicSurvey.Data.Entities;

namespace WorldMusicSurvey.Data;

public class SurveyDbContext(DbContextOptions<SurveyDbContext> options) : DbContext(options)
{
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Installment> Installments => Set<Installment>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Track> Tracks => Set<Track>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Region>(e =>
        {
            e.Property(x => x.Stem).HasMaxLength(64);
            e.Property(x => x.Label).HasMaxLength(128);
            e.HasIndex(x => x.Stem).IsUnique();
        });

        b.Entity<Installment>(e =>
        {
            e.Property(x => x.Era).HasMaxLength(128);
            e.Property(x => x.SourceFile).HasMaxLength(256);
            e.HasIndex(x => x.SourceFile).IsUnique();
            e.HasIndex(x => new { x.RegionId, x.Number });
            e.HasOne(x => x.Region).WithMany(x => x.Installments)
                .HasForeignKey(x => x.RegionId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Section>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(256);
            e.Property(x => x.Intro).HasMaxLength(4000);
            e.HasIndex(x => new { x.InstallmentId, x.Title }).IsUnique();
            e.HasOne(x => x.Installment).WithMany(x => x.Sections)
                .HasForeignKey(x => x.InstallmentId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Track>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(256);
            e.Property(x => x.Artist).HasMaxLength(256);
            e.HasIndex(x => new { x.SectionId, x.LineNumber }).IsUnique();
            e.HasIndex(x => x.Artist);
            e.HasIndex(x => x.Title); // search results are sorted by title
            e.HasOne(x => x.Section).WithMany(x => x.Tracks)
                .HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
