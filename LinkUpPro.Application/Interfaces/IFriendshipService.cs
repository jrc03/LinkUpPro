using LinkUpPro.Application.DTOs.Friendship;

namespace LinkUpPro.Application.Interfaces
{
    public interface IFriendshipService
    {
        Task<bool> RemoveFriendshipAsync(Guid friendshipId, string currentUserId);
        Task<bool> ReactivateFriendshipAsync(Guid friendshipId, string currentUserId);
        Task<IReadOnlyList<FriendshipDto>> GetActiveFriendsAsync(string userId, string? search = null);
        Task<int> CountActiveFriendsAsync(string userId);
        Task<FriendshipDto?> GetActiveFriendAsync(string userId, string friendId);
        Task<FriendshipDto?> GetActiveFriendshipByIdAsync(Guid friendshipId, string currentUserId);
        Task<IReadOnlyList<UserSummaryDto>> GetAvailableUsersAsync(string currentUserId, string? search = null);
        Task<IReadOnlyList<UserSummaryDto>> GetMutualFriendsAsync(string targetUserId, string currentUserId);
        Task<UserSummaryDto?> GetUserSummaryAsync(string targetUserId, string currentUserId);
        Task<bool> AreFriendsAsync(string userId, string otherUserId);
        Task<IReadOnlyList<string>> GetActiveFriendIdsAsync(string userId);
    }
}
