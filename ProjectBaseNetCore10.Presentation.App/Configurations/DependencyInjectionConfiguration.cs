using KissLog;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Repositories;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Infrastructure.Data.Repositories;
using ProjectBaseNetCore10.Infrastructure.SignalR;
using ProjectBaseNetCore10.Service;
using ProjectBaseNetCore10.Service.Service;
using ProjectBaseNetCore10.Service.Service.Base;

namespace ProjectBaseNetCore10.Presentation.App.Configurations
{
	public static class DependencyInjectionConfiguration
	{
		public static IServiceCollection ResolveDependencies(this IServiceCollection services)
		{
			services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
			services.AddScoped(sp => Logger.Factory.Get());

			services.AddScoped<IErrorService, ErrorService>();
			services.AddScoped<IEmailService, EmailService>();
			//services.AddScoped<IFirebaseCloudMessagingService, FirebaseCloudMessagingService>();

			//services.AddScoped<IUsuarioRepository, UsuarioRepository>();
			services.AddScoped<IApplicationUserService, ApplicationUserService>();

			services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();
			services.AddScoped<INotificationBroadcaster, SignalRNotificationBroadcaster>();

			services.AddScoped<INotificationRepository, NotificationRepository>();
			services.AddScoped<INotificationService, NotificationService>();

			services.AddScoped<ILanguageRepository, LanguageRepository>();
			services.AddScoped<ILanguageService, LanguageService>();
			
			services.AddScoped<ITranslationRepository, TranslationRepository>();
			services.AddScoped<ITranslationService, TranslationService>();

			services.AddScoped<IPermissionService, PermissionService>();

			services.AddScoped<ISiteSettingRepository, SiteSettingRepository>();
			services.AddScoped<ISiteSettingService, SiteSettingService>();

			return services;
		}
	}
}
