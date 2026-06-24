using FluentValidation;
using LinkUpPro.Application.DTOs.User;

namespace LinkUpPro.Application.Validators.User
{
    public class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("El nombre de usuario es requerido.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("La contraseña es requerida.");
        }
    }
}