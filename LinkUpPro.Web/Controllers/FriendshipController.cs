using System.Security.Claims;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Friendship;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class FriendshipController(IFriendshipService friendshipService) : Controller
    {
        private readonly IFriendshipService _friendshipService = friendshipService;

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var userId = GetCurrentUserId();

            var vm = new FriendshipIndexViewModel
            {
                Friends = await _friendshipService.GetActiveFriendsAsync(userId, search),
                TotalFriends = await _friendshipService.CountActiveFriendsAsync(userId),
                SearchTerm = search,
                SuccessMessage = TempData["Success"] as string,
                ErrorMessage = TempData["Error"] as string
            };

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

        private async Task<FriendProfileViewModel?> BuildFriendProfileViewModelAsync(string friendId)
        {
            if (string.IsNullOrWhiteSpace(friendId))
                return null;

            var userId = GetCurrentUserId();
            var friend = await _friendshipService.GetActiveFriendAsync(userId, friendId);

            if (friend is null)
                return null;

            return new FriendProfileViewModel
            {
                FriendId = friend.FriendId,
                FriendFullName = friend.FriendName,
                FriendUserName = friend.FriendUserName,
                FriendPhoto = friend.FriendPhoto,
                MutualFriendsCount = friend.MutualFriendsCount,
                MutualFriends = await _friendshipService.GetMutualFriendsAsync(friendId, userId)
            };
        }

        public async Task<IActionResult> Remove(Guid id)
        {
            var userId = GetCurrentUserId();
            var friendship = await _friendshipService.GetActiveFriendshipByIdAsync(id, userId);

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
            var result = await _friendshipService.RemoveFriendshipAsync(id, userId);

            if (!result)
            {
                TempData["Error"] = "La amistad seleccionada ya no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "La amistad fue eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
