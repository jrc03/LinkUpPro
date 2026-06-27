using System.Text;
using System.Transactions;
using AutoMapper;
using FluentValidation;
using LinkUpPro.Application.DTOs.Email;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace LinkUpPro.Infrastructure.Identity.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepository;
        private readonly IValidator<RegisterUserDto> _createValidator;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IValidator<ResetPasswordRequestDto> _resetPasswordValidator;
        private readonly IValidator<UpdateUserDto> _updateValidator;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IMemoryCache _cache;
        private readonly IMapper _mapper;
        private readonly IFileManager _fileManager;

        public AccountService(IUserRepository userRepository, IValidator<RegisterUserDto> createValidator, UserManager<AppUser> userManager, IUnitOfWork unitOfWork, IEmailService emailService, SignInManager<AppUser> signInManager, IValidator<LoginDto> loginValidator, IMemoryCache cache, IValidator<ResetPasswordRequestDto> resetPasswordValidator, IMapper mapper, IValidator<UpdateUserDto> updateValidator, IFileManager fileManager)
        {
            _userRepository = userRepository;
            _createValidator = createValidator;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _signInManager = signInManager;
            _loginValidator = loginValidator;
            _cache = cache;
            _resetPasswordValidator = resetPasswordValidator;
            _mapper = mapper;
            _updateValidator = updateValidator;
            _fileManager = fileManager;
        }
        public async Task<RegisterResponseDto> RegisterUser(RegisterUserDto dto, string origin, Stream? profilePhoto = null, string? fileName = null)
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

                dto.ProfilePhoto ??= string.Empty;
                var domainuser = _mapper.Map<User>(dto);
                domainuser.Id = appUser.Id;
                await _userRepository.AddAsync(domainuser);
                await _unitOfWork.CompleteAsync();

                if (profilePhoto is not null)
                {
                    var photoPath = _fileManager.Upload(profilePhoto, domainuser.Id, "Users", fileName);
                    if (string.IsNullOrEmpty(photoPath))
                        throw new Exception("El archivo seleccionado no tiene un formato de imagen válido.");
                    if (!photoPath.StartsWith("/"))
                        throw new Exception(photoPath);

                    domainuser.ProfilePhoto = photoPath;
                    await _userRepository.UpdateAsync(domainuser.Id, domainuser);
                    await _unitOfWork.CompleteAsync();
                }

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
            catch (Exception ex)
            {
                response.HasError = true;
                response.Error = ex.Message;
                return response;
            }
        }
        public async Task<string> ConfirmAccountAsync(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return "El enlace de activación no es válido o ya fue utilizado.";

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return "No hay una cuenta registrada con este usuario";

            try
            {
                token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

                var result = await _userManager.ConfirmEmailAsync(user, token);

                if (result.Succeeded)
                {
                    await _userManager.UpdateSecurityStampAsync(user);
                    return "Su cuenta fue activada correctamente. Ya puede iniciar sesión.";
                }
                return "El enlace de activación no es válido o ya fue utilizado";
            }
            catch
            {
                return "El enlace de activación no es válido o ya fue utilizado.";
            }
        }

        public async Task<string> ResendActivationEmailAsync(string userName, string origin)
        {
            string successMessage = "Si la cuenta existe y todavia no ha sido activada, recibirá un nuevo enlace de activación";

            if (string.IsNullOrWhiteSpace(userName))
                return "El nombre de usuario es requerido.";

            string cacheKey = $"ActivationRequest_{userName.Trim().ToLower()}";
            if (_cache.TryGetValue(cacheKey, out _))
            {
                // si ya se pidió uno hace 5 mins, se corta flujo
                return successMessage;
            }

            // registrar la soli en caché para que expire en 5 mins
            _cache.Set(cacheKey, true, TimeSpan.FromMinutes(5));

            var appUser = await _userManager.FindByNameAsync(userName);
            if (appUser is null)
            {
                return successMessage;
            }

            if (appUser.EmailConfirmed)
            {
                return successMessage;
            }

            try
            {
                // invalidación de tokens anteriores
                await _userManager.UpdateSecurityStampAsync(appUser);

                string token = await _userManager.GenerateEmailConfirmationTokenAsync(appUser);
                string verificationUri = await GetVerificationEmailUri(appUser, origin);

                await _emailService.SendAsync(new EmailRequestDto()
                {
                    ToEmail = appUser.Email!,
                    Subject = "Nuevo Enlace de Activación - LinkUpPro",
                    Body = $"Hola, {appUser.UserName}, has solicitado un nuevo enlace. Por favor confirma tu cuenta visitando esta URL: {verificationUri}"
                });
                return successMessage;
            }
            catch
            {
                return successMessage;
            }

        }

        public async Task<LoginResponseDto> AuthenticateAsync(LoginDto dto)
        {
            LoginResponseDto response = new()
            {
                Id = "",
                UserName = "",
                Email = "",
                LastName = "",
                HasError = false
            };

            var validationResult = await _loginValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                response.HasError = true;
                response.Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage ?? "Datos de formulario inválidos.";
                return response;
            }

            var appUser = await _userManager.FindByNameAsync(dto.UserName);
            if (appUser is null)
            {
                response.HasError = true;
                response.Error = "El nombre de usuario o contraseña son incorrectos.";
                return response;
            }

            if (!appUser.EmailConfirmed)
            {
                response.HasError = true;
                response.Error = "Su cuenta se encuentra inactiva, debe activarla mediante el enlace enviado a su correo electronico";
                return response;
            }

            var result = await _signInManager.PasswordSignInAsync(appUser.UserName ?? "", dto.Password, dto.RememberMe, true);

            if (result.IsLockedOut)
            {
                response.HasError = true;
                response.Error = "La cuenta se encuentra bloqueada temporalmente debido a varios intentos fallidos.Inténtelo nuevamente en 15 minutos o restablezca sucontraseña.";
                return response;
            }

            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Error = "El nombre de usuario o contraseña son incorrectos";
                return response;
            }

            // Si AppUser existe, este siempre existirá, por eso no validacion, pero lamentablemente por NullReference la hago
            var user = await _userRepository.GetById(appUser.Id);
            if (user is null)
            {
                response.HasError = true;
                response.Error = "Hubo un error inesperado";
                return response;
            }
            response = _mapper.Map(user, response);
            response.Id = appUser.Id;
            response.Email = appUser.Email ?? "";
            response.UserName = appUser.UserName ?? "";
            response.IsVerified = appUser.EmailConfirmed;

            return response;
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<UserResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto dto)
        {
            UserResponseDto response = new() { HasError = false };
            var appUser = await _userManager.FindByNameAsync(dto.UserName);
            if (appUser is null)
            {
                response.HasError = false; // aunque hubo error, es para no revelar existencia
                response.Error = "Si el nombre de usuario corresponde a una cuenta registrada, recibirá un correo para restablecer su contraseña";
                return response;
            }

            var uri = await GetResetPasswordUri(appUser, dto.Origin);

            await _emailService.SendAsync(new EmailRequestDto()
            {
                ToEmail = appUser.Email!,
                Subject = "Restablecer Contraseña - LinkUpPro",
                Body = $"Hola, {appUser.UserName}, has solicitado un nuevo enlace para restablecer tu contraseña. Por favor confirma tu cuenta visitando esta URL: {uri}"
            });

            response.Message = "Si el nombre de usuario corresponde a una cuenta registrada, recibirá un correo para restablecer su contraseña";
            return response;
        }

        public async Task<UserResponseDto> ResetPasswordAsync(ResetPasswordRequestDto dto)
        {
            UserResponseDto response = new() { HasError = false };
            var validationResult = await _resetPasswordValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                response.HasError = true;
                response.Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage ?? "Datos de formulario inválidos.";
                return response;
            }

            var appUser = await _userManager.FindByIdAsync(dto.Id);
            if (appUser is null)
            {
                response.HasError = true;
                response.Error = "El usuario no existe";
                return response;
            }

            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token));
            var result = await _userManager.ResetPasswordAsync(appUser, token, dto.Password);

            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Error = $"Un error ha ocurrido mientras se restablecia su contraseña, haga el proceso de nuevo.";
                return response;
            }

            await _userManager.UpdateSecurityStampAsync(appUser);
            await _userManager.ResetAccessFailedCountAsync(appUser);
            await _userManager.SetLockoutEndDateAsync(appUser, null);

            response.Message = "Su cuenta fue restablecida correctamente, ya puede iniciar sesión";
            return response;
        }

        public async Task<UserGetDto?> GetByUserNameAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return null;
            
            // solo para que no grite
            var appUser = await _userManager.FindByNameAsync(userName);

            if (appUser is null)
                return null;

            var user = await _userRepository.GetById(appUser.Id);
            if (user is null)
                return null;

            var dto = _mapper.Map<UserGetDto>(user);
            dto.Id = appUser.Id;
            dto.Email = appUser.Email ?? "";
            dto.UserName = appUser.UserName ?? "";

            return dto;
        }

        public async Task<bool> IsAccountActiveAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return false;

            var appUser = await _userManager.FindByIdAsync(userId);
            return appUser?.EmailConfirmed == true;
        }

        public async Task<List<string>> GetActiveUserIdsAsync(IEnumerable<string> userIds)
        {
            if (userIds == null || !userIds.Any())
                return new List<string>();

            var ids = userIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
            return await _userManager.Users
                .Where(u => ids.Contains(u.Id) && u.EmailConfirmed)
                .Select(u => u.Id)
                .ToListAsync();
        }

        public async Task<List<string>> SearchActiveUserIdsByUserNameAsync(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return new List<string>();

            var term = search.Trim();
            return await _userManager.Users
                .Where(u => u.EmailConfirmed &&
                            u.UserName != null &&
                            u.UserName.Contains(term))
                .Select(u => u.Id)
                .ToListAsync();
        }
        
        public async Task<Dictionary<string, string>> GetUsernamesAsync(IEnumerable<string> userIds)
        {
            if (userIds == null || !userIds.Any())
                return new Dictionary<string, string>();

            var ids = userIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
            return await _userManager.Users
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName ?? "");
        }

        public async Task<UserResponseDto> UpdateProfilePhotoAsync(string userId, string photoPath)
        {
            UserResponseDto response = new() { HasError = false };

            if (string.IsNullOrWhiteSpace(userId))
            {
                response.HasError = true;
                response.Error = "El id del usuario no puede estar vacío.";
                return response;
            }

            if (string.IsNullOrWhiteSpace(photoPath))
            {
                response.HasError = true;
                response.Error = "La ruta de la foto no puede estar vacía.";
                return response;
            }

            var user = await _userRepository.GetById(userId);
            if (user is null)
            {
                response.HasError = true;
                response.Error = "El usuario no existe.";
                return response;
            }

            try
            {
                user.ProfilePhoto = photoPath;
                user.UpdatedAt = DateTime.UtcNow;
                await _userRepository.UpdateAsync(userId, user);
                await _unitOfWork.CompleteAsync();

                response.HasError = false;
                response.Message = "Foto de perfil actualizada correctamente.";
                return response;
            }
            catch
            {
                response.HasError = true;
                response.Error = "Ha ocurrido un error al actualizar la foto de perfil.";
                return response;
            }
        }

        public async Task<UserResponseDto> EditUser(UpdateUserDto dto, Stream? profilePhoto = null, string? fileName = null)
        {
            UserResponseDto response = new() {HasError = false};

            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                response.HasError = true;
                response.Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage ?? "Datos de formulario inválidos.";
                return response;
            }

            var appUser = await _userManager.FindByIdAsync(dto.Id);
            if (appUser == null)
            {
                response.HasError = true;
                response.Error = "Hubo un error inesperado";
                return response;
            }

            var user = await _userRepository.GetById(dto.Id);
            if (user == null)
            {
                response.HasError = true;
                response.Error = "Hubo un error inesperado";
                return response;
            }

            var passwordChanged = !string.IsNullOrWhiteSpace(dto.NewPassword);
            if (passwordChanged)
            {
                var currentPasswordValid = await _userManager.CheckPasswordAsync(appUser, dto.CurrentPassword ?? "");
                if (!currentPasswordValid)
                {
                    response.HasError = true;
                    response.Error = "La contraseña actual es incorrecta.";
                    return response;
                }
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                user.Name = dto.Name.Trim();
                user.LastName = dto.LastName.Trim();
                user.Phone = dto.Phone.Trim();
                user.UpdatedAt = DateTime.UtcNow;

                if (profilePhoto is not null)
                {
                    var photoPath = _fileManager.Upload(profilePhoto, dto.Id, "Users", fileName, true, user.ProfilePhoto);
                    if (string.IsNullOrEmpty(photoPath))
                        throw new Exception("El archivo seleccionado no tiene un formato de imagen válido.");
                    if (!photoPath.StartsWith("/"))
                        throw new Exception(photoPath);

                    user.ProfilePhoto = photoPath;
                }

                await _userRepository.UpdateAsync(dto.Id, user);
                await _unitOfWork.CompleteAsync();

                if (passwordChanged)
                {
                    var resultPassword = await _userManager.ChangePasswordAsync(appUser, dto.CurrentPassword ?? "", dto.NewPassword ?? "");
                    if (!resultPassword.Succeeded)
                    {
                        response.HasError = true;
                        response.Error = resultPassword.Errors.FirstOrDefault()?.Description ?? "Ha ocurrido un error al intentar modificar su contraseña.";
                        return response;
                    }

                    // invalida sesiones existentes
                    await _userManager.UpdateSecurityStampAsync(appUser);
                }

                scope.Complete();

                if (passwordChanged)
                    await _signInManager.SignOutAsync();

                response.HasError = false;
                response.Message = passwordChanged
                    ? "Su perfil y contraseña fueron actualizados correctamente. Inicie sesión nuevamente."
                    : "Su perfil fue actualizado correctamente.";
                return response;
            }
            catch
            {
                response.HasError = true;
                response.Error = "Ha ocurrido un error al intentar modificar sus datos";
                return response;
            }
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
