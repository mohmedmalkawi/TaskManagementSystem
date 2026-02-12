using TaskManagementSystem.Infrastructure.Persistence.Context;
using TaskManagmentSystem.Domain.Entities;
using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Infrastructure.Persistence.Seed
{
    internal static class Seeder
    {
        public static void Seed(TaskManagmentDbContext context)
        {
            if (!context.Set<User>().Any())
                SeedUsers(context);

            if (!context.Set<TaskItem>().Any())
                SeedTaskItems(context);
        }

        private static void SeedUsers(TaskManagmentDbContext context)
        {
            if (context.Set<User>().Any())
                return;

            var admin = new User("Admin User", "admin@mailinator.com", UserRole.Admin);

            var normalUser = new User("Normal User", "user@mailinator.com", UserRole.User);

            context.Set<User>().AddRange(admin, normalUser);

            context.SaveChanges();
        }

        private static void SeedTaskItems(TaskManagmentDbContext context)
        {
            if (context.Set<TaskItem>().Any())
                return;

            var admin = context.Set<User>().First(x => x.Role == UserRole.Admin);
            var normalUser = context.Set<User>().First(x => x.Role == UserRole.User);

            var taskItems = new List<TaskItem>
            {
                new TaskItem( "Test one", "Hi From Test One", admin.Id,admin.Id),

                new TaskItem("Test two", "Hi From Test Two",normalUser.Id,admin.Id),
                
                new TaskItem("Test Three", "Hi From Test Three",normalUser.Id,admin.Id),
            };

            context.Set<TaskItem>().AddRange(taskItems);
            context.SaveChanges();
        }
    }
}
