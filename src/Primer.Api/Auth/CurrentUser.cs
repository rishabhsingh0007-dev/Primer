using System.Security.Claims;
using Primer.Domain.Users;

namespace Primer.Api.Auth;

public static class CurrentUser
{
    public static Guid Id(ClaimsPrincipal user)
    {
        return Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public static UserRole Role(ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        return Enum.Parse<UserRole>(role!);
    }
}
