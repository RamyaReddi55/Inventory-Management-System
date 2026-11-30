using System.ComponentModel.DataAnnotations;

namespace AssetSphere.Models;

public class Permission
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

public static class Permissions
{
    public const string ViewAsset = "VIEW_ASSET";
    public const string CreateAsset = "CREATE_ASSET";
    public const string EditAsset = "EDIT_ASSET";
    public const string DeleteAsset = "DELETE_ASSET";
    public const string ViewReport = "VIEW_REPORT";
    public const string ManageUsers = "MANAGE_USERS";
    public const string ManageRoles = "MANAGE_ROLES";
    public const string ManagePermissions = "MANAGE_PERMISSIONS";
    public const string ManageOrganization = "MANAGE_ORGANIZATION";
    public const string ViewNotifications = "VIEW_NOTIFICATIONS";

    public static readonly string[] All =
    {
        ViewAsset, CreateAsset, EditAsset, DeleteAsset, ViewReport,
        ManageUsers, ManageRoles, ManagePermissions, ManageOrganization, ViewNotifications
    };
}

public static class RoleNames
{
    public const string AssetManager = "Asset Manager";
    public const string InventoryExecutive = "Inventory Executive";
}
