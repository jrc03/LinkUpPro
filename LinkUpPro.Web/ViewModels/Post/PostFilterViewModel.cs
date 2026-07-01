using Microsoft.AspNetCore.Mvc.Rendering;

namespace LinkUpPro.Web.ViewModels.Post;

public class PostFilterViewModel
{
    public string? SearchText { get; set; }
    public string? ContentType { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? IsEdited { get; set; }
    public string? FriendId { get; set; }
    public List<SelectListItem> FriendList { get; set; } = [];
}
