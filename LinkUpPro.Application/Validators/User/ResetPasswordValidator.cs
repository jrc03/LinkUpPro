using FluentValidation;
using LinkUpPro.Application.DTOs.User;

namespace LinkUpPro.Application.Validators.User
{
    public class ResetPasswordValidator : AbstractValidator<ResetPasswordRequestDto>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.Password).NotEmpty();
            RuleFor(x => x.ConfirmPassword).NotEmpty();

            RuleFor(x => x).Must(x => x.Password == x.ConfirmPassword)
                .WithMessage("Las contraseñas no coinciden.");
        }
    }
}
