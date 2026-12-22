
using Catalog.API.Products.GetProducts;

namespace Catalog.API.Products.GetProductById;

//public record GetProductByIdRequest();


public class GetProductByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products/{id}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetProductByIdQuery(id));

            if (result.IsFailure) return Results.NotFound(result.Error);
            return Results.Ok(result);
        })
        .WithName("GetProductById")
        .Produces<Result<ProductResponse>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Get Product By Id")
        .WithDescription("Get Product By Id");
    }
}