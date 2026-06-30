using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class SelectShipViewModel
    {
        public Guid GameId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un barco para posicionar.")]
        public int? SelectedShipSize { get; set; }

        public string OpponentName { get; set; } = string.Empty;
        public IReadOnlyList<ShipOptionViewModel> PendingShips { get; set; } = new List<ShipOptionViewModel>();
        public IReadOnlyList<BoardCellViewModel> OwnBoard { get; set; } = new List<BoardCellViewModel>();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
