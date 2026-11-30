using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public interface IAuthService
{
    Task<(bool Success, string? Error, User? User, string? Token, DateTime? Expiry)> LoginAsync(string usernameOrEmail, string password);
}
