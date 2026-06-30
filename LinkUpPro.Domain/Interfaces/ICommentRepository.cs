using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface ICommentRepository : IGenericRepository<Comment, Guid>
    {
        Task<Comment?> GetCommentWithUserAsync(Guid id);
        Task HardDeleteAsync(Guid id);
        Task<bool> HasRepliesAsync(Guid id);
        Task<IReadOnlyList<Comment>> GetPostCommentsAsync(Guid postId);
    }
}