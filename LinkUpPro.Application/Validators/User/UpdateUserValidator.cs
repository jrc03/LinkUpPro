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
        }
    }
}