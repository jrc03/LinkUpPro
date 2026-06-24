using AutoMapper;
using LinkUpPro.Application.DTOs.FriendRequest;
using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class FriendRequestService(IUnitOfWork unitOfWork, IMapper mapper, IFriendRequestRepository friendRequestRepository, IFriendshipRepository friendshipRepository) : IFriendRequestService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IFriendRequestRepository _friendRequestRepository = friendRequestRepository;
        private readonly IFriendshipRepository _friendshipRepository = friendshipRepository;

        public async Task<FriendshipDto?> AcceptRequestAsync(Guid requestId, string currentUserId)
        {
            var request = await _friendRequestRepository.GetById(requestId);
            if (request is null) return null;
            if (request.ReceiverId != currentUserId) return null;
            if (request.Status != FriendRequestStatus.Pending) return null;

            FriendshipDto result;

            request.Status = FriendRequestStatus.Accepted;
            request.UpdatedAt = DateTime.UtcNow;
            await _friendRequestRepository.UpdateAsync(requestId, request);

            var existingFriendship = await _friendshipRepository.GetByUsersAsync(request.SenderId, request.ReceiverId);

            if (existingFriendship is not null)
            {
                existingFriendship.Status = FriendshipStatus.Active;
                existingFriendship.UpdatedAt = DateTime.UtcNow;

                await _friendshipRepository.UpdateAsync(existingFriendship.Id, existingFriendship);
                result = _mapper.Map<FriendshipDto>(existingFriendship);
            }
            else
            {
                var frienship = new Friendship
                {
                    Id = Guid.NewGuid(),
                    User1Id = request.SenderId,
                    User2Id = request.ReceiverId,
                    Status = FriendshipStatus.Active,
                    CreatedAt = DateTime.UtcNow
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
            if (request.Status == FriendRequestStatus.Pending) return false;

            if (request.SenderId == currentUserId)
                request.SenderHistoryVisible = false;

            request.UpdatedAt = DateTime.UtcNow;
            await _friendRequestRepository.UpdateAsync(requestId, request);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IReadOnlyList<FriendRequestDto>> GetPendingReceivedAsync(string userId)
        {
            var list = await _friendRequestRepository.GetPendingReceivedAsync(userId);
            return _mapper.Map<IReadOnlyList<FriendRequestDto>>(list);
        }

        public async Task<IReadOnlyList<FriendRequestDto>> GetSentHistoryAsync(string userId)
        {
            var list = await _friendRequestRepository.GetSentHistoryAsync(userId);
            return _mapper.Map<IReadOnlyList<FriendRequestDto>>(list);
        }

        public async Task<bool> RejectRequestAsync(Guid requestId, string currentUserId)
        {
            var request = await _friendRequestRepository.GetById(requestId);

            if (request is null) return false;
            if (request.ReceiverId != currentUserId) return false;
            if (request.Status != FriendRequestStatus.Pending) return false;

            request.Status = FriendRequestStatus.Rejected;
            request.UpdatedAt = DateTime.UtcNow;

            await _friendRequestRepository.UpdateAsync(requestId, request);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<FriendRequestDto?> SendRequestAsync(CreateFriendRequestDto dto)
        {
            bool alreadyPending = await _friendRequestRepository.HasPendingRequestAsync(dto.SenderId, dto.ReceiverId);
            if (alreadyPending) return null;

            bool alreadyFriends = await _friendshipRepository.AreFriendsActiveAsync(dto.SenderId, dto.ReceiverId);
            if (alreadyFriends) return null;

            var entity = new FriendRequest
            {
                Id = Guid.NewGuid(),
                SenderId = dto.SenderId,
                ReceiverId = dto.ReceiverId,
                Status = FriendRequestStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _friendRequestRepository.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<FriendRequestDto>(entity);
        }
    }
}