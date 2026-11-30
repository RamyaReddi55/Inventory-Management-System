using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public class UserSearchFilter
{
    public string? Keyword { get; set; }
    public int? RoleId { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public interface IUserService
{
    Task<PagedResult<User>> SearchAsync(UserSearchFilter filter);
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string username);
    Task<(bool Success, string? Error, User? User)> CreateAsync(User user, string plainPassword);
    Task<(bool Success, string? Error)> UpdateAsync(User user);
    Task<(bool Success, string? Error)> SetActiveStatusAsync(int userId, bool isActive);
    Task<(bool Success, string? Error)> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<(bool Success, string? Error)> UpdateOwnProfileAsync(int userId, string firstName, string lastName, string email, string? mobile);
    Task<bool> UsernameExistsAsync(string username, int? excludeId = null);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
}
