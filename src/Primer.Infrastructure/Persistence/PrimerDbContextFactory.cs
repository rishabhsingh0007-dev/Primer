using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Primer.Infrastructure.Persistence;

public sealed class PrimerDbContextFactory : IDesignTimeDbContextFactory<PrimerDbContext>
{
    public PrimerDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PrimerDbContext>()
            .UseNpgsql("Host=localhost;Database=primer;Username=postgres;Password=postgres")
            .Options;

        return new PrimerDbContext(options);
    }
}
