using LinkUpPro.Application.DTOs.Comment;

namespace LinkUpPro.Application.Interfaces
{
    public interface ICommentService 
    {
        Task<CommentDto> CreateCommentAsync(string userId, CreateCommentDto dto);
        Task<CommentDto> UpdateCommentAsync(string userId, Guid commentId, UpdateCommentDto dto);
        Task DeleteCommentAsync(string userId, Guid commentId);
        Task<IReadOnlyList<CommentDto>> GetPostCommentsAsync(Guid postId, string currentUserId);
    }
}