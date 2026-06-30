namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class BattleshipIndexViewModel
    {
        public List<ActiveGameViewModel> ActiveGames { get; set; } = new();
        public List<FinishedGameViewModel> FinishedGames { get; set; } = new();

        public int TotalGames { get; set; }
        public int WonGames { get; set; }
        public int LostGames { get; set; }

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
