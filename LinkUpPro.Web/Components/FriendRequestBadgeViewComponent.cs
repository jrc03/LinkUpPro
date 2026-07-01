using LinkUpPro.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinkUpPro.Web.Components
{
    [ViewComponent]
    public class FriendRequestBadgeViewComponent : ViewComponent
    {
        private readonly IFriendRequestService _friendRequestService;

        public FriendRequestBadgeViewComponent(IFriendRequestService friendRequestService)
        {
            _friendRequestService = friendRequestService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Content("");

            var pendingRequests = await _friendRequestService.GetPendingReceivedAsync(userId);
            var count = pendingRequests.Count;

            if (count == 0)
                return Content("");

            return Content($"({count})");
        }
    }
}
