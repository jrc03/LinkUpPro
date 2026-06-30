namespace LinkUpPro.Application.DTOs.Battleship
{
    public class AttackResultDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;

        public bool IsHit { get; set; }
        public bool GameFinished { get; set; }

        public string? WinnerId { get; set; }

        public int Row { get; set; }
        public int Column { get; set; }
    }
}