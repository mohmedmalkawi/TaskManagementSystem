using TaskManagementSystem.API.Common;
using TaskManagementSystem.API.Middlewares;
using TaskManagementSystem.Infrastructure;
using TaskManagmentSystem.Application;
using TaskManagmentSystem.Application.Interfaces;

namespace TaskManagementSystem.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddInfrstructuerDependencies();
            services.AddApplicationDependencies(configuration);
            services.AddScoped<IUserSession, UserSession>();
            return services;
        }

        public static WebApplication UseApiMiddlewares(this WebApplication app)
        {
            app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
            app.UseMiddleware<GlobalLoggingMiddleware>();
            app.UseMiddleware<PermissionAuthorizationMiddleware>();
            app.UseMiddleware<UnitOfWorkMiddleware>();
            return app;
        }
    }
}