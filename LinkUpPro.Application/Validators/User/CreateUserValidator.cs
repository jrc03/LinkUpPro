using FluentValidation;
using LinkUpPro.Application.DTOs.User;

namespace LinkUpPro.Application.Validators.User
{
    public class CreateUserValidator : AbstractValidator<RegisterUserDto>
    {
        public CreateUserValidator()
        {
            // para dominio
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Debe ingresar su nombre.")
                .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Debe ingresar su nombre.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Debe ingresar su apellido.")
                .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Debe ingresar su apellido.");

            RuleFor(x => x.Phone)
                 .NotEmpty().WithMessage("Debe ingresar un número de teléfono.")
                 .Matches(@"^(809|829|849)-\d{3}-\d{4}$")
                 .WithMessage("Debe ingresar un número telefónico válido de República Dominicana.");

            // para identity
            RuleFor(x => x.UserName)
                 .NotEmpty().WithMessage("El nombre de usuario es requerido.")
                 .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("El nombre de usuario es requerido.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo electrónico es requerido.")
                .EmailAddress().WithMessage("El correo electrónico debe tener un formato válido.");

            RuleFor(x => x.ProfilePhoto)
                .NotEmpty().WithMessage("Debe ingresar una foto de perfil.")
                .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Debe ingresar una foto de perfil.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es requerida.")
                .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
                .Matches(@"[A-Z]").WithMessage("Debe contener al menos una mayúscula.")
                .Matches(@"[a-z]").WithMessage("Debe contener al menos una minúscula.")
                .Matches(@"[0-9]").WithMessage("Debe contener al menos un dígito.")
                .Matches(@"[^a-zA-Z0-9]").WithMessage("Debe contener al menos un carácter especial.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Debe confirmar su contraseña.")
                .Equal(x => x.Password).WithMessage("La contraseña y su confirmación no coinciden.");
        }
    }
}
