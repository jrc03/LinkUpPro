using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.Friendship
{
    public class FriendshipDto
    {
        public Guid Id { get; set; }

        // Datos del amigo (el "otro" usuario en la relación)
        public string FriendId { get; set; } = string.Empty;
        public string FriendName { get; set; } = string.Empty;      // "Nombre Apellido"
        public string FriendUserName { get; set; } = string.Empty;  // username para el enlace al perfil
        public string FriendPhoto { get; set; } = string.Empty;

        // Estado de la relación
        public FriendshipStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        // Dato calculado — se asigna después de consultar amigos mutuos
        public int MutualFriendsCount { get; set; }
    }
}