using Ecommerce.Application.Features.Products.Commands;
using Ecommerce.Application.Features.Products.DTOs;
using Ecommerce.Application.Features.Products.Queries;
using Ecommerce.Application.Common.Models;
using MediatR;

namespace Ecommerce.WebAPI.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/products").WithTags("Products");

        group.MapGet("", GetProducts)
            .WithName("GetProducts")
            .WithOpenApi()
            .AllowAnonymous()
            .Produces<PaginatedResponse<ProductDto>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("{id:guid}", GetProductById)
            .WithName("GetProductById")
            .WithOpenApi()
            .AllowAnonymous()
            .Produces<ProductDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("", CreateProduct)
            .WithName("CreateProduct")
            .WithOpenApi()
            .RequireAuthorization("RequireAdminRole")
            .Produces<ProductDto>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status403Forbidden);

        group.MapPut("{id:guid}", UpdateProduct)
            .WithName("UpdateProduct")
            .WithOpenApi()
            .RequireAuthorization("RequireAdminRole")
            .Produces<ProductDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("{id:guid}", DeleteProduct)
            .WithName("DeleteProduct")
            .WithOpenApi()
            .RequireAuthorization("RequireAdminRole")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status403Forbidden)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetProducts(
        [AsParameters] GetProductsQueryParams queryParams,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var query = new GetProductsQuery(
            Page: queryParams.Page,
            PageSize: queryParams.PageSize,
            CategoryId: queryParams.CategoryId,
            MinPrice: queryParams.MinPrice,
            MaxPrice: queryParams.MaxPrice
        );

        var result = await mediator.Send(query, cancellationToken);
        return Results.Ok(result);
    }

    private static async Task<IResult> GetProductById(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery(id);
        var result = await mediator.Send(query, cancellationToken);
        return Results.Ok(result);
    }

    private static async Task<IResult> CreateProduct(
        CreateProductDto dto,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            Name: dto.Name,
            Description: dto.Description,
            Price: dto.Price,
            Stock: dto.Stock,
            CategoryId: dto.CategoryId
        );

        var result = await mediator.Send(command, cancellationToken);
        return Results.Created($"/api/v1/products/{result.Id}", result);
    }

    private static async Task<IResult> UpdateProduct(
        Guid id,
        UpdateProductDto dto,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            Id: id,
            Name: dto.Name,
            Description: dto.Description,
            Price: dto.Price,
            Stock: dto.Stock,
            CategoryId: dto.CategoryId
        );

        var result = await mediator.Send(command, cancellationToken);
        return Results.Ok(result);
    }

    private static async Task<IResult> DeleteProduct(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand(id);
        await mediator.Send(command, cancellationToken);
        return Results.Ok(new { message = "Sản phẩm đã được xóa thành công" });
    }
}

public class GetProductsQueryParams
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public Guid? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}
