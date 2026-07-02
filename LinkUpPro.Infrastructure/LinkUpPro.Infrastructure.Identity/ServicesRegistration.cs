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
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Authentication;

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

                    opt.Events = new CookieAuthenticationEvents
                    {
                        OnValidatePrincipal = async context =>
                        {
                            var validator = context.HttpContext.RequestServices.GetRequiredService<ISecurityStampValidator>();
                            await validator.ValidateAsync(context);

                            if (context.Principal?.Identity?.IsAuthenticated != true)
                                return;

                            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<AppUser>>();
                            var userId = userManager.GetUserId(context.Principal);
                            if (userId is not null)
                            {
                                var appUser = await userManager.FindByIdAsync(userId);
                                if (appUser is null || !appUser.EmailConfirmed)
                                {
                                    context.RejectPrincipal();
                                    return;
                                }
                            }

                            if (context.Properties.IsPersistent)
                                return;

                            const string activityKey = "LastActivityTime";
                            var items = context.Properties.Items;

                            if (!items.TryGetValue(activityKey, out var lastActivityStr))
                            {
                                items[activityKey] = DateTime.UtcNow.ToString("O");
                                context.ShouldRenew = true;
                                return;
                            }

                            var lastActivity = DateTime.Parse(lastActivityStr ?? "", null, DateTimeStyles.RoundtripKind);
                            var inactivity = DateTime.UtcNow - lastActivity;

                            if (inactivity >= TimeSpan.FromMinutes(30))
                            {
                                context.HttpContext.Items["InactivityLogout"] = true;
                                context.RejectPrincipal();
                                return;
                            }

                            items[activityKey] = DateTime.UtcNow.ToString("O");
                            context.ShouldRenew = true;
                        },
                        OnRedirectToLogin = context =>
                        {
                            var redirectUri = context.RedirectUri;
                            if (context.HttpContext.Items["InactivityLogout"] is true)
                            {
                                var separator = redirectUri.Contains('?') ? '&' : '?';
                                redirectUri = $"{redirectUri}{separator}inactivity=true";
                            }
                            context.Response.Redirect(redirectUri);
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