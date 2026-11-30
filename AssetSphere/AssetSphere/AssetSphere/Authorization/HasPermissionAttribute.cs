using Microsoft.AspNetCore.Authorization;

namespace AssetSphere.Authorization;

/// <summary>Shortcut for [Authorize(Policy = "Permission:XYZ")].</summary>
public class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permission) : base()
    {
        Policy = PermissionPolicyProvider.Prefix + permission;
    }
}
