using LinkUpPro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Components
{
    [ViewComponent]
    public class NotificationBadgeViewComponent : ViewComponent
    {
        private readonly INotificationService _notificationService;
        private readonly IAccountService _accountService;

        public NotificationBadgeViewComponent(INotificationService notificationService, IAccountService accountService)
        {
            _notificationService = notificationService;
            _accountService = accountService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _accountService.GetByUserNameAsync(User.Identity?.Name ?? "");

            if (user is null)
                return Content("");

            var count = await _notificationService.GetUnreadCountAsync(user.Id);

            if (count == 0)
                return Content("");

            return Content($"({count})");
        }
    }
}
