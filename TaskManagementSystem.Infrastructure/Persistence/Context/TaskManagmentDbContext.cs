using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Infrastructure.Persistence.EntitiesConfigs;

namespace TaskManagementSystem.Infrastructure.Persistence.Context
{
    public class TaskManagmentDbContext : DbContext
    {
        public TaskManagmentDbContext(DbContextOptions<TaskManagmentDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyAllConfigurations();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseLazyLoadingProxies();
        }
    }
}
