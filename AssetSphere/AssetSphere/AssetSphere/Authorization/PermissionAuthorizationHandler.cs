using Microsoft.AspNetCore.Authorization;

namespace AssetSphere.Authorization;

/// <summary>
/// Grants access when the authenticated principal carries a "permission" claim
/// matching the required permission. Permission claims are embedded in the JWT
/// at login time based on the user's role (see AuthService).
/// </summary>
public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated == true &&
            context.User.HasClaim("permission", requirement.Permission))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
