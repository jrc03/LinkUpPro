using LinkUpPro.Application.DTOs.Friendship;

namespace LinkUpPro.Web.ViewModels.Friendship
{
    /// <summary>
    /// ViewModel para la pantalla de confirmación "Eliminar amigo".
    /// El PDF exige: "¿Está seguro que desea eliminar de sus amigos al usuario [username]?"
    /// con botones Cancelar y Aceptar.
    /// </summary>
    public class RemoveFriendViewModel
    {
        // La amistad a eliminar (contiene el nombre y foto del amigo)
        public FriendshipDto Friendship { get; set; } = null!;

        // Mensaje de error si la validación en POST falla
        public string? ErrorMessage { get; set; }
    }
}
