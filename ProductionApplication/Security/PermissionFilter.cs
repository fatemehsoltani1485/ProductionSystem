using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ProductionApplication.Security;
using ProductionDomain.Enums;

public class PermissionFilter : IAuthorizationFilter
{
    private readonly IPermissionChecker _permissionChecker;
    private readonly RoleChecker _permission;

    public PermissionFilter(IPermissionChecker permissionChecker, RoleChecker permission)
    {
        _permissionChecker = permissionChecker;
        _permission = permission;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (user?.Identity == null || !user.Identity.IsAuthenticated)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (!int.TryParse(userIdClaim.Value, out var userId))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var permissionId = (int)_permission;

        if (!_permissionChecker.CheckPermission(permissionId, userId))
        {
            context.Result = new ForbidResult();
        }
    }
}