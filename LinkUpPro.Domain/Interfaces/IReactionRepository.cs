using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IReactionRepository : IGenericRepository<Reaction, Guid>
    {
        Task<Reaction?> GetByUserAndPostAsync(string userId, Guid postId);
        Task HardDeleteAsync(Guid id);
        Task<Dictionary<Guid, string>> GetUserReactionsAsync(string userId, IEnumerable<Guid> postIds);
    }
}