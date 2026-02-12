using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TaskManagmentSystem.Application.Interfaces.Services;
using TaskManagmentSystem.Application.Services;
using TaskManagmentSystem.Application.Settings;

namespace TaskManagmentSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ApplicationSettings>(options => configuration.GetSection("ApplicationSettings").Bind(options));
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITaskItemService, TaskItemService>();

            return services;
        }

    }
}
