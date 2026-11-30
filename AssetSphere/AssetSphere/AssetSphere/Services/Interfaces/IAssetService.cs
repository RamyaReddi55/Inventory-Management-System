using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public class AssetSearchFilter
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public AssetStatus? Status { get; set; }
    public string? Location { get; set; }
    public string? Department { get; set; }
    public int? AssignedToUserId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public interface IAssetService
{
    Task<PagedResult<Asset>> SearchAsync(AssetSearchFilter filter);
    Task<Asset?> GetByIdAsync(int id);
    Task<(bool Success, string? Error, Asset? Asset)> CreateAsync(Asset asset, string performedBy);
    Task<(bool Success, string? Error)> UpdateAsync(Asset asset, string performedBy);
    Task<(bool Success, string? Error)> DeleteAsync(int id, string performedBy);
    Task<bool> AssetCodeExistsAsync(string code, int? excludeId = null);
}
