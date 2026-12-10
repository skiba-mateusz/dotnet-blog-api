using Blog.Exceptions;
using System.Security.Claims;

namespace Blog.AppConfig.Identity;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(value, out var userId))
        {
            throw new ForbiddenException("Token does not contain a user id");
        }

        return userId;
    }

    public static bool IsAdmin(this ClaimsPrincipal user)
    {
        return user.HasClaim(Roles.ClaimName, Roles.Admin);
    }
}