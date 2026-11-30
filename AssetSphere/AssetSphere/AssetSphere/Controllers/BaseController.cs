using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

public abstract class BaseController : Controller
{
    protected int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    protected string CurrentUsername => User.FindFirstValue(ClaimTypes.Name) ?? "unknown";

    protected string CurrentUserFullName => User.FindFirstValue("fullName") ?? CurrentUsername;

    protected string CurrentUserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
}
