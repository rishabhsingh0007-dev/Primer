using Microsoft.AspNetCore.Identity;
using Primer.Application.Auth;

namespace Primer.Infrastructure.Auth;

public sealed class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<string> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword("primer", password);

    public bool Verify(string passwordHash, string password)
    {
        return _hasher.VerifyHashedPassword("primer", passwordHash, password) != PasswordVerificationResult.Failed;
    }
}
