namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class WaitingOpponentViewModel
    {
        public Guid GameId { get; set; }
        public string OpponentName { get; set; } = string.Empty;
        public IReadOnlyList<BoardCellViewModel> OwnBoard { get; set; } = new List<BoardCellViewModel>();

        public string Message { get; set; } = "El otro jugador aun no termina de configurar sus barcos.";
    }
}
