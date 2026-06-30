namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class SelectCellViewModel
    {
        public Guid GameId { get; set; }
        public int ShipSize { get; set; }

        public string OpponentName { get; set; } = string.Empty;
        public IReadOnlyList<BoardCellViewModel> OwnBoard { get; set; } = new List<BoardCellViewModel>();

        public string? ErrorMessage { get; set; }
    }
}
