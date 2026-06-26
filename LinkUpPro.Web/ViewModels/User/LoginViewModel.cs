using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.User
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Debe ingresar el nombre de usuario")]
        [DataType(DataType.Text)]
        public required string UserName {get; set;}
        [Required(ErrorMessage = "Debe ingresar la contraseña de usuario")]
        [DataType(DataType.Password)]
        public required string Password {get; set;}
        public bool RememberMe {get; set;}
    }
}