using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using ProjectBaseNetCore10.Domain.Models.AppSettings;

public static class SwaggerConfiguration
{
	public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
	{
		services.AddEndpointsApiExplorer();

		services.AddSwaggerGen(options =>
		{
			var provider = services.BuildServiceProvider()
									.GetRequiredService<IApiVersionDescriptionProvider>();

			var env = services.BuildServiceProvider()
				  .GetRequiredService<IHostEnvironment>();

			foreach (var description in provider.ApiVersionDescriptions)
			{
				options.SwaggerDoc(
					description.GroupName,
					CreateInfoForApiVersion(description, env));
			}

			// JWT (se usar autenticação)
			options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
			{
				Name = "Authorization",
				Type = SecuritySchemeType.Http,
				Scheme = "bearer",
				BearerFormat = "JWT",
				In = ParameterLocation.Header,
				Description = "Informe o token JWT"
			});

			options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
			{
				[new OpenApiSecuritySchemeReference("bearer", document)] = []
			});
		});

		return services;
	}

	public static IApplicationBuilder UseSwaggerConfiguration(this IApplicationBuilder app)
	{
		var provider = app.ApplicationServices
			.GetRequiredService<IApiVersionDescriptionProvider>();

		var env = app.ApplicationServices
			.GetRequiredService<IHostEnvironment>();

		app.UseSwagger();

		app.UseSwaggerUI(options =>
		{
			foreach (var description in provider.ApiVersionDescriptions)
			{
				options.SwaggerEndpoint(
					$"/swagger/{description.GroupName}/swagger.json",
					CreateInfoForApiVersion(description, env).Title
				);
			}
		});

		return app;
	}

	private static OpenApiInfo CreateInfoForApiVersion(
		ApiVersionDescription description,
		IHostEnvironment env)
	{
		var info = new OpenApiInfo
		{
			Title = $"{AppSettings.ProjectName} API {description.GroupName.ToUpper()} - ({env.EnvironmentName})",
			Version = description.ApiVersion.ToString(),
		};

		if (description.IsDeprecated)
		{
			info.Description += " This version is obsolete!";
		}

		return info;
	}
}