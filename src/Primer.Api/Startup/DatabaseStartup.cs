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

        var passwords = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var now = DateTimeOffset.UtcNow;

        await EnsureUserAsync(
            db,
            User.SeedAdministrator(
                app.Configuration["SeedAdmin:Name"] ?? "Primer Admin",
                app.Configuration["SeedAdmin:Email"] ?? "admin@primer.local",
                passwords.Hash(app.Configuration["SeedAdmin:Password"] ?? "Admin123!"),
                now));

        await EnsureUserAsync(
            db,
            User.Register("Asha Mentor", "mentor@primer.local", passwords.Hash("Demo1234!"), UserRole.Mentor, now));

        await EnsureUserAsync(
            db,
            User.Register("Ravi Mentee", "mentee@primer.local", passwords.Hash("Demo1234!"), UserRole.Mentee, now));

        await db.SaveChangesAsync();
    }

    private static async Task EnsureUserAsync(PrimerDbContext db, User user)
    {
        if (await db.Users.AnyAsync(existing => existing.Email == user.Email))
            return;

        db.Users.Add(user);
    }
}
