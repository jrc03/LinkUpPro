using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace LinkUpPro.Infrastructure.Identity
{
    public class ConfigureIdentityOptions : IConfigureOptions<IdentityOptions>
    {
        public void Configure(IdentityOptions options)
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;

            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@";

            options.Tokens.EmailConfirmationTokenProvider = "EmailConfirmation"; // 24h
            options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultProvider;
        }
    }
}