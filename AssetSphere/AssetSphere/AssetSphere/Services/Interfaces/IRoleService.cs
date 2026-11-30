using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public interface IRoleService
{
    Task<List<Role>> GetAllRolesAsync();
    Task<List<Permission>> GetAllPermissionsAsync();
    Task<List<string>> GetPermissionsForRoleAsync(int roleId);
    Task<(bool Success, string? Error)> UpdateRolePermissionsAsync(int roleId, List<int> permissionIds);
}
