using Catalog.API.Errors;
using Catalog.API.Products.GetProducts;

namespace Catalog.API.Products.GetProductById;

public record GetProductByIdQuery(Guid Id) : IQuery<ProductResponse>;


internal class GetProductByIdQueryHandler
    (IDocumentSession session, ILogger<GetProductByIdQueryHandler> logger)
    : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        logger.LogInformation("GetProductByIdQueryHandler.Handle called with {@Query}", query);

        var product = await session.LoadAsync<Product>(query.Id, cancellationToken);

        if (product is null)
            return Result.Failure<ProductResponse>(ProductErrors.ProductNotFound);

        return new ProductResponse(
            product.Id,
            product.Name,
            product.Category,
            product.Description,
            product.ImageFile,
            product.Price);

    
    }
}