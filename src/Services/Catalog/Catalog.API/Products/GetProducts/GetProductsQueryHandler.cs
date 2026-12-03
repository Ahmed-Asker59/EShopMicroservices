namespace Catalog.API.Products.GetProducts;

public record GetProductsQuery() : IQuery<IEnumerable<ProductResponse>>;


internal class GetProductsQueryHandler
    (IDocumentSession session, ILogger<GetProductsQueryHandler> logger)
    : IQueryHandler<GetProductsQuery, IEnumerable<ProductResponse>>
{
    public async Task<Result<IEnumerable<ProductResponse>>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        logger.LogInformation("GetProductsQueryHandler.Handle called with {@Query}", query);

        var products = await session.Query<Product>().ToListAsync(cancellationToken);

        var response = products
            .Select(p => new ProductResponse(
                p.Id, p.Name, p.Category, p.Description, p.ImageFile, p.Price))
            .ToList();

        return response;
    }


}


