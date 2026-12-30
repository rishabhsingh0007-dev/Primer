using Primer.Domain.Users;

namespace Primer.Application.Auth;

public interface ITokenIssuer
{
    string Issue(User user);
}
