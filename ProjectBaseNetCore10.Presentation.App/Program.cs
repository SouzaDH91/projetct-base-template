using KissLog.AspNetCore;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models.AppSettings;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using ProjectBaseNetCore10.Presentation.App.Configurations;
using ProjectBaseNetCore10.Service.Service.Base;
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using ProjectBaseNetCore10.Infrastructure.SignalR;
using ProjectBaseNetCore10.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
	.SetBasePath(builder.Environment.ContentRootPath)
	.AddJsonFile("appsettings.json", true, true)
	.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", true, true)
	.AddEnvironmentVariables();

builder.Services.AddIdentityConfiguration();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
	if (!builder.Environment.IsProduction())
	{
		options.EnableSensitiveDataLogging();
		options.ConfigureWarnings(w =>
		{
			w.Throw(RelationalEventId.MultipleCollectionIncludeWarning);
			w.Log(RelationalEventId.PendingModelChangesWarning);
		});
	}

	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddAutoMapper(cfg =>
{
	cfg.AddProfile<AutoMapperConfiguration>();
});

builder.Services.AddSignalR();

builder.Services.AddMvcConfiguration();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.ResolveDependencies();

builder.Configuration.Get<AppSettings>();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

using (var scope = builder.Services.BuildServiceProvider().CreateScope())
{
	var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

	try
	{
		// Testa a conexão
		if (dbContext.Database.CanConnect())
		{
			Console.WriteLine("✅ Conexão com o banco estabelecida!");

			var languageService = scope.ServiceProvider.GetRequiredService<ILanguageService>();
			var languages = languageService.GetLanguages().GetAwaiter().GetResult();
			var cultures = languages.Select(x => new CultureInfo(x.Culture)).ToList();

			if (cultures.Any())
			{
				builder.Services.Configure<RequestLocalizationOptions>(options =>
				{
					options.DefaultRequestCulture = new RequestCulture(cultures.FirstOrDefault(c => c.Name == "en-US")?.Name ?? cultures[0].Name);
					options.SupportedCultures = cultures;
					options.SupportedUICultures = cultures;
				});
			}

			var siteSetting = dbContext.SiteSettings.FirstOrDefault();
			if (siteSetting != null)
			{
				builder.Services.Configure<SiteSetting>(options =>
				{
					options.Id = siteSetting.Id;
					options.Name = siteSetting.Name;
					options.Email = siteSetting.Email;
					options.Phone = siteSetting.Phone;
					options.Document = siteSetting.Document;
					options.Address = siteSetting.Address;
				});
			}

			Console.WriteLine("✅ Banco verificado/criado com sucesso!");
		}
		else
		{
			Console.WriteLine("❌ Não foi possível conectar ao banco.");
		}
	}
	catch (Exception ex)
	{
		Console.WriteLine($"❌ Erro ao verificar o banco: {ex.Message}");
	}
}

var app = builder.Build();

app.MapHub<NotificationHub>("/hub/notifications");

Console.WriteLine($"{DateTime.Now} | Environment: " + builder.Environment);

if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
	app.UseDeveloperExceptionPage();
	app.UseMigrationsEndPoint();
}
else
{
	app.UseExceptionHandler("/erro/500");
	app.UseStatusCodePagesWithRedirects("/erro/{0}");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseGlobalization();
app.UseRequestLocalization();

// app.UseKissLogMiddleware() deve ser referenciado depois de app.UseAuthentication(), app.UseSession()
app.UseKissLogMiddleware(options =>
{
	KissLogConfiguration.ConfigureKissLog(options, builder.Configuration);
});

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();
app.MapRazorPages();

app.Run();
