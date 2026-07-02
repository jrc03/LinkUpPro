using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IPostRepository : IGenericRepository<Post, Guid>
    {
        Task<Post?> GetPostWithDetailsAsync(Guid id);
        Task<IReadOnlyList<Post>> GetUserPostsWithDetailsAsync(string userId, PostQueryFilter? filter = null);
        Task<Dictionary<Guid, (int Likes, int Dislikes, int Comments)>> GetPostCountsAsync(IEnumerable<Guid> postIds);
        Task<IReadOnlyList<Post>> GetFriendsFeedAsync(IReadOnlyList<string> friendIds, PostQueryFilter? filter = null);
    }
}