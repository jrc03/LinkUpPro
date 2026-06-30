namespace LinkUpPro.Application.DTOs.Battleship
{
    public class AttackCellDto
    {
        public Guid GameId { get; set; }
        public string AttackerId { get; set; } = string.Empty;

        public int Row { get; set; }
        public int Column { get; set; }
    }
}