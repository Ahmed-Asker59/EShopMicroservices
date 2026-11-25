
using BuildingBlocks.Abstractions.Results;
using MediatR;

namespace BuildingBlocks.Abstractions.Messaging
{
    public interface IQuery<TResponse> : IRequest<Result<TResponse>>
        where TResponse:notnull 
    {
    }
}
