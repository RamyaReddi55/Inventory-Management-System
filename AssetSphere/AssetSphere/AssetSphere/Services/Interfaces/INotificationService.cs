using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public interface INotificationService
{
    Task NotifyAssetEventAsync(NotificationType type, Asset asset, string performedByName, string performedByEmailFallback);
    Task<List<Notification>> GetForUserAsync(int userId, bool unreadOnly = false);
    Task<int> GetUnreadCountAsync(int userId);
    Task MarkAsReadAsync(int notificationId, int userId);
    Task MarkAllAsReadAsync(int userId);
}
