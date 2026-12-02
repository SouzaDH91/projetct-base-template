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

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
	// Criamos um escopo temporário para acessar o banco de dados durante a configuração
	using (var serviceScope = builder.Services.BuildServiceProvider().CreateScope())
	{
		var languageService = serviceScope.ServiceProvider.GetRequiredService<ILanguageService>();

		// Use .GetAwaiter().GetResult() para chamadas síncronas no Program.cs
		var languages = languageService.GetLanguages().GetAwaiter().GetResult();
		var cultures = languages.Select(x => new CultureInfo(x.Culture)).ToList();

		if (cultures.Any())
		{
			options.DefaultRequestCulture = new RequestCulture(cultures.FirstOrDefault(c => c.Name == "en-US")?.Name ?? cultures[0].Name);
			options.SupportedCultures = cultures;
			options.SupportedUICultures = cultures;
		}
	}
});

var app = builder.Build();

app.MapHub<NotificationHub>("/hub/notifications");

Console.WriteLine($"{DateTime.Now} | Environment: " + builder.Environment);

/*using (var scope = app.Services.CreateScope())
{
	var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

	try
	{
		// Testa a conexão
		if (dbContext.Database.CanConnect())
		{
			Console.WriteLine("✅ Conexão com o banco estabelecida!");

			var languageService = scope.ServiceProvider.GetRequiredService<ILanguageService>();
			var languages = languageService.GetLanguages();
			var cultures = languages.Result.Select(x => new CultureInfo(x.Culture)).ToArray();

			builder.Services.Configure<RequestLocalizationOptions>(options =>
			{
				var englishCulture = cultures.FirstOrDefault(x => x.Name == "en-US");
				options.DefaultRequestCulture = new RequestCulture(englishCulture?.Name ?? "en-US");

				options.SupportedCultures = cultures;
				options.SupportedUICultures = cultures;
			});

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
}*/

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
