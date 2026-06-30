using System.ComponentModel.DataAnnotations;
using LinkUpPro.Application.DTOs.Friendship;

namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class CreateGameViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un usuario para iniciar la partida.")]
        public string? SelectedFriendId { get; set; }

        public string? SearchUserName { get; set; }

        public IReadOnlyList<UserSummaryDto> AvailableFriends { get; set; } = new List<UserSummaryDto>();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
