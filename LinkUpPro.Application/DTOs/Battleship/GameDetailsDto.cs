namespace LinkUpPro.Application.DTOs.Battleship
{
    public class GameDetailsDto
    {
        public Guid Id { get; set; }

        public string CreatorId { get; set; } = string.Empty;
        public string CreatorName { get; set; } = string.Empty;

        public string OpponentId { get; set; } = string.Empty;
        public string OpponentName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
        public bool IsSettingUp { get; set; }
        public bool IsInBattle { get; set; }
        public bool IsFinished { get; set; }

        public DateTime CreatedAt { get; set; }

        public string CurrentTurnPlayerId { get; set; } = string.Empty;
        public DateTime? TurnStartedAt { get; set; }

        public string? WinnerId { get; set; }
        public DateTime? FinishedAt { get; set; }

        public bool CurrentUserHasPlacedAllShips { get; set; }
        public bool OpponentHasPlacedAllShips { get; set; }
        public List<int> CurrentUserPlacedShipSizes { get; set; } = new();
        public List<PendingShipDto> CurrentUserPendingShips { get; set; } = new();

        public List<BoardCellDto> OwnBoard { get; set; } = new();
        public List<BoardCellDto> OpponentBoard { get; set; } = new();
    }
}
