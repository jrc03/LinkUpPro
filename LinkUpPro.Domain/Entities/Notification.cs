using System;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Domain.Entities
{
    public class Notification : BaseEntityWithCreatedAt<Guid>
    {
        public string TriggerUserId { get; set; } = string.Empty;
        public string RecipientUserId { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public Guid? PostId { get; set; }
        public Guid? CommentId { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsRead { get; set; }

        // Navigation properties
        public User TriggerUser { get; set; } = null!;
        public User RecipientUser { get; set; } = null!;
        public Post? Post { get; set; }
        public Comment? Comment { get; set; }
    }
}
