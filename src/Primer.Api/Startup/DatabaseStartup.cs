using Microsoft.EntityFrameworkCore;
using Primer.Application.Auth;
using Primer.Domain.Users;
using Primer.Infrastructure.Persistence;

namespace Primer.Api.Startup;

public static class DatabaseStartup
{
    public static async Task PrepareAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PrimerDbContext>();
        await db.Database.MigrateAsync();

        var email = User.NormaliseEmail(app.Configuration["SeedAdmin:Email"] ?? "admin@primer.local");
        if (await db.Users.AnyAsync(user => user.Email == email))
            return;

        var passwords = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var password = app.Configuration["SeedAdmin:Password"] ?? "Admin123!";
        var name = app.Configuration["SeedAdmin:Name"] ?? "Primer Admin";
        db.Users.Add(User.SeedAdministrator(name, email, passwords.Hash(password), DateTimeOffset.UtcNow));
        await db.SaveChangesAsync();
    }
}
