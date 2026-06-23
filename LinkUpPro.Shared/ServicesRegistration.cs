using System.ComponentModel.DataAnnotations;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Settings;
using LinkUpPro.Shared.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Shared
{
    public static class ServicesRegistration
    {
        public static void AddSharedLayer(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<EmailSettings>(config.GetSection("EmailSettings"));

            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IFileManager, FileManager>();

        }
    }
}