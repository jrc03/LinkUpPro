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
                var (user1Id, user2Id) = OrderUserIds(request.SenderId, request.ReceiverId);
                var frienship = new Friendship
                {
                    Id = Guid.NewGuid(),
                    User1Id = user1Id,
                    User2Id = user2Id,
                    Status = FriendshipStatus.Active,
                    CreatedAt = now
                };

                await _friendshipRepository.AddAsync(frienship);
                result = _mapper.Map<FriendshipDto>(frienship);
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
            return await MapRequestsWithMutualCountAsync(list, userId);
        }

        public async Task<IReadOnlyList<FriendRequestDto>> GetSentHistoryAsync(string userId)
        {
            var list = await _friendRequestRepository.GetSentHistoryAsync(userId);
            list = await KeepRequestsWithActiveOtherUserAsync(list, userId);
            return await MapRequestsWithMutualCountAsync(list, userId);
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

        private static (string User1Id, string User2Id) OrderUserIds(string userId1, string userId2)
        {
            return string.CompareOrdinal(userId1, userId2) <= 0
                ? (userId1, userId2)
                : (userId2, userId1);
        }

        private async Task<IReadOnlyList<FriendRequest>> KeepRequestsWithActiveOtherUserAsync(IReadOnlyList<FriendRequest> requests, string currentUserId)
        {
            if (!requests.Any())
                return requests;

            var otherUserIds = requests
                .Select(r => r.SenderId == currentUserId ? r.ReceiverId : r.SenderId)
                .Distinct()
                .ToList();

            var activeUserIds = await _accountService.GetActiveUserIdsAsync(otherUserIds);
            var activeUserSet = new HashSet<string>(activeUserIds);

            return requests
                .Where(r =>
                {
                    var otherUserId = r.SenderId == currentUserId ? r.ReceiverId : r.SenderId;
                    return activeUserSet.Contains(otherUserId);
                })
                .ToList();
        }

        private async Task<IReadOnlyList<FriendRequestDto>> MapRequestsWithMutualCountAsync(IReadOnlyList<FriendRequest> requests, string currentUserId)
        {
            var result = _mapper.Map<List<FriendRequestDto>>(requests);
            if (!requests.Any())
                return result;

            var allUserIds = requests.SelectMany(r => new[] { r.SenderId, r.ReceiverId }).Distinct().ToList();
            var usernames = await _accountService.GetUsernamesAsync(allUserIds);

            var targetUserIds = requests.Select(r => r.SenderId == currentUserId ? r.ReceiverId : r.SenderId).ToList();
            var mutualCounts = await _friendshipRepository.GetMutualFriendsCountMapForAvailableUsersAsync(currentUserId, targetUserIds);

            for (var i = 0; i < requests.Count; i++)
            {
                var req = requests[i];
                result[i].SenderUserName = usernames.TryGetValue(req.SenderId, out var senderUN) ? senderUN : "";
                result[i].ReceiverUserName = usernames.TryGetValue(req.ReceiverId, out var receiverUN) ? receiverUN : "";
                var targetUserId = req.SenderId == currentUserId ? req.ReceiverId : req.SenderId;
                result[i].MutualFriendsCount = mutualCounts.TryGetValue(targetUserId, out var count) ? count : 0;
            }

            return result;
        }
    }
}
