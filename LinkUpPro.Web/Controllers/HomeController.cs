using System.Security.Claims;
using AutoMapper;
using LinkUpPro.Application.DTOs.Post;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Comment;
using LinkUpPro.Web.ViewModels.Post;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers;

[Authorize]
public class HomeController(
    IPostService postService,
    ICommentService commentService,
    IReactionService reactionService,
    INotificationService notificationService,
    IMapper mapper) : Controller
{
    private string GetCurrentUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var postDtos = await postService.GetUserPostsAsync(userId);
        var postVms = mapper.Map<List<PostViewModel>>(postDtos);

        await LoadPostDetailsAsync(postVms, userId);

        ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);
        ViewBag.CurrentUserId = userId;

        return View(new HomeViewModel { Posts = postVms });
    }

    [HttpPost]
    public async Task<IActionResult> Index(PostFilterViewModel filterVm)
    {
        var userId = GetCurrentUserId();

        if (filterVm.DateFrom > filterVm.DateTo)
        {
            ModelState.AddModelError(string.Empty, "La fecha inicial no puede ser posterior a la fecha final.");
        }

        var filterDto = new PostFilterDto
        {
            SearchText = string.IsNullOrWhiteSpace(filterVm.SearchText) ? null : filterVm.SearchText.Trim(),
            ContentType = filterVm.ContentType is "Todos" or null or "" ? null : filterVm.ContentType,
            DateFrom = filterVm.DateFrom > filterVm.DateTo ? null : filterVm.DateFrom,
            DateTo = filterVm.DateFrom > filterVm.DateTo ? null : filterVm.DateTo,
            IsEdited = filterVm.IsEdited?.Trim() switch
            {
                "Editadas" => true,
                "No editadas" => false,
                _ => null
            }
        };

        var postDtos = await postService.GetUserPostsAsync(userId, filterDto);
        var postVms = mapper.Map<List<PostViewModel>>(postDtos);

        await LoadPostDetailsAsync(postVms, userId);

        ViewBag.UnreadNotifications = await notificationService.GetUnreadCountAsync(userId);
        ViewBag.CurrentUserId = userId;

        return View(new HomeViewModel
        {
            Posts = postVms,
            Filter = filterVm
        });
    }

    private async Task LoadPostDetailsAsync(List<PostViewModel> postVms, string userId)
    {
        var postIds = postVms.Select(p => p.Id).ToList();
        if (postIds.Count == 0) return;

        var userReactions = await reactionService.GetUserReactionsAsync(userId, postIds);

        foreach (var vm in postVms)
        {
            var commentDtos = await commentService.GetPostCommentsAsync(vm.Id, userId);
            vm.Comments = mapper.Map<List<CommentViewModel>>(commentDtos);
            vm.CurrentUserReaction = userReactions.GetValueOrDefault(vm.Id);
        }
    }
}
