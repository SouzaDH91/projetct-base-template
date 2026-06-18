using ProjectBaseNetCore10.Presentation.Api.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ProjectBaseNetCore10.Presentation.Api.Configurations
{
    public static class ApiConfiguration
    {
        public static IServiceCollection AddApiConfiguration(this IServiceCollection services)
        {
            services.AddControllers(x =>
            {
                x.Filters.Add<HttpResponseExceptionFilter>();
            });

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            return services;
        }
    }
}
