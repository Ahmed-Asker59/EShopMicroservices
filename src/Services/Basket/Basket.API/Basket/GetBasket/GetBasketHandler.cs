
namespace Basket.API.Basket.GetBasket;

public record GetBasketQuery(string UserName) : IQuery<ShoppingCart>;

public class GetBasketQueryHandler : IQueryHandler<GetBasketQuery, ShoppingCart>
{
    public async Task<Result<ShoppingCart>> Handle(GetBasketQuery request, CancellationToken cancellationToken)
    {

        return new ShoppingCart("asker");
    }
}
