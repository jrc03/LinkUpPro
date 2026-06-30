using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Post;

public class CreatePostViewModel
{
    [Required(ErrorMessage = "El contenido es obligatorio.")]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    [Required]
    public string ContentType { get; set; } = string.Empty;

    public IFormFile? MediaFile { get; set; }
    public string? YouTubeUrl { get; set; }

    [Required]
    public string Privacy { get; set; } = "OnlyFriends";

    public bool AllowComments { get; set; } = true;
    public string? ExistingMediaUrl { get; set; }
}
