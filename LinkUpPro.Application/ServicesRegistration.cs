using LinkUpPro.Application.Interfaces;
using LinkUpPro.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LinkUpPro.Application
{
    public static class ServicesRegistration
    {
        public static void AddApplicationLayer(this IServiceCollection services)
        {
            // Registro de los servicios de negocio específicos como Scoped
            services.AddScoped<IFriendRequestService, FriendRequestService>();
            services.AddScoped<IFriendshipService, FriendshipService>();
            services.AddScoped<IReactionService, ReactionService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IBattleshipService, BattleshipService>();

        }
    }
}