using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Comment;

public class CreateCommentViewModel
{
    public Guid PostId { get; set; }
    public Guid? ParentCommentId { get; set; }

    [Required(ErrorMessage = "El contenido es obligatorio.")]
    [MaxLength(500)]
    public string Content { get; set; } = string.Empty;
}
