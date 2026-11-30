namespace AssetSphere.ViewModels;

public class RolePermissionsViewModel
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public List<PermissionCheckbox> Permissions { get; set; } = new();
}

public class PermissionCheckbox
{
    public int PermissionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsChecked { get; set; }
}
