using MediatR;
using OrderService.Domain.Shared;

namespace OrderService.Application.Abstractions.Messaging;

public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}
