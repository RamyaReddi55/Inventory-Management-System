using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

public class ProfileController : BaseController
{
    private readonly IUserService _userService;
    public ProfileController(IUserService userService) => _userService = userService;

    public async Task<IActionResult> Index()
    {
        var user = await _userService.GetByIdAsync(CurrentUserId);
        if (user is null) return NotFound();

        return View(new ProfileViewModel
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            MobileNumber = user.MobileNumber,
            Username = user.Username,
            RoleName = user.Role.Name,
            EmployeeId = user.EmployeeId,
            Department = user.Department,
            CreatedDate = user.CreatedDate
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, error) = await _userService.UpdateOwnProfileAsync(
            CurrentUserId, model.FirstName.Trim(), model.LastName.Trim(), model.Email.Trim(), model.MobileNumber);

        TempData[success ? "ToastSuccess" : "ToastError"] = success ? "Profile updated successfully." : error;
        return RedirectToAction(nameof(Index));
    }

    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, error) = await _userService.ChangePasswordAsync(CurrentUserId, model.CurrentPassword, model.NewPassword);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }

        TempData["ToastSuccess"] = "Password changed successfully.";
        return RedirectToAction(nameof(Index));
    }
}
