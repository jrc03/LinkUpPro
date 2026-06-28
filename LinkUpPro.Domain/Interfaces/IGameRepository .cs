
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IGameRepository : IGenericRepository<Game, Guid>
    {
        Task<Game?> GetGameWithDetailsAsync(Guid gameId);
        Task<bool> HasActiveGameBetweenUsersAsync(string user1Id, string user2Id);
        Task<IReadOnlyList<Game>> GetActiveGamesForUserAsync(string userId);
        Task<IReadOnlyList<Game>> GetGameHistoryForUserAsync(string userId);
    }
}