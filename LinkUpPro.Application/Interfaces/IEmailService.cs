using LinkUpPro.Application.DTOs.Email;

namespace LinkUpPro.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(EmailRequestDto emailRequestDto);
    }
}