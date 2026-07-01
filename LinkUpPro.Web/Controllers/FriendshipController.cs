using AutoMapper;
using LinkUpPro.Application.DTOs.Post;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Comment;
using LinkUpPro.Web.ViewModels.Friendship;
using LinkUpPro.Web.ViewModels.Post;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class FriendshipController(
        IFriendshipService friendshipService,
        IPostService postService,
        ICommentService commentService,
        IReactionService reactionService,
        IMapper mapper) : Controller
    {
        public async Task<IActionResult> Index(PostFilterViewModel filterVm, string? search)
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
                },
                FriendId = filterVm.FriendId
            };

            IReadOnlyList<PostDto> postDtos;
            try
            {
                postDtos = await postService.GetFriendsFeedAsync(userId, filterDto);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                postDtos = new List<PostDto>();
            }

            var postVms = mapper.Map<List<PostViewModel>>(postDtos);
            await LoadPostDetailsAsync(postVms, userId);

            var friendDtos = await friendshipService.GetActiveFriendsAsync(userId, search);
            var totalFriends = await friendshipService.CountActiveFriendsAsync(userId);

            var vm = new FriendshipIndexViewModel
            {
                TotalFriends = totalFriends,
                AvailablePostsCount = (await postService.GetFriendsFeedAsync(userId)).Count,
                Friends = friendDtos,
                SearchTerm = search,
                Posts = postVms,
                Filter = new PostFilterViewModel
                {
                    SearchText = filterVm.SearchText,
                    ContentType = filterVm.ContentType,
                    DateFrom = filterVm.DateFrom,
                    DateTo = filterVm.DateTo,
                    IsEdited = filterVm.IsEdited,
                    FriendId = filterVm.FriendId,
                    FriendList = friendDtos.Select(f => new SelectListItem
                    {
                        Value = f.FriendId,
                        Text = $"{f.FriendName} (@{f.FriendUserName})",
                        Selected = f.FriendId == filterVm.FriendId
                    }).ToList()
                },
                SuccessMessage = TempData["Success"] as string,
                ErrorMessage = TempData["Error"] as string
            };

            ViewBag.CurrentUserId = userId;

            return View(vm);
        }

        public async Task<IActionResult> Profile(string friendId)
        {
            var vm = await BuildFriendProfileViewModelAsync(friendId);
            if (vm is null)
            {
                TempData["Error"] = "No posee permisos para visualizar el perfil de este usuario.";
                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }

        public async Task<IActionResult> MutualFriends(string friendId)
        {
            var vm = await BuildFriendProfileViewModelAsync(friendId);
            if (vm is null)
            {
                TempData["Error"] = "No posee permisos para visualizar las amistades de este usuario.";
                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }

        public async Task<IActionResult> Remove(Guid id)
        {
            var userId = GetCurrentUserId();
            var friendship = await friendshipService.GetActiveFriendshipByIdAsync(id, userId);

            if (friendship is null)
            {
                TempData["Error"] = "La amistad seleccionada ya no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new RemoveFriendViewModel
            {
                Friendship = friendship
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Remove")]
        public async Task<IActionResult> RemoveConfirmed(Guid id)
        {
            var userId = GetCurrentUserId();
            var result = await friendshipService.RemoveFriendshipAsync(id, userId);

            if (!result)
            {
                TempData["Error"] = "La amistad seleccionada ya no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "La amistad fue eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<FriendProfileViewModel?> BuildFriendProfileViewModelAsync(string friendId)
        {
            if (string.IsNullOrWhiteSpace(friendId))
                return null;

            var userId = GetCurrentUserId();
            var friend = await friendshipService.GetActiveFriendAsync(userId, friendId);

            if (friend is null)
                return null;

            var filterDto = new PostFilterDto { FriendId = friendId };
            var postDtos = await postService.GetFriendsFeedAsync(userId, filterDto);
            var postVms = mapper.Map<List<PostViewModel>>(postDtos);
            await LoadPostDetailsAsync(postVms, userId);

            return new FriendProfileViewModel
            {
                FriendId = friend.FriendId,
                FriendFullName = friend.FriendName,
                FriendUserName = friend.FriendUserName,
                FriendPhoto = friend.FriendPhoto,
                MutualFriendsCount = friend.MutualFriendsCount,
                MutualFriends = await friendshipService.GetMutualFriendsAsync(friendId, userId),
                Posts = postVms
            };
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

        private string GetCurrentUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}
