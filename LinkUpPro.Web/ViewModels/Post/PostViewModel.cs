using LinkUpPro.Web.ViewModels.Comment;

namespace LinkUpPro.Web.ViewModels.Post;

public class PostViewModel
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserPhoto { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string MediaUrl { get; set; } = string.Empty;
    public string? YouTubeEmbedUrl { get; set; }
    public string Privacy { get; set; } = string.Empty;
    public bool AllowComments { get; set; }
    public bool IsEdited { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int LikeCount { get; set; }
    public int DislikeCount { get; set; }
    public int CommentCount { get; set; }
    public string? CurrentUserReaction { get; set; }
    public List<CommentViewModel> Comments { get; set; } = [];
}
