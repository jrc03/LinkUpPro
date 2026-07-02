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

        public async Task<IReadOnlyList<Post>> GetUserPostsWithDetailsAsync(string userId, PostQueryFilter? filter = null)
        {
            var query = _context.Posts
                .Include(x => x.User)
                .Include(x => x.Comments)
                .Include(x => x.Reactions)
                .Where(x => x.UserId == userId)
                .Where(x => x.IsDeleted != true);

            query = ApplyFilter(query, filter);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Post>> GetFriendsFeedAsync(IReadOnlyList<string> friendIds, PostQueryFilter? filter = null)
        {
            var query = _context.Posts
                .Include(x => x.User)
                .Include(x => x.Comments)
                .Include(x => x.Reactions)
                .Where(x => friendIds.Contains(x.UserId))
                .Where(x => !x.IsDeleted)
                .Where(x => x.Privacy == PrivacyType.OnlyFriends);

            query = ApplyFilter(query, filter);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        private static IQueryable<Post> ApplyFilter(IQueryable<Post> query, PostQueryFilter? filter)
        {
            if (filter is null)
                return query;

            if (!string.IsNullOrWhiteSpace(filter.SearchText))
                query = query.Where(x => x.Content.Contains(filter.SearchText));

            if (!string.IsNullOrWhiteSpace(filter.ContentType))
                query = query.Where(x => x.ContentType == filter.ContentType);

            if (filter.DateFrom.HasValue)
                query = query.Where(x => x.CreatedAt >= filter.DateFrom.Value);

            if (filter.DateTo.HasValue)
                query = query.Where(x => x.CreatedAt <= filter.DateTo.Value.AddDays(1));

            if (filter.IsEdited.HasValue)
                query = query.Where(x => x.IsEdited == filter.IsEdited.Value);

            return query;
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