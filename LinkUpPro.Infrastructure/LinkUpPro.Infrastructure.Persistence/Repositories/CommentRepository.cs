using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class CommentRepository(AppDbContext context) : GenericRepository<Comment, Guid>(context), ICommentRepository
    {
        
    }
}