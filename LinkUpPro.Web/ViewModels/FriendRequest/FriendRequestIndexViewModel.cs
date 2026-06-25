using LinkUpPro.Application.DTOs.FriendRequest;
using LinkUpPro.Application.DTOs.Friendship;

namespace LinkUpPro.Web.ViewModels.FriendRequest
{
    /// <summary>
    /// ViewModel para la pantalla principal de Solicitudes de Amistad.
    /// Agrupa las dos secciones que el PDF exige:
    ///   1. Solicitudes pendientes de responder (recibidas)
    ///   2. Historial de solicitudes enviadas (visibles)
    /// También incluye el contador para la badge del menú.
    /// </summary>
    public class FriendRequestIndexViewModel
    {
        // --- Sección 1: solicitudes recibidas en espera ---
        public IReadOnlyList<FriendRequestDto> PendingReceived { get; set; }
            = new List<FriendRequestDto>();

        // --- Sección 2: historial de solicitudes enviadas ---
        public IReadOnlyList<FriendRequestDto> SentHistory { get; set; }
            = new List<FriendRequestDto>();

        // Usado por el badge del menú (se pasa desde el layout vía ViewBag o aquí directamente)
        public int PendingCount => PendingReceived.Count;

        // Mensaje de éxito/error para mostrar tras una acción (Aceptar, Rechazar, etc.)
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
