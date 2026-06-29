using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.Post
{
    public class UpdatePostDto
    {
        public Guid Id {get; set;}
        public string Content {get; set;} = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string? YoutubeUrl {get; set;}
        public PrivacyType Privacy {get; set;}
        public bool AllowComments {get; set;}
    }
}