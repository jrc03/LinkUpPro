using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.FriendRequest
{
    public class FriendRequestDto
    {
        public Guid Id { get; set; }

        // Datos del emisor
        public string SenderId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;       // "Nombre Apellido"
        public string SenderUserName { get; set; } = string.Empty;   // username único de login
        public string SenderPhoto { get; set; } = string.Empty;

        // Datos del receptor
        public string ReceiverId { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;     // "Nombre Apellido"
        public string ReceiverUserName { get; set; } = string.Empty; // username único de login
        public string ReceiverPhoto { get; set; } = string.Empty;    // foto para vista "enviadas"

        // Estado y fechas
        public FriendRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }  // fecha de aceptación/rechazo/cancelación

        // Datos calculados (se llenan en el servicio o controlador)
        public int MutualFriendsCount { get; set; }
    }
}