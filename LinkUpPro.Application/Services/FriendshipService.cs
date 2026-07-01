using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class FriendshipService(IUnitOfWork unitOfWork, IFriendshipRepository friendshipRepository, IFriendRequestRepository friendRequestRepository, IAccountService accountService) : IFriendshipService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IFriendshipRepository _friendshipRepository = friendshipRepository;
        private readonly IFriendRequestRepository _friendRequestRepository = friendRequestRepository;
        private readonly IAccountService _accountService = accountService;

        public async Task<bool> AreFriendsAsync(string userId, string otherUserId)
        {
            return await _friendshipRepository.AreFriendsActiveAsync(userId, otherUserId);
        }

        public async Task<int> CountActiveFriendsAsync(string userId)
        {
            // Corregido Media #9: el controller ya no calcula totales tras cargar la lista completa.
            var friendIds = await _friendshipRepository.GetActiveFriendIdsAsync(userId);
            var activeFriendIds = await _accountService.GetActiveUserIdsAsync(friendIds);
            return activeFriendIds.Count;
        }

        public async Task<IReadOnlyList<string>> GetActiveFriendIdsAsync(string userId)
        {
            var friendIds = await _friendshipRepository.GetActiveFriendIdsAsync(userId);
            return await _accountService.GetActiveUserIdsAsync(friendIds);
        }

        public async Task<FriendshipDto?> GetActiveFriendAsync(string userId, string friendId)
        {
            var friendship = await _friendshipRepository.GetByUsersAsync(userId, friendId);
            if (friendship is null || friendship.Status != FriendshipStatus.Active)
                return null;

            return await MapFriendshipDtoAsync(friendship, userId);
        }

        public async Task<FriendshipDto?> GetActiveFriendshipByIdAsync(Guid friendshipId, string currentUserId)
        {
            // Corregido Alta #2: se busca la amistad específica sin traer todos los amigos a memoria.
            var friendship = await _friendshipRepository.GetActiveFriendshipByIdAsync(friendshipId, currentUserId);
            if (friendship is null)
                return null;

            return await MapFriendshipDtoAsync(friendship, currentUserId);
        }

        public async Task<IReadOnlyList<FriendshipDto>> GetActiveFriendsAsync(string userId, string? search = null)
        {
            var friendships = await _friendshipRepository.GetActiveFriendsAsync(userId);
            if (!friendships.Any())
                return new List<FriendshipDto>();

            var friendIds = friendships
                .Select(f => GetOtherUserId(f, userId))
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList();

            var activeFriendIds = await _accountService.GetActiveUserIdsAsync(friendIds);
            var activeFriendSet = new HashSet<string>(activeFriendIds);

            var activeFriendships = friendships
                .Where(f => activeFriendSet.Contains(GetOtherUserId(f, userId)))
                .ToList();

            if (!activeFriendships.Any())
                return new List<FriendshipDto>();

            var visibleFriendIds = activeFriendships
                .Select(f => GetOtherUserId(f, userId))
                .Distinct()
                .ToList();

            var usernames = await _accountService.GetUsernamesAsync(visibleFriendIds);
            var mutualCounts = await GetMutualFriendsCountMapAsync(userId, visibleFriendIds);

            var result = activeFriendships
                .Select(f =>
                {
                    var friend = GetOtherUser(f, userId);
                    var friendId = friend!.Id;
                    return new FriendshipDto
                    {
                        Id = f.Id,
                        FriendId = friendId,
                        FriendName = GetFullName(friend),
                        FriendUserName = usernames.TryGetValue(friendId, out var userName) ? userName : string.Empty,
                        FriendPhoto = friend.ProfilePhoto,
                        Status = f.Status,
                        CreatedAt = f.CreatedAt,
                        MutualFriendsCount = mutualCounts.TryGetValue(friendId, out var count) ? count : 0
                    };
                })
                .ToList();

            // Corregido Alta #1: el filtro por búsqueda vive en Application, no en el controller.
            result = ApplyFriendSearch(result, search).ToList();

            // Corregido Media #7: la ordenación alfabética vive en Application.
            return result
                .OrderBy(f => f.FriendName)
                .ThenBy(f => f.FriendUserName)
                .ToList();
        }

        public async Task<IReadOnlyList<UserSummaryDto>> GetAvailableUsersAsync(string currentUserId, string? search = null)
        {
            var term = NormalizeSearch(search);

            // Corregido Alta #3 y #6: el repositorio trae conjuntos base; el service decide disponibilidad.
            var usersByName = await _friendshipRepository.GetUsersExceptAsync(currentUserId, term);
            var users = usersByName.ToDictionary(u => u.Id, u => u);

            if (!string.IsNullOrWhiteSpace(term))
            {
                var usernameMatchedIds = await _accountService.SearchActiveUserIdsByUserNameAsync(term);
                var missingUserIds = usernameMatchedIds
                    .Where(id => id != currentUserId && !users.ContainsKey(id))
                    .Distinct()
                    .ToList();

                var usersByUserName = await _friendshipRepository.GetUsersByIdsAsync(missingUserIds);
                foreach (var user in usersByUserName)
                {
                    users[user.Id] = user;
                }
            }

            if (!users.Any())
                return new List<UserSummaryDto>();

            var candidateIds = users.Keys.ToList();
            var activeUserIds = await _accountService.GetActiveUserIdsAsync(candidateIds);
            var activeUserSet = new HashSet<string>(activeUserIds);

            var activeFriendIds = await _friendshipRepository.GetActiveFriendIdsAsync(currentUserId);
            var activeFriendSet = new HashSet<string>(activeFriendIds);

            var pendingRequestPairs = await _friendRequestRepository.GetPendingRequestPairsAsync(currentUserId);
            var pendingUserSet = pendingRequestPairs
                .Select(r => r.SenderId == currentUserId ? r.ReceiverId : r.SenderId)
                .ToHashSet();

            var availableUsers = users.Values
                .Where(u =>
                    activeUserSet.Contains(u.Id) &&
                    !activeFriendSet.Contains(u.Id) &&
                    !pendingUserSet.Contains(u.Id))
                .ToList();

            if (!availableUsers.Any())
                return new List<UserSummaryDto>();

            var availableUserIds = availableUsers.Select(u => u.Id).ToList();
            var usernames = await _accountService.GetUsernamesAsync(availableUserIds);
            var mutualCounts = await GetMutualFriendsCountMapAsync(currentUserId, availableUserIds);

            return availableUsers
                .Select(user => new UserSummaryDto
                {
                    Id = user.Id,
                    FullName = GetFullName(user),
                    UserName = usernames.TryGetValue(user.Id, out var userName) ? userName : string.Empty,
                    ProfilePhoto = user.ProfilePhoto,
                    MutualFriendsCount = mutualCounts.TryGetValue(user.Id, out var count) ? count : 0
                })
                .OrderBy(u => u.FullName)
                .ThenBy(u => u.UserName)
                .ToList();
        }

        public async Task<IReadOnlyList<UserSummaryDto>> GetMutualFriendsAsync(string targetUserId, string currentUserId)
        {
            var currentFriendIds = await _friendshipRepository.GetActiveFriendIdsAsync(currentUserId);
            var targetFriendIds = await _friendshipRepository.GetActiveFriendIdsAsync(targetUserId);

            var currentActiveFriendIds = await _accountService.GetActiveUserIdsAsync(currentFriendIds);
            var targetFriendSet = new HashSet<string>(targetFriendIds);

            var mutualIds = currentActiveFriendIds
                .Where(id => id != currentUserId && id != targetUserId && targetFriendSet.Contains(id))
                .Distinct()
                .ToList();

            if (!mutualIds.Any())
                return new List<UserSummaryDto>();

            var users = await _friendshipRepository.GetUsersByIdsAsync(mutualIds);
            var usernames = await _accountService.GetUsernamesAsync(mutualIds);

            return users
                .Select(user => new UserSummaryDto
                {
                    Id = user.Id,
                    FullName = GetFullName(user),
                    UserName = usernames.TryGetValue(user.Id, out var userName) ? userName : string.Empty,
                    ProfilePhoto = user.ProfilePhoto
                })
                .OrderBy(f => f.FullName)
                .ThenBy(f => f.UserName)
                .ToList();
        }

        public async Task<UserSummaryDto?> GetUserSummaryAsync(string targetUserId, string currentUserId)
        {
            var user = await _friendshipRepository.GetUserByIdAsync(targetUserId);
            if (user is null || !await _accountService.IsAccountActiveAsync(targetUserId))
                return null;

            var usernameMap = await _accountService.GetUsernamesAsync(new[] { targetUserId });
            var mutualCounts = await GetMutualFriendsCountMapAsync(currentUserId, new[] { targetUserId });

            return new UserSummaryDto
            {
                Id = user.Id,
                FullName = GetFullName(user),
                UserName = usernameMap.TryGetValue(targetUserId, out var userName) ? userName : string.Empty,
                ProfilePhoto = user.ProfilePhoto,
                MutualFriendsCount = mutualCounts.TryGetValue(targetUserId, out var count) ? count : 0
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
            var friendship = await _friendshipRepository.GetById(friendshipId);
            if (friendship is null) return false;
            if (friendship.User1Id != currentUserId && friendship.User2Id != currentUserId) return false;

            if (friendship.Status != FriendshipStatus.Active) return false;
            if (!await BothAccountsAreActiveAsync(friendship.User1Id, friendship.User2Id)) return false;

            friendship.Status = FriendshipStatus.Deleted;
            friendship.UpdatedAt = DateTime.UtcNow;

            await _friendshipRepository.UpdateAsync(friendshipId, friendship);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        private async Task<FriendshipDto?> MapFriendshipDtoAsync(Friendship friendship, string currentUserId)
        {
            var friend = GetOtherUser(friendship, currentUserId);
            if (friend is null || !await _accountService.IsAccountActiveAsync(friend.Id))
                return null;

            var usernames = await _accountService.GetUsernamesAsync(new[] { friend.Id });
            var mutualCounts = await GetMutualFriendsCountMapAsync(currentUserId, new[] { friend.Id });

            return new FriendshipDto
            {
                Id = friendship.Id,
                FriendId = friend.Id,
                FriendName = GetFullName(friend),
                FriendUserName = usernames.TryGetValue(friend.Id, out var userName) ? userName : string.Empty,
                FriendPhoto = friend.ProfilePhoto,
                Status = friendship.Status,
                CreatedAt = friendship.CreatedAt,
                // Corregido Baja #11: se reutiliza el conteo ya calculado por el service.
                MutualFriendsCount = mutualCounts.TryGetValue(friend.Id, out var count) ? count : 0
            };
        }

        private async Task<Dictionary<string, int>> GetMutualFriendsCountMapAsync(string currentUserId, IEnumerable<string> targetUserIds)
        {
            var targetIds = targetUserIds
                .Where(id => !string.IsNullOrWhiteSpace(id) && id != currentUserId)
                .Distinct()
                .ToList();

            var result = targetIds.ToDictionary(id => id, _ => 0);
            if (!targetIds.Any())
                return result;

            var currentFriendIds = await _friendshipRepository.GetActiveFriendIdsAsync(currentUserId);
            var activeCurrentFriendIds = await _accountService.GetActiveUserIdsAsync(currentFriendIds);
            if (!activeCurrentFriendIds.Any())
                return result;

            var activeCurrentFriendSet = new HashSet<string>(activeCurrentFriendIds);
            var targetSet = new HashSet<string>(targetIds);

            // Corregido Media #8: una sola consulta batch para evitar N+1; el cruce en memoria es O(pares retornados).
            var pairs = await _friendshipRepository.GetActiveFriendshipPairsBetweenUserSetsAsync(activeCurrentFriendIds, targetIds);

            foreach (var pair in pairs)
            {
                if (targetSet.Contains(pair.User1Id) && activeCurrentFriendSet.Contains(pair.User2Id))
                    result[pair.User1Id]++;

                if (targetSet.Contains(pair.User2Id) && activeCurrentFriendSet.Contains(pair.User1Id))
                    result[pair.User2Id]++;
            }

            return result;
        }

        private async Task<bool> BothAccountsAreActiveAsync(string userId1, string userId2)
        {
            return await _accountService.IsAccountActiveAsync(userId1)
                && await _accountService.IsAccountActiveAsync(userId2);
        }

        private static IEnumerable<FriendshipDto> ApplyFriendSearch(IEnumerable<FriendshipDto> friends, string? search)
        {
            var term = NormalizeSearch(search);
            if (string.IsNullOrWhiteSpace(term))
                return friends;

            return friends.Where(f =>
                f.FriendName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                f.FriendUserName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        private static User? GetOtherUser(Friendship friendship, string currentUserId)
        {
            return friendship.User1Id == currentUserId ? friendship.User2 : friendship.User1;
        }

        private static string GetOtherUserId(Friendship friendship, string currentUserId)
        {
            return friendship.User1Id == currentUserId ? friendship.User2Id : friendship.User1Id;
        }

        private static string GetFullName(User user)
        {
            return $"{user.Name} {user.LastName}".Trim();
        }

        private static string? NormalizeSearch(string? search)
        {
            return string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        }
    }
}
