namespace LinkUpPro.Web.ViewModels.Post;

public class HomeViewModel
{
    public CreatePostViewModel CreatePost { get; set; } = new();
    public PostFilterViewModel Filter { get; set; } = new();
    public List<PostViewModel> Posts { get; set; } = [];
}
