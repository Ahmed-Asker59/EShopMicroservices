namespace Basket.API.Basket.DeleteBasket;

public record DeleteBasketCommand(string UserName) : ICommand<bool>;


public class DeleteBasketCommandValidator : AbstractValidator<DeleteBasketCommand>
{
    public DeleteBasketCommandValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName is required");
    }
}

public class DeleteBasketCommandHandler(IBasketRepository respository)
    : ICommandHandler<DeleteBasketCommand, bool>
{
    public async Task<Result<bool>> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
    {

        await respository.DeleteBasket(command.UserName,cancellationToken);

        return true;
    }
}