using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Services.Implementations;

public class RoleService : IRoleService
{
    private readonly ApplicationDbContext _db;
    private readonly IAuditService _auditService;

    public RoleService(ApplicationDbContext db, IAuditService auditService)
    {
        _db = db;
        _auditService = auditService;
    }

    public async Task<List<Role>> GetAllRolesAsync() => await _db.Roles.OrderBy(r => r.Name).ToListAsync();

    public async Task<List<Permission>> GetAllPermissionsAsync() => await _db.Permissions.OrderBy(p => p.Name).ToListAsync();

    public async Task<List<string>> GetPermissionsForRoleAsync(int roleId) =>
        await _db.RolePermissions.Where(rp => rp.RoleId == roleId)
            .Include(rp => rp.Permission)
            .Select(rp => rp.Permission.Name)
            .ToListAsync();

    public async Task<(bool Success, string? Error)> UpdateRolePermissionsAsync(int roleId, List<int> permissionIds)
    {
        var role = await _db.Roles.FindAsync(roleId);
        if (role is null) return (false, "Role not found.");

        var existing = await _db.RolePermissions.Where(rp => rp.RoleId == roleId).ToListAsync();
        _db.RolePermissions.RemoveRange(existing);

        foreach (var permissionId in permissionIds.Distinct())
        {
            _db.RolePermissions.Add(new RolePermission { RoleId = roleId, PermissionId = permissionId });
        }

        await _db.SaveChangesAsync();
        await _auditService.LogAsync("Permissions Updated", "Role", roleId, "system", $"Updated permission set for role {role.Name}");
        return (true, null);
    }
}
