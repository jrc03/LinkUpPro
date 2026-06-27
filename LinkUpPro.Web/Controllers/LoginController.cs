using AutoMapper;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using LinkUpPro.Web.ViewModels.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LinkUpPro.Web.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public LoginController(IAccountService accountService, IMapper mapper, UserManager<AppUser> userManager)
        {
            _accountService = accountService;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            AppUser? userSession = await _userManager.GetUserAsync(User);
            if (userSession is not null)
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            if (Request.Query["inactivity"] == "true")
            {
                TempData["Error"] = "Su sesión finalizó por inactividad. Inicie sesión nuevamente para continuar.";
            }

            return View(new LoginViewModel() { UserName = "", Password = "" });
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            AppUser? userSession = await _userManager.GetUserAsync(User);
            if (userSession is not null)
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }

            if (!ModelState.IsValid)
            {
                vm.Password = "";
                return View("Index", vm);
            }


            LoginResponseDto dto = await _accountService.AuthenticateAsync(new LoginDto()
            {
                UserName = vm.UserName,
                Password = vm.Password,
                RememberMe = vm.RememberMe
            });
            if (dto.HasError)
            {
                vm.Password = "";
                ModelState.AddModelError(string.Empty, dto.Error ?? "Ocurrió un error inesperado");
                return View("Index", vm);
            }
            else
            {
                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }
        }

        public async Task<IActionResult> Register()
        {
            return View(new RegisterUserViewModel() { Name = "", LastName = "", UserName = "", Phone = "", Password = "", ConfirmPassword = "", Email = "" });
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            RegisterUserDto dto = _mapper.Map<RegisterUserDto>(vm);
            var origin = Request.Headers["Origin"].FirstOrDefault() ?? "";

            RegisterResponseDto? user = await _accountService.RegisterUser(dto, origin, vm.ProfilePhoto);

            if (user.HasError)
            {
                ModelState.AddModelError(string.Empty, user.Error ?? "Ocurrió un error inesperado");
                return View(vm);
            }

            TempData["Success"] = "Su cuenta fue creada correctamente. Hemos enviado un enlace de activación a su correo electrónico.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            string response = await _accountService.ConfirmAccountAsync(userId, token);
            return View("ConfirmEmail", response);
        }

        // ——— Reenviar activación ———
        public IActionResult ResendEmail()
        {
            return View(new ResendEmailViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ResendEmail(ResendEmailViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var origin = Request.Headers["Origin"].FirstOrDefault() ?? "";
            var result = await _accountService.ResendActivationEmailAsync(vm.UserName, origin);

            TempData["Success"] = result;
            return RedirectToAction("Index");
        }

        // ——— Solicitar restablecimiento ———
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var origin = Request.Headers["Origin"].FirstOrDefault() ?? "";
            var dto = new ForgotPasswordRequestDto { UserName = vm.UserName, Origin = origin };
            var result = await _accountService.ForgotPasswordAsync(dto);

            TempData["Success"] = result.Message ?? "Si el nombre de usuario corresponde a una cuenta registrada, recibirá un enlace para restablecer su contraseña.";
            return RedirectToAction("Index");
        }

        // ——— Registrar nueva contraseña ———
        public IActionResult ResetPassword(string userId, string token)
        {
            var vm = new ResetPasswordViewModel { UserId = userId, Token = token };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var dto = new ResetPasswordRequestDto
            {
                Id = vm.UserId,
                Token = vm.Token,
                Password = vm.Password,
                ConfirmPassword = vm.ConfirmPassword
            };
            var result = await _accountService.ResetPasswordAsync(dto);

            if (result.HasError)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Error al restablecer la contraseña.");
                return View(vm);
            }

            TempData["Success"] = "Su contraseña fue restablecida correctamente. Ya puede iniciar sesión.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Logout()
        {
            await _accountService.SignOutAsync();
            return RedirectToRoute(new { controller = "Login", action = "Index" });
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}