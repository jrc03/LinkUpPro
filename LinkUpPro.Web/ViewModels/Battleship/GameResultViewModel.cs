namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class GameResultViewModel
    {
        public Guid GameId { get; set; }

        public string FriendName { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
        public string WinnerName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public double DurationHours { get; set; }

        public string BoardTitle { get; set; } = string.Empty;
        public bool ShowingOpponentAttackBoard { get; set; }

        public IReadOnlyList<BoardCellViewModel> Board { get; set; } = new List<BoardCellViewModel>();
    }
}
