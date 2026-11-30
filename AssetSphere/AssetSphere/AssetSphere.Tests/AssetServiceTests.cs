using AssetSphere.Models;
using AssetSphere.Services.Implementations;
using AssetSphere.Services.Interfaces;
using AssetSphere.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AssetSphere.Tests;

public class AssetServiceTests
{
    private static (IAssetService service, AssetSphere.Data.ApplicationDbContext db, Category category, User activeUser, User inactiveUser) Build()
    {
        var db = TestDbFactory.Create();

        var role = new Role { Name = RoleNames.InventoryExecutive };
        db.Roles.Add(role);
        db.SaveChanges();

        var category = new Category { Name = "Laptop", IsActive = true };
        db.Categories.Add(category);

        var activeUser = new User { EmployeeId = "E1", FirstName = "A", LastName = "B", Email = "a@demo.com", Username = "activeuser", PasswordHash = "x", PasswordSalt = "y", RoleId = role.Id, IsActive = true };
        var inactiveUser = new User { EmployeeId = "E2", FirstName = "C", LastName = "D", Email = "c@demo.com", Username = "inactiveuser", PasswordHash = "x", PasswordSalt = "y", RoleId = role.Id, IsActive = false };
        db.Users.AddRange(activeUser, inactiveUser);
        db.SaveChanges();

        var auditService = new AuditService(db);
        var emailService = new NoOpEmailService();
        var notificationService = new NotificationService(db, emailService, NullLogger<NotificationService>.Instance);
        var assetService = new AssetService(db, auditService, notificationService);

        return (assetService, db, category, activeUser, inactiveUser);
    }

    private class NoOpEmailService : IEmailService
    {
        public Task<bool> SendEmailAsync(string toAddress, string subject, string body) => Task.FromResult(true);
    }

    [Fact]
    public async Task CreateAsset_DuplicateCode_Fails()
    {
        var (service, _, category, _, _) = Build();

        await service.CreateAsync(new Asset { AssetCode = "AST-001", AssetName = "Laptop 1", CategoryId = category.Id, Status = AssetStatus.Available }, "tester");
        var result = await service.CreateAsync(new Asset { AssetCode = "AST-001", AssetName = "Laptop 2", CategoryId = category.Id, Status = AssetStatus.Available }, "tester");

        Assert.False(result.Success);
        Assert.Contains("already exists", result.Error);
    }

    [Fact]
    public async Task CreateAsset_ValidData_Succeeds()
    {
        var (service, _, category, _, _) = Build();

        var result = await service.CreateAsync(new Asset { AssetCode = "AST-100", AssetName = "Laptop", CategoryId = category.Id, Status = AssetStatus.Available }, "tester");

        Assert.True(result.Success);
        Assert.NotNull(result.Asset);
    }

    [Fact]
    public async Task CreateAsset_AssignToInactiveUser_Fails()
    {
        var (service, _, category, _, inactiveUser) = Build();

        var result = await service.CreateAsync(new Asset
        {
            AssetCode = "AST-200", AssetName = "Laptop", CategoryId = category.Id,
            Status = AssetStatus.Assigned, AssignedToUserId = inactiveUser.Id
        }, "tester");

        Assert.False(result.Success);
    }

    [Fact]
    public async Task CreateAsset_AssignToActiveUser_Succeeds()
    {
        var (service, _, category, activeUser, _) = Build();

        var result = await service.CreateAsync(new Asset
        {
            AssetCode = "AST-300", AssetName = "Laptop", CategoryId = category.Id,
            Status = AssetStatus.Assigned, AssignedToUserId = activeUser.Id
        }, "tester");

        Assert.True(result.Success);
    }

    [Fact]
    public async Task DeleteAsset_UnknownId_ReturnsError()
    {
        var (service, _, _, _, _) = Build();
        var result = await service.DeleteAsync(9999, "tester");
        Assert.False(result.Success);
    }

    [Fact]
    public async Task UpdateAsset_ChangingToExistingCode_Fails()
    {
        var (service, _, category, _, _) = Build();

        var first = await service.CreateAsync(new Asset { AssetCode = "AST-A", AssetName = "A", CategoryId = category.Id, Status = AssetStatus.Available }, "tester");
        var second = await service.CreateAsync(new Asset { AssetCode = "AST-B", AssetName = "B", CategoryId = category.Id, Status = AssetStatus.Available }, "tester");

        second.Asset!.AssetCode = "AST-A"; // collide with the first asset's code
        var result = await service.UpdateAsync(second.Asset, "tester");

        Assert.False(result.Success);
    }
}
