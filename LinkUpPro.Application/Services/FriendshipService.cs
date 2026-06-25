using AutoMapper;
using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class FriendshipService(IUnitOfWork unitOfWork, IFriendshipRepository friendshipRepository, IMapper mapper, IAccountService accountService) : IFriendshipService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IFriendshipRepository _friendshipRepository = friendshipRepository;
        private readonly IMapper _mapper = mapper;
        private readonly IAccountService _accountService = accountService;

        public async Task<bool> AreFriendsAsync(string userId, string otherUserId)
        {
            return await _friendshipRepository.AreFriendsActiveAsync(userId, otherUserId);
        }

        public async Task<IReadOnlyList<FriendshipDto>> GetActiveFriendsAsync(string userId)
        {
            var friendships = await _friendshipRepository.GetActiveFriendsAsync(userId);
            var result = new List<FriendshipDto>();

            foreach (var f in friendships)
            {
                bool iAmUser1 = f.User1Id == userId;
                var friend = iAmUser1 ? f.User2 : f.User1;
                if (friend is null || !await _accountService.IsAccountActiveAsync(friend.Id))
                    continue;

                var mutuals = await _friendshipRepository.GetMutualFriendsAsync(userId, friend.Id);
                result.Add(new FriendshipDto
                {
                    Id = f.Id,
                    FriendId = friend.Id,
                    FriendName = $"{friend.Name} {friend.LastName}",
                    FriendUserName = friend.UserName ?? string.Empty,
                    FriendPhoto = friend.ProfilePhoto,
                    Status = f.Status,
                    CreatedAt = f.CreatedAt,
                    MutualFriendsCount = mutuals.Count
                });
            }

            return result
                .OrderBy(f => f.FriendName)
                .ThenBy(f => f.FriendUserName)
                .ToList();
        }

        public async Task<IReadOnlyList<UserSummaryDto>> GetAvailableUsersAsync(string currentUserId)
        {
            // El repositorio ya aplica todos los filtros:
            // activos, no amigos, sin solicitud pendiente
            var users = await _friendshipRepository.GetAvailableUsersAsync(currentUserId);

            // Para cada usuario disponible calculamos amigos en común
            var result = new List<UserSummaryDto>();
            foreach (var user in users)
            {
                if (!await _accountService.IsAccountActiveAsync(user.Id))
                    continue;

                var mutuals = await _friendshipRepository.GetMutualFriendsAsync(currentUserId, user.Id);
                result.Add(new UserSummaryDto
                {
                    Id = user.Id,
                    FullName = $"{user.Name} {user.LastName}",
                    UserName = user.UserName ?? string.Empty,
                    ProfilePhoto = user.ProfilePhoto,
                    MutualFriendsCount = mutuals.Count
                });
            }

            return result
                .OrderBy(u => u.FullName)
                .ThenBy(u => u.UserName)
                .ToList();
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
                if (friend is null)
                    return null;

                return new FriendshipDto
                {
                    Id = f.Id,
                    FriendId = friendId,
                    FriendName = $"{friend.Name} {friend.LastName}",
                    FriendUserName = friend.UserName ?? string.Empty,
                    FriendPhoto = friend.ProfilePhoto,
                    Status = f.Status,
                    CreatedAt = f.CreatedAt
                };
            })
            .Where(f => f is not null)
            .OrderBy(f => f!.FriendName)
            .ThenBy(f => f!.FriendUserName)
            .Select(f => f!)
            .ToList();
        }

        public async Task<bool> ReactivateFriendshipAsync(Guid friendshipId, string currentUserId)
        {
            var friendship = await _friendshipRepository.GetById(friendshipId);
            if (friendship is null) return false;
            if (friendship.User1Id != currentUserId && friendship.User2Id != currentUserId)
                return false;

            if (friendship.Status != FriendshipStatus.Deleted) return false;
            if (!await BothAccountsAreActiveAsync(friendship.User1Id, friendship.User2Id)) return false;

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
            if (frienship.User1Id != currentUserId && frienship.User2Id != currentUserId) return false;

            if (frienship.Status != FriendshipStatus.Active) return false;
            if (!await BothAccountsAreActiveAsync(frienship.User1Id, frienship.User2Id)) return false;

            frienship.Status = FriendshipStatus.Deleted;
            frienship.UpdatedAt = DateTime.UtcNow;

            await _friendshipRepository.UpdateAsync(friendshipId, frienship);
            await _unitOfWork.CompleteAsync();

            return true;

        }

        private async Task<bool> BothAccountsAreActiveAsync(string userId1, string userId2)
        {
            return await _accountService.IsAccountActiveAsync(userId1)
                && await _accountService.IsAccountActiveAsync(userId2);
        }
    }
}
