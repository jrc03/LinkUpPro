using LinkUpPro.Application.DTOs.Reaction;
using LinkUpPro.Application.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class ReactionService : IReactionService
    {
        public Task<Dictionary<Guid, string?>> GetUserReactionsAsync(string userId, IEnumerable<Guid> postIds)
        {
            throw new NotImplementedException();
        }

        public Task RemoveReactionAsync(string userId, Guid postId)
        {
            throw new NotImplementedException();
        }

        public Task<ReactionDto?> SetReactionAsync(string userId, CreateReactionDto dto)
        {
            throw new NotImplementedException();
        }
    }
}