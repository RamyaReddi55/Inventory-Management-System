using System.ComponentModel.DataAnnotations;

namespace AssetSphere.Models;

public class AuditLog
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string EntityName { get; set; } = string.Empty;

    public int EntityId { get; set; }

    [Required, MaxLength(50)]
    public string PerformedBy { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
