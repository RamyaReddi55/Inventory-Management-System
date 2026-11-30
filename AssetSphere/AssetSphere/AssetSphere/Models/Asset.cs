using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetSphere.Models;

public enum AssetStatus
{
    Available = 0,
    Assigned = 1,
    UnderMaintenance = 2,
    Damaged = 3,
    Retired = 4,
    Lost = 5
}

public class Asset
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string AssetCode { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string AssetName { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(100)]
    public string? SerialNumber { get; set; }

    public DateTime? PurchaseDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? PurchaseCost { get; set; }

    [MaxLength(100)]
    public string? Location { get; set; }

    [MaxLength(50)]
    public string? Department { get; set; }

    public int? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    [Required]
    public AssetStatus Status { get; set; } = AssetStatus.Available;

    [MaxLength(50)]
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
