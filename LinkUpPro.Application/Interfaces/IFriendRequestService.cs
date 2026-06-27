using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LinkUpPro.Application.DTOs.FriendRequest;
using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Interfaces
{
    public interface IFriendRequestService
    {
        Task<FriendRequestDto?> SendRequestAsync(CreateFriendRequestDto dto);
        Task<FriendshipDto?> AcceptRequestAsync(Guid requestId, string currentUserId);
        Task<bool> RejectRequestAsync(Guid requestId, string currentUserId);
        Task<bool> CancelRequestAsync(Guid requestId, string currentUserId);
        Task<bool> DeleteFromHistoryAsync(Guid requestId, string currentUserId);
        Task<IReadOnlyList<FriendRequestDto>> GetPendingReceivedAsync(string userId);
        Task<FriendRequestDto?> GetPendingReceivedByIdAsync(Guid requestId, string currentUserId);
        Task<FriendRequestDto?> GetPendingSentByIdAsync(Guid requestId, string currentUserId);
        Task<IReadOnlyList<FriendRequestDto>> GetSentHistoryAsync(string userId);
        Task<FriendRequestDto?> GetSentHistoryByIdAsync(Guid requestId, string currentUserId);

    }
}
