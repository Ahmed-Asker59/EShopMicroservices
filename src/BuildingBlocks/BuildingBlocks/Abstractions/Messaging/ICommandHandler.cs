using BuildingBlocks.Abstractions.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Abstractions.Messaging
{
    public interface ICommandHandler<TCommand,TResponse>:IRequestHandler<TCommand,Result<TResponse>>
        where TCommand: ICommand<TResponse>
        where TResponse : notnull
    {
    }

    public interface ICommandHandler<TCommand>:IRequestHandler<TCommand,Result>
        where TCommand:ICommand
    {

    }
}
