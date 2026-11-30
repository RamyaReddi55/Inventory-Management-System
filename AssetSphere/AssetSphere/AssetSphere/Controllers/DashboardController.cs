using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Controllers;

public class DashboardController : BaseController
{
    private readonly ApplicationDbContext _db;
    private readonly IAuditService _auditService;
    private readonly INotificationService _notificationService;

    public DashboardController(ApplicationDbContext db, IAuditService auditService, INotificationService notificationService)
    {
        _db = db;
        _auditService = auditService;
        _notificationService = notificationService;
    }

    public async Task<IActionResult> Index()
    {
        var assets = _db.Assets.Include(a => a.Category).AsQueryable();

        var vm = new DashboardViewModel
        {
            TotalAssets = await assets.CountAsync(),
            AvailableAssets = await assets.CountAsync(a => a.Status == AssetStatus.Available),
            AssignedAssets = await assets.CountAsync(a => a.Status == AssetStatus.Assigned),
            UnderMaintenanceAssets = await assets.CountAsync(a => a.Status == AssetStatus.UnderMaintenance),
            DamagedAssets = await assets.CountAsync(a => a.Status == AssetStatus.Damaged),
            RetiredAssets = await assets.CountAsync(a => a.Status == AssetStatus.Retired),
            LostAssets = await assets.CountAsync(a => a.Status == AssetStatus.Lost),
            CategoryCount = await _db.Categories.CountAsync(c => c.IsActive),
            UnreadNotificationCount = await _notificationService.GetUnreadCountAsync(CurrentUserId),

            RecentAssets = await assets.OrderByDescending(a => a.UpdatedDate ?? a.CreatedDate).Take(5).ToListAsync(),
            RecentActivities = await _auditService.GetRecentAsync(8),

            AssetsByCategory = await assets.GroupBy(a => a.Category.Name)
                .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count),

            AssetsByStatus = await assets.GroupBy(a => a.Status.ToString())
                .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count),

            AssetsByLocation = await assets.GroupBy(a => a.Location ?? "Unspecified")
                .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count),

            AssetsByDepartment = await assets.GroupBy(a => a.Department ?? "Unassigned")
                .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count),
        };

        return View(vm);
    }
}
