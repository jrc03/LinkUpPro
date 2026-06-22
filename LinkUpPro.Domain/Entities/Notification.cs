using System;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public string TriggerUserId { get; set; } = string.Empty;
        public string RecipientUserId { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public int? PostId { get; set; }
        public int? CommentId { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User TriggerUser { get; set; } = null!;
        public User RecipientUser { get; set; } = null!;
        public Post? Post { get; set; }
        public Comment? Comment { get; set; }
    }
}
