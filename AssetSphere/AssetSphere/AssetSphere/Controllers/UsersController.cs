using AssetSphere.Authorization;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

[HasPermission(Permissions.ManageUsers)] // Inventory Executives must not reach any action here (SRS section 3/6).
public class UsersController : BaseController
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;

    public UsersController(IUserService userService, IRoleService roleService)
    {
        _userService = userService;
        _roleService = roleService;
    }

    public async Task<IActionResult> Index(string? keyword, int? roleId, bool? isActive, int page = 1)
    {
        var filter = new UserSearchFilter { Keyword = keyword, RoleId = roleId, IsActive = isActive, Page = page < 1 ? 1 : page, PageSize = 10 };
        var result = await _userService.SearchAsync(filter);

        var vm = new UserListViewModel
        {
            Keyword = keyword,
            RoleId = roleId,
            IsActive = isActive,
            Users = result.Items,
            Roles = await _roleService.GetAllRolesAsync(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user is null) return NotFound();
        return View(user);
    }

    public async Task<IActionResult> Create() => View(new UserFormViewModel
    {
        Roles = await _roleService.GetAllRolesAsync(),
        IsEditMode = false
    });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
            ModelState.AddModelError(nameof(model.Password), "Password is required for a new user.");

        if (!ModelState.IsValid)
        {
            model.Roles = await _roleService.GetAllRolesAsync();
            return View(model);
        }

        var user = new User
        {
            EmployeeId = model.EmployeeId.Trim(),
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Email = model.Email.Trim(),
            MobileNumber = model.MobileNumber,
            Username = model.Username.Trim(),
            Department = model.Department,
            RoleId = model.RoleId
        };

        var (success, error, _) = await _userService.CreateAsync(user, model.Password!);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            model.Roles = await _roleService.GetAllRolesAsync();
            return View(model);
        }

        TempData["ToastSuccess"] = "User created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user is null) return NotFound();

        return View(new UserFormViewModel
        {
            Id = user.Id,
            EmployeeId = user.EmployeeId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            MobileNumber = user.MobileNumber,
            Username = user.Username,
            Department = user.Department,
            RoleId = user.RoleId,
            IsActive = user.IsActive,
            IsEditMode = true,
            Roles = await _roleService.GetAllRolesAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        ModelState.Remove(nameof(model.Password)); // Password not edited from this screen.

        if (!ModelState.IsValid)
        {
            model.Roles = await _roleService.GetAllRolesAsync();
            return View(model);
        }

        var (success, error) = await _userService.UpdateAsync(new User
        {
            Id = model.Id,
            EmployeeId = model.EmployeeId.Trim(),
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Email = model.Email.Trim(),
            MobileNumber = model.MobileNumber,
            Username = model.Username.Trim(),
            Department = model.Department,
            RoleId = model.RoleId
        });

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            model.Roles = await _roleService.GetAllRolesAsync();
            return View(model);
        }

        TempData["ToastSuccess"] = "User updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id, bool activate)
    {
        var (success, error) = await _userService.SetActiveStatusAsync(id, activate);
        TempData[success ? "ToastSuccess" : "ToastError"] = success
            ? (activate ? "User activated." : "User deactivated.")
            : error;
        return RedirectToAction(nameof(Index));
    }
}
