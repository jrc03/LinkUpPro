using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.Notification
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public string TriggerUserId { get; set; } = string.Empty;
        public string TriggerUserName { get; set; } = string.Empty;
        public string TriggerUserPhoto { get; set; } = string.Empty;
        public string RecipientUserId { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public Guid? PostId { get; set; }
        public Guid? CommentId { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}