using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.User
{
    public class ResendEmailViewModel
    {
        [Required(ErrorMessage = "Debe ingresar el nombre de usuario.")]
        public string UserName { get; set; } = string.Empty;
    }
}
