using System.Security.Claims;
using AutoMapper;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Notification;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers;

[Authorize]
public class NotificationController(
    INotificationService notificationService,
    IPostService postService,
    IMapper mapper) : Controller
{
    private string GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();

        var notificationDtos = await notificationService.GetUserNotificationsAsync(userId);
        var notificationVms = mapper.Map<List<NotificationViewModel>>(notificationDtos);

        foreach (var vm in notificationVms)
        {
            if (vm.PostId.HasValue)
            {
                vm.ContentAvailable = await postService.CanViewPostAsync(vm.PostId.Value, userId);
            }
        }

        var unreadCount = await notificationService.GetUnreadCountAsync(userId);
        ViewBag.UnreadNotifications = unreadCount;

        return View(new NotificationIndexViewModel
        {
            Notifications = notificationVms,
            UnreadCount = unreadCount
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        var userId = GetCurrentUserId();

        await notificationService.MarkAsReadAsync(userId, id);

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = GetCurrentUserId();

        await notificationService.MarkAllAsReadAsync(userId);

        return RedirectToAction("Index");
    }
}
