namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class BattleViewModel
    {
        public Guid GameId { get; set; }

        public string CurrentUserId { get; set; } = string.Empty;
        public string CurrentTurnPlayerId { get; set; } = string.Empty;
        public string OpponentName { get; set; } = string.Empty;

        public bool IsCurrentUserTurn { get; set; }
        public bool GameFinished { get; set; }

        public string Status { get; set; } = string.Empty;
        public string TurnMessage { get; set; } = string.Empty;

        public IReadOnlyList<BoardCellViewModel> AttackBoard { get; set; } = new List<BoardCellViewModel>();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
