using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagementSystem.Infrastructure.Persistence.Context;
using TaskManagementSystem.Infrastructure.Persistence.Repositories;
using TaskManagmentSystem.Application.Interfaces.Repositories;

namespace TaskManagementSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrstructuerDependencies(this IServiceCollection services)
        {
            services.AddDbContext<TaskManagmentDbContext>(o => o.UseInMemoryDatabase("TaskManagementDb"));
            
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
           
            return services;
        }
    }
}
