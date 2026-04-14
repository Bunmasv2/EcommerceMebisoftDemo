using Ecommerce.Application.Features.Cart.Commands;
using Ecommerce.Application.Features.Cart.DTOs;
using Ecommerce.Application.Features.Cart.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.WebAPI.Endpoints;

public static class CartEndpoints
{
    public static void MapCartEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/cart").RequireAuthorization();

        group.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetCartQuery());
            return Results.Ok(result);
        })
        .WithName("GetCart")
        .WithOpenApi();

        group.MapPost("/add", async ([FromBody] AddToCartRequest request, IMediator mediator) =>
        {
            var command = new AddToCartCommand(request.ProductId, request.Quantity);
            var result = await mediator.Send(command);
            return Results.Ok(result);
        })
        .WithName("AddToCart")
        .WithOpenApi();

        group.MapPut("/items/{id}", async (Guid id, [FromBody] UpdateCartItemRequest request, IMediator mediator) =>
        {
            var command = new UpdateCartItemCommand(id, request.Quantity);
            var result = await mediator.Send(command);
            return Results.Ok(result);
        })
        .WithName("UpdateCartItem")
        .WithOpenApi();
    }
}
