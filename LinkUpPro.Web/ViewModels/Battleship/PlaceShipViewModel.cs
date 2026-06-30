using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class PlaceShipViewModel
    {
        public Guid GameId { get; set; }

        [Range(2, 5, ErrorMessage = "El barco seleccionado no es valido.")]
        public int ShipSize { get; set; }

        [Range(1, 12, ErrorMessage = "La fila seleccionada esta fuera del tablero.")]
        public int StartRow { get; set; }

        [Range(1, 12, ErrorMessage = "La columna seleccionada esta fuera del tablero.")]
        public int StartColumn { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la direccion del barco.")]
        public string? Direction { get; set; }

        public string OpponentName { get; set; } = string.Empty;
        public IReadOnlyList<DirectionOptionViewModel> Directions { get; set; } = new List<DirectionOptionViewModel>();
        public IReadOnlyList<BoardCellViewModel> OwnBoard { get; set; } = new List<BoardCellViewModel>();

        public string? ErrorMessage { get; set; }
    }
}
