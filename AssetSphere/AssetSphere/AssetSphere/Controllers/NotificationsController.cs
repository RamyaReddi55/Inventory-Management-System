using AssetSphere.Authorization;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

[HasPermission(Permissions.ViewNotifications)]
public class NotificationsController : BaseController
{
    private readonly INotificationService _notificationService;
    public NotificationsController(INotificationService notificationService) => _notificationService = notificationService;

    public async Task<IActionResult> Index(bool unreadOnly = false)
    {
        ViewBag.UnreadOnly = unreadOnly;
        return View(await _notificationService.GetForUserAsync(CurrentUserId, unreadOnly));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        await _notificationService.MarkAsReadAsync(id, CurrentUserId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        await _notificationService.MarkAllAsReadAsync(CurrentUserId);
        return RedirectToAction(nameof(Index));
    }
}
