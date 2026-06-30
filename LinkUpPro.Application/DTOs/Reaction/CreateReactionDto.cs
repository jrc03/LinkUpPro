using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.Reaction
{
    public class CreateReactionDto
    {
        public Guid PostId { get; set; }
        public ReactionType Type { get; set; }
    }
}