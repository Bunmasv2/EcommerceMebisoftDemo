using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.WebAPI.Services;

namespace Ecommerce.WebAPI.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWebAPIServices(this IServiceCollection services)
    {
        // Add Authentication & Authorization
        var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "fallback_secret_key_needs_to_be_long_enough_for_hmac_sha256";
        var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "Ecommerce.API";
        var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "Ecommerce.Client";

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
            options.AddPolicy("RequireUserRole", policy => policy.RequireRole("User"));
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUserService>();

        services.AddEndpointsApiExplorer();
        services.AddOpenApi();

        return services;
    }
}
