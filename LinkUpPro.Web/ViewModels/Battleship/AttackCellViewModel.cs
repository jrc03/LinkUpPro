using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class AttackCellViewModel
    {
        public Guid GameId { get; set; }

        [Range(1, 12, ErrorMessage = "La fila seleccionada esta fuera del tablero.")]
        public int Row { get; set; }

        [Range(1, 12, ErrorMessage = "La columna seleccionada esta fuera del tablero.")]
        public int Column { get; set; }
    }
}
