using LinkUpPro.Application.DTOs.Notification;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.Interfaces
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(NotificationType type, string triggerUserId, string recipientUserId, Guid postId, Guid? commentId);
        Task<IReadOnlyList<NotificationDto>> GetUserNotificationsAsync(string userId, string? filterType = null, string? filterStatus = null);
        Task<int> GetUnreadCountAsync(string userId);
        Task MarkAsReadAsync(string userId, Guid notificationId);
        Task MarkAllAsReadAsync(string userId);
    }
}