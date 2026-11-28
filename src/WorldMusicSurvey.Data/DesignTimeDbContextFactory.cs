using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WorldMusicSurvey.Data;

/// <summary>
/// Used only by the `dotnet ef` tool to build migrations. Reads the
/// WMS_CONNECTION environment variable, else targets LocalDB.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SurveyDbContext>
{
    public const string LocalDbDefault =
        @"Server=(localdb)\MSSQLLocalDB;Database=WorldMusicSurvey;Trusted_Connection=True;TrustServerCertificate=True";

    public SurveyDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("WMS_CONNECTION") ?? LocalDbDefault;
        var options = new DbContextOptionsBuilder<SurveyDbContext>().UseSqlServer(cs).Options;
        return new SurveyDbContext(options);
    }
}
