using AssetSphere.Helpers;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;

namespace AssetSphere.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;
    private readonly IJwtService _jwtService;
    private readonly IAuditService _auditService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserService userService, IRoleService roleService, IJwtService jwtService,
        IAuditService auditService, ILogger<AuthService> logger)
    {
        _userService = userService;
        _roleService = roleService;
        _jwtService = jwtService;
        _auditService = auditService;
        _logger = logger;
    }

    public async Task<(bool Success, string? Error, User? User, string? Token, DateTime? Expiry)> LoginAsync(string usernameOrEmail, string password)
    {
        var user = await _userService.GetByUsernameAsync(usernameOrEmail);

        if (user is null)
        {
            _logger.LogWarning("Login failed: unknown user {User}", usernameOrEmail);
            return (false, "Invalid username or password.", null, null, null); // FR-AUTH-002
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login blocked: deactivated user {User}", usernameOrEmail);
            return (false, "This account has been deactivated. Please contact your administrator.", null, null, null); // BR-007
        }

        if (!PasswordHasher.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
        {
            _logger.LogWarning("Login failed: bad password for {User}", usernameOrEmail);
            return (false, "Invalid username or password.", null, null, null);
        }

        var permissions = await _roleService.GetPermissionsForRoleAsync(user.RoleId);
        var token = _jwtService.GenerateToken(user, permissions);
        var expiry = _jwtService.GetExpiry();

        await _auditService.LogAsync("User Login", "User", user.Id, user.Username);

        return (true, null, user, token, expiry);
    }
}
