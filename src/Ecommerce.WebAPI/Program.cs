using DotNetEnv;
using Ecommerce.Application;
using Ecommerce.Infrastructure;
using Ecommerce.Infrastructure.Persistence.Configurations;
using Ecommerce.WebAPI.Endpoints;
using Ecommerce.WebAPI.Extensions;
using Ecommerce.WebAPI.Middleware;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

var connectionString = DatabaseConfiguration.GetConnectionString();
builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString;

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Đăng ký toàn bộ các cấu hình (Auth, policy...) qua file Extension
builder.Services.AddWebAPIServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTime.UtcNow,
    Version = "1.0.0"
}))
.WithName("HealthCheck")
.WithTags("System");

app.MapAuthEndpoints();

app.Run();
