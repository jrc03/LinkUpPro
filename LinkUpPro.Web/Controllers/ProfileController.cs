using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using LinkUpPro.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly UserManager<AppUser> _userManager;

        public ProfileController(
            IAccountService accountService,
            UserManager<AppUser> userManager)
        {
            _accountService = accountService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var appUser = await _userManager.GetUserAsync(User);
            if (appUser is null)
                return RedirectToAction("Index", "Login");

            var userDto = await _accountService.GetByUserNameAsync(appUser.UserName ?? "");
            if (userDto is null)
                return RedirectToAction("Index", "Home");

            var vm = new ProfileViewModel
            {
                Id = userDto.Id,
                Name = userDto.Name,
                LastName = userDto.LastName,
                UserName = userDto.UserName,
                Email = userDto.Email,
                Phone = userDto.Phone,
                ProfilePhoto = userDto.ProfilePhoto
            };

            return View(vm);
        }

        public async Task<IActionResult> Edit()
        {
            var appUser = await _userManager.GetUserAsync(User);
            if (appUser is null)
                return RedirectToAction("Index", "Login");

            var userDto = await _accountService.GetByUserNameAsync(appUser.UserName ?? "");
            if (userDto is null)
                return RedirectToAction("Index", "Home");

            var vm = new EditProfileViewModel
            {
                Name = userDto.Name,
                LastName = userDto.LastName,
                Phone = userDto.Phone,
                CurrentPhoto = userDto.ProfilePhoto
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel vm)
        {
            var appUser = await _userManager.GetUserAsync(User);
            if (appUser is null)
                return RedirectToAction("Index", "Login");

            if (!ModelState.IsValid)
                return View(vm);

            var dto = new UpdateUserDto
            {
                Id = appUser.Id,
                Name = vm.Name.Trim(),
                LastName = vm.LastName.Trim(),
                Phone = vm.Phone.Trim(),
                CurrentPassword = vm.CurrentPassword,
                NewPassword = vm.NewPassword,
                ConfirmPassword = vm.ConfirmPassword
            };

            var result = await _accountService.EditUser(dto, vm.ProfilePhoto);

            if (result.HasError)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Ha ocurrido un error al modificar sus datos.");
                return View(vm);
            }

            var passwordChanged = !string.IsNullOrWhiteSpace(vm.NewPassword);

            TempData["Success"] = result.Message;

            if (passwordChanged)
                return RedirectToAction("Index", "Login");

            return RedirectToAction("Index");
        }
    }
}
