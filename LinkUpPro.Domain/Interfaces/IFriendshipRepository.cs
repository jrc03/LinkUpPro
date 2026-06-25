using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IFriendshipRepository : IGenericRepository<Friendship, Guid>
    {
        Task<bool> AreFriendsActiveAsync(string userId1, string userId2);
        Task<IReadOnlyList<Friendship>> GetActiveFriendsAsync(string userId);
        Task<IReadOnlyList<Friendship>> GetMutualFriendsAsync(string currentUserId, string targetUserId);
        Task<IReadOnlyList<Friendship>> GetAvailableUsersAsync(string userId);
        Task<Friendship?> GetByUsersAsync(string userId1, string userId2);
    }
}