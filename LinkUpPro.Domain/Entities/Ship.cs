using System.Collections.Generic;

namespace LinkUpPro.Domain.Entities
{
    public class Ship
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public string PlayerId { get; set; } = string.Empty;
        public int Size { get; set; }
        public bool IsPlaced { get; set; }
        public bool IsSunk { get; set; }

        // Navigation properties
        public Game Game { get; set; } = null!;
        public User Player { get; set; } = null!;
        public ICollection<ShipPosition> Positions { get; set; } = new List<ShipPosition>();
    }
}
