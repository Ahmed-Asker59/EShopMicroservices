using Basket.API.Errors;

namespace Basket.API.Basket.GetBasket;

public record GetBasketQuery(string UserName) : IQuery<ShoppingCart>;

public class GetBasketQueryHandlerbasket(IBasketRepository respository) : IQueryHandler<GetBasketQuery, ShoppingCart>
{
    public async Task<Result<ShoppingCart>> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {
        var basket = await respository.GetBasket(request.UserName, cancellationToken);
        if (basket is null) return Result.Failure<ShoppingCart>(BasketErrors.NotFound);
        return basket;
    }
}
