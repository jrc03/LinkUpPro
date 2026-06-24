using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Application.Services;

namespace LinkUpPro.Application
{
    public class ServicesRegistration
    {
        public static void AddApplicationLayer(IServiceProvider services)
        {
            // AutoMapper escanea todos los Profile en este Assembly automáticamente
            //todo implementar cuando termine los servicios
            // services.AddAutoMapper(Assembly.GetExecutingAssembly());
            // services.AddScoped<IFriendRequestService, FriendRequestService>();
            // services.AddScoped<IFriendshipService, FriendshipService>();
        }
    }
}