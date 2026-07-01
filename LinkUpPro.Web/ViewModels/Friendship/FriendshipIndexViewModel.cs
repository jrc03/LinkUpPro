using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Web.ViewModels.Post;

namespace LinkUpPro.Web.ViewModels.Friendship
{
    public class FriendshipIndexViewModel
    {
        public int TotalFriends { get; set; }
        public int AvailablePostsCount { get; set; }

        public IReadOnlyList<FriendshipDto> Friends { get; set; }
            = new List<FriendshipDto>();

        public string? SearchTerm { get; set; }

        public List<PostViewModel> Posts { get; set; } = [];
        public PostFilterViewModel Filter { get; set; } = new();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
