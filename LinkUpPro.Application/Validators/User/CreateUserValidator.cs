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
                .NotEmpty().WithMessage("Debe ingresar su nombre.");

            RuleFor(x => x.LastName)
           .NotEmpty().WithMessage("Debe ingresar su apellido.");

            RuleFor(x => x.Phone)
                 .NotEmpty().WithMessage("Debe ingresar un número de teléfono.")
                 .Matches(@"^(809|829|849)-\d{3}-\d{4}$")
                 .WithMessage("Debe ingresar un número telefónico válido de República Dominicana.");

            // para identity
            RuleFor(x => x.UserName)
                 .NotEmpty().WithMessage("El nombre de usuario es requerido.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El correo electrónico es requerido.")
                .EmailAddress().WithMessage("El correo electrónico debe tener un formato válido.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es requerida.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Debe confirmar su contraseña.")
                .Equal(x => x.Password).WithMessage("La contraseña y su confirmación no coinciden.");
        }
    }
}