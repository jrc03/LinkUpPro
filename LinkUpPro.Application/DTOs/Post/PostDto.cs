using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.Post
{
    public class PostDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserPhoto { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Content { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string MediaUrl { get; set; } = string.Empty;
        public PrivacyType Privacy { get; set; }
        public bool AllowComments { get; set; }
        public bool IsEdited { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public int CommentCount { get; set; }


    }
}