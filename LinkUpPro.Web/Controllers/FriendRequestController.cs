using System.Security.Claims;
using LinkUpPro.Application.DTOs.FriendRequest;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Web.ViewModels.FriendRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class FriendRequestController(IFriendRequestService friendRequestService, IFriendshipService friendshipService) : Controller
    {
        private readonly IFriendRequestService _friendRequestService = friendRequestService;
        private readonly IFriendshipService _friendshipService = friendshipService;

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            var vm = new FriendRequestIndexViewModel
            {
                PendingReceived = await _friendRequestService.GetPendingReceivedAsync(userId),
                SentHistory = await _friendRequestService.GetSentHistoryAsync(userId),
                SuccessMessage = TempData["Success"] as string,
                ErrorMessage = TempData["Error"] as string
            };
            return View(vm);
        }

        public async Task<IActionResult> Create(string? search)
        {
            var userId = GetCurrentUserId();
            var availableUsers = await _friendshipService.GetAvailableUsersAsync(userId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                availableUsers = availableUsers.Where(u =>
                u.UserName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
            }

            var vm = new SendFriendRequestViewModel
            {
                AvailableUsers = availableUsers,
                SearchUserName = search,
                SuccessMessage = TempData["Success"] as string,
                ErrorMessage = TempData["Error"] as string
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SendFriendRequestViewModel vm)
        {
            var userId = GetCurrentUserId();

            if (!ModelState.IsValid)
            {
                vm.AvailableUsers = await _friendshipService.GetAvailableUsersAsync(userId);
                return View(vm);
            }

            var dto = new CreateFriendRequestDto
            {
                SenderId = userId,
                ReceiverId = vm.SelectedUserId!
            };

            var result = await _friendRequestService.SendRequestAsync(dto);
            if (result is null)
            {
                TempData["Error"] = "No se pudo enviar la solicitud. Verifique que el usuario continúe disponible.";
                return RedirectToAction(nameof(Create));
            }

            TempData["Success"] = "La solicitud de amistad fue enviada correctamente.";
            return RedirectToAction(nameof(Index));
        }


        // GET: muestra pantalla de confirmación — el PDF exige confirmación antes de aceptar
        public async Task<IActionResult> Accept(Guid id)
        {
            var userId = GetCurrentUserId();
            var pendingRequests = await _friendRequestService.GetPendingReceivedAsync(userId);
            var request = pendingRequests.FirstOrDefault(r => r.Id == id);

            if (request is null)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible para ser aceptada.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ConfirmFriendRequestViewModel
            {
                Request = request,
                Action = "Aceptar"
            };
            return View("Confirm", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Accept")]
        public async Task<IActionResult> AcceptConfirmed(Guid id)
        {
            var userId = GetCurrentUserId();

            var result = await _friendRequestService.AcceptRequestAsync(id, userId);
            if (result is null)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible para ser aceptada.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "La solicitud fue aceptada correctamente.";
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Reject(Guid id)
        {
            var userId = GetCurrentUserId();

            var pendingRequests = await _friendRequestService.GetPendingReceivedAsync(userId);
            var request = pendingRequests.FirstOrDefault(r => r.Id == id);

            if (request is null)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible para ser rechazada.";
                return RedirectToAction(nameof(Index));
            }
            var vm = new ConfirmFriendRequestViewModel
            {
                Request = request,
                Action = "Rechazar"
            };
            return View("Confirm", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Reject")]
        public async Task<IActionResult> RejectConfirmed(Guid id)
        {
            var userId = GetCurrentUserId();
            var result = await _friendRequestService.RejectRequestAsync(id, userId);

            if (!result)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible para ser rechazada.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "La solicitud fue rechazada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Cancel(Guid id)
        {
            var userId = GetCurrentUserId();

            var sentRequests = await _friendRequestService.GetSentHistoryAsync(userId);
            var request = sentRequests.FirstOrDefault(r =>
                r.Id == id &&
                r.Status == FriendRequestStatus.Pending);

            if (request is null)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible para ser cancelada.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ConfirmFriendRequestViewModel
            {
                Request = request,
                Action = "Cancelar"
            };

            return View("Confirm", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Cancel")]
        public async Task<IActionResult> CancelConfirmed(Guid id)
        {
            var userId = GetCurrentUserId();

            var result = await _friendRequestService.CancelRequestAsync(id, userId);

            if (!result)
            {
                TempData["Error"] = "Esta solicitud ya no se encuentra disponible para ser cancelada.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "La solicitud fue cancelada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteHistory(Guid id)
        {
            var userId = GetCurrentUserId();

            var sentRequests = await _friendRequestService.GetSentHistoryAsync(userId);

            var request = sentRequests.FirstOrDefault(r =>
                r.Id == id &&
                (r.Status == FriendRequestStatus.Accepted ||
                 r.Status == FriendRequestStatus.Rejected));

            if (request is null)
            {
                TempData["Error"] = "Esta solicitud no se encuentra disponible para eliminar del historial.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new ConfirmFriendRequestViewModel
            {
                Request = request,
                Action = "EliminarHistorial"
            };

            return View("Confirm", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("DeleteHistory")]
        public async Task<IActionResult> DeleteHistoryConfirmed(Guid id)
        {
            var userId = GetCurrentUserId();

            var result = await _friendRequestService.DeleteFromHistoryAsync(id, userId);

            if (!result)
            {
                TempData["Error"] = "Esta solicitud no se encuentra disponible para eliminar del historial.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "La solicitud fue eliminada de su historial.";
            return RedirectToAction(nameof(Index));
        }

    }
}