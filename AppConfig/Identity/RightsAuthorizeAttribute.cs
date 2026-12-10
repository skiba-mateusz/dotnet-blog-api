using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Blog.AppConfig.Identity;

public class RightsAuthorizeAttribute : Attribute, IAuthorizationFilter {
    private readonly string _right;

    public RightsAuthorizeAttribute(string right) {
        _right = right;
    }

    public void OnAuthorization(AuthorizationFilterContext context) {
        var user = context.HttpContext.User;
        var roles = user.Claims.Where(c => c.Type == Roles.ClaimName).Select(c => c.Value).ToList();
        var hasAccess = RoleRightMap.HasAcces(_right, roles);
        if (!hasAccess) {
            context.Result = new ForbidResult();
        }
    }
}