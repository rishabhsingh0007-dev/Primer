using Primer.Domain.Common;

namespace Primer.Domain.Users;

public sealed class User
{
    public const int MinimumNameLength = 2;

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsDisabled { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private User()
    {
    }

    public static User Register(string name, string email, string passwordHash, UserRole role, DateTimeOffset createdAt)
    {
        if (role == UserRole.Admin)
            throw new AdminRegistrationNotAllowedException();

        return Create(name, email, passwordHash, role, createdAt);
    }

    public static User SeedAdministrator(string name, string email, string passwordHash, DateTimeOffset createdAt)
    {
        return Create(name, email, passwordHash, UserRole.Admin, createdAt);
    }

    public void Disable()
    {
        IsDisabled = true;
    }

    private static User Create(string name, string email, string passwordHash, UserRole role, DateTimeOffset createdAt)
    {
        var trimmedName = Guard.RequiredText(name, "Name");
        if (trimmedName.Length < MinimumNameLength)
            throw new RequiredTextException("Name");

        return new User
        {
            Id = Guid.CreateVersion7(),
            Name = trimmedName,
            Email = NormaliseEmail(email),
            PasswordHash = Guard.RequiredText(passwordHash, "Password hash"),
            Role = role,
            CreatedAt = createdAt
        };
    }

    public static string NormaliseEmail(string email)
    {
        return Guard.RequiredText(email, "Email").ToLowerInvariant();
    }
}
