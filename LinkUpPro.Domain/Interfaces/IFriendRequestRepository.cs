using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IFriendRequestRepository : IGenericRepository<FriendRequest, Guid>
    {
        Task<bool> HasPendingRequestAsync(string senderId, string receiverId);
        Task<IReadOnlyList<FriendRequest>> GetPendingReceivedAsync(string userId);
        Task<IReadOnlyList<FriendRequest>> GetSentHistoryAsync(string userId);

        // No valida ownership; el service debe verificar que el usuario actual pueda ver o mutar la solicitud.
        Task<FriendRequest?> GetByIdWithUsersAsync(Guid requestId);
        Task<IReadOnlyList<(string SenderId, string ReceiverId)>> GetPendingRequestPairsAsync(string userId);
    }
}
