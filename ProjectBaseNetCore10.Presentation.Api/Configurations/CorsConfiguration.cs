namespace ProjectBaseNetCore10.Presentation.Api.Configurations
{
    public static class CorsConfiguration
    {
        public static IServiceCollection AddCorsConfiguration(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("Production",
                       builder =>
                           builder
                               .WithOrigins("")
                               .SetIsOriginAllowedToAllowWildcardSubdomains()
                               .AllowAnyMethod()
                               .AllowAnyHeader());

                options.AddPolicy("Development",
                    builder =>
                        builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            return services;
        }

        public static IApplicationBuilder UseCorsConfig(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsProduction())
            {
                app.UseCors("Production");
                app.UseHsts();
            }
            else
            {
                app.UseCors("Development");
            }

            return app;
        }
    }
}
