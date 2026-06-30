using LinkUpPro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Components
{
    [ViewComponent]
    public class FriendRequestBadgeViewComponent : ViewComponent
    {
        private readonly IFriendRequestService _friendRequestService;
        private readonly IAccountService _accountService;

        public FriendRequestBadgeViewComponent(IFriendRequestService friendRequestService, IAccountService accountService)
        {
            _friendRequestService = friendRequestService;
            _accountService = accountService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _accountService.GetByUserNameAsync(User.Identity?.Name ?? "");

            var pendingRequests = await _friendRequestService.GetPendingReceivedAsync(user.Id);
            var count = pendingRequests.Count;

            if(count == 0)
                return Content("");
                
            return Content($"({count})");
        }
    }
}