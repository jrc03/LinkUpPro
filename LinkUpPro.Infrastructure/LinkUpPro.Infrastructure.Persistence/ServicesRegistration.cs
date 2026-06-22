using System.Security.Cryptography.X509Certificates;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Infrastructure.Persistence
{
    public static class ServicesRegistration
    {
        public static void AddInfrastructurePersistence(this IServiceCollection services, IConfiguration config)
        {
             #region Context
            services.AddDbContext<DbContext>((serviceProvider, opt) =>
            {
                opt.EnableSensitiveDataLogging();
                opt.UseSqlServer(
                    config.GetConnectionString("DefaultConnection"),
                    m => m.MigrationsAssembly(typeof(DbContext).Assembly.FullName));
            },
            contextLifetime: ServiceLifetime.Scoped,
            optionsLifetime: ServiceLifetime.Scoped);
            #endregion

            #region Repositories

            #endregion
        }
    }
}