using System;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Domain.Entities
{
    public class FriendRequest
    {
        public int Id { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string ReceiverId { get; set; } = string.Empty;
        public FriendRequestStatus Status { get; set; }
        public bool SenderHistoryVisible { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public User Sender { get; set; } = null!;
        public User Receiver { get; set; } = null!;
    }
}
