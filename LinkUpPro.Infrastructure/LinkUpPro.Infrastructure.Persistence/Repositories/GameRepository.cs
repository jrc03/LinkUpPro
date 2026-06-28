using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class GameRepository(AppDbContext context) : GenericRepository<Game, Guid>(context), IGameRepository
    {
        public async Task<Game?> GetGameWithDetailsAsync(Guid gameId)
        {
            return await _context.Games
                .Include(g => g.Creator)
                .Include(g => g.Opponent)
                .Include(g => g.Winner)
                .Include(g => g.Ships)
                    .ThenInclude(s => s.Positions)
                .Include(g => g.Attacks)
                .FirstOrDefaultAsync(g => g.Id == gameId);
        }

        public async Task<bool> HasActiveGameBetweenUsersAsync(string user1Id, string user2Id)
        {
            return await _context.Games.AnyAsync(g =>
                ((g.CreatorId == user1Id && g.OpponentId == user2Id) ||
                 (g.CreatorId == user2Id && g.OpponentId == user1Id)) &&
                (g.Status == GameStatus.SettingUp || g.Status == GameStatus.InBattle));
        }

        public async Task<IReadOnlyList<Game>> GetActiveGamesForUserAsync(string userId)
        {
            return await _context.Games
                .Include(g => g.Creator)
                .Include(g => g.Opponent)
                .Include(g => g.Winner)
                .Where(g =>
                    (g.CreatorId == userId || g.OpponentId == userId) &&
                    (g.Status == GameStatus.SettingUp || g.Status == GameStatus.InBattle))
                .OrderByDescending(g => g.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Game>> GetGameHistoryForUserAsync(string userId)
        {
            return await _context.Games
                .Include(g => g.Creator)
                .Include(g => g.Opponent)
                .Include(g => g.Winner)
                .Where(g =>
                    (g.CreatorId == userId || g.OpponentId == userId) &&
                    (g.Status == GameStatus.Won ||
                     g.Status == GameStatus.Surrendered ||
                     g.Status == GameStatus.Abandoned))
                .OrderByDescending(g => g.FinishedAt ?? g.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
