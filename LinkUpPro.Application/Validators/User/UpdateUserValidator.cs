using System.Security.Cryptography.X509Certificates;
using FluentValidation;
using LinkUpPro.Application.DTOs.User;

namespace LinkUpPro.Application.Validators.User
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Debe ingresar su nombre");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Debe ingresar su apellido");

            RuleFor(x => x.Phone)
             .NotEmpty().WithMessage("Debe ingresar un número de teléfono.")
             .Matches(@"^(809|829|849)-\d{3}-\d{4}$")
             .WithMessage("Debe ingresar un número telefónico válido de República Dominicana.");

            // Si un campo de contraseña está lleno, todos deben estar llenos
            RuleFor(x => x).Custom((dto, context) =>
            {
                var anyFilled = !string.IsNullOrWhiteSpace(dto.CurrentPassword)
                             || !string.IsNullOrWhiteSpace(dto.NewPassword)
                             || !string.IsNullOrWhiteSpace(dto.ConfirmPassword);

                var allFilled = !string.IsNullOrWhiteSpace(dto.CurrentPassword)
                             && !string.IsNullOrWhiteSpace(dto.NewPassword)
                             && !string.IsNullOrWhiteSpace(dto.ConfirmPassword);

                if (anyFilled && !allFilled)
                    context.AddFailure("Para cambiar su contraseña debe completar la contraseña actual, la nueva contraseña y su confirmación.");
            });

            // Solo valida reglas detalladas cuando los tres campos están presentes
            When(x => !string.IsNullOrWhiteSpace(x.CurrentPassword)
                   && !string.IsNullOrWhiteSpace(x.NewPassword)
                   && !string.IsNullOrWhiteSpace(x.ConfirmPassword), () =>
                {
                    RuleFor(x => x.ConfirmPassword)
                        .Equal(x => x.NewPassword).WithMessage("La nueva contraseña y su confirmación no coinciden.");

                    RuleFor(x => x.NewPassword)
                        .NotEqual(x => x.CurrentPassword).WithMessage("La nueva contraseña debe ser diferente de la contraseña actual.")
                        .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
                        .Matches(@"[A-Z]").WithMessage("Debe contener al menos una mayúscula.")
                        .Matches(@"[a-z]").WithMessage("Debe contener al menos una minúscula.")
                        .Matches(@"[0-9]").WithMessage("Debe contener al menos un dígito.")
                        .Matches(@"[^a-zA-Z0-9]").WithMessage("Debe contener al menos un carácter especial.");
                });

        }
    }
}
