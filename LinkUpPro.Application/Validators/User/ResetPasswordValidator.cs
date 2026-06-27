using FluentValidation;
using LinkUpPro.Application.DTOs.User;

namespace LinkUpPro.Application.Validators.User
{
    public class ResetPasswordValidator : AbstractValidator<ResetPasswordRequestDto>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Debe ingresar una nueva contraseña.")
                .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
                .Matches(@"[A-Z]").WithMessage("Debe contener al menos una mayúscula.")
                .Matches(@"[a-z]").WithMessage("Debe contener al menos una minúscula.")
                .Matches(@"[0-9]").WithMessage("Debe contener al menos un dígito.")
                .Matches(@"[^a-zA-Z0-9]").WithMessage("Debe contener al menos un carácter especial.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Debe confirmar su contraseña.")
                .Equal(x => x.Password).WithMessage("Las contraseñas no coinciden.");
        }
    }
}
