using Primer.Domain.Users;

namespace Primer.Application.Auth;

public sealed class AuthService : IAuthService
{
    public const int MinimumPasswordLength = 8;

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwords;
    private readonly ITokenIssuer _tokens;
    private readonly Common.IClock _clock;

    public AuthService(IUserRepository users, IPasswordHasher passwords, ITokenIssuer tokens, Common.IClock clock)
    {
        _users = users;
        _passwords = passwords;
        _tokens = tokens;
        _clock = clock;
    }

    public async Task RegisterAsync(string name, string email, string password, string role, CancellationToken cancellationToken)
    {
        EnsurePasswordLongEnough(password);
        var parsedRole = ParsePublicRole(role);
        var normalisedEmail = User.NormaliseEmail(email);

        if (await _users.FindByEmailAsync(normalisedEmail, cancellationToken) is not null)
            throw new DuplicateEmailException();

        var user = User.Register(name, normalisedEmail, _passwords.Hash(password), parsedRole, _clock.UtcNow);
        await _users.AddAsync(user, cancellationToken);
        await _users.SaveAsync(cancellationToken);
    }

    public async Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await _users.FindByEmailAsync(User.NormaliseEmail(email), cancellationToken);
        if (user is null || user.IsDisabled || !_passwords.Verify(user.PasswordHash, password))
            throw new InvalidCredentialsException();

        return new LoginResult(_tokens.Issue(user), user.Id, user.Name, user.Email, ToApiRole(user.Role));
    }

    public async Task<ProfileResult> GetProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _users.FindByIdAsync(userId, cancellationToken)
            ?? throw new InvalidCredentialsException();

        return new ProfileResult(user.Id, user.Name, user.Email, ToApiRole(user.Role));
    }

    private static void EnsurePasswordLongEnough(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < MinimumPasswordLength)
            throw new WeakPasswordException();
    }

    private static UserRole ParsePublicRole(string role)
    {
        if (string.Equals(role, "MENTEE", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role, "Mentee", StringComparison.OrdinalIgnoreCase))
            return UserRole.Mentee;

        if (string.Equals(role, "MENTOR", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role, "Mentor", StringComparison.OrdinalIgnoreCase))
            return UserRole.Mentor;

        if (string.Equals(role, "ADMIN", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            return UserRole.Admin;

        throw new InvalidRoleException();
    }

    public static string ToApiRole(UserRole role) => role switch
    {
        UserRole.Mentee => "MENTEE",
        UserRole.Mentor => "MENTOR",
        UserRole.Admin => "ADMIN",
        _ => role.ToString().ToUpperInvariant()
    };
}

public sealed record LoginResult(string Token, Guid UserId, string Name, string Email, string Role);

public sealed record ProfileResult(Guid UserId, string Name, string Email, string Role);
