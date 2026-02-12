using Serilog;
using TaskManagementSystem.API;
using TaskManagementSystem.API.Swagger;
using TaskManagementSystem.Infrastructure.Persistence.Context;
using TaskManagmentSystem.Infrastructure.Persistence.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, logger) => logger
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14));

builder.Services.AddControllers();

builder.Services.AddApiDependencies(builder.Configuration);

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<AddSwaggerHeadersOperationFilter>();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1"));
}
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<TaskManagmentDbContext>();

    Seeder.Seed(dbContext);
}

app.UseHttpsRedirection();

app.UseApiMiddlewares();

app.UseAuthorization();

app.MapControllers();

app.Run();