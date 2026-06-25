using LinkUpPro.Application.DTOs.FriendRequest;

namespace LinkUpPro.Web.ViewModels.FriendRequest
{
    /// <summary>
    /// ViewModel para las pantallas de confirmación:
    /// - Confirmar Aceptar solicitud
    /// - Confirmar Rechazar solicitud
    /// - Confirmar Cancelar solicitud
    /// - Confirmar Eliminar del historial
    /// Reutilizamos uno solo porque todas siguen el mismo patrón:
    /// "¿Está seguro que desea [Acción] la solicitud de [Usuario]?"
    /// </summary>
    public class ConfirmFriendRequestViewModel
    {
        // La solicitud sobre la que se actúa
        public FriendRequestDto Request { get; set; } = null!;

        // Tipo de acción: "Aceptar", "Rechazar", "Cancelar", "EliminarHistorial"
        // Lo usamos en la Vista para cambiar el texto del botón y el mensaje
        public string Action { get; set; } = string.Empty;

        // Mensaje de error (si la validación en POST falla)
        public string? ErrorMessage { get; set; }
    }
}
