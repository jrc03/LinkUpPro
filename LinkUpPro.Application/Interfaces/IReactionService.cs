using LinkUpPro.Application.DTOs.Reaction;

namespace LinkUpPro.Application.Interfaces
{
    public interface IReactionService
    {
        Task<ReactionDto?> SetReactionAsync(string userId, CreateReactionDto dto);
Task RemoveReactionAsync(string userId, Guid postId);
Task<Dictionary<Guid, string?>> GetUserReactionsAsync(string userId, IEnumerable<Guid> postIds);
    }
}