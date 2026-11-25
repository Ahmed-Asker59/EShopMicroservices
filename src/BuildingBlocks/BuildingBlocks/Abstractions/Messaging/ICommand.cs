using BuildingBlocks.Abstractions.Results;
using MediatR;


namespace BuildingBlocks.Abstractions.Messaging
{
    public interface ICommand : IRequest<Result>, IBaseCommand
    {

    }
    public  interface ICommand<TResponse>:IRequest<Result<TResponse>>,IBaseCommand
    {
    }

    public interface IBaseCommand
    {

    }
}
