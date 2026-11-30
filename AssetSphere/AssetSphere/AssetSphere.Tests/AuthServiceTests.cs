using AssetSphere.Helpers;
using AssetSphere.Models;
using AssetSphere.Services.Implementations;
using AssetSphere.Services.Interfaces;
using AssetSphere.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AssetSphere.Tests;

public class AuthServiceTests
{
    private static (IAuthService authService, AssetSphere.Data.ApplicationDbContext db) Build()
    {
        var db = TestDbFactory.Create();

        var role = new Role { Name = RoleNames.InventoryExecutive };
        db.Roles.Add(role);
        db.SaveChanges();

        var (hash, salt) = PasswordHasher.HashPassword("Valid@Pass1");
        db.Users.Add(new User
        {
            EmployeeId = "EMP-1", FirstName = "Test", LastName = "User", Email = "test@demo.com",
            Username = "testuser", PasswordHash = hash, PasswordSalt = salt, RoleId = role.Id, IsActive = true
        });
        db.Users.Add(new User
        {
            EmployeeId = "EMP-2", FirstName = "Inactive", LastName = "User", Email = "inactive@demo.com",
            Username = "inactiveuser", PasswordHash = hash, PasswordSalt = salt, RoleId = role.Id, IsActive = false
        });
        db.SaveChanges();

        var userService = new UserService(db, new AuditService(db));
        var roleService = new RoleService(db, new AuditService(db));
        var jwtConfig = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "unit-test-signing-key-must-be-at-least-32-characters-long",
            ["Jwt:Issuer"] = "AssetSphereTests",
            ["Jwt:Audience"] = "AssetSphereTests",
            ["Jwt:AccessTokenMinutes"] = "30"
        };
        var config = new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddInMemoryCollection(jwtConfig).Build();
        var jwtService = new JwtService(config);
        var auditService = new AuditService(db);

        var authService = new AuthService(userService, roleService, jwtService, auditService, NullLogger<AuthService>.Instance);
        return (authService, db);
    }

    [Fact]
    public async Task Login_ValidCredentials_Succeeds()
    {
        var (authService, _) = Build();
        var result = await authService.LoginAsync("testuser", "Valid@Pass1");
        Assert.True(result.Success);
        Assert.NotNull(result.Token);
    }

    [Fact]
    public async Task Login_InvalidPassword_Fails()
    {
        var (authService, _) = Build();
        var result = await authService.LoginAsync("testuser", "WrongPassword");
        Assert.False(result.Success);
    }

    [Fact]
    public async Task Login_DeactivatedUser_Fails()
    {
        var (authService, _) = Build();
        var result = await authService.LoginAsync("inactiveuser", "Valid@Pass1");
        Assert.False(result.Success);
        Assert.Contains("deactivated", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_UnknownUser_Fails()
    {
        var (authService, _) = Build();
        var result = await authService.LoginAsync("nobody", "Valid@Pass1");
        Assert.False(result.Success);
    }
}
