using LinkUpPro.Application.DTOs.Friendship;

namespace LinkUpPro.Application.Interfaces
{
    public interface IFriendshipService
    {
        Task<bool> RemoveFriendshipAsync(Guid friendshipId, string currentUserId);
        Task<bool> ReactivateFriendshipAsync(Guid friendshipId, string currentUserId);
        Task<IReadOnlyList<FriendshipDto>> GetActiveFriendsAsync(string userId);
        Task<FriendshipDto?> GetActiveFriendAsync(string userId, string friendId);
        Task<IReadOnlyList<UserSummaryDto>> GetAvailableUsersAsync(string currentUserId);
        Task<IReadOnlyList<UserSummaryDto>> GetMutualFriendsAsync(string targetUserId, string currentUserId);
        Task<UserSummaryDto?> GetUserSummaryAsync(string targetUserId, string currentUserId);
        Task<bool> AreFriendsAsync(string userId, string otherUserId);
    }
}
