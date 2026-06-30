using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface INotificationRepository : IGenericRepository<Notification, Guid>
    {
        Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(string userId);
        Task<IReadOnlyList<Notification>> GetUnreadUserNotificationsAsync(string userId);
        Task<int> GetUnreadCountAsync(string userId);
    }
}