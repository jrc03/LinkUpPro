using System;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Domain.Entities
{
    public class Attack
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public string AttackerId { get; set; } = string.Empty;
        public int Row { get; set; }
        public int Column { get; set; }
        public AttackResult Result { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Game Game { get; set; } = null!;
        public User Attacker { get; set; } = null!;
    }
}
