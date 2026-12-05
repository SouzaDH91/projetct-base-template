using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProjectBaseNetCore10.Domain.Entities;
using ProjectBaseNetCore10.Domain.Interfaces.Services;
using ProjectBaseNetCore10.Domain.Models.AppSettings;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using ProjectBaseNetCore10.Infrastructure.SignalR;
using ProjectBaseNetCore10.Presentation.Api.Configurations;
using ProjectBaseNetCore10.Presentation.Api.Configurations.v1;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var environment = builder.Environment;

builder.Configuration
	.SetBasePath(environment.ContentRootPath)
	.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
	.AddJsonFile($"appsettings.{environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
	.AddEnvironmentVariables();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Adicionar serviços ao contêiner
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
	if (!environment.IsProduction())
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

builder.Services.AddApiConfiguration();
builder.Services.AddIdentityConfiguration(builder.Configuration);
builder.Services.AddAutoMapper(cfg =>
{
	cfg.AddProfile<AutoMapperConfiguration>();
});
builder.Services.AddSignalR();
builder.Services.AddCorsConfiguration();
builder.Services.AddApiVersioningConfiguration();
builder.Services.AddSwaggerConfiguration();
builder.Services.ResolveDependencies();
builder.Configuration.Get<AppSettings>();

using (var scope = builder.Services.BuildServiceProvider().CreateScope())
{
	var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

	try
	{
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

// Configure the HTTP request pipeline.
if (!app.Environment.IsProduction())
{
	app.UseDeveloperExceptionPage();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
	var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
	foreach (var description in provider.ApiVersionDescriptions)
	{
		options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
	}
});

app.UseCorsConfig(app.Environment);

app.UseHttpsRedirection();
app.UseHsts();
app.UseRouting();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
