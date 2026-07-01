namespace LinkUpPro.Web.ViewModels.Notification;

public class NotificationIndexViewModel
{
    public List<NotificationViewModel> Notifications { get; set; } = [];
    public int UnreadCount { get; set; }
    public string? FilterType { get; set; }
    public string? FilterStatus { get; set; }
}
