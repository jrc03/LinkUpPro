using LinkUpPro.Application.DTOs.Friendship;

namespace LinkUpPro.Web.ViewModels.Friendship
{
    /// <summary>
    /// ViewModel para la pantalla principal de Amigos.
    /// El PDF exige mostrar tres secciones en esta pantalla:
    ///   1. Resumen (total amigos, publicaciones disponibles)
    ///   2. Listado de amigos con buscador
    ///   3. (Las publicaciones de amigos son responsabilidad del Programador 1)
    /// </summary>
    public class FriendshipIndexViewModel
    {
        // --- Resumen ---
        public int TotalFriends { get; set; }
        // PublicacionesDisponibles lo calculará el Programador 1 cuando integre Posts

        // --- Listado de amigos con buscador ---
        public IReadOnlyList<FriendshipDto> Friends { get; set; }
            = new List<FriendshipDto>();

        // Término de búsqueda actual (para mantener el valor en el input tras el POST)
        public string? SearchTerm { get; set; }

        // Mensajes de retroalimentación
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
