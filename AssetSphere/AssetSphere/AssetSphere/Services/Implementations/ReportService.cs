using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Services.Implementations;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _db;
    public ReportService(ApplicationDbContext db) => _db = db;

    private IQueryable<Asset> BaseFilteredQuery(ReportFilter filter)
    {
        var query = _db.Assets.Include(a => a.Category).Include(a => a.AssignedToUser).AsQueryable();

        if (filter.FromDate.HasValue) query = query.Where(a => a.CreatedDate >= filter.FromDate);
        if (filter.ToDate.HasValue) query = query.Where(a => a.CreatedDate <= filter.ToDate);
        if (filter.CategoryId.HasValue) query = query.Where(a => a.CategoryId == filter.CategoryId);
        if (filter.Status.HasValue) query = query.Where(a => a.Status == filter.Status);
        if (!string.IsNullOrWhiteSpace(filter.Location)) query = query.Where(a => a.Location == filter.Location);
        if (!string.IsNullOrWhiteSpace(filter.Department)) query = query.Where(a => a.Department == filter.Department);
        if (filter.AssignedToUserId.HasValue) query = query.Where(a => a.AssignedToUserId == filter.AssignedToUserId);

        return query;
    }

    public async Task<List<Asset>> GetInventoryRegisterAsync(ReportFilter filter) =>
        await BaseFilteredQuery(filter).OrderBy(a => a.AssetCode).ToListAsync();

    public async Task<Dictionary<AssetStatus, int>> GetAssetStatusReportAsync(ReportFilter filter) =>
        await BaseFilteredQuery(filter)
            .GroupBy(a => a.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

    public async Task<Dictionary<string, int>> GetCategoryReportAsync(ReportFilter filter) =>
        await BaseFilteredQuery(filter)
            .GroupBy(a => a.Category.Name)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

    public async Task<Dictionary<string, int>> GetLocationReportAsync(ReportFilter filter) =>
        await BaseFilteredQuery(filter)
            .GroupBy(a => a.Location ?? "Unspecified")
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

    public async Task<Dictionary<string, int>> GetDepartmentReportAsync(ReportFilter filter) =>
        await BaseFilteredQuery(filter)
            .GroupBy(a => a.Department ?? "Unassigned")
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

    public async Task<List<AuditLog>> GetActivityReportAsync(ReportFilter filter)
    {
        var query = _db.AuditLogs.Where(a => a.EntityName == "Asset").AsQueryable();
        if (filter.FromDate.HasValue) query = query.Where(a => a.CreatedDate >= filter.FromDate);
        if (filter.ToDate.HasValue) query = query.Where(a => a.CreatedDate <= filter.ToDate);
        return await query.OrderByDescending(a => a.CreatedDate).ToListAsync();
    }
}
