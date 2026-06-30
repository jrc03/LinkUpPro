using FluentValidation;
using LinkUpPro.Application.DTOs.Post;
using LinkUpPro.Application.Validators.Helpers;

namespace LinkUpPro.Application.Validators.Post
{
    public class CreatePostValidator : AbstractValidator<CreatePostDto>
    {
        public CreatePostValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Debe ingresar el contenido de la publicación.")
                .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Debe ingresar el contenido de la publicación.")
                .MaximumLength(1000).WithMessage("El contenido no puede exceder los 1000 caracteres.");

            RuleFor(x => x.ContentType)
                .NotEmpty().WithMessage("Debe seleccionar un tipo de contenido.")
                .Must(x => x == "Image" || x == "YouTubeVideo")
                    .WithMessage("El tipo de contenido debe ser 'Imagen' o 'Video de YouTube'.");

            RuleFor(x => x.YoutubeUrl)
                .NotEmpty().WithMessage("Debe ingresar un enlace válido de YouTube.")
                .Must(CheckUrlYt.BeValidYouTubeUrl).WithMessage("Debe ingresar un enlace válido de YouTube.")
                .When(x => x.ContentType == "YouTubeVideo");

            RuleFor(x => x.YoutubeUrl)
                .Empty().WithMessage("No debe proporcionar un enlace de YouTube si va a publicar una imagen.")
                .When(x => x.ContentType == "Image");

            RuleFor(x => x.Privacy)
                .IsInEnum().WithMessage("La privacidad debe ser 'Solo amigos' o 'Solo yo'.");
        }

        
    }
}