using Microsoft.AspNetCore.SignalR;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Infrastructure.Data.Repositories;
using ProjectBaseNetCore10.Infrastructure.SignalR;
using ProjectBaseNetCore10.Service;
using ProjectBaseNetCore10.Service.Service;
using ProjectBaseNetCore10.Service.Service.Base;

namespace ProjectBaseNetCore10.Presentation.Api.Configurations
{
    public static class DependencyInjectionConfiguration
    {
        public static IServiceCollection ResolveDependencies(this IServiceCollection services)
        {
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.AddScoped<IErrorService, ErrorService>();
            services.AddScoped<IEmailService, EmailService>();

            services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();
            services.AddScoped<IApplicationUserService, ApplicationUserService>();

            services.AddScoped<IAuthService, AuthService>();

			services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();
			services.AddScoped<INotificationBroadcaster, SignalRNotificationBroadcaster>();

			services.AddScoped<INotificationRepository, NotificationRepository>();
			services.AddScoped<INotificationService, NotificationService>();

			services.AddScoped<IShortcutRepository, ShortcutRepository>();
			services.AddScoped<IShortcutService, ShortcutService>();

			services.AddScoped<IPermissionService, PermissionService>();

			return services;
        }
    }
}
