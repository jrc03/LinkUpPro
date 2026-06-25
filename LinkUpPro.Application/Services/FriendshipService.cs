using AutoMapper;
using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class FriendshipService(IUnitOfWork unitOfWork, IFriendshipRepository friendshipRepository, IMapper mapper) : IFriendshipService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IFriendshipRepository _friendshipRepository = friendshipRepository;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> AreFriendsAsync(string userId, string otherUserId)
        {
            return await _friendshipRepository.AreFriendsActiveAsync(userId, otherUserId);
        }

        public async Task<IReadOnlyList<FriendshipDto>> GetActiveFriendsAsync(string userId)
        {
            var friendships = await _friendshipRepository.GetActiveFriendsAsync(userId);

            return friendships.Select(f =>
            {
                bool iAmUser1 = f.User1Id == userId;
                var friend = iAmUser1 ? f.User2 : f.User1;
                return new FriendshipDto
                {
                    Id = f.Id,
                    FriendId = friend?.Id ?? string.Empty,
                    FriendName = friend != null ? $"{friend.Name} {friend.LastName}" : string.Empty,
                    FriendPhoto = friend?.ProfilePhoto ?? string.Empty,
                    Status = f.Status,
                    CreatedAt = f.CreatedAt
                };
            }).ToList();

        }

        public async Task<IReadOnlyList<FriendshipDto>> GetAvailableUsersAsync(string userId)
        {
            var availableUsers = await _friendshipRepository.GetAvailableUsersAsync(userId);

            return availableUsers.Select(f =>
            {
                bool iAmUser1 = f.User1Id == userId;
                var friend = iAmUser1 ? f.User2 : f.User1;

                return new FriendshipDto
                {
                    Id = f.Id,
                    FriendId = friend?.Id ?? string.Empty,
                    FriendName = friend != null ? $"{friend.Name} {friend.LastName}" : string.Empty,
                    FriendPhoto = friend?.ProfilePhoto ?? string.Empty,
                    Status = f.Status,
                    CreatedAt = f.CreatedAt

                };
            }).ToList();
        }

        public async Task<IReadOnlyList<FriendshipDto>> GetMutualFriendsAsync(string targetUserId, string currentUserId)
        {
            var mutuals = await _friendshipRepository.GetMutualFriendsAsync(currentUserId, targetUserId);

            return mutuals.Select(f =>
            {
                // El amigo en común es el tercero en la relación (el que NO es ninguno de los dos principales)
                var friendId = f.User1Id != targetUserId && f.User1Id != currentUserId
                    ? f.User1Id
                    : f.User2Id;

                var friend = f.User1Id == friendId ? f.User1 : f.User2;

                return new FriendshipDto
                {
                    Id = f.Id,
                    FriendId = friendId,
                    FriendName = friend != null ? $"{friend.Name} {friend.LastName}" : string.Empty,
                    FriendPhoto = friend?.ProfilePhoto ?? string.Empty,
                    Status = f.Status,
                    CreatedAt = f.CreatedAt
                };
            }).ToList();
        }

        public async Task<bool> ReactivateFriendshipAsync(Guid friendshipId, string currentUserId)
        {
            var friendship = await _friendshipRepository.GetById(friendshipId);
            if (friendship is null) return false;
            if (friendship.User1Id != currentUserId && friendship.User2Id != currentUserId)
                return false;

            if (friendship.Status != FriendshipStatus.Deleted) return false;

            friendship.Status = FriendshipStatus.Active;
            friendship.UpdatedAt = DateTime.UtcNow;

            await _friendshipRepository.UpdateAsync(friendshipId, friendship);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> RemoveFriendshipAsync(Guid friendshipId, string currentUserId)
        {
            var frienship = await _friendshipRepository.GetById(friendshipId);
            if (frienship is null) return false;

            if (frienship.Status != FriendshipStatus.Active) return false;

            frienship.Status = FriendshipStatus.Deleted;
            frienship.UpdatedAt = DateTime.Now;

            await _friendshipRepository.UpdateAsync(friendshipId, frienship);
            await _unitOfWork.CompleteAsync();

            return true;

        }
    }
}