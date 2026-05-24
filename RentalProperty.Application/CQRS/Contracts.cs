using MediatR;

namespace RentalProperty.Application.CQRS
{
    /// <summary>
    /// Base query interface for handling read operations
    /// </summary>
    /// <typeparam name="TResponse">The response type</typeparam>
    public interface IQuery<out TResponse> : IRequest<TResponse>
    {
    }

    /// <summary>
    /// Base command interface for handling write operations
    /// </summary>
    /// <typeparam name="TResponse">The response type</typeparam>
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {
    }

    /// <summary>
    /// Base query handler
    /// </summary>
    /// <typeparam name="TQuery">The query type</typeparam>
    /// <typeparam name="TResponse">The response type</typeparam>
    public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
    }

    /// <summary>
    /// Base command handler
    /// </summary>
    /// <typeparam name="TCommand">The command type</typeparam>
    /// <typeparam name="TResponse">The response type</typeparam>
    public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
    }
}
