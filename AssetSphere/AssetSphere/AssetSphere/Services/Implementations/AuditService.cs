using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Services.Implementations;

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _db;
    public AuditService(ApplicationDbContext db) => _db = db;

    public async Task LogAsync(string action, string entityName, int entityId, string performedBy, string? description = null)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            PerformedBy = performedBy,
            Description = description,
            CreatedDate = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
    }

    public async Task<List<AuditLog>> GetRecentAsync(int count = 20) =>
        await _db.AuditLogs.OrderByDescending(a => a.CreatedDate).Take(count).ToListAsync();

    public async Task<List<AuditLog>> GetAllAsync(DateTime? from = null, DateTime? to = null)
    {
        var query = _db.AuditLogs.AsQueryable();
        if (from.HasValue) query = query.Where(a => a.CreatedDate >= from.Value);
        if (to.HasValue) query = query.Where(a => a.CreatedDate <= to.Value);
        return await query.OrderByDescending(a => a.CreatedDate).ToListAsync();
    }
}
