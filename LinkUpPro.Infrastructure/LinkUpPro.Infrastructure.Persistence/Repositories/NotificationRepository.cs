using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Hosting.Builder;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class NotificationRepository(AppDbContext context) : GenericRepository<Notification, Guid>(context), INotificationRepository
    {
        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _context.Notifications
                .CountAsync(x => x.RecipientUserId == userId && !x.IsRead);
        }

        public async Task<IReadOnlyList<Notification>> GetUnreadUserNotificationsAsync(string userId)
        {
            return await _context.Notifications
                .Include(x => x.TriggerUser)
                .Where(x => x.RecipientUserId == userId)
                .Where(x => x.IsRead == false)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Notification>> GetUserNotificationsAsync(string userId)
        {
            return await _context.Notifications
                .Include(x => x.TriggerUser)
                .Where(x => x.RecipientUserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}