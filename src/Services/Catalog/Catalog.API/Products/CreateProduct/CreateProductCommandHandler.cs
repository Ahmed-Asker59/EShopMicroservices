namespace Catalog.API.Products.CreateProduct
{
    public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price) : ICommand<Guid>;
    public record CreatProductResult(Guid Id);


    public class CreateProductCommandHandler(IDocumentSession documentSession) : ICommandHandler<CreateProductCommand, Guid>
    {
        public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product()
            {
                Name = request.Name,
                Category = request.Category,
                Description = request.Description,
                ImageFile = request.ImageFile,
                Price = request.Price

            };

            documentSession.Store(product);
            await documentSession.SaveChangesAsync();
            return product.Id;
        }
    }
}
