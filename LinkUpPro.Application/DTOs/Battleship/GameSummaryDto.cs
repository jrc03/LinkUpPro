namespace LinkUpPro.Application.DTOs.Battleship
{
    public class GameSummaryDto
    {
        public Guid Id { get; set; }

        public string CreatorId { get; set; } = string.Empty;
        public string CreatorName { get; set; } = string.Empty;

        public string OpponentId { get; set; } = string.Empty;
        public string OpponentName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
        public bool IsInBattle { get; set; }

        public string? WinnerId { get; set; }
        public string? WinnerName { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
    }
}
