using Catalog.API.Products.GetProducts;


namespace Catalog.API.Products.GetProductByCategory;

public record GetProductByCategoryQuery(string Cateogry) : IQuery<IEnumerable<ProductResponse>>;
public class GetProductByCategoryQueryHandler(IDocumentSession session, ILogger<GetProductByCategoryQueryHandler> logger) : IQueryHandler<GetProductByCategoryQuery, IEnumerable<ProductResponse>>
{
    public async Task<Result<IEnumerable<ProductResponse>>> Handle(GetProductByCategoryQuery query, CancellationToken cancellationToken)
    {

        logger.LogInformation("GetProductByCategoryQueryHandler.Handle called with {@Query}", query);

        var products = await session.Query<Product>()
            .Where(p => p.Category.Contains(query.Cateogry))
            .ToListAsync(cancellationToken);

        var response = products
           .Select(p => new ProductResponse(
               p.Id, p.Name, p.Category, p.Description, p.ImageFile, p.Price))
           .ToList();

        return response;
    }
}

