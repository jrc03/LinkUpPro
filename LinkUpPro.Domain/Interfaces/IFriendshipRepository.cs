using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IFriendshipRepository : IGenericRepository<Friendship, Guid>
    {
        Task<bool> AreFriendsActiveAsync(string userId1, string userId2);
        Task<IReadOnlyList<Friendship>> GetActiveFriendsAsync(string userId);
        Task<int> CountActiveFriendsAsync(string userId);
        Task<IReadOnlyList<string>> GetActiveFriendIdsAsync(string userId);
        Task<Friendship?> GetActiveFriendshipByIdAsync(Guid friendshipId, string currentUserId);
        Task<IReadOnlyList<(string User1Id, string User2Id)>> GetActiveFriendshipPairsBetweenUserSetsAsync(IEnumerable<string> leftUserIds, IEnumerable<string> rightUserIds);
        Task<Friendship?> GetByUsersAsync(string userId1, string userId2);
        Task<IReadOnlyList<User>> GetUsersExceptAsync(string currentUserId, string? search = null);
        Task<IReadOnlyList<User>> GetUsersByIdsAsync(IEnumerable<string> userIds);
        Task<User?> GetUserByIdAsync(string id);
    }
}
