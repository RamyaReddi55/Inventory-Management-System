using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public class ReportFilter
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? CategoryId { get; set; }
    public AssetStatus? Status { get; set; }
    public string? Location { get; set; }
    public string? Department { get; set; }
    public int? AssignedToUserId { get; set; }
}

public interface IReportService
{
    Task<List<Asset>> GetInventoryRegisterAsync(ReportFilter filter);
    Task<Dictionary<AssetStatus, int>> GetAssetStatusReportAsync(ReportFilter filter);
    Task<Dictionary<string, int>> GetCategoryReportAsync(ReportFilter filter);
    Task<Dictionary<string, int>> GetLocationReportAsync(ReportFilter filter);
    Task<Dictionary<string, int>> GetDepartmentReportAsync(ReportFilter filter);
    Task<List<AuditLog>> GetActivityReportAsync(ReportFilter filter);
}
