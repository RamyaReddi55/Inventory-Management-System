using System.ComponentModel.DataAnnotations;

namespace AssetSphere.Models;

public class Notification
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    public NotificationType NotificationType { get; set; }

    public int? EntityId { get; set; }

    public bool IsRead { get; set; } = false;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
