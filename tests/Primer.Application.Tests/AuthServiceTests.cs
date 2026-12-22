using Primer.Application.Auth;
using Primer.Application.Common;
using Primer.Domain.Users;

namespace Primer.Application.Tests;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task Registering_a_mentee_creates_the_account()
    {
        var users = new FakeUsers();
        var auth = Create(users);

        await auth.RegisterAsync("Neha Sharma", "Neha@test.com", "Password123", "MENTEE", CancellationToken.None);

        var saved = Assert.Single(users.Items);
        Assert.Equal("neha@test.com", saved.Email);
        Assert.Equal(UserRole.Mentee, saved.Role);
    }

    [Fact]
    public async Task Registering_a_mentor_creates_the_account()
    {
        var users = new FakeUsers();
        var auth = Create(users);

        await auth.RegisterAsync("Ravi Mehta", "ravi@test.com", "Password123", "MENTOR", CancellationToken.None);

        Assert.Equal(UserRole.Mentor, Assert.Single(users.Items).Role);
    }

    [Fact]
    public async Task Registering_as_admin_is_rejected()
    {
        var auth = Create(new FakeUsers());

        await Assert.ThrowsAsync<AdminRegistrationNotAllowedException>(() =>
            auth.RegisterAsync("Kavya Iyer", "kavya@test.com", "Password123", "ADMIN", CancellationToken.None));
    }

    [Fact]
    public async Task Registering_an_existing_email_is_rejected()
    {
        var users = new FakeUsers();
        var auth = Create(users);
        await auth.RegisterAsync("Neha Sharma", "neha@test.com", "Password123", "MENTEE", CancellationToken.None);

        await Assert.ThrowsAsync<DuplicateEmailException>(() =>
            auth.RegisterAsync("Neha Sharma", "NEHA@test.com", "Password123", "MENTEE", CancellationToken.None));
    }

    [Fact]
    public async Task Login_with_the_right_password_returns_a_token()
    {
        var users = new FakeUsers();
        var auth = Create(users);
        await auth.RegisterAsync("Neha Sharma", "neha@test.com", "Password123", "MENTEE", CancellationToken.None);

        var result = await auth.LoginAsync("neha@test.com", "Password123", CancellationToken.None);

        Assert.Equal("token-for-neha@test.com", result.Token);
        Assert.Equal("MENTEE", result.Role);
    }

    [Fact]
    public async Task Login_with_a_wrong_password_is_rejected()
    {
        var users = new FakeUsers();
        var auth = Create(users);
        await auth.RegisterAsync("Neha Sharma", "neha@test.com", "Password123", "MENTEE", CancellationToken.None);

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            auth.LoginAsync("neha@test.com", "WrongPassword", CancellationToken.None));
    }

    private static AuthService Create(FakeUsers users)
    {
        return new AuthService(users, new FakeHasher(), new FakeTokens(), new FixedClock());
    }

    private sealed class FakeUsers : IUserRepository
    {
        public List<User> Items { get; } = [];

        public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken)
            => Task.FromResult(Items.FirstOrDefault(user => user.Email == email));

        public Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(Items.FirstOrDefault(user => user.Id == id));

        public Task AddAsync(User user, CancellationToken cancellationToken)
        {
            Items.Add(user);
            return Task.CompletedTask;
        }

        public Task SaveAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakeHasher : IPasswordHasher
    {
        public string Hash(string password) => "hash:" + password;

        public bool Verify(string passwordHash, string password) => passwordHash == "hash:" + password;
    }

    private sealed class FakeTokens : ITokenIssuer
    {
        public string Issue(User user) => "token-for-" + user.Email;
    }

    private sealed class FixedClock : IClock
    {
        public DateTimeOffset UtcNow => new(2026, 12, 22, 0, 0, 0, TimeSpan.Zero);
    }
}
