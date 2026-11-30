namespace AssetSphere.Services.Interfaces;

public interface IAuditService
{
    Task LogAsync(string action, string entityName, int entityId, string performedBy, string? description = null);
    Task<List<Models.AuditLog>> GetRecentAsync(int count = 20);
    Task<List<Models.AuditLog>> GetAllAsync(DateTime? from = null, DateTime? to = null);
}
