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
            var friends = await _friendshipService.GetActiveFriendsAsync(userId);
            var totalFriends = friends.Count;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                friends = friends
                    .Where(f =>
                        f.FriendName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                        f.FriendUserName.Contains(term, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var vm = new FriendshipIndexViewModel
            {
                Friends = friends,
                TotalFriends = totalFriends,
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
            if (string.IsNullOrWhiteSpace(friendId))
            {
                TempData["Error"] = "El usuario especificado no es válido.";
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            var userSummary = await _friendshipService.GetUserSummaryAsync(friendId, userId);
            if (userSummary is null)
            {
                TempData["Error"] = "El usuario especificado no se encuentra disponible o su cuenta está inactiva.";
                return RedirectToAction(nameof(Index));
            }

            var mutualFriends = await _friendshipService.GetMutualFriendsAsync(friendId, userId);

            var vm = new FriendProfileViewModel
            {
                FriendId = userSummary.Id,
                FriendFullName = userSummary.FullName,
                FriendUserName = userSummary.UserName,
                FriendPhoto = userSummary.ProfilePhoto,
                MutualFriendsCount = userSummary.MutualFriendsCount,
                MutualFriends = mutualFriends
            };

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

            var mutualFriends = await _friendshipService.GetMutualFriendsAsync(friendId, userId);

            return new FriendProfileViewModel
            {
                FriendId = friend.FriendId,
                FriendFullName = friend.FriendName,
                FriendUserName = friend.FriendUserName,
                FriendPhoto = friend.FriendPhoto,
                MutualFriendsCount = mutualFriends.Count,
                MutualFriends = mutualFriends
            };
        }

        public async Task<IActionResult> Remove(Guid id)
        {
            var userId = GetCurrentUserId();
            var friends = await _friendshipService.GetActiveFriendsAsync(userId);
            var friendship = friends.FirstOrDefault(f => f.Id == id);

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
