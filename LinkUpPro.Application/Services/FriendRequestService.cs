using AutoMapper;
using LinkUpPro.Application.DTOs.FriendRequest;
using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class FriendRequestService(IUnitOfWork unitOfWork, IMapper mapper, IFriendRequestRepository friendRequestRepository, IFriendshipRepository friendshipRepository, IAccountService accountService) : IFriendRequestService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IFriendRequestRepository _friendRequestRepository = friendRequestRepository;
        private readonly IFriendshipRepository _friendshipRepository = friendshipRepository;
        private readonly IAccountService _accountService = accountService;

        public async Task<FriendshipDto?> AcceptRequestAsync(Guid requestId, string currentUserId)
        {
            var request = await _friendRequestRepository.GetById(requestId);
            if (request is null) return null;
            if (request.ReceiverId != currentUserId) return null;
            if (request.Status != FriendRequestStatus.Pending) return null;
            if (request.SenderId == request.ReceiverId) return null;
            if (!await BothAccountsAreActiveAsync(request.SenderId, request.ReceiverId)) return null;
            if (await _friendshipRepository.AreFriendsActiveAsync(request.SenderId, request.ReceiverId)) return null;

            FriendshipDto result;
            var now = DateTime.UtcNow;

            request.Status = FriendRequestStatus.Accepted;
            request.UpdatedAt = now;
            await _friendRequestRepository.UpdateAsync(requestId, request);

            var existingFriendship = await _friendshipRepository.GetByUsersAsync(request.SenderId, request.ReceiverId);

            if (existingFriendship is not null)
            {
                existingFriendship.Status = FriendshipStatus.Active;
                existingFriendship.UpdatedAt = now;

                await _friendshipRepository.UpdateAsync(existingFriendship.Id, existingFriendship);
                result = _mapper.Map<FriendshipDto>(existingFriendship);
            }
            else
            {
                // Corregido Baja #10: el orden canónico se centraliza en la entidad de dominio.
                var (user1Id, user2Id) = FriendRequest.GetOrderedUserIds(request.SenderId, request.ReceiverId);
                var friendship = new Friendship
                {
                    Id = Guid.NewGuid(),
                    User1Id = user1Id,
                    User2Id = user2Id,
                    Status = FriendshipStatus.Active,
                    CreatedAt = now
                };

                await _friendshipRepository.AddAsync(friendship);
                result = _mapper.Map<FriendshipDto>(friendship);
            }

            await _unitOfWork.CompleteAsync();

            return result;
        }

        public async Task<bool> CancelRequestAsync(Guid requestId, string currentUserId)
        {
            var request = await _friendRequestRepository.GetById(requestId);

            if (request is null) return false;
            if (request.SenderId != currentUserId) return false;
            if (request.Status != FriendRequestStatus.Pending) return false;
            if (!await BothAccountsAreActiveAsync(request.SenderId, request.ReceiverId)) return false;

            request.Status = FriendRequestStatus.Cancelled;
            request.UpdatedAt = DateTime.UtcNow;

            await _friendRequestRepository.UpdateAsync(requestId, request);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteFromHistoryAsync(Guid requestId, string currentUserId)
        {
            var request = await _friendRequestRepository.GetById(requestId);
            if (request is null) return false;
            if (request.SenderId != currentUserId) return false;
            if (request.Status is not (FriendRequestStatus.Accepted or FriendRequestStatus.Rejected)) return false;
            if (!request.SenderHistoryVisible) return false;
            if (!await BothAccountsAreActiveAsync(request.SenderId, request.ReceiverId)) return false;

            request.SenderHistoryVisible = false;
            request.UpdatedAt = DateTime.UtcNow;
            await _friendRequestRepository.UpdateAsync(requestId, request);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IReadOnlyList<FriendRequestDto>> GetPendingReceivedAsync(string userId)
        {
            var list = await _friendRequestRepository.GetPendingReceivedAsync(userId);
            list = await KeepRequestsWithActiveOtherUserAsync(list, userId);
            return await MapRequestsWithUserDataAsync(list, userId);
        }

        public async Task<FriendRequestDto?> GetPendingReceivedByIdAsync(Guid requestId, string currentUserId)
        {
            // Corregido Alta #4: se valida una solicitud específica sin cargar todas las pendientes.
            var request = await _friendRequestRepository.GetByIdWithUsersAsync(requestId);
            if (request is null) return null;
            if (request.ReceiverId != currentUserId) return null;
            if (request.Status != FriendRequestStatus.Pending) return null;
            if (!await BothAccountsAreActiveAsync(request.SenderId, request.ReceiverId)) return null;

            var mapped = await MapRequestsWithUserDataAsync(new[] { request }, currentUserId);
            return mapped.FirstOrDefault();
        }

        public async Task<FriendRequestDto?> GetPendingSentByIdAsync(Guid requestId, string currentUserId)
        {
            // Corregido Alta #5: cancelar valida status pendiente directo en el service.
            var request = await _friendRequestRepository.GetByIdWithUsersAsync(requestId);
            if (request is null) return null;
            if (request.SenderId != currentUserId) return null;
            if (request.Status != FriendRequestStatus.Pending) return null;
            if (!request.SenderHistoryVisible) return null;
            if (!await BothAccountsAreActiveAsync(request.SenderId, request.ReceiverId)) return null;

            var mapped = await MapRequestsWithUserDataAsync(new[] { request }, currentUserId);
            return mapped.FirstOrDefault();
        }

        public async Task<IReadOnlyList<FriendRequestDto>> GetSentHistoryAsync(string userId)
        {
            var list = await _friendRequestRepository.GetSentHistoryAsync(userId);
            list = await KeepRequestsWithActiveOtherUserAsync(list, userId);
            return await MapRequestsWithUserDataAsync(list, userId);
        }

        public async Task<FriendRequestDto?> GetSentHistoryByIdAsync(Guid requestId, string currentUserId)
        {
            // Corregido Alta #5: eliminar historial valida la solicitud específica en Application.
            var request = await _friendRequestRepository.GetByIdWithUsersAsync(requestId);
            if (request is null) return null;
            if (request.SenderId != currentUserId) return null;
            if (request.Status is not (FriendRequestStatus.Accepted or FriendRequestStatus.Rejected)) return null;
            if (!request.SenderHistoryVisible) return null;
            if (!await BothAccountsAreActiveAsync(request.SenderId, request.ReceiverId)) return null;

            var mapped = await MapRequestsWithUserDataAsync(new[] { request }, currentUserId);
            return mapped.FirstOrDefault();
        }

        public async Task<bool> RejectRequestAsync(Guid requestId, string currentUserId)
        {
            var request = await _friendRequestRepository.GetById(requestId);

            if (request is null) return false;
            if (request.ReceiverId != currentUserId) return false;
            if (request.Status != FriendRequestStatus.Pending) return false;
            if (!await BothAccountsAreActiveAsync(request.SenderId, request.ReceiverId)) return false;

            request.Status = FriendRequestStatus.Rejected;
            request.UpdatedAt = DateTime.UtcNow;

            await _friendRequestRepository.UpdateAsync(requestId, request);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<FriendRequestDto?> SendRequestAsync(CreateFriendRequestDto dto)
        {
            if (dto.SenderId == dto.ReceiverId) return null;
            if (!await BothAccountsAreActiveAsync(dto.SenderId, dto.ReceiverId)) return null;

            bool alreadyPending = await _friendRequestRepository.HasPendingRequestAsync(dto.SenderId, dto.ReceiverId);
            if (alreadyPending) return null;

            bool alreadyFriends = await _friendshipRepository.AreFriendsActiveAsync(dto.SenderId, dto.ReceiverId);
            if (alreadyFriends) return null;

            var entity = new FriendRequest
            {
                Id = Guid.NewGuid(),
                SenderId = dto.SenderId,
                ReceiverId = dto.ReceiverId,
                PairKey = FriendRequest.CreatePairKey(dto.SenderId, dto.ReceiverId),
                Status = FriendRequestStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _friendRequestRepository.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<FriendRequestDto>(entity);
        }

        private async Task<bool> BothAccountsAreActiveAsync(string userId1, string userId2)
        {
            return await _accountService.IsAccountActiveAsync(userId1)
                && await _accountService.IsAccountActiveAsync(userId2);
        }

        private async Task<IReadOnlyList<FriendRequest>> KeepRequestsWithActiveOtherUserAsync(IReadOnlyList<FriendRequest> requests, string currentUserId)
        {
            if (!requests.Any())
                return requests;

            var otherUserIds = requests
                .Select(r => GetOtherUserId(r, currentUserId))
                .Distinct()
                .ToList();

            var activeUserIds = await _accountService.GetActiveUserIdsAsync(otherUserIds);
            var activeUserSet = new HashSet<string>(activeUserIds);

            return requests
                .Where(r => activeUserSet.Contains(GetOtherUserId(r, currentUserId)))
                .ToList();
        }

        private async Task<IReadOnlyList<FriendRequestDto>> MapRequestsWithUserDataAsync(IReadOnlyList<FriendRequest> requests, string currentUserId)
        {
            var result = _mapper.Map<List<FriendRequestDto>>(requests);
            if (!requests.Any())
                return result;

            var allUserIds = requests.SelectMany(r => new[] { r.SenderId, r.ReceiverId }).Distinct().ToList();
            var usernames = await _accountService.GetUsernamesAsync(allUserIds);

            var targetUserIds = requests.Select(r => GetOtherUserId(r, currentUserId)).Distinct().ToList();
            var mutualCounts = await GetMutualFriendsCountMapAsync(currentUserId, targetUserIds);

            for (var i = 0; i < requests.Count; i++)
            {
                var request = requests[i];
                result[i].SenderUserName = usernames.TryGetValue(request.SenderId, out var senderUserName) ? senderUserName : string.Empty;
                result[i].ReceiverUserName = usernames.TryGetValue(request.ReceiverId, out var receiverUserName) ? receiverUserName : string.Empty;

                var targetUserId = GetOtherUserId(request, currentUserId);
                result[i].MutualFriendsCount = mutualCounts.TryGetValue(targetUserId, out var count) ? count : 0;
            }

            return result;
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

        private static string GetOtherUserId(FriendRequest request, string currentUserId)
        {
            return request.SenderId == currentUserId ? request.ReceiverId : request.SenderId;
        }
    }
}
