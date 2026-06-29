using FluentValidation;
using LinkUpPro.Application.DTOs.Comment;

namespace LinkUpPro.Application.Validators.Comment
{
    public class CreateCommentValidator : AbstractValidator<CreateCommentDto>
    {
        public CreateCommentValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Debe ingresar el contenido del comentario.")
                .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Debe ingresar el contenido del comentario.")
                .MaximumLength(500).WithMessage("El comentario no puede exceder los 500 caracteres.");

            RuleFor(x => x.PostId)
                .NotEmpty().WithMessage("El comentario debe estar asociado a una publicación.");
        }
    }
}
