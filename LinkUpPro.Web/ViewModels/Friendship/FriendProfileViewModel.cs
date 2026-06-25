using LinkUpPro.Application.DTOs.Friendship;

namespace LinkUpPro.Web.ViewModels.Friendship
{
    /// <summary>
    /// ViewModel para la pantalla de perfil de un amigo.
    /// El PDF exige mostrar: foto, nombre completo, username, amigos en común,
    /// y las publicaciones del amigo (Solo amigos, activas).
    /// Las publicaciones vendrán del servicio de Posts (Programador 1 - Fase 3).
    /// </summary>
    public class FriendProfileViewModel
    {
        // Datos del amigo visitado
        public string FriendId { get; set; } = string.Empty;
        public string FriendFullName { get; set; } = string.Empty;
        public string FriendUserName { get; set; } = string.Empty;
        public string FriendPhoto { get; set; } = string.Empty;

        // Amigos en común (conteo y lista detallada al hacer clic)
        public int MutualFriendsCount { get; set; }
        public IReadOnlyList<UserSummaryDto> MutualFriends { get; set; }
            = new List<UserSummaryDto>();

        // Publicaciones — placeholder hasta integración con Programador 1
        // Se llenará en Fase 3 cuando exista IPostService
        // public IReadOnlyList<PostDto> Posts { get; set; } = new List<PostDto>();

        public string? ErrorMessage { get; set; }
    }
}
