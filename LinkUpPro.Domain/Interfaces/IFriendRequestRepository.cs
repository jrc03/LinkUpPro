using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IFriendRequestRepository : IGenericRepository<FriendRequest, Guid>
    {
        Task<bool> HasPendingRequestAsync(string senderId, string receiverId);
        Task<IReadOnlyList<FriendRequest>> GetPendingReceivedAsync(string userId);
        Task<IReadOnlyList<FriendRequest>> GetSentHistoryAsync(string userId);
    }
}