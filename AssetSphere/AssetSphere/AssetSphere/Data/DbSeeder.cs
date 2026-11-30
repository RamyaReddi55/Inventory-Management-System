using AssetSphere.Helpers;
using AssetSphere.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Data;

/// <summary>Seeds roles, permissions, demo users, categories and sample assets (SRS section 20/27).</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, IConfiguration config, ILogger logger)
    {
        // No pre-generated EF Core migrations ship with this project (the build environment that produced
        // this source tree had no network access to restore EF tooling). EnsureCreated builds the schema
        // directly from the model on first run. Once you have the SDK locally, switch to
        // `dotnet ef migrations add InitialCreate` + db.Database.MigrateAsync() for a production workflow -
        // see README "Switching to migrations".
        await db.Database.EnsureCreatedAsync();

        // ---- Permissions ----
        foreach (var name in Permissions.All)
        {
            if (!await db.Permissions.AnyAsync(p => p.Name == name))
            {
                db.Permissions.Add(new Permission { Name = name, Description = DescribePermission(name) });
            }
        }
        await db.SaveChangesAsync();

        // ---- Roles ----
        var managerRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.AssetManager);
        if (managerRole is null)
        {
            managerRole = new Role { Name = RoleNames.AssetManager, Description = "Primary administrative user with full access." };
            db.Roles.Add(managerRole);
            await db.SaveChangesAsync();
        }

        var executiveRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.InventoryExecutive);
        if (executiveRole is null)
        {
            executiveRole = new Role { Name = RoleNames.InventoryExecutive, Description = "Handles day-to-day inventory operations." };
            db.Roles.Add(executiveRole);
            await db.SaveChangesAsync();
        }

        // ---- Role -> Permission mapping ----
        var allPermissions = await db.Permissions.ToListAsync();

        await AssignPermissions(db, managerRole.Id, allPermissions.Select(p => p.Id)); // Manager: everything

        var executivePermissionNames = new[]
        {
            Permissions.ViewAsset, Permissions.CreateAsset, Permissions.EditAsset,
            Permissions.DeleteAsset, Permissions.ViewReport, Permissions.ViewNotifications
        };
        await AssignPermissions(db, executiveRole.Id,
            allPermissions.Where(p => executivePermissionNames.Contains(p.Name)).Select(p => p.Id));

        // ---- Users ----
        var adminPassword = config["SeedData:AdminPassword"] ?? "Admin@123";
        var adminUsername = config["SeedData:AdminUsername"] ?? "admin";
        var adminEmail = config["SeedData:AdminEmail"] ?? "admin@demo.com";
        var execPassword = config["SeedData:ExecutivePassword"] ?? "Exec@123";

        var adminUser = await EnsureUser(db, adminEmail, adminUsername, "Reddi", "Ramya",
            "EMP-0001", managerRole.Id, adminPassword);
        var execUser = await EnsureUser(db, "inventory@demo.com", "inventory", "Inventory", "Executive",
            "EMP-0002", executiveRole.Id, execPassword);

        // ---- Organisation ----
        if (!await db.Organisations.AnyAsync())
        {
            db.Organisations.Add(new Organisation
            {
                OrganisationName = "AssetSphere Demo Organisation",
                OrganisationCode = "ASD-001",
                Address = "123 Corporate Avenue",
                City = "Bengaluru",
                State = "Karnataka",
                Country = "India",
                PostalCode = "560001",
                Phone = "+91-80-0000-0000",
                Email = "contact@assetsphere.local",
                Website = "https://www.assetsphere.local",
                UpdatedBy = "system",
                UpdatedDate = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        // ---- Categories ----
        string[] categoryNames = { "Laptop", "Desktop", "Printer", "Monitor", "Networking", "Furniture", "Mobile", "Other" };
        foreach (var name in categoryNames)
        {
            if (!await db.Categories.AnyAsync(c => c.Name == name))
            {
                db.Categories.Add(new Category { Name = name, Description = $"{name} assets", IsActive = true });
            }
        }
        await db.SaveChangesAsync();

        // ---- Sample assets ----
        if (!await db.Assets.AnyAsync())
        {
            var categories = await db.Categories.ToListAsync();
            var locations = new[] { "Head Office - Floor 1", "Head Office - Floor 2", "Branch Office - Mumbai", "Warehouse - Chennai" };
            var departments = new[] { "IT", "Finance", "HR", "Operations", "Sales" };
            var statuses = Enum.GetValues<AssetStatus>();
            var rnd = new Random(42);

            var assets = new List<Asset>();
            for (int i = 1; i <= 35; i++)
            {
                var category = categories[rnd.Next(categories.Count)];
                var status = statuses[rnd.Next(statuses.Length)];
                bool assignToAdmin = status == AssetStatus.Assigned && i % 2 == 0;

                assets.Add(new Asset
                {
                    AssetCode = $"AST-{i:D5}",
                    AssetName = $"{category.Name} Unit {i}",
                    CategoryId = category.Id,
                    Description = $"Sample seeded {category.Name.ToLower()} asset #{i}",
                    SerialNumber = $"SN-{1000 + i}",
                    PurchaseDate = DateTime.UtcNow.AddDays(-rnd.Next(30, 900)),
                    PurchaseCost = Math.Round((decimal)(rnd.NextDouble() * 90000 + 5000), 2),
                    Location = locations[rnd.Next(locations.Length)],
                    Department = departments[rnd.Next(departments.Length)],
                    AssignedToUserId = assignToAdmin ? adminUser.Id : (status == AssetStatus.Assigned ? execUser.Id : null),
                    Status = status,
                    CreatedBy = "system",
                    CreatedDate = DateTime.UtcNow.AddDays(-rnd.Next(1, 60))
                });
            }
            db.Assets.AddRange(assets);
            await db.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} sample assets.", assets.Count);
        }

        logger.LogInformation("Database seed complete.");
    }

    private static async Task AssignPermissions(ApplicationDbContext db, int roleId, IEnumerable<int> permissionIds)
    {
        foreach (var permissionId in permissionIds)
        {
            bool exists = await db.RolePermissions.AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
            if (!exists)
            {
                db.RolePermissions.Add(new RolePermission { RoleId = roleId, PermissionId = permissionId });
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task<User> EnsureUser(ApplicationDbContext db, string email, string username,
        string firstName, string lastName, string employeeId, int roleId, string password)
    {
        var existing = await db.Users.FirstOrDefaultAsync(u =>
            u.EmployeeId == employeeId ||
            u.Username == username ||
            u.Email == email ||
            (u.RoleId == roleId && u.FirstName == "Ravada" && u.LastName == "Rupalatha"));
        if (existing is not null)
        {
            var changed = false;
            if (existing.Email != email)
            {
                existing.Email = email;
                changed = true;
            }
            if (existing.Username != username)
            {
                existing.Username = username;
                changed = true;
            }
            if (existing.FirstName != firstName)
            {
                existing.FirstName = firstName;
                changed = true;
            }
            if (existing.LastName != lastName)
            {
                existing.LastName = lastName;
                changed = true;
            }
            if (!PasswordHasher.VerifyPassword(password, existing.PasswordHash, existing.PasswordSalt))
            {
                var (updatedHash, updatedSalt) = PasswordHasher.HashPassword(password);
                existing.PasswordHash = updatedHash;
                existing.PasswordSalt = updatedSalt;
                changed = true;
            }
            if (changed)
            {
                await db.SaveChangesAsync();
            }
            return existing;
        }

        var (hash, salt) = PasswordHasher.HashPassword(password);
        var user = new User
        {
            EmployeeId = employeeId,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Username = username,
            PasswordHash = hash,
            PasswordSalt = salt,
            RoleId = roleId,
            Department = "Administration",
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    private static string DescribePermission(string name) => name switch
    {
        Permissions.ViewAsset => "View inventory/asset records",
        Permissions.CreateAsset => "Create new inventory/asset records",
        Permissions.EditAsset => "Edit existing inventory/asset records",
        Permissions.DeleteAsset => "Delete inventory/asset records",
        Permissions.ViewReport => "View inventory reports",
        Permissions.ManageUsers => "Create, edit, activate and deactivate users",
        Permissions.ManageRoles => "Manage roles",
        Permissions.ManagePermissions => "Manage role-permission assignments",
        Permissions.ManageOrganization => "Manage organisation profile",
        Permissions.ViewNotifications => "View in-app notifications",
        _ => name
    };
}
