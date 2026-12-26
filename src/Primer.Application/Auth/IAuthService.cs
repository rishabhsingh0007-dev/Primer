namespace Primer.Application.Auth;

public interface IAuthService
{
    Task RegisterAsync(string name, string email, string password, string role, CancellationToken cancellationToken);
    Task<LoginResult> LoginAsync(string email, string password, CancellationToken cancellationToken);
    Task<ProfileResult> GetProfileAsync(Guid userId, CancellationToken cancellationToken);
}
