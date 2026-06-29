using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface ICommentRepository : IGenericRepository<Comment, Guid>
    {
    }
}