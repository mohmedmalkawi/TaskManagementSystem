using TaskManagementSystem.Infrastructure.Persistence.Context;

namespace TaskManagementSystem.API.Middlewares
{
    public class UnitOfWorkMiddleware
    {
        private readonly RequestDelegate _next;

        public UnitOfWorkMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, TaskManagmentDbContext dbContext)
        {
            await _next(context);

            if (IsSuccessfulWriteRequest(context) && dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync();
        }

        private static bool IsSuccessfulWriteRequest(HttpContext context)
        {
            return context.Response.StatusCode < 400 &&
                   context.Request.Method != HttpMethods.Get;
        }
    }
}
