using System.ComponentModel.DataAnnotations;

namespace LinkUpPro.Web.ViewModels.Reaction;

public class ReactionViewModel
{
    public Guid PostId { get; set; }
    public string Type { get; set; } = string.Empty;
}
