using System;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Domain.Entities
{
    public class FriendRequest : BaseEntityWithCreatedAt<Guid>
    {
        public string SenderId { get; set; } = string.Empty;
        public string ReceiverId { get; set; } = string.Empty;
        public string PairKey { get; set; } = string.Empty;
        public FriendRequestStatus Status { get; set; }
        public bool SenderHistoryVisible { get; set; } = true;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public User Sender { get; set; } = null!;
        public User Receiver { get; set; } = null!;

        public static string CreatePairKey(string userId1, string userId2)
        {
            return string.CompareOrdinal(userId1, userId2) <= 0
                ? $"{userId1}|{userId2}"
                : $"{userId2}|{userId1}";
        }
    }
}
