namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class OwnBoardViewModel
    {
        public Guid GameId { get; set; }
        public string OpponentName { get; set; } = string.Empty;
        public IReadOnlyList<BoardCellViewModel> OwnBoard { get; set; } = new List<BoardCellViewModel>();

        public bool IsFinishedGame { get; set; }
    }
}
