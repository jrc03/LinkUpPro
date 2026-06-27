using AutoMapper;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IMapper _mapper;

        public ProfileController(
            IAccountService accountService,
            IMapper mapper)
        {
            _accountService = accountService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Index", "Login");
            }

            var userDto = await _accountService.GetByUserNameAsync(User.Identity?.Name ?? "");
            if (userDto is null)
                return RedirectToAction("Index", "Home");

            var vm = _mapper.Map<ProfileViewModel>(userDto);

            return View(vm);
        }

        public async Task<IActionResult> Edit()
        {
             if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Index", "Login");
            }

            var userDto = await _accountService.GetByUserNameAsync(User.Identity?.Name ?? "");
            if (userDto is null)
                return RedirectToAction("Index", "Home");

            var vm = _mapper.Map<EditProfileViewModel>(userDto);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel vm)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Index", "Login");
            }

            var appUser = await _accountService.GetByUserNameAsync(User.Identity?.Name ?? "");
            if(appUser is null)
                return RedirectToAction("Index", "Home");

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

            using var stream = vm.ProfilePhoto?.OpenReadStream();
            var result = await _accountService.EditUser(dto, stream, vm.ProfilePhoto?.FileName);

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
