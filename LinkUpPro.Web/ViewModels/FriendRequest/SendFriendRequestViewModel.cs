using LinkUpPro.Application.DTOs.Friendship;
using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.FriendRequest
{
    /// <summary>
    /// ViewModel para la pantalla "Nueva Solicitud de Amistad".
    /// Muestra el listado de usuarios disponibles y un buscador por username.
    /// El usuario selecciona uno via radio button y presiona "Enviar solicitud".
    /// </summary>
    public class SendFriendRequestViewModel
    {
        // Listado de usuarios disponibles (viene del servicio)
        public IReadOnlyList<UserSummaryDto> AvailableUsers { get; set; }
            = new List<UserSummaryDto>();

        // El ID del usuario seleccionado mediante el radio button
        // Required: si no seleccionó nadie, el PDF pide mostrar un error
        [Required(ErrorMessage = "Debe seleccionar un usuario para enviar la solicitud de amistad.")]
        public string? SelectedUserId { get; set; }

        // Campo del buscador — no es requerido, es un filtro opcional
        public string? SearchUserName { get; set; }

        // Mensajes de retroalimentación
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
