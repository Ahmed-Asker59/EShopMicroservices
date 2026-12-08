
namespace Basket.API.Basket.GetBasket;

//public record GetBasketRequest(string UserName); 
//public record GetBasketResponse(ShoppingCart Cart);

public class GetBasketEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/basket/{userName}", async (string userName, ISender sender) =>
        {
            var result = await sender.Send(new GetBasketQuery(userName));
            if (result.IsFailure) return Results.NotFound(result.Error);
            return Results.Ok(result);
        })
        .WithName("GetProductById")
        .Produces<Result<ShoppingCart>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Get Product By Id")
        .WithDescription("Get Product By Id");
    }
}