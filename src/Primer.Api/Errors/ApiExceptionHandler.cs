using Microsoft.AspNetCore.Diagnostics;
using Primer.Application.Auth;
using Primer.Application.Common;
using Primer.Application.Questions;
using Primer.Domain.Common;
using Primer.Domain.Users;

namespace Primer.Api.Errors;

public sealed class ApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, message) = exception switch
        {
            DuplicateEmailException duplicate => (StatusCodes.Status409Conflict, duplicate.Message),
            DuplicateQuestionException duplicateQuestion => (StatusCodes.Status409Conflict, duplicateQuestion.Message),
            InvalidCredentialsException credentials => (StatusCodes.Status401Unauthorized, credentials.Message),
            WeakPasswordException weak => (StatusCodes.Status400BadRequest, weak.Message),
            InvalidRoleException role => (StatusCodes.Status400BadRequest, role.Message),
            AdminRegistrationNotAllowedException admin => (StatusCodes.Status400BadRequest, admin.Message),
            ForbiddenException forbidden => (StatusCodes.Status403Forbidden, forbidden.Message),
            InvalidRequestException invalid => (StatusCodes.Status400BadRequest, invalid.Message),
            NotFoundException missing => (StatusCodes.Status404NotFound, missing.Message),
            DomainException domain => (StatusCodes.Status400BadRequest, domain.Message),
            _ => (0, string.Empty)
        };

        if (status == 0)
            return false;

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(new { message }, cancellationToken);
        return true;
    }
}
