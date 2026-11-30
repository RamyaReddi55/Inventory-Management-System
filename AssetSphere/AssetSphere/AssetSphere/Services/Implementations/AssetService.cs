using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Services.Implementations;

public class AssetService : IAssetService
{
    private readonly ApplicationDbContext _db;
    private readonly IAuditService _auditService;
    private readonly INotificationService _notificationService;

    public AssetService(ApplicationDbContext db, IAuditService auditService, INotificationService notificationService)
    {
        _db = db;
        _auditService = auditService;
        _notificationService = notificationService;
    }

    public async Task<PagedResult<Asset>> SearchAsync(AssetSearchFilter filter)
    {
        var query = _db.Assets
            .Include(a => a.Category)
            .Include(a => a.AssignedToUser)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var kw = filter.Keyword.Trim().ToLower();
            query = query.Where(a =>
                a.AssetCode.ToLower().Contains(kw) ||
                a.AssetName.ToLower().Contains(kw) ||
                (a.SerialNumber != null && a.SerialNumber.ToLower().Contains(kw)) ||
                a.Category.Name.ToLower().Contains(kw) ||
                (a.Location != null && a.Location.ToLower().Contains(kw)) ||
                (a.AssignedToUser != null && (a.AssignedToUser.FirstName + " " + a.AssignedToUser.LastName).ToLower().Contains(kw)));
        }

        if (filter.CategoryId.HasValue) query = query.Where(a => a.CategoryId == filter.CategoryId);
        if (filter.Status.HasValue) query = query.Where(a => a.Status == filter.Status);
        if (!string.IsNullOrWhiteSpace(filter.Location)) query = query.Where(a => a.Location == filter.Location);
        if (!string.IsNullOrWhiteSpace(filter.Department)) query = query.Where(a => a.Department == filter.Department);
        if (filter.AssignedToUserId.HasValue) query = query.Where(a => a.AssignedToUserId == filter.AssignedToUserId);
        if (filter.FromDate.HasValue) query = query.Where(a => a.CreatedDate >= filter.FromDate);
        if (filter.ToDate.HasValue) query = query.Where(a => a.CreatedDate <= filter.ToDate);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.UpdatedDate ?? a.CreatedDate)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Asset> { Items = items, TotalCount = totalCount, Page = filter.Page, PageSize = filter.PageSize };
    }

    public async Task<Asset?> GetByIdAsync(int id) =>
        await _db.Assets.Include(a => a.Category).Include(a => a.AssignedToUser)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<bool> AssetCodeExistsAsync(string code, int? excludeId = null) =>
        await _db.Assets.AnyAsync(a => a.AssetCode == code && (!excludeId.HasValue || a.Id != excludeId));

    public async Task<(bool Success, string? Error, Asset? Asset)> CreateAsync(Asset asset, string performedBy)
    {
        if (await AssetCodeExistsAsync(asset.AssetCode))
            return (false, "An asset with this Asset Code already exists.", null);

        if (asset.AssignedToUserId.HasValue)
        {
            var assignedUser = await _db.Users.FindAsync(asset.AssignedToUserId.Value);
            if (assignedUser is null || !assignedUser.IsActive)
                return (false, "Cannot assign this asset to an inactive or unknown user.", null); // BR-008
        }

        asset.CreatedBy = performedBy;
        asset.CreatedDate = DateTime.UtcNow;

        _db.Assets.Add(asset);
        await _db.SaveChangesAsync();

        await _auditService.LogAsync("Asset Created", "Asset", asset.Id, performedBy,
            $"Created asset {asset.AssetCode} - {asset.AssetName}");

        var full = await GetByIdAsync(asset.Id) ?? asset;
        await _notificationService.NotifyAssetEventAsync(NotificationType.AssetCreated, full, performedBy, performedBy);

        return (true, null, full);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(Asset asset, string performedBy)
    {
        var existing = await _db.Assets.FindAsync(asset.Id);
        if (existing is null) return (false, "Asset not found.");

        if (await AssetCodeExistsAsync(asset.AssetCode, asset.Id))
            return (false, "An asset with this Asset Code already exists.");

        if (asset.AssignedToUserId.HasValue)
        {
            var assignedUser = await _db.Users.FindAsync(asset.AssignedToUserId.Value);
            if (assignedUser is null || !assignedUser.IsActive)
                return (false, "Cannot assign this asset to an inactive or unknown user.");
        }

        existing.AssetCode = asset.AssetCode;
        existing.AssetName = asset.AssetName;
        existing.CategoryId = asset.CategoryId;
        existing.Description = asset.Description;
        existing.SerialNumber = asset.SerialNumber;
        existing.PurchaseDate = asset.PurchaseDate;
        existing.PurchaseCost = asset.PurchaseCost;
        existing.Location = asset.Location;
        existing.Department = asset.Department;
        existing.AssignedToUserId = asset.AssignedToUserId;
        existing.Status = asset.Status;
        existing.UpdatedBy = performedBy;
        existing.UpdatedDate = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _auditService.LogAsync("Asset Updated", "Asset", existing.Id, performedBy,
            $"Updated asset {existing.AssetCode} - {existing.AssetName}");

        var full = await GetByIdAsync(existing.Id) ?? existing;
        await _notificationService.NotifyAssetEventAsync(NotificationType.AssetUpdated, full, performedBy, performedBy);

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id, string performedBy)
    {
        var existing = await GetByIdAsync(id);
        if (existing is null) return (false, "Asset not found.");

        var snapshotCode = existing.AssetCode;
        var snapshotName = existing.AssetName;

        _db.Assets.Remove(existing);
        await _db.SaveChangesAsync();

        await _auditService.LogAsync("Asset Deleted", "Asset", id, performedBy,
            $"Deleted asset {snapshotCode} - {snapshotName}");

        // Build a lightweight detached asset for the notification message since the row is gone.
        var deletedSnapshot = new Asset { Id = id, AssetCode = snapshotCode, AssetName = snapshotName };
        await _notificationService.NotifyAssetEventAsync(NotificationType.AssetDeleted, deletedSnapshot, performedBy, performedBy);

        return (true, null);
    }
}
