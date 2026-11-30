using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly IAuthService _authService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IAuthService authService, ILogger<AccountController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (Request.Cookies.ContainsKey("access_token"))
            return RedirectToAction("Index", "Dashboard");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, error, user, token, expiry) = await _authService.LoginAsync(model.UsernameOrEmail, model.Password);

        if (!success || user is null || token is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Invalid username or password.");
            return View(model);
        }

        Response.Cookies.Append("access_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Strict,
            Expires = expiry
        });

        _logger.LogInformation("User {Username} logged in.", user.Username);

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        // Stateless JWT: "invalidation" is achieved by discarding the client-held token.
        // The token itself remains valid server-side until its (short) expiry elapses;
        // for stricter logout semantics a server-side token blacklist/refresh-token store
        // could be added, but is out of scope for this academic build.
        Response.Cookies.Delete("access_token");
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
