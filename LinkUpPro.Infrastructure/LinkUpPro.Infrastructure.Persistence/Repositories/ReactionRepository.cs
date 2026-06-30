using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class ReactionRepository(AppDbContext context) : GenericRepository<Reaction, Guid>(context), IReactionRepository
    {
        public async Task<Reaction?> GetByUserAndPostAsync(string userId, Guid postId)
        {
            return await _context.Reactions
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId);
        }

        public async Task HardDeleteAsync(Guid id)
        {
            var reaction = await _context.Reactions.FirstOrDefaultAsync(r => r.Id == id);
            if (reaction is not null)
                _context.Reactions.Remove(reaction);
        }

        public async Task<Dictionary<Guid, string>> GetUserReactionsAsync(string userId, IEnumerable<Guid> postIds)
        {
            return await _context.Reactions
                .Where(r => r.UserId == userId && postIds.Contains(r.PostId))
                .ToDictionaryAsync(r => r.PostId, r => r.Type.ToString());
        }
    }
}