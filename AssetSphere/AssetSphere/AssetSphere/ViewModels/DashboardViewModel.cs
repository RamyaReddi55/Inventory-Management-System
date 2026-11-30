using AssetSphere.Models;

namespace AssetSphere.ViewModels;

public class DashboardViewModel
{
    public int TotalAssets { get; set; }
    public int AvailableAssets { get; set; }
    public int AssignedAssets { get; set; }
    public int UnderMaintenanceAssets { get; set; }
    public int DamagedAssets { get; set; }
    public int RetiredAssets { get; set; }
    public int LostAssets { get; set; }
    public int CategoryCount { get; set; }
    public int UnreadNotificationCount { get; set; }

    public List<Asset> RecentAssets { get; set; } = new();
    public List<AuditLog> RecentActivities { get; set; } = new();

    public Dictionary<string, int> AssetsByCategory { get; set; } = new();
    public Dictionary<string, int> AssetsByStatus { get; set; } = new();
    public Dictionary<string, int> AssetsByLocation { get; set; } = new();
    public Dictionary<string, int> AssetsByDepartment { get; set; } = new();
}
