using System;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Domain.Entities
{
    public class Reaction : BaseEntityWithCreatedAt<Guid>
    {
        public Guid PostId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ReactionType Type { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Post Post { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
