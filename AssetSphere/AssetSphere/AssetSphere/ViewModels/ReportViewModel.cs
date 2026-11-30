using AssetSphere.Models;

namespace AssetSphere.ViewModels;

public class ReportViewModel
{
    public string ReportName { get; set; } = string.Empty;
    public string OrganisationName { get; set; } = string.Empty;
    public DateTime GeneratedDate { get; set; } = DateTime.Now;
    public int TotalRecords { get; set; }

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? CategoryId { get; set; }
    public AssetStatus? Status { get; set; }
    public string? Location { get; set; }
    public string? Department { get; set; }
    public int? AssignedToUserId { get; set; }

    public List<Category> Categories { get; set; } = new();
    public List<User> Users { get; set; } = new();

    public List<Asset> InventoryRegister { get; set; } = new();
    public Dictionary<AssetStatus, int>? StatusBreakdown { get; set; }
    public Dictionary<string, int>? GroupedBreakdown { get; set; }
    public List<AuditLog>? ActivityLog { get; set; }
}
