namespace LinkUpPro.Application.DTOs.Post
{
    public class PostFilterDto
    {
        public string? SearchText {get; set;}
        public string? ContentType {get; set;}
        public DateTime? DateFrom {get; set;}
        public DateTime? DateTo {get; set;}
        public bool? IsEdited {get; set;}
        public string? FriendId {get; set;}
    }
}