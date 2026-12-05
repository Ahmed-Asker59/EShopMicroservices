namespace Catalog.API.Products.GetProducts;

//public record GetProductsRequest();


public class GetProductsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async (ISender sender) =>
        {
            var result = await sender.Send(new GetProductsQuery());

      
            return Results.Ok(result);
        })
        .WithName("GetProducts")
        .Produces<Result<IEnumerable<ProductResponse>>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Get Products")
        .WithDescription("Get Products");
    }
}