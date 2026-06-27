using System.Globalization;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Identity.Context;
using LinkUpPro.Infrastructure.Identity.Entities;
using LinkUpPro.Infrastructure.Identity.Seeds;
using LinkUpPro.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Infrastructure.Identity
{
    public static class ServicesRegistration
    {
        public static void AddInfrastructureIdentity(this IServiceCollection services, IConfiguration config)
        {
            #region Context
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            var isDevelopment = string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase);

            services.AddDbContext<IdentityContext>((serviceProvider, opt) =>
            {
                if (isDevelopment)
                {
                    opt.EnableSensitiveDataLogging();
                }
                opt.UseSqlServer(
                    config.GetConnectionString("DefaultConnection"),
                    m => m.MigrationsAssembly(typeof(IdentityContext).Assembly.FullName));
            },
            contextLifetime: ServiceLifetime.Scoped,
            optionsLifetime: ServiceLifetime.Scoped);
            #endregion

            #region Identity Configs

            services.ConfigureOptions<ConfigureIdentityOptions>();

            services.AddIdentityCore<AppUser>()
                .AddSignInManager()
                .AddEntityFrameworkStores<IdentityContext>()
                .AddDefaultTokenProviders()
                .AddTokenProvider<EmailConfirmationTokenProvider<AppUser>>("EmailConfirmation");

            services.Configure<DataProtectionTokenProviderOptions>(opt =>
            {
                opt.TokenLifespan = TimeSpan.FromHours(1);
            });

            services.AddAuthentication(opt =>
                {
                    opt.DefaultScheme = IdentityConstants.ApplicationScheme;
                    opt.DefaultChallengeScheme = IdentityConstants.
  ApplicationScheme;
                    opt.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
                }).AddCookie(IdentityConstants.ApplicationScheme, opt =>
                {
                    opt.Cookie.HttpOnly = true;
                    opt.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    opt.Cookie.SameSite = SameSiteMode.Lax;
                    opt.ExpireTimeSpan = TimeSpan.FromDays(7);
                    opt.SlidingExpiration = false;
                    opt.LoginPath = "/Login";
                    opt.AccessDeniedPath = "/Login/AccessDenied";

                    // para manejar la persistencia de la sesión y eso
                    opt.Events = new CookieAuthenticationEvents
                    {
                        OnValidatePrincipal = context =>
                        {
                            if (context.Properties.IsPersistent)
                                return Task.CompletedTask;

                            const string activityKey = "LastActivityTime";
                            var items = context.Properties.Items;

                            if (!items.TryGetValue(activityKey, out var lastActivityStr))
                            {
                                items[activityKey] = DateTime.UtcNow.ToString("O");
                                context.ShouldRenew = true;
                                return Task.CompletedTask;
                            }

                            var lastActivity = DateTime.Parse(lastActivityStr ?? "", null, DateTimeStyles.RoundtripKind);
                            var inactivity = DateTime.UtcNow - lastActivity;

                            // Cierra la sesión si la inactividad es mayor a 30

                            if (inactivity >= TimeSpan.FromMinutes(30))
                            {
                                context.RejectPrincipal();
                                return Task.CompletedTask;
                            }

                            items[activityKey] = DateTime.UtcNow.ToString("O");
                            context.ShouldRenew = true;

                            return Task.CompletedTask;
                        },
                        OnRedirectToLogin = context =>
                        {
                            var redirectUri = context.RedirectUri;
                            var separator = redirectUri.Contains('?') ? '&' : '?';
                            context.Response.Redirect($"{redirectUri}{separator}inactivity=true");
                            return Task.CompletedTask;
                        }
                    };
                });
            #endregion

            services.AddScoped<IAccountService, AccountService>();
        }

        public static async Task RunIdentitySeedAsync(this IServiceProvider service)
        {
            using var scope = service.CreateScope();
            var servicesProvider = scope.ServiceProvider;

            var userManager = servicesProvider.GetRequiredService<UserManager<AppUser>>();
            var repository = servicesProvider.GetRequiredService<IGenericRepository<User, string>>();
            var uof = servicesProvider.GetRequiredService<IUnitOfWork>();

            await DefaultUser.SeedAsync(userManager, repository, uof);

        }
    }
}