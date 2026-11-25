using BuildingBlocks.Abstractions.Messaging;
using BuildingBlocks.Abstractions.Results;
using System.Windows.Input;

namespace Catalog.API.Products
{
    public record CreatProductCommand(Guid Id, string Name, List<string> Category, string Description, string ImageFile, decimal Price):ICommand<CreatProductResult>
    public record CreatProductResult(Guid Id);


    public class CreateProductCommandHandler : ICommandHandler<CreatProductCommand, CreatProductResult>
    {
        public Task<Result<CreatProductResult>> Handle(CreatProductCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
