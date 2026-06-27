using LinkUpPro.Application.DTOs.User;

namespace LinkUpPro.Application.Interfaces
{
    public interface IAccountService
    {
        Task<RegisterResponseDto> RegisterUser(RegisterUserDto dto, string origin, Stream? profilePhoto = null, string? fileName = null);
        Task<string> ConfirmAccountAsync(string userId, string token);
        Task<string> ResendActivationEmailAsync(string userName, string origin);
        Task<LoginResponseDto> AuthenticateAsync(LoginDto dto);
        Task SignOutAsync();
        Task<UserResponseDto> ResetPasswordAsync(ResetPasswordRequestDto dto);
        Task<UserResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto dto);
        Task<UserGetDto?> GetByUserNameAsync(string userName);
        Task<UserResponseDto> EditUser(UpdateUserDto dto, Stream? profilePhoto = null, string? fileName = null);
        Task<UserResponseDto> UpdateProfilePhotoAsync(string userId, string photoPath);
        Task<bool> IsAccountActiveAsync(string userId);
        Task<List<string>> GetActiveUserIdsAsync(IEnumerable<string> userIds);
        Task<List<string>> SearchActiveUserIdsByUserNameAsync(string search);
        Task<Dictionary<string, string>> GetUsernamesAsync(IEnumerable<string> userIds);


        // Task<List<UserDto>> GetAllUser(bool? isActive = true);
        // Task<UserDto?> GetUserByEmail(string email);
        // Task<UserResponseDto> DeleteAsync(string id);
    }
}
