namespace LinkUpPro.Application.DTOs.Friendship
{
    /// <summary>
    /// DTO ligero que representa un usuario en contextos de listado:
    /// - Usuarios disponibles para enviar solicitud
    /// - Amigos en común (clic sobre el contador)
    /// No representa una relación de amistad, solo datos del usuario.
    /// </summary>
    public class UserSummaryDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;    // "Nombre Apellido"
        public string UserName { get; set; } = string.Empty;    // identificador único
        public string ProfilePhoto { get; set; } = string.Empty;
        public int MutualFriendsCount { get; set; }             // calculado en el servicio
    }
}
