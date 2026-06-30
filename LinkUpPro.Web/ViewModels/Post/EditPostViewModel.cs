using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Post;

public class EditPostViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "El contenido es obligatorio.")]
    [MaxLength(1000)]
    public string Content { get; set; } = string.Empty;

    [Required]
    public string ContentType { get; set; } = string.Empty;

    public IFormFile? MediaFile { get; set; }
    public string? YouTubeUrl { get; set; }

    [Required]
    public string Privacy { get; set; } = "OnlyFriends";

    public bool AllowComments { get; set; }
    public string? ExistingMediaUrl { get; set; }
}
