using System.Security.Claims;
using TaskManagement.Core.Common;
using TaskManagement.Core.Enums;

namespace TaskManagement.API.Extensions;

/// <summary>JWT token ke claims se login wala user (Id + Role) nikalna.</summary>
public static class ClaimsPrincipalExtensions
{
    public static CurrentUser ToCurrentUser(this ClaimsPrincipal principal)
    {
        var idValue = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var roleValue = principal.FindFirst(ClaimTypes.Role)?.Value;

        if (!int.TryParse(idValue, out var userId) || !Enum.TryParse<UserRole>(roleValue, out var role))
        {
            // GlobalExceptionHandler isay 401 Unauthorized mein badal deta hai
            throw new UnauthorizedAccessException("Invalid or missing user information in token.");
        }

        return new CurrentUser(userId, role);
    }
}
