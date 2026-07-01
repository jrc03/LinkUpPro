using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Web.ViewModels.Post;

namespace LinkUpPro.Web.ViewModels.Friendship
{
    public class FriendProfileViewModel
    {
        public string FriendId { get; set; } = string.Empty;
        public string FriendFullName { get; set; } = string.Empty;
        public string FriendUserName { get; set; } = string.Empty;
        public string FriendPhoto { get; set; } = string.Empty;

        public int MutualFriendsCount { get; set; }
        public IReadOnlyList<UserSummaryDto> MutualFriends { get; set; }
            = new List<UserSummaryDto>();

        public List<PostViewModel> Posts { get; set; } = [];

        public string? ErrorMessage { get; set; }
    }
}
