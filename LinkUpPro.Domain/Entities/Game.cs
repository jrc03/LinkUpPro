using System;
using System.Collections.Generic;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Domain.Entities
{
    public class Game
    {
        public int Id { get; set; }
        public string CreatorId { get; set; } = string.Empty;
        public string OpponentId { get; set; } = string.Empty;
        public GameStatus Status { get; set; }
        public string CurrentTurnPlayerId { get; set; } = string.Empty;
        public DateTime? TurnStartedAt { get; set; }
        public string? WinnerId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; set; }

        // Navigation properties
        public User Creator { get; set; } = null!;
        public User Opponent { get; set; } = null!;
        public User? Winner { get; set; }
        public ICollection<Ship> Ships { get; set; } = new List<Ship>();
        public ICollection<Attack> Attacks { get; set; } = new List<Attack>();
    }
}
