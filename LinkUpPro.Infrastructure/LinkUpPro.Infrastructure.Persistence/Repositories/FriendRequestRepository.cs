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
            var pairKey = FriendRequest.CreatePairKey(senderId, receiverId);

            return await _context.FriendRequests
                .AnyAsync(r =>
                    r.PairKey == pairKey &&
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
                .Where(r =>
                    r.SenderId == userId &&
                    r.SenderHistoryVisible &&
                    r.Status != FriendRequestStatus.Cancelled)
                .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
