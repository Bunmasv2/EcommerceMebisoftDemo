using DotNetEnv;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public static class DatabaseConfiguration
{
    public static string GetConnectionString()
    {
        Env.TraversePath().Load();

        var server   = Environment.GetEnvironmentVariable("SQLSERVER_SERVER")   ?? "localhost";
        var database = Environment.GetEnvironmentVariable("SQLSERVER_DATABASE") ?? "EcommerceDemoMebisoft";
        var trusted  = Environment.GetEnvironmentVariable("SQLSERVER_TRUSTED_CONNECTION");
        var user     = Environment.GetEnvironmentVariable("SQLSERVER_USER")     ?? "sa";
        var password = Environment.GetEnvironmentVariable("SQLSERVER_PASSWORD") ?? "";

        var isTrusted = !string.IsNullOrEmpty(trusted) && trusted.Equals("true", StringComparison.OrdinalIgnoreCase);

        return isTrusted
            ? $"Server={server};Database={database};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
            : $"Server={server};Database={database};User Id={user};Password={password};TrustServerCertificate=True;MultipleActiveResultSets=True;";
    }
}