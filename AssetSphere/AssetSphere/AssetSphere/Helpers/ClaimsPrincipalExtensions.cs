using System.Security.Claims;

namespace AssetSphere.Helpers;

public static class ClaimsPrincipalExtensions
{
    public static bool HasPermission(this ClaimsPrincipal user, string permission) =>
        user.HasClaim("permission", permission);
}
