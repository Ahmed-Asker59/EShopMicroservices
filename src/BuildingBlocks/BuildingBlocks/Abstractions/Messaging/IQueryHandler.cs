using BuildingBlocks.Abstractions.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Abstractions.Messaging
{
    public interface IQueryHandler<TQuery,TResponse>:IRequestHandler<TQuery,Result<TResponse>>
        where TQuery : IQuery<TResponse>
        where TResponse : notnull
       
    {
    }
}
