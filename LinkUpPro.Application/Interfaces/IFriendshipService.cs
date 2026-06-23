using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LinkUpPro.Application.DTOs.Friendship;

namespace LinkUpPro.Application.Interfaces
{
    public interface IFriendshipService
    {
        Task<bool> RemoveFriendshipAsync(Guid friendshipId, string currentUserId);
        Task<bool> ReactivateFriendshipAsync(Guid friendshipId, string currentUserId);
        Task<IReadOnlyList<FriendshipDto>> GetActiveFriendsAsync(string userId);
        Task<IReadOnlyList<FriendshipDto>> GetAvailableUsersAsync(string userId);
        Task<IReadOnlyList<FriendshipDto>> GetMutualFriendsAsync(string userId, string currentUserId);
        Task<bool> AreFriendsAsync(string userId, string otherUserId);
    }
}