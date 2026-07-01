using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class CreateGameViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un usuario para iniciar la partida.")]
        public string? SelectedFriendId { get; set; }

        public string? SearchUserName { get; set; }

        public IReadOnlyList<AvailableBattleshipFriendViewModel> AvailableFriends { get; set; } = new List<AvailableBattleshipFriendViewModel>();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
