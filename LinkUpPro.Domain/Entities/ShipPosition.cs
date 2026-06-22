namespace LinkUpPro.Domain.Entities
{
    public class ShipPosition
    {
        public int Id { get; set; }
        public int ShipId { get; set; }
        public int GameId { get; set; }
        public string PlayerId { get; set; } = string.Empty;
        public int Row { get; set; }
        public int Column { get; set; }
        public bool IsHit { get; set; }

        // Navigation property
        public Ship Ship { get; set; } = null!;
    }
}
