using DotNetEnv;
using Ecommerce.Application;
using Ecommerce.Infrastructure;
using Ecommerce.Infrastructure.Persistence.Configurations;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

var connectionString = DatabaseConfiguration.GetConnectionString();
builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString;

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Dùng built-in .NET 10 OpenAPI thay vì Swashbuckle (tương thích với net10.0)
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTime.UtcNow,
    Version = "1.0.0"
}))
.WithName("HealthCheck")
.WithTags("System");

// TODO: Register feature endpoint groups (Products, Orders, Auth...)
// app.MapGroup("/api/v1").MapProductEndpoints();

app.Run();
