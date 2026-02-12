using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace TaskManagementSystem.Infrastructure.Persistence.EntitiesConfigs
{
    public static class ModelBuilderExtensions
    {
        public static void ApplyAllConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
