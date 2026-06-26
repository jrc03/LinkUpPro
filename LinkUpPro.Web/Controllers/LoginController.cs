using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using LinkUpPro.Web.ViewModels.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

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

        public async Task<IActionResult> Logout()
        {
            await _accountService.SignOutAsync();
            return RedirectToRoute(new {controller = "Login", action = "Index"});
        }
    }


}