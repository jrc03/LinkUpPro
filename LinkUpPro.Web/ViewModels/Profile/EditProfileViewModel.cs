using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Profile
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Debe ingresar su nombre.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Debe ingresar su apellido.")]
        public required string LastName { get; set; }

        [Required(ErrorMessage = "Debe ingresar un número de teléfono.")]
        [RegularExpression(@"^(809|829|849)-\d{3}-\d{4}$",
            ErrorMessage = "Debe ingresar un número telefónico válido de República Dominicana.")]
        public required string Phone { get; set; }

        [DataType(DataType.Upload)]
        public IFormFile? ProfilePhoto { get; set; }

        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "La nueva contraseña y su confirmación no coinciden.")]
        public string? ConfirmPassword { get; set; }

        public string? CurrentPhoto { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
