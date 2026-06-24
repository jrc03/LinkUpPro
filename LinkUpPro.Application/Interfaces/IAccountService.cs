using LinkUpPro.Application.DTOs.User;

namespace LinkUpPro.Application.Interfaces
{
    public interface IAccountService
    {
        Task<RegisterResponseDto> RegisterUser(RegisterUserDto dto, string origin);
        Task<string> ConfirmAccountAsync(string userId, string token);
        // Task<LoginResponseDto> AuthenticateAsync(LoginDto dto);
        
        // Task<UserResponseDto> ResetPasswordAsync(ResetPasswordRequestDto request);
        // Task<UserResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto request);
        // Task<EditResponseDto> EditUser(SaveUserDto dto, string origin);
        // Task<List<UserDto>> GetAllUser(bool? isActive = true);
        // Task<UserDto?> GetByUserName(string userName);
        // Task<UserDto?> GetUserByEmail(string email);
        // Task<UserResponseDto> DeleteAsync(string id);
        // Task SignOutAsync();
    }
}