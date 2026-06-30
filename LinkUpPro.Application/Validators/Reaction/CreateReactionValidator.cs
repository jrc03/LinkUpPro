using FluentValidation;
using LinkUpPro.Application.DTOs.Reaction;

namespace LinkUpPro.Application.Validators.Reaction
{
    public class CreateReactionValidator : AbstractValidator<CreateReactionDto>
    {
        public CreateReactionValidator()
        {
            RuleFor(x => x.PostId)
                .NotEmpty();
            RuleFor(x => x.Type)
                .IsInEnum();
        }
    }
}