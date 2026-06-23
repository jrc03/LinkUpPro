using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.Email.FriendRequest
{
    public class FriendRequestDto
    {
        public Guid Id { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string SenderPhoto { get; set; } = string.Empty;
        public string ReceiverId { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;
        public FriendRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}