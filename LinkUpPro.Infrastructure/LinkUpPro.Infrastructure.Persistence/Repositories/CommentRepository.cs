using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class CommentRepository(AppDbContext context) : GenericRepository<Comment, Guid>(context), ICommentRepository
    {
        public async Task<Comment?> GetCommentWithUserAsync(Guid id)
        {
            return await _context.Comments
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task HardDeleteAsync(Guid id)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(x => x.Id == id);
            
            if(comment is not null)
                _context.Comments.Remove(comment);
        }

        public async Task<bool> HasRepliesAsync(Guid id)
        {
            return await _context.Comments.AnyAsync(x => x.ParentCommentId == id);
        }

        public async Task<IReadOnlyList<Comment>> GetPostCommentsAsync(Guid postId)
        {
            return await _context.Comments
                .Include(x => x.User)
                .Where(x => x.PostId == postId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}