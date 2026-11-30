using AssetSphere.Data;
using AssetSphere.Helpers;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Services.Implementations;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _db;
    private readonly IAuditService _auditService;

    public UserService(ApplicationDbContext db, IAuditService auditService)
    {
        _db = db;
        _auditService = auditService;
    }

    public async Task<PagedResult<User>> SearchAsync(UserSearchFilter filter)
    {
        var query = _db.Users.Include(u => u.Role).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var kw = filter.Keyword.Trim().ToLower();
            query = query.Where(u =>
                u.FirstName.ToLower().Contains(kw) ||
                u.LastName.ToLower().Contains(kw) ||
                u.Username.ToLower().Contains(kw) ||
                u.Email.ToLower().Contains(kw) ||
                u.EmployeeId.ToLower().Contains(kw));
        }

        if (filter.RoleId.HasValue) query = query.Where(u => u.RoleId == filter.RoleId);
        if (filter.IsActive.HasValue) query = query.Where(u => u.IsActive == filter.IsActive);

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(u => u.FirstName)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<User> { Items = items, TotalCount = totalCount, Page = filter.Page, PageSize = filter.PageSize };
    }

    public async Task<User?> GetByIdAsync(int id) =>
        await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User?> GetByUsernameAsync(string username) =>
        await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u =>
            u.Username == username || u.Email == username);

    public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null) =>
        await _db.Users.AnyAsync(u => u.Username == username && (!excludeId.HasValue || u.Id != excludeId));

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null) =>
        await _db.Users.AnyAsync(u => u.Email == email && (!excludeId.HasValue || u.Id != excludeId));

    public async Task<(bool Success, string? Error, User? User)> CreateAsync(User user, string plainPassword)
    {
        if (await UsernameExistsAsync(user.Username)) return (false, "Username is already taken.", null);
        if (await EmailExistsAsync(user.Email)) return (false, "Email is already registered.", null);
        if (!PasswordHasher.IsPolicyCompliant(plainPassword, out var pwdError)) return (false, pwdError, null);

        var (hash, salt) = PasswordHasher.HashPassword(plainPassword);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        user.CreatedDate = DateTime.UtcNow;
        user.IsActive = true;

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await _auditService.LogAsync("User Created", "User", user.Id, "system", $"Created user {user.Username}");

        return (true, null, await GetByIdAsync(user.Id));
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(User user)
    {
        var existing = await _db.Users.FindAsync(user.Id);
        if (existing is null) return (false, "User not found.");

        if (await UsernameExistsAsync(user.Username, user.Id)) return (false, "Username is already taken.");
        if (await EmailExistsAsync(user.Email, user.Id)) return (false, "Email is already registered.");

        existing.EmployeeId = user.EmployeeId;
        existing.FirstName = user.FirstName;
        existing.LastName = user.LastName;
        existing.Email = user.Email;
        existing.MobileNumber = user.MobileNumber;
        existing.Username = user.Username;
        existing.Department = user.Department;
        existing.RoleId = user.RoleId; // Only an Asset Manager screen can reach this path - users can't self-edit their role (FR 7.8).
        existing.UpdatedDate = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> SetActiveStatusAsync(int userId, bool isActive)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null) return (false, "User not found.");

        user.IsActive = isActive;
        user.UpdatedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _auditService.LogAsync(isActive ? "User Activated" : "User Deactivated", "User", userId, "system");
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null) return (false, "User not found.");

        if (!PasswordHasher.VerifyPassword(currentPassword, user.PasswordHash, user.PasswordSalt))
            return (false, "Current password is incorrect.");

        if (!PasswordHasher.IsPolicyCompliant(newPassword, out var pwdError))
            return (false, pwdError);

        var (hash, salt) = PasswordHasher.HashPassword(newPassword);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        user.UpdatedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _auditService.LogAsync("Password Changed", "User", userId, user.Username);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateOwnProfileAsync(int userId, string firstName, string lastName, string email, string? mobile)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null) return (false, "User not found.");

        if (await EmailExistsAsync(email, userId)) return (false, "Email is already registered.");

        user.FirstName = firstName;
        user.LastName = lastName;
        user.Email = email;
        user.MobileNumber = mobile;
        user.UpdatedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, null);
    }
}
