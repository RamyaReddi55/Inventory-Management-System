using AssetSphere.Authorization;
using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

[HasPermission("MANAGE_ROLES")]
public class RolesController : BaseController
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _roleService.GetAllRolesAsync());
    }

    [HasPermission("MANAGE_PERMISSIONS")]
    public async Task<IActionResult> Permissions(int roleId)
    {
        var roles = await _roleService.GetAllRolesAsync();

        var role = roles.FirstOrDefault(r => r.Id == roleId);

        if (role is null)
            return NotFound();

        var allPermissions = await _roleService.GetAllPermissionsAsync();

        var assigned = await _roleService.GetPermissionsForRoleAsync(roleId);

        var vm = new RolePermissionsViewModel
        {
            RoleId = role.Id,
            RoleName = role.Name,
            Permissions = allPermissions.Select(p => new PermissionCheckbox
            {
                PermissionId = p.Id,
                Name = p.Name,
                Description = p.Description,
                IsChecked = assigned.Contains(p.Name)
            }).ToList()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission("MANAGE_PERMISSIONS")]
    public async Task<IActionResult> Permissions(
        int roleId,
        List<int> selectedPermissionIds)
    {
        var (success, error) =
            await _roleService.UpdateRolePermissionsAsync(
                roleId,
                selectedPermissionIds ?? new List<int>());

        TempData[success ? "ToastSuccess" : "ToastError"] =
            success
                ? "Permissions updated successfully."
                : error;

        return RedirectToAction(nameof(Permissions), new { roleId });
    }
}