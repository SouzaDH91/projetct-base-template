using Asp.Versioning.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProjectBaseNetCore10.Domain.Models.AppSettings;
using ProjectBaseNetCore10.Infrastructure.Data.Context;
using ProjectBaseNetCore10.Infrastructure.SignalR;
using ProjectBaseNetCore10.Presentation.Api.Configurations;
using ProjectBaseNetCore10.Presentation.Api.Configurations.v1;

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
