using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class FriendRequestRepository(AppDbContext context) : GenericRepository<FriendRequest, Guid>(context), IFriendRequestRepository
    {
        public async Task<bool> HasPendingRequestAsync(string senderId, string receiverId)
        {
            return await _context.FriendRequests
                .AnyAsync(r =>
                    r.SenderId == senderId &&
                    r.ReceiverId == receiverId &&
                    r.Status == FriendRequestStatus.Pending);
        }

        public async Task<IReadOnlyList<FriendRequest>> GetPendingReceivedAsync(string userId)
        {
            return await _context.FriendRequests
                .Include(r => r.Sender)
                .Where(r => r.ReceiverId == userId && r.Status == FriendRequestStatus.Pending)
                .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IReadOnlyList<FriendRequest>> GetSentHistoryAsync(string userId)
        {
            return await _context.FriendRequests
                .Include(r => r.Receiver)
                .Where(r => r.SenderId == userId && r.SenderHistoryVisible)
                .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}