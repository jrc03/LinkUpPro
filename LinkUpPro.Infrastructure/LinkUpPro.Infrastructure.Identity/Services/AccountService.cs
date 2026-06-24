using System.Text;
using System.Transactions;
using FluentValidation;
using LinkUpPro.Application.DTOs.Email;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Application.Validators.User;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace LinkUpPro.Infrastructure.Identity.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepository;
        private readonly IValidator<RegisterUserDto> _createValidator;
        private readonly UserManager<AppUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public AccountService(IUserRepository userRepository, IValidator<RegisterUserDto> createValidator, UserManager<AppUser> userManager, IUnitOfWork unitOfWork, IEmailService emailService)
        {
            _userRepository = userRepository;
            _createValidator = createValidator;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }
        public async Task<RegisterResponseDto> RegisterUser(RegisterUserDto dto, string origin)
        {
            RegisterResponseDto response = new()
            {
                Id = "",
                HasError = false,
                IsVerified = false
            };

            ArgumentNullException.ThrowIfNull(dto);

            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                response.HasError = true;
                response.Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage ?? "Datos de formulario inválidos.";
                return response;
            }

            var userWithSameUserName = await _userManager.FindByNameAsync(dto.UserName);
            if (userWithSameUserName is not null)
            {
                response.HasError = true;
                response.Error = "Este nombre de usuario ya se encuentra registrado.";
                return response;
            }

            var userWithSameEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (userWithSameEmail is not null)
            {
                response.HasError = true;
                response.Error = "Este correo electronico ya se encuentra registrado.";
                return response;
            }

            // No requerido, pero logico en un sistema de redes sociales, credencial debe ser unica.
            var phoneExists = await _userRepository.GetUserByPhoneAsync(dto.Phone);
            if (phoneExists)
            {
                response.HasError = true;
                response.Error = "Este número de teléfono ya se encuentra registrado por otro usuario.";
                return response;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                AppUser appUser = new()
                {
                    Email = dto.Email.Trim(),
                    UserName = dto.UserName.Trim(),
                    EmailConfirmed = false
                };

                var result = await _userManager.CreateAsync(appUser, dto.Password);
                if (!result.Succeeded)
                {
                    var errorIdentity = result.Errors.FirstOrDefault()?.Description ?? "La contraseña no cumple con los requisitos mínimos de seguridad.";
                    throw new Exception(errorIdentity);
                }

                User domainuser = new()
                {
                    Id = appUser.Id,
                    Name = dto.Name,
                    LastName = dto.LastName,
                    Phone = dto.Phone,
                    ProfilePhoto = dto.ProfileImage
                };
                await _userRepository.AddAsync(domainuser);
                await _unitOfWork.CompleteAsync();

                // Envio del correo de confirmación
                string verificationUri = await GetVerificationEmailUri(appUser, origin);
                await _emailService.SendAsync(new EmailRequestDto()
                {
                    ToEmail = dto.Email,
                    Subject = "Confirmación de Registro",
                    Body = $"Hola, {appUser.UserName}, te has registrado en LinkUpPro, por favor confirma tu tu cuenta visitando esta URL: {verificationUri}"
                });

                scope.Complete();
                response.Id = appUser.Id;
                response.IsVerified = false;
                response.HasError = false;

                return response;
            }
            catch
            {
                response.HasError = true;
                response.Error = "Ha ocurrido un error mientras intentaba registrarse.";
                return response;
            }
        }
        public Task<string> ConfirmAccountAsync(string userId, string token)
        {
            throw new NotImplementedException();
        }


        #region Private methods

        // url necesaria para la activación
        private async Task<string> GetVerificationEmailUri(AppUser user, string origin)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var route = "Login/ConfirmEmail";
            var completeUrl = new Uri(string.Concat(origin, "/", route));
            var verificationUri = QueryHelpers.AddQueryString(completeUrl.ToString(), "userId", user.Id);
            verificationUri = QueryHelpers.AddQueryString(verificationUri.ToString(), "token", token);

            return verificationUri;
        }

        private async Task<string> GetResetPasswordUri(AppUser user, string origin)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var route = "Login/ResetPassword";
            var completeUrl = new Uri(string.Concat(origin, "/", route));
            var resetUri = QueryHelpers.AddQueryString(completeUrl.ToString(), "userId", user.Id);
            resetUri = QueryHelpers.AddQueryString(resetUri.ToString(), "token", token);

            return resetUri;
        }


        #endregion
    }


}