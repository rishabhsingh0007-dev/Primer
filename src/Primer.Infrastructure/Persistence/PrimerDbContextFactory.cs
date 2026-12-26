using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Primer.Infrastructure.Persistence;

public sealed class PrimerDbContextFactory : IDesignTimeDbContextFactory<PrimerDbContext>
{
    public PrimerDbContext CreateDbContext(string[] args)
    {
        var connectionString = ReadLocalConnectionString()
            ?? "Host=localhost;Database=primer;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<PrimerDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new PrimerDbContext(options);
    }

    private static string? ReadLocalConnectionString()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Primer.Api", "appsettings.Development.local.json"));
        if (!File.Exists(path))
            return null;

        using var document = System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement.GetProperty("ConnectionStrings").GetProperty("Primer").GetString();
    }
}
