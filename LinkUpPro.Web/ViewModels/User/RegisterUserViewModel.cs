using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.User
{
    public class RegisterUserViewModel
    {
        [Required(ErrorMessage = "Debe ingresar su nombre.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Debe ingresar su apellido.")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "Debe ingresar un número de teléfono.")]
        [RegularExpression(@"^(809|829|849)-\d{3}-\d{4}$",
            ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana.")]
        public required string Phone { get; set; }

        [Required(ErrorMessage = "El correo electrónico es requerido.")]
        [EmailAddress(ErrorMessage = "El correo electrónico debe tener un formato válido.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una foto de perfil.")]
        [DataType(DataType.Upload)]
        public IFormFile? ProfilePhoto { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es requerido.")]
        public required string UserName { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public required string Password { get; set; }

        [Required(ErrorMessage = "Debe confirmar su contraseña.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "La contraseña y su confirmación no coinciden.")]
        public required string ConfirmPassword { get; set; }

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
