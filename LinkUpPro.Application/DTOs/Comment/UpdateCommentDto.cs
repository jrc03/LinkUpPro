namespace LinkUpPro.Application.DTOs.Comment
{
    public class UpdateCommentDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
