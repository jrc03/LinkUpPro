using System.Reflection;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Application
{
    public static class ServicesRegistration
    {
        public static void AddApplicationLayer(this IServiceCollection services)
        {
            // AutoMapper escanea todos los Profile en este Assembly automáticamente
            //todo implementar cuando termine los servicios
            // AutoMapper escanea todos los Profile en este Assembly automáticamente?
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // Registro de los servicios de negocio específicos como Scoped
            services.AddScoped<IFriendRequestService, FriendRequestService>();
            services.AddScoped<IFriendshipService, FriendshipService>();
        }
    }
}