using Ecommerce.Application.Features.Auth.Commands;
using MediatR;

namespace Ecommerce.WebAPI.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/auth").WithTags("Authentication");

        group.MapPost("/register", async (RegisterUserCommand command, IMediator mediator) =>
        {
            try
            {
                var response = await mediator.Send(command);
                return Results.Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        })
        .WithName("RegisterUser")
        .Produces<Ecommerce.Application.Features.Auth.DTOs.AuthResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/login", async (LoginUserCommand command, IMediator mediator) =>
        {
            try
            {
                var response = await mediator.Send(command);
                return Results.Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Results.Unauthorized();
            }
        })
        .WithName("LoginUser")
        .Produces<Ecommerce.Application.Features.Auth.DTOs.AuthResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);
    }
}
