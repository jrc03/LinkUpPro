using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class PostRepository(AppDbContext context) : GenericRepository<Post, Guid>(context), IPostRepository
    {
        public async Task<Post?> GetPostWithDetailsAsync(Guid id)
        {
            return await _context.Posts
                .Include(x => x.User)
                .Include(x => x.Comments)
                .Include(x => x.Reactions)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IReadOnlyList<Post>> GetUserPostsWithDetailsAsync(string userId)
        {
            return await _context.Posts
                .Include(x => x.User)
                .Include(x => x.Comments)
                .Include(x => x.Reactions)
                .Where(x => x.UserId == userId)
                .Where(x => x.IsDeleted != true)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Post>> GetFriendsFeedAsync(IReadOnlyList<string> friendIds)
        {
            return await _context.Posts
                .Include(x => x.User)
                .Include(x => x.Comments)
                .Include(x => x.Reactions)
                .Where(x => friendIds.Contains(x.UserId))
                .Where(x => !x.IsDeleted)
                .Where(x => x.Privacy == PrivacyType.OnlyFriends)
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Dictionary<Guid, (int Likes, int Dislikes, int Comments)>> GetPostCountsAsync(IEnumerable<Guid> postIds)
        {
            return await _context.Posts
                .Where(p => postIds.Contains(p.Id))
                .Select(p => new
                {
                    PostId = p.Id,
                    Likes = p.Reactions.Count(r => r.Type == ReactionType.Like),
                    Dislikes = p.Reactions.Count(r => r.Type == ReactionType.Dislike),
                    Comments = p.Comments.Count(c => !c.IsDeleted)
                })
                .ToDictionaryAsync(
                    k => k.PostId,
                    v => (v.Likes, v.Dislikes, v.Comments));
        }
    }
}