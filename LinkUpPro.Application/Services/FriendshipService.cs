using AutoMapper;
using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Application.Interfaces;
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

        public async Task<FriendshipDto?> GetActiveFriendAsync(string userId, string friendId)
        {
            var friendship = await _friendshipRepository.GetByUsersAsync(userId, friendId);
            if (friendship == null || friendship.Status != FriendshipStatus.Active)
                return null;

            bool iAmUser1 = friendship.User1Id == userId;
            var friend = iAmUser1 ? friendship.User2 : friendship.User1;
            if (friend is null || !await _accountService.IsAccountActiveAsync(friend.Id))
                return null;

            var usernameMap = await _accountService.GetUsernamesAsync(new[] { friend.Id });
            var friendUserName = usernameMap.TryGetValue(friend.Id, out var un) ? un : "";

            var mutuals = await _friendshipRepository.GetMutualFriendsAsync(userId, friend.Id);
            var activeMutuals = new List<UserSummaryDto>();
            if (mutuals.Any())
            {
                var candidateIds = mutuals.Select(f => f.User1Id != friend.Id && f.User1Id != userId ? f.User1Id : f.User2Id).ToList();
                var activeUserIds = await _accountService.GetActiveUserIdsAsync(candidateIds);
                var activeUserSet = new HashSet<string>(activeUserIds);
                var mutualUsernames = await _accountService.GetUsernamesAsync(candidateIds);

                activeMutuals = mutuals.Where(f => {
                    var mId = f.User1Id != friend.Id && f.User1Id != userId ? f.User1Id : f.User2Id;
                    return activeUserSet.Contains(mId);
                }).Select(f => {
                    var mId = f.User1Id != friend.Id && f.User1Id != userId ? f.User1Id : f.User2Id;
                    var mUser = f.User1Id == mId ? f.User1 : f.User2;
                    return new UserSummaryDto
                    {
                        Id = mId,
                        FullName = $"{mUser!.Name} {mUser.LastName}",
                        UserName = mutualUsernames.TryGetValue(mId, out var mun) ? mun : "",
                        ProfilePhoto = mUser.ProfilePhoto
                    };
                }).ToList();
            }

            return new FriendshipDto
            {
                Id = friendship.Id,
                FriendId = friend.Id,
                FriendName = $"{friend.Name} {friend.LastName}",
                FriendUserName = friendUserName,
                FriendPhoto = friend.ProfilePhoto,
                Status = friendship.Status,
                CreatedAt = friendship.CreatedAt,
                MutualFriendsCount = activeMutuals.Count
            };
        }

        public async Task<IReadOnlyList<FriendshipDto>> GetActiveFriendsAsync(string userId)
        {
            var friendships = await _friendshipRepository.GetActiveFriendsAsync(userId);
            if (!friendships.Any())
                return new List<FriendshipDto>();

            var friendProfiles = friendships.Select(f => f.User1Id == userId ? f.User2 : f.User1).Where(u => u != null).ToList();
            var friendIds = friendProfiles.Select(u => u!.Id).ToList();

            var activeUserIds = await _accountService.GetActiveUserIdsAsync(friendIds);
            var activeUserSet = new HashSet<string>(activeUserIds);

            var activeFriendships = friendships.Where(f => {
                var friendId = f.User1Id == userId ? f.User2Id : f.User1Id;
                return activeUserSet.Contains(friendId);
            }).ToList();

            if (!activeFriendships.Any())
                return new List<FriendshipDto>();

            var activeFriendIds = activeFriendships.Select(f => f.User1Id == userId ? f.User2Id : f.User1Id).ToList();
            var mutualCounts = await _friendshipRepository.GetMutualFriendsCountMapAsync(userId, activeFriendIds);
            var usernames = await _accountService.GetUsernamesAsync(activeFriendIds);

            var result = activeFriendships.Select(f =>
            {
                bool iAmUser1 = f.User1Id == userId;
                var friend = iAmUser1 ? f.User2 : f.User1;
                var friendId = friend!.Id;
                return new FriendshipDto
                {
                    Id = f.Id,
                    FriendId = friendId,
                    FriendName = $"{friend.Name} {friend.LastName}",
                    FriendUserName = usernames.TryGetValue(friendId, out var un) ? un : "",
                    FriendPhoto = friend.ProfilePhoto,
                    Status = f.Status,
                    CreatedAt = f.CreatedAt,
                    MutualFriendsCount = mutualCounts.TryGetValue(friendId, out var count) ? count : 0
                };
            }).ToList();

            return result
                .OrderBy(f => f.FriendName)
                .ToList();
        }

        public async Task<IReadOnlyList<UserSummaryDto>> GetAvailableUsersAsync(string currentUserId)
        {
            var users = await _friendshipRepository.GetAvailableUsersAsync(currentUserId);
            if (!users.Any())
                return new List<UserSummaryDto>();

            var userIds = users.Select(u => u.Id).ToList();

            var activeUserIds = await _accountService.GetActiveUserIdsAsync(userIds);
            var activeUserSet = new HashSet<string>(activeUserIds);

            var activeUsers = users.Where(u => activeUserSet.Contains(u.Id)).ToList();
            if (!activeUsers.Any())
                return new List<UserSummaryDto>();

            var activeUserIdsFiltered = activeUsers.Select(u => u.Id).ToList();
            var mutualCounts = await _friendshipRepository.GetMutualFriendsCountMapForAvailableUsersAsync(currentUserId, activeUserIdsFiltered);
            var usernames = await _accountService.GetUsernamesAsync(activeUserIdsFiltered);

            var result = activeUsers.Select(user => new UserSummaryDto
            {
                Id = user.Id,
                FullName = $"{user.Name} {user.LastName}",
                UserName = usernames.TryGetValue(user.Id, out var un) ? un : "",
                ProfilePhoto = user.ProfilePhoto,
                MutualFriendsCount = mutualCounts.TryGetValue(user.Id, out var count) ? count : 0
            }).ToList();

            return result
                .OrderBy(u => u.FullName)
                .ToList();
        }

        public async Task<IReadOnlyList<UserSummaryDto>> GetMutualFriendsAsync(string targetUserId, string currentUserId)
        {
            var mutuals = await _friendshipRepository.GetMutualFriendsAsync(currentUserId, targetUserId);
            if (!mutuals.Any())
                return new List<UserSummaryDto>();

            var candidates = mutuals.Select(f =>
            {
                var friendId = f.User1Id != targetUserId && f.User1Id != currentUserId
                    ? f.User1Id
                    : f.User2Id;

                var friend = f.User1Id == friendId ? f.User1 : f.User2;
                return new { FriendId = friendId, Friend = friend };
            })
            .Where(x => x.Friend is not null)
            .ToList();

            if (!candidates.Any())
                return new List<UserSummaryDto>();

            var friendIds = candidates.Select(x => x.FriendId).ToList();
            var activeUserIds = await _accountService.GetActiveUserIdsAsync(friendIds);
            var activeUserSet = new HashSet<string>(activeUserIds);
            var usernames = await _accountService.GetUsernamesAsync(friendIds);

            return candidates
                .Where(x => activeUserSet.Contains(x.FriendId))
                .Select(x => new UserSummaryDto
                {
                    Id = x.FriendId,
                    FullName = $"{x.Friend!.Name} {x.Friend.LastName}",
                    UserName = usernames.TryGetValue(x.FriendId, out var un) ? un : "",
                    ProfilePhoto = x.Friend.ProfilePhoto
                })
                .OrderBy(f => f.FullName)
                .ToList();
        }

        public async Task<UserSummaryDto?> GetUserSummaryAsync(string targetUserId, string currentUserId)
        {
            var user = await _friendshipRepository.GetUserByIdAsync(targetUserId);
            if (user is null || !await _accountService.IsAccountActiveAsync(targetUserId))
                return null;

            var mutuals = await _friendshipRepository.GetMutualFriendsAsync(currentUserId, targetUserId);
            var activeMutualsCount = 0;
            if (mutuals.Any())
            {
                var candidateIds = mutuals.Select(f => f.User1Id != targetUserId && f.User1Id != currentUserId ? f.User1Id : f.User2Id).ToList();
                var activeUserIds = await _accountService.GetActiveUserIdsAsync(candidateIds);
                activeMutualsCount = activeUserIds.Count;
            }

            var usernameMap = await _accountService.GetUsernamesAsync(new[] { targetUserId });
            var targetUsername = usernameMap.TryGetValue(targetUserId, out var un) ? un : "";

            return new UserSummaryDto
            {
                Id = user.Id,
                FullName = $"{user.Name} {user.LastName}",
                UserName = targetUsername,
                ProfilePhoto = user.ProfilePhoto,
                MutualFriendsCount = activeMutualsCount
            };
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
