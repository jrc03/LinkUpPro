using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class ReactionRepository(AppDbContext context) : GenericRepository<Reaction, Guid>(context), IReactionRepository
    {
        
    }
}