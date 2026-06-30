using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Web.ViewModels.Notification;

public class NotificationViewModel
{
    public Guid Id { get; set; }
    public string TriggerUserId { get; set; } = string.Empty;
    public string TriggerUserName { get; set; } = string.Empty;
    public string TriggerUserPhoto { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public Guid? PostId { get; set; }
    public Guid? CommentId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool ContentAvailable { get; set; }
}
