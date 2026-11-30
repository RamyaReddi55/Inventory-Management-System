using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Services.Implementations;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _db;
    private readonly IEmailService _emailService;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ApplicationDbContext db, IEmailService emailService, ILogger<NotificationService> logger)
    {
        _db = db;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task NotifyAssetEventAsync(NotificationType type, Asset asset, string performedByName, string performedByEmailFallback)
    {
        var (subject, verb) = type switch
        {
            NotificationType.AssetCreated => ("New Inventory Added", "added to"),
            NotificationType.AssetUpdated => ("Inventory Updated", "updated in"),
            NotificationType.AssetDeleted => ("Inventory Deleted", "removed from"),
            _ => ("Inventory Notification", "changed in")
        };

        var message = $"{subject}: {asset.AssetName} ({asset.AssetCode}) has been {verb} the inventory by {performedByName} on {DateTime.UtcNow:dd-MMM-yyyy HH:mm} UTC.";

        // In-app notifications go to every active Asset Manager and Inventory Executive,
        // so the whole team stays aware of inventory changes.
        var recipients = await _db.Users
            .Where(u => u.IsActive)
            .Include(u => u.Role)
            .ToListAsync();

        foreach (var recipient in recipients)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = recipient.Id,
                Message = message,
                NotificationType = type,
                EntityId = asset.Id,
                IsRead = false,
                CreatedDate = DateTime.UtcNow
            });
        }
        await _db.SaveChangesAsync();

        foreach (var recipient in recipients)
        {
            var sent = await _emailService.SendEmailAsync(recipient.Email, subject, message);
            if (!sent)
            {
                _logger.LogWarning("Email notification failed for user {Email}, event {Event}", recipient.Email, type);
            }
        }
    }

    public async Task<List<Notification>> GetForUserAsync(int userId, bool unreadOnly = false)
    {
        var query = _db.Notifications.Where(n => n.UserId == userId);
        if (unreadOnly) query = query.Where(n => !n.IsRead);
        return await query.OrderByDescending(n => n.CreatedDate).Take(100).ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(int userId) =>
        await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    public async Task MarkAsReadAsync(int notificationId, int userId)
    {
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);
        if (notification is null) return;
        notification.IsRead = true;
        await _db.SaveChangesAsync();
    }

    public async Task MarkAllAsReadAsync(int userId)
    {
        var unread = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var n in unread) n.IsRead = true;
        await _db.SaveChangesAsync();
    }
}
